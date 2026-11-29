package main

import (
	"reflect"
	"strings"
	"testing"
)

func TestReadEvents(t *testing.T) {
	stream := "event: Connected\ndata: {\"tableId\":\"t\"}\n\n" +
		": keep-alive\n\n" +
		"data: line1\r\ndata: line2\r\n\r\n" +
		"event: PlayerJoined\ndata:{\"name\":\"Danny\"}\n\n" +
		"event: Incomplete\ndata: never dispatched\n"

	var got []Event
	if err := readEvents(strings.NewReader(stream), func(e Event) { got = append(got, e) }); err != nil {
		t.Fatal(err)
	}

	want := []Event{
		{"Connected", `{"tableId":"t"}`},
		{"message", "line1\nline2"},
		{"PlayerJoined", `{"name":"Danny"}`},
	}
	if !reflect.DeepEqual(got, want) {
		t.Fatalf("got %#v\nwant %#v", got, want)
	}
}
