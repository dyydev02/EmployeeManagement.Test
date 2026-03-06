using EmployeeManagement.Application.Features.Departments.Commands;
using EmployeeManagement.Application.Features.Departments.Commands.UpdateDepartment;
using EmployeeManagement.Application.Interfaces;
using FluentAssertions;
using Moq;

namespace EmployeeManagement.Test;

public class UpdateDepartment
{
    private readonly Mock<IDepartmentRepository> _repoMock;

    public UpdateDepartment()
    {
        _repoMock = new Mock<IDepartmentRepository>();
    }
    //public async Task<bool> Handle(
    //       UpdateDepartmentCommand request,
    //       CancellationToken cancellationToken)
    //{
    //    var department = await _repository.GetByIdAsync(request.Id);
    //    if (department == null) return false;

    //    department.DepartmentName = request.DepartmentName;

    //    _repository.Update(department);

    //    await _repository.SaveChangesAsync(cancellationToken);

    //    return true;
    //}
    //postman tra ve 1
    [Fact]
    public async Task UpdateDepartment_Success()
    {
        // Arrange
        var department = new Domain.Entities.Department { Id = 1, DepartmentName = "HR" };
        _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(department);
        _repoMock.Setup(r => r.GetByNameAsync("HR")).ReturnsAsync(department);
        var command = new UpdateDepartmentCommand
        {
            Id = 1,
            DepartmentName = "Human Resources"
        };
        var handler = new UpdateDepartmentCommand.Handler(_repoMock.Object);
        // Act
        var result = await handler.Handle(command, CancellationToken.None);
        // Assert
       result.Should().BeTrue();
        //_repoMock.Verify(r => r.Update(It.Is<Domain.Entities.Department>(d => d.Id == 1 && d.DepartmentName == "Human Resources")), Times.Once);
        //_repoMock.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task UpdateDepartment_ShouldFail_WhenIdIsEmpty()
    {
        // Arrange
        var validator = new UpdateDepartmentValidator(_repoMock.Object);

        var command = new UpdateDepartmentCommand
        {
            Id = 0,
            DepartmentName = "IT"
        };

        // Act
        var result = await validator.ValidateAsync(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors[0].PropertyName.Should().Be("Id");
        result.Errors[0].ErrorMessage.Should().Be("Id is required.");
    }
    [Fact]
    public async Task UpdateDepartment_ShouldFail_WhenDepartmentNameIsEmpty()
    {
        // Arrange
        var validator = new UpdateDepartmentValidator(_repoMock.Object);
        var command = new UpdateDepartmentCommand
        {
            Id = 1,
            DepartmentName = ""
        };
        // Act
        var result = await validator.ValidateAsync(command);
        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors[0].PropertyName.Should().Be("DepartmentName");
        result.Errors[0].ErrorMessage.Should().Be("Department name is required.");
    }
        [Fact]
        public async Task UpdateDepartment_ShouldFail_WhenDepartmentNameIsAlreadyExists()
        {
            // Arrange
            var existingDepartment = new Domain.Entities.Department { Id = 2, DepartmentName = "Finance" };
            _repoMock.Setup(r => r.GetByNameAsync("Finance")).ReturnsAsync(existingDepartment);
            var validator = new UpdateDepartmentValidator(_repoMock.Object);
            var command = new UpdateDepartmentCommand
            {
                Id = 1,
                DepartmentName = "Finance"
            };
            // Act
            var result = await validator.ValidateAsync(command);
            // Assert
            result.IsValid.Should().BeFalse();
            result.Errors[0].PropertyName.Should().Be("DepartmentName");
            result.Errors[0].ErrorMessage.Should().Be("Department name already exists.");
    }

}
