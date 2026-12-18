using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using RS.IntegratedResumeEnvironment.Application.Abstractions.Messaging;
using RS.IntegratedResumeEnvironment.Application.Features.Terminal;
using RS.IntegratedResumeEnvironment.Domain.Common;
using RS.IntegratedResumeEnvironment.Domain.Terminal;
using Xunit;

namespace RS.IntegratedResumeEnvironment.Application.Tests;

/// <summary>
/// Tests of the mediator and its pipeline behaviors.
/// </summary>
public sealed class MessagingTests
{
    /// <summary>
    /// Behaviors run in registration order, outermost first.
    /// </summary>
    /// <returns>The task.</returns>
    [Fact]
    public async Task SenderRunsBehaviorsInRegistrationOrderAsync()
    {
        List<string> calls = [];
        await using ServiceProvider provider = TestHost.Build(services =>
        {
            services.AddSingleton(calls);
            services.AddScoped<IQueryHandler<PingQuery, Result<string, Error>>, PingHandler>();
            services.AddScoped<IPipelineBehavior<PingQuery, Result<string, Error>>, OuterBehavior>();
            services.AddScoped<IPipelineBehavior<PingQuery, Result<string, Error>>, InnerBehavior>();
        });
        await using AsyncServiceScope scope = provider.CreateAsyncScope();

        Result<string, Error> result = await TestHost.SenderOf(scope).SendAsync(new PingQuery(), CancellationToken.None).ConfigureAwait(true);

        result.Value.Should().Be("pong");
        calls.Should().Equal("outer", "inner", "handler");
    }

    /// <summary>
    /// An invalid command fails validation without reaching its handler.
    /// </summary>
    /// <returns>The task.</returns>
    [Fact]
    public async Task ValidationBehaviorReturnsValidationErrorAsync()
    {
        await using ServiceProvider provider = TestHost.Build();
        await using AsyncServiceScope scope = provider.CreateAsyncScope();

        Result<TerminalExecution, Error> result = await TestHost.SenderOf(scope)
            .SendAsync(new ExecuteTerminalCommandCommand(Samples.Script, string.Empty), CancellationToken.None)
            .ConfigureAwait(true);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().BeOfType<InvalidRequestError>();
        result.Error.Type.Should().Be(ErrorType.Validation);
    }

    /// <summary>
    /// A known command returns its recorded output and result screen flag.
    /// </summary>
    /// <returns>The task.</returns>
    [Fact]
    public async Task ExecuteKnownCommandReturnsOutputAsync()
    {
        await using ServiceProvider provider = TestHost.Build();
        await using AsyncServiceScope scope = provider.CreateAsyncScope();

        Result<TerminalExecution, Error> result = await TestHost.SenderOf(scope)
            .SendAsync(new ExecuteTerminalCommandCommand(Samples.Script, "npm run dev"), CancellationToken.None)
            .ConfigureAwait(true);

        result.Value.OpensResultScreen.Should().BeTrue();
        result.Value.Lines.Should().HaveCount(1);
    }

    /// <summary>
    /// An unknown command returns a not-found error.
    /// </summary>
    /// <returns>The task.</returns>
    [Fact]
    public async Task ExecuteUnknownCommandReturnsNotFoundAsync()
    {
        await using ServiceProvider provider = TestHost.Build();
        await using AsyncServiceScope scope = provider.CreateAsyncScope();

        Result<TerminalExecution, Error> result = await TestHost.SenderOf(scope)
            .SendAsync(new ExecuteTerminalCommandCommand(Samples.Script, "rm -rf"), CancellationToken.None)
            .ConfigureAwait(true);

        result.Error.Code.Should().Be("Terminal.CommandNotFound");
    }

    /// <summary>
    /// The built-in commands clear and list.
    /// </summary>
    /// <returns>The task.</returns>
    [Fact]
    public async Task ExecuteClearAndHelpAreBuiltInAsync()
    {
        await using ServiceProvider provider = TestHost.Build();
        await using AsyncServiceScope scope = provider.CreateAsyncScope();
        ISender sender = TestHost.SenderOf(scope);

        Result<TerminalExecution, Error> clear = await sender.SendAsync(new ExecuteTerminalCommandCommand(Samples.Script, "clear"), CancellationToken.None).ConfigureAwait(true);
        Result<TerminalExecution, Error> help = await sender.SendAsync(new ExecuteTerminalCommandCommand(Samples.Script, "help"), CancellationToken.None).ConfigureAwait(true);

        clear.Value.Clear.Should().BeTrue();
        help.Value.Lines.Count.Should().Be(3 + 2 + Samples.Script.Commands.Count);
    }

    /// <summary>
    /// The run command prefers a result screen command and then the default.
    /// </summary>
    /// <returns>The task.</returns>
    [Fact]
    public async Task GetRunCommandPrefersResultScreenThenDefaultAsync()
    {
        await using ServiceProvider provider = TestHost.Build();
        await using AsyncServiceScope scope = provider.CreateAsyncScope();
        ISender sender = TestHost.SenderOf(scope);
        ApplicationScript onlyDefault = Samples.Script with { Commands = [.. Samples.Script.Commands.Where(static command => !command.OpensResultScreen)] };

        Result<CommandScript, Error> preferred = await sender.SendAsync(new GetRunCommandQuery(Samples.Script), CancellationToken.None).ConfigureAwait(true);
        Result<CommandScript, Error> fallback = await sender.SendAsync(new GetRunCommandQuery(onlyDefault), CancellationToken.None).ConfigureAwait(true);

        preferred.Value.Input.Should().Be("npm run dev");
        fallback.Value.Input.Should().Be("npm test");
    }

    /// <summary>
    /// With nothing runnable the run command returns a not-found error.
    /// </summary>
    /// <returns>The task.</returns>
    [Fact]
    public async Task GetRunCommandReturnsNotFoundWhenNothingRunnableAsync()
    {
        await using ServiceProvider provider = TestHost.Build();
        await using AsyncServiceScope scope = provider.CreateAsyncScope();

        Result<CommandScript, Error> result = await TestHost.SenderOf(scope).SendAsync(new GetRunCommandQuery(Samples.WithoutRunnable), CancellationToken.None).ConfigureAwait(true);

        result.Error.Should().Be(TerminalErrors.NothingToRun);
    }

    internal sealed record PingQuery : IQuery<Result<string, Error>>;

    internal sealed class PingHandler(List<string> calls) : IQueryHandler<PingQuery, Result<string, Error>>
    {
        public Task<Result<string, Error>> HandleAsync(PingQuery query, CancellationToken ct)
        {
            calls.Add("handler");
            return Task.FromResult(Result<string, Error>.Success("pong"));
        }
    }

    internal sealed class OuterBehavior(List<string> calls) : IPipelineBehavior<PingQuery, Result<string, Error>>
    {
        public Task<Result<string, Error>> HandleAsync(PingQuery request, HandlerDelegate<Result<string, Error>> next, CancellationToken ct)
        {
            calls.Add("outer");
            return next(ct);
        }
    }

    internal sealed class InnerBehavior(List<string> calls) : IPipelineBehavior<PingQuery, Result<string, Error>>
    {
        public Task<Result<string, Error>> HandleAsync(PingQuery request, HandlerDelegate<Result<string, Error>> next, CancellationToken ct)
        {
            calls.Add("inner");
            return next(ct);
        }
    }
}
