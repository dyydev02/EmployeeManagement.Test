using EmployeeManagement.Application.Features.Employees.Commands;
using EmployeeManagement.Application.Interfaces;
using EmployeeManagement.Domain.Entities;
using FluentAssertions;
using Moq;
using Xunit;

namespace EmployeeManagement.Test.Employee
{
    public class DeleteEmployeeTests
    {
        private readonly Mock<IEmployeeRepository> _employeeRepoMock;
        private readonly Mock<IDepartmentRepository> _departmentRepoMock;

        public DeleteEmployeeTests()
        {
            _employeeRepoMock = new Mock<IEmployeeRepository>();
            _departmentRepoMock = new Mock<IDepartmentRepository>();
        }

        [Fact]
        public async Task DeleteEmployee_ShouldSucceed_WhenEmployeeExists()
        {
            var employeeId = 1;

            var employee = new Domain.Entities.Employee
            {
                Id = employeeId,
                EmployeeName = "John Doe"
            };

            _employeeRepoMock
                .Setup(x => x.GetByIdAsync(employeeId))
                .ReturnsAsync(employee);

            _employeeRepoMock
                .Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);

            var handler = new DeleteEmployeeCommand.Handler(_employeeRepoMock.Object);

            var result = await handler.Handle(new DeleteEmployeeCommand(employeeId), CancellationToken.None);

            result.Should().BeTrue();
        }

        //[Fact]
        //public async Task DeleteEmployee_ShouldFail_WhenEmployeeDoesNotExist()
        //{
        //    // Arrange
        //    var employeeId = 99;

        //    _employeeRepoMock
        //        .Setup(x => x.GetByIdAsync(employeeId))
        //        .ReturnsAsync((Employee?)null);

        //    var handler = new DeleteEmployeeCommand.Handler(_employeeRepoMock.Object);
        //    var command = new DeleteEmployeeCommand(employeeId);

        //    // Act
        //    var result = await handler.Handle(command, CancellationToken.None);

        //    // Assert
        //    result.Should().BeFalse();
        //    _employeeRepoMock.Verify(x => x.Delete(It.IsAny<Employee>()), Times.Never);
        //}

        [Fact]
        public async Task DeleteEmployee_ValidationShouldPass_WhenEmployeeIdIsValid()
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

            _employeeRepoMock
                .Setup(x => x.GetByIdAsync(1))
                .ReturnsAsync(employee);

            var validator = new DeleteEmployeeValidator(_employeeRepoMock.Object);
            var command = new DeleteEmployeeCommand(1);

            // Act
            var result = await validator.ValidateAsync(command);

            // Assert
            result.IsValid.Should().BeTrue();
        }

        //[Fact]
        //public async Task DeleteEmployee_ShouldSucceed_WhenDeleteIsNotCascading()
        //{
        //    // Arrange
        //    var employeeId = 1;
        //    var employee = new Domain.Entities.Employee
        //    {
        //        Id = employeeId,
        //        EmployeeName = "John Doe",
        //        DayOfBirth = new DateTime(1990, 5, 15),
        //        DepartmentId = 1,
        //        Status = "Active"
        //    };

        //    _employeeRepoMock
        //        .Setup(x => x.GetByIdAsync(employeeId))
        //        .ReturnsAsync(employee);

        //    _employeeRepoMock
        //        .Setup(x => x.Delete(employee))
        //        .Returns(true);

        //    _employeeRepoMock
        //        .Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
        //        .Returns(Task.CompletedTask);

        //    var handler = new DeleteEmployeeCommand.Handler(_employeeRepoMock.Object);
        //    var command = new DeleteEmployeeCommand(employeeId);

        //    // Act
        //    var result = await handler.Handle(command, CancellationToken.None);

        //    // Assert
        //    result.Should().BeTrue();
        //    _employeeRepoMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        //}
    }
}
