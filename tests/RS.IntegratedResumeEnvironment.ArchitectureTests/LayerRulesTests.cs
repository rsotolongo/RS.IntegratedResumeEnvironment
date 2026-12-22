using System.Reflection;
using FluentAssertions;
using FluentValidation;
using NetArchTest.Rules;
using RS.IntegratedResumeEnvironment.Application;
using RS.IntegratedResumeEnvironment.Application.Abstractions.Messaging;
using RS.IntegratedResumeEnvironment.Domain.Common;
using Xunit;

namespace RS.IntegratedResumeEnvironment.ArchitectureTests;

/// <summary>
/// Layer rules of the solution.
/// </summary>
public sealed class LayerRulesTests
{
    private static readonly Assembly DomainAssembly = typeof(Error).Assembly;
    private static readonly Assembly InfrastructureAssembly = typeof(Infrastructure.DependencyInjection).Assembly;
    private static readonly Assembly ApplicationAssembly = typeof(IApplicationMarker).Assembly;

    /// <summary>
    /// The domain depends on nothing outside itself.
    /// </summary>
    /// <param name="forbidden">A namespace prefix the domain must not use.</param>
    [Theory]
    [InlineData("RS.IntegratedResumeEnvironment.Application")]
    [InlineData("RS.IntegratedResumeEnvironment.Infrastructure")]
    [InlineData("Microsoft.Extensions")]
    [InlineData("Terminal.Gui")]
    [InlineData("FluentValidation")]
    [InlineData("Serilog")]
    public void DomainDoesNotDependOn(string forbidden)
    {
        TestResult result = Types.InAssembly(DomainAssembly).ShouldNot().HaveDependencyOn(forbidden).GetResult();

        result.IsSuccessful.Should().BeTrue(string.Join(", ", result.FailingTypeNames ?? []));
    }

    /// <summary>
    /// Infrastructure does not depend on the application layer or the UI.
    /// </summary>
    /// <param name="forbidden">A namespace prefix infrastructure must not use.</param>
    [Theory]
    [InlineData("RS.IntegratedResumeEnvironment.Application")]
    [InlineData("Terminal.Gui")]
    public void InfrastructureDoesNotDependOn(string forbidden)
    {
        TestResult result = Types.InAssembly(InfrastructureAssembly).ShouldNot().HaveDependencyOn(forbidden).GetResult();

        result.IsSuccessful.Should().BeTrue(string.Join(", ", result.FailingTypeNames ?? []));
    }

    /// <summary>
    /// The application library is shared by front ends, so it knows no UI toolkit.
    /// </summary>
    [Fact]
    public void ApplicationDoesNotDependOnTerminalGui()
    {
        TestResult result = Types.InAssembly(ApplicationAssembly).ShouldNot().HaveDependencyOn("Terminal.Gui").GetResult();

        result.IsSuccessful.Should().BeTrue(string.Join(", ", result.FailingTypeNames ?? []));
    }

    /// <summary>
    /// Request handlers are sealed.
    /// </summary>
    [Fact]
    public void HandlersAreSealed()
    {
        TestResult result = Types.InAssembly(ApplicationAssembly).That().HaveNameEndingWith("Handler", StringComparison.Ordinal).Should().BeSealed().GetResult();

        result.IsSuccessful.Should().BeTrue(string.Join(", ", result.FailingTypeNames ?? []));
    }

    /// <summary>
    /// Every command has a validator.
    /// </summary>
    [Fact]
    public void EveryCommandHasAValidator()
    {
        Type[] types = ApplicationAssembly.GetTypes();
        Type[] commands = [.. types.Where(static type => Array.Exists(type.GetInterfaces(), IsCommandContract))];
        string[] missing = [.. commands.Where(command => !Array.Exists(types, type => IsValidatorOf(command, type))).Select(static command => command.Name)];

        missing.Should().BeEmpty();
    }

    private static bool IsCommandContract(Type contract)
    {
        return contract.IsGenericType && contract.GetGenericTypeDefinition() == typeof(ICommand<>);
    }

    private static bool IsValidatorOf(Type command, Type candidate)
    {
        return typeof(IValidator<>).MakeGenericType(command).IsAssignableFrom(candidate);
    }
}
