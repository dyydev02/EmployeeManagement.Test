using EmployeeManagement.Application.Features.Employees.Commands;
using EmployeeManagement.Application.Interfaces;
using EmployeeManagement.Domain.Entities;
using FluentAssertions;
using Moq;
using Xunit;

namespace EmployeeManagement.Test.Employee
{
    public class UpdateEmployeeTests
    {
        private readonly Mock<IEmployeeRepository> _employeeRepoMock;
        private readonly Mock<IDepartmentRepository> _departmentRepoMock;

        public UpdateEmployeeTests()
        {
            _employeeRepoMock = new Mock<IEmployeeRepository>();
            _departmentRepoMock = new Mock<IDepartmentRepository>();
        }

        [Fact]
        public async Task UpdateEmployee_ShouldSuccess_WhenDataIsValid()
        {
            // Arrange
            var employee = new Domain.Entities.Employee
            {
                Id = 1,
                EmployeeName = "John Doe",
                DayOfBirth = new DateTime(1990, 5, 15),
                DepartmentId = 1,
                Status = "Active"
            };

            var department = new Domain.Entities.Department { Id = 1, DepartmentName = "IT" };

            _employeeRepoMock
                .Setup(x => x.GetByIdAsync(1))
                .ReturnsAsync(employee);

            _departmentRepoMock
                .Setup(x => x.GetByIdAsync(1))
                .ReturnsAsync(department);

            _employeeRepoMock
                .Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);

            var command = new UpdateEmployeeCommand
            {
                Id = 1,
                EmployeeName = "Jane Doe",
                DayOfBirth = new DateTime(1992, 3, 20),
                DepartmentId = 1,
                Status = "Inactive"
            };

            var handler = new UpdateEmployeeCommand.Handler(_employeeRepoMock.Object, _departmentRepoMock.Object);

            // Act
            var result = await handler.Handle(command, CancellationToken.None);

            // Assert
            result.Should().BeTrue();
            employee.EmployeeName.Should().Be("Jane Doe");
            employee.Status.Should().Be("Inactive");
            _employeeRepoMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task UpdateEmployee_ShouldFail_WhenEmployeeNameIsEmpty()
        {
            // Arrange
            var validator = new UpdateEmployeeValidator(_departmentRepoMock.Object, _employeeRepoMock.Object);
            var command = new UpdateEmployeeCommand
            {
                Id = 1,
                EmployeeName = "",
                DayOfBirth = new DateTime(1992, 3, 20),
                DepartmentId = 1,
                Status = "Active"
            };

            // Act
            var result = await validator.ValidateAsync(command);

            // Assert
            result.IsValid.Should().BeFalse();
            result.Errors.Should().ContainSingle(e => e.PropertyName == "EmployeeName");
        }

        [Fact]
        public async Task UpdateEmployee_ShouldFail_WhenIdIsEmpty()
        {
            _departmentRepoMock
        .Setup(x => x.GetByIdAsync(It.IsAny<int>()))
        .ReturnsAsync(new Domain.Entities.Department
        {
            Id = 1,
            DepartmentName = "IT"
        });
            // Arrange
            var validator = new UpdateEmployeeValidator(_departmentRepoMock.Object, _employeeRepoMock.Object);
            var command = new UpdateEmployeeCommand
            {
                Id = 1,
                EmployeeName = "Jane Doe",
                DayOfBirth = new DateTime(1992, 3, 20),
                DepartmentId = 1,
                Status = "Active"
            };

            // Act
            var result = await validator.ValidateAsync(command);

            // Assert
            result.IsValid.Should().BeFalse();
            result.IsValid.Should().BeFalse();

            result.Errors.Should().Contain(e =>
                e.PropertyName == "Id" &&
                e.ErrorMessage == "Employee does not exist.");
        }
    }
}
