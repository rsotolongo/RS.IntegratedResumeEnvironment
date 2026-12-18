namespace RS.IntegratedResumeEnvironment.Application.Abstractions.Messaging;

internal interface ICommand<out TResponse>
{
    Type ResponseType => typeof(TResponse);
}
