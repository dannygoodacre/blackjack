using System.Reflection;
using DannyGoodacre.Results;
using Microsoft.Extensions.Logging;

namespace Blackjack.Grains.Filters;

public sealed partial class GrainExceptionFilter(ILogger<GrainExceptionFilter> logger) : IIncomingGrainCallFilter
{
    public async Task Invoke(IIncomingGrainCallContext context)
    {
        try
        {
            await context.Invoke();
        }
        catch (OperationCanceledException) when (ResultType(context) is { } resultType)
        {
            LogGrainCallMethodCanceled(context.ImplementationMethod);

            context.Result = CreateResult(resultType, typeof(Canceled), typeof(Canceled<>));
        }
        catch (Exception ex) when (ResultType(context) is { } resultType)
        {
            LogGrainCallMethodFailed(ex, context.ImplementationMethod);

            context.Result = CreateResult(resultType, typeof(InternalError), typeof(InternalError<>), new Error(ex.Message));
        }
    }

    // Returns IResult or IResult<T> for methods declared as Task<IResult> / Task<IResult<T>>, otherwise null so
    // everything else (including Orleans' own calls) keeps normal exception behaviour.
    private static Type? ResultType(IIncomingGrainCallContext context)
    {
        Type? returnType = context.InterfaceMethod?.ReturnType;

        if (returnType is not { IsGenericType: true } || returnType.GetGenericTypeDefinition() != typeof(Task<>))
        {
            return null;
        }

        Type resultType = returnType.GetGenericArguments()[0];

        return resultType == typeof(IResult) || (resultType.IsGenericType && resultType.GetGenericTypeDefinition() == typeof(IResult<>))
            ? resultType
            : null;
    }

    private static object CreateResult(Type resultType, Type type, Type genericType, params object[] args)
        => Activator.CreateInstance(resultType == typeof(IResult) ? type : genericType.MakeGenericType(resultType.GetGenericArguments()), args)!;

    [LoggerMessage(LogLevel.Information, "Grain call '{Method}' was canceled.")]
    partial void LogGrainCallMethodCanceled(MethodInfo method);

    [LoggerMessage(LogLevel.Error, "Grain call '{Method}' threw an unhandled exception.")]
    partial void LogGrainCallMethodFailed(Exception exception, MethodInfo method);
}
