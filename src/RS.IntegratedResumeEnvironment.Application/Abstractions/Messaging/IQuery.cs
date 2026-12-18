namespace RS.IntegratedResumeEnvironment.Application.Abstractions.Messaging;

internal interface IQuery<out TResponse>
{
    Type ResponseType => typeof(TResponse);
}
