// sse-listen prints the server-sent events for one blackjack table.
//
// Usage: go run . [-base http://localhost:5000] <tableId>
package main

import (
	"bufio"
	"context"
	"flag"
	"fmt"
	"io"
	"mime"
	"net/http"
	"os"
	"os/signal"
	"strings"
	"time"
)

type Event struct {
	Name string
	Data string
}

func main() {
	base := flag.String("base", "http://localhost:5000", "API base URL")
	flag.Parse()

	if flag.NArg() != 1 {
		fmt.Fprintln(os.Stderr, "usage: sse-listen [-base URL] <tableId>")
		os.Exit(2)
	}

	ctx, stop := signal.NotifyContext(context.Background(), os.Interrupt)
	defer stop()

	url := strings.TrimRight(*base, "/") + "/tables/" + flag.Arg(0) + "/events"

	if err := listen(ctx, url); err != nil && ctx.Err() == nil {
		fmt.Fprintln(os.Stderr, "error:", err)
		os.Exit(1)
	}
}

func listen(ctx context.Context, url string) error {
	req, err := http.NewRequestWithContext(ctx, http.MethodGet, url, nil)
	if err != nil {
		return err
	}

	req.Header.Set("Accept", "text/event-stream")

	// The default client has no timeout, which a long-lived stream needs.
	resp, err := http.DefaultClient.Do(req)
	if err != nil {
		return err
	}
	defer resp.Body.Close()

	if resp.StatusCode != http.StatusOK {
		body, _ := io.ReadAll(io.LimitReader(resp.Body, 4096))
		return fmt.Errorf("%s: %s", resp.Status, strings.TrimSpace(string(body)))
	}

	if mediaType, _, _ := mime.ParseMediaType(resp.Header.Get("Content-Type")); mediaType != "text/event-stream" {
		return fmt.Errorf("unexpected content type %q", resp.Header.Get("Content-Type"))
	}

	fmt.Fprintln(os.Stderr, "listening on", url)

	err = readEvents(resp.Body, func(e Event) {
		fmt.Printf("%s  %-14s %s\n", time.Now().Format("15:04:05"), e.Name, e.Data)
	})
	if err == nil {
		err = fmt.Errorf("server closed the stream")
	}

	return err
}

// readEvents parses a text/event-stream body and calls onEvent for each complete event.
// Only the event and data fields are used; id and retry are ignored because the server doesn't send them.
func readEvents(r io.Reader, onEvent func(Event)) error {
	scanner := bufio.NewScanner(r)
	scanner.Buffer(make([]byte, 64*1024), 1024*1024)

	var name string
	var data []string

	for scanner.Scan() {
		line := strings.TrimSuffix(scanner.Text(), "\r")

		if line == "" {
			if len(data) > 0 {
				if name == "" {
					name = "message"
				}
				onEvent(Event{Name: name, Data: strings.Join(data, "\n")})
			}
			name, data = "", nil
			continue
		}

		if strings.HasPrefix(line, ":") {
			continue // comment / keep-alive
		}

		field, value, _ := strings.Cut(line, ":")
		value = strings.TrimPrefix(value, " ")

		switch field {
		case "event":
			name = value
		case "data":
			data = append(data, value)
		}
	}

	return scanner.Err()
}
