using Microsoft.AspNetCore.Mvc;
using NetArchTest.Rules;
using Tracker.Api.Controllers;
using Tracker.Application.Contracts;
using Tracker.Domain;
using Tracker.Infrastructure;

namespace Tracker.Tests;

public sealed class ArchitectureTests
{
    [Fact]
    public void DomainIsIndependentOfOuterLayers()
    {
        var result = Types.InAssembly(typeof(WorkItem).Assembly)
            .ShouldNot().HaveDependencyOnAny(
                "Tracker.Application", "Tracker.Infrastructure", "Tracker.Api",
                "Microsoft.EntityFrameworkCore", "Npgsql", "Microsoft.AspNetCore")
            .GetResult();

        AssertIndependent(result);
    }

    [Fact]
    public void ApplicationIsIndependentOfWebAndPersistenceImplementations()
    {
        var result = Types.InAssembly(typeof(ITaskService).Assembly)
            .ShouldNot().HaveDependencyOnAny(
                "Tracker.Infrastructure", "Tracker.Api", "Microsoft.EntityFrameworkCore",
                "Npgsql", "Microsoft.AspNetCore")
            .GetResult();

        AssertIndependent(result);
    }

    [Fact]
    public void InfrastructureIsIndependentOfWebLayer()
    {
        var result = Types.InAssembly(typeof(TrackerDbContext).Assembly)
            .ShouldNot().HaveDependencyOnAny("Tracker.Api", "Microsoft.AspNetCore")
            .GetResult();

        AssertIndependent(result);
    }

    [Fact]
    public void ControllersDoNotAccessPersistenceDirectly()
    {
        var controllers = Types.InAssembly(typeof(TasksController).Assembly)
            .That().Inherit(typeof(ControllerBase));
        Assert.Contains(typeof(TasksController), controllers.GetTypes());

        var result = controllers
            .ShouldNot().HaveDependencyOnAny(
                "Tracker.Application.Persistence", "Tracker.Infrastructure",
                "Microsoft.EntityFrameworkCore", "Npgsql")
            .GetResult();

        AssertIndependent(result);
    }

    private static void AssertIndependent(TestResult result) =>
        Assert.True(result.IsSuccessful, $"Unexpected dependencies in: {string.Join(", ", result.FailingTypeNames ?? [])}");
}
