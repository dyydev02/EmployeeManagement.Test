using EmployeeManagement.Application.Features.Employees.Commands;
using EmployeeManagement.Application.Interfaces;
using EmployeeManagement.Domain.Entities;
using FluentAssertions;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeManagement.Test.Employee
{
    public class CreateEmployee
    {
        private readonly Mock<IEmployeeRepository> _employeeRepoMock;
        private readonly Mock<IDepartmentRepository> _departmentRepoMock;

        public CreateEmployee()
        {
            _employeeRepoMock = new Mock<IEmployeeRepository>();
            _departmentRepoMock = new Mock<IDepartmentRepository>();
        }

        [Fact]
        public async Task CreateEmployee_ShouldSucceed_WhenDepartmentExists()
        {
            // Arrange
            var employeeRepoMock = new Mock<IEmployeeRepository>();
            var departmentRepoMock = new Mock<IDepartmentRepository>();

            var department = new Domain.Entities.Department
            {
                Id = 1,
                DepartmentName = "IT"
            };

            departmentRepoMock
                .Setup(x => x.GetByIdAsync(1))
                .ReturnsAsync(department);

            employeeRepoMock
                .Setup(x => x.AddAsync(It.IsAny<Domain.Entities.Employee>()))
                .Returns(Task.CompletedTask);

            employeeRepoMock
                .Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);

            var handler = new CreateEmployeeCommand.Handler(
                employeeRepoMock.Object,
                departmentRepoMock.Object);

            var command = new CreateEmployeeCommand
            {
                EmployeeName = "John Doe",
                DayOfBirth = new DateTime(1990, 5, 15),
                DepartmentId = 1,
                Status = "Active"
            };

            // Act
            var result = await handler.Handle(command, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.EmployeeName.Should().Be("John Doe");
            result.DepartmentId.Should().Be(1);
            result.DepartmentName.Should().Be("IT");

            employeeRepoMock.Verify(
                x => x.AddAsync(It.IsAny<Domain.Entities.Employee>()),
                Times.Once);

            employeeRepoMock.Verify(
                x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
                Times.Once);
        }

        [Fact]
        public async Task CreateEmployee_ShouldThrowException_WhenDepartmentDoesNotExist()
        {
                _departmentRepoMock
                .Setup(x => x.GetByIdAsync(It.IsAny<int>()))
                .ReturnsAsync((Domain.Entities.Department?)null);

            var handler = new CreateEmployeeCommand.Handler(
                _employeeRepoMock.Object,
                _departmentRepoMock.Object);

            var command = new CreateEmployeeCommand
            {
                EmployeeName = "John Doe",
                DayOfBirth = new DateTime(1990, 5, 15),
                DepartmentId = 1,
                Status = "Active"
            };

            // Act
            Func<Task> act = async () => await handler.Handle(command, CancellationToken.None);

            // Assert
            await act.Should().ThrowAsync<KeyNotFoundException>()
                .WithMessage("Department does not exist.");
        }

        [Fact]
        public async Task CreateEmployee_ShouldFail_WhenEmployeeNameIsEmpty()
        {
            // Arrange
            var departmentRepoMock = new Mock<IDepartmentRepository>();

            departmentRepoMock
                .Setup(x => x.GetByIdAsync(It.IsAny<int>()))
                .ReturnsAsync(new Domain.Entities.Department { Id = 1 });

            var validator = new CreateEmployeeValidator(departmentRepoMock.Object);

            var command = new CreateEmployeeCommand
            {
                EmployeeName = "",
                DayOfBirth = new DateTime(1990, 5, 15),
                DepartmentId = 1,
                Status = "Active"
            };

            // Act
            var result = await validator.ValidateAsync(command);

            // Assert
            result.IsValid.Should().BeFalse();
            result.Errors.Should().Contain(e => e.PropertyName == "EmployeeName");
        }

        [Fact]
        public async Task CreateEmployee_ShouldFail_WhenDayOfBirthIsFuture()
        {
            // Arrange
            var departmentRepoMock = new Mock<IDepartmentRepository>();

            departmentRepoMock
                .Setup(x => x.GetByIdAsync(It.IsAny<int>()))
                .ReturnsAsync(new Domain.Entities.Department { Id = 1 });

            var validator = new CreateEmployeeValidator(departmentRepoMock.Object);

            var command = new CreateEmployeeCommand
            {
                EmployeeName = "John",
                DayOfBirth = DateTime.Today.AddDays(1),
                DepartmentId = 1,
                Status = "Active"
            };
            // Act
            var result = await validator.ValidateAsync(command);
            // Assert
            result.IsValid.Should().BeFalse();
            result.Errors.Should().Contain(e => e.PropertyName == "DayOfBirth");
        }
    }
}
