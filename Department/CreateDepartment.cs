using EmployeeManagement.Application.Features.Departments.Commands.CreateDepartment;
using EmployeeManagement.Application.Interfaces;
using EmployeeManagement.Application.Middleware;
using EmployeeManagement.Domain.Entities;
using FluentAssertions;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using System.Text.Json;
using Xunit;

public class CreateDepartmentTests
{
    private readonly Mock<IDepartmentRepository> _repoMock;

    public CreateDepartmentTests()
    {
        _repoMock = new Mock<IDepartmentRepository>();
    }

    [Fact]
    public async Task CreateDepartment_ShouldCreate_WhenDepartmentNameIsCorrect()
    {
        _repoMock
            .Setup(x => x.GetByNameAsync("IT"))
            .ReturnsAsync((Department?)null);

        _repoMock
            .Setup(x => x.AddAsync(It.IsAny<Department>()))
            .Returns(Task.CompletedTask);

        _repoMock
            .Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var validator = new CreateDepartmentValidator(_repoMock.Object);
        var command = new CreateDepartmentCommand { DepartmentName = "IT" };

        var validationResult = await validator.ValidateAsync(command);

        validationResult.IsValid.Should().BeTrue();
    }

    //[Fact]
    //public async Task CreateDepartment_DuplicateName_ShouldReturn_ValidationFailed_Json()
    //{
    //    var ex = new ValidationException(new List<ValidationFailure>
    //    {
    //        new("DepartmentName", "Department name already exists.")
    //    });

    //    RequestDelegate next = _ => throw ex;
    //    var middleware = new GlobalExceptionHandler(next, NullLogger<GlobalExceptionHandler>.Instance);

    //    var context = new DefaultHttpContext();
    //    context.Response.Body = new MemoryStream();

    //    await middleware.InvokeAsync(context);

    //    context.Response.StatusCode.Should().Be(StatusCodes.Status400BadRequest);

    //    context.Response.Body.Position = 0;
    //    var json = await new StreamReader(context.Response.Body).ReadToEndAsync();
    //    var problem = JsonSerializer.Deserialize<ProblemDetails>(json, new JsonSerializerOptions
    //    {
    //        PropertyNameCaseInsensitive = true
    //    });

    //    problem.Should().NotBeNull();
    //    problem!.Title.Should().Be("Validation failed");
    //    problem.Status.Should().Be(400);
    //    problem.Detail.Should().Be("DepartmentName: Department name already exists.");
    //}

    [Fact]
    public async Task CreateDepartment_ShouldFail_WhenNameAlreadyExists()
    {
        // Arrange
        _repoMock
            .Setup(x => x.GetByNameAsync("IT"))
            .ReturnsAsync(new Department { DepartmentName = "IT" });

        var validator = new CreateDepartmentValidator(_repoMock.Object);

        var command = new CreateDepartmentCommand
        {
            DepartmentName = "IT"
        };

        // Act
        var result = await validator.ValidateAsync(command);

        // Convert giống middleware
        var detail = string.Join("; ",
            result.Errors.Select(x => $"{x.PropertyName}: {x.ErrorMessage}"));

        // Assert
        detail.Should().Be("DepartmentName: Department name already exists.");
    }
    [Fact]
    public async Task CreateDepartment_ShouldFail_WhenNameIsEmpty()
    {
        // Arrange
        var validator = new CreateDepartmentValidator(_repoMock.Object);
        var command = new CreateDepartmentCommand
        {
            DepartmentName = ""
        };
        // Act
        var result = await validator.ValidateAsync(command);
        // Convert giống middleware
        var detail = string.Join("; ",
            result.Errors.Select(x => $"{x.PropertyName}: {x.ErrorMessage}"));
        // Assert
        detail.Should().Be("DepartmentName: Department name is required.");
    }
}
