using EmployeeManagement.Application.Features.Departments.Commands;
using EmployeeManagement.Application.Features.Departments.Commands.DeleteDepartment;
using EmployeeManagement.Application.Interfaces;
using EmployeeManagement.Domain.Entities;
using FluentAssertions;
using Moq;
using System.ComponentModel.DataAnnotations;
using Xunit;

namespace EmployeeManagement.Test.Department
{
    public class DeleteDepartmentTests
    {
        private readonly Mock<IDepartmentRepository> _repoMock;

        public DeleteDepartmentTests()
        {
            _repoMock = new Mock<IDepartmentRepository>();
        }

        [Fact]
        public async Task DeleteDepartment_ShouldReturnTrue_WhenDeleteSuccess()
        {
            var departmentId = 1;
            var department = new Domain.Entities.Department
            {
                Id = departmentId,
                DepartmentName = "IT",
            };
            _repoMock
                .Setup(x => x.GetByIdAsync(departmentId))
                .ReturnsAsync(department);
            _repoMock
                .Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);

            var handler = new DeleteDepartmentCommand.Handler(_repoMock.Object, null!);

            var command = new DeleteDepartmentCommand(departmentId);

            // Act
            var result = await handler.Handle(command, default);

            // Assert
            result.Should().BeTrue();

            _repoMock.Verify(x => x.Delete(department), Times.Once);
            _repoMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
          public async Task DeleteDepartment_ShouldThrowValidationException_WhenDepartmentDoesNotExist()
        {
            // Arrange
            var departmentId = 99;

            _repoMock
                .Setup(x => x.GetByIdAsync(departmentId))
                .ReturnsAsync((Domain.Entities.Department?)null);

            var validator = new DeleteDepartmentValidator(_repoMock.Object);

            var command = new DeleteDepartmentCommand(departmentId);

            var result = await validator.ValidateAsync(command);
            // Assert
            result.IsValid.Should().BeFalse();
            result.Errors[0].PropertyName.Should().Be("Id");
            result.Errors[0].ErrorMessage.Should().Be("Department does not exist.");
        }
        [Fact]
        public async Task DeleteDepartment_ShouldFail_WhenDepartmentHasEmployees()
        {
            // Arrange
            var departmentId = 1;

            _repoMock
                .Setup(x => x.GetByIdAsync(departmentId))
                .ReturnsAsync(new Domain.Entities.Department
                {
                    Id = departmentId,
                    DepartmentName = "IT"
                });

            _repoMock
                .Setup(x => x.GetByDepartmentIdAsync(departmentId))
                .ReturnsAsync(new List<Domain.Entities.Employee>
                {
            new Domain.Entities.Employee
            {
                Id = 1,
                EmployeeName = "John Doe",
                DepartmentId = departmentId
            }
                });

            var validator = new DeleteDepartmentValidator(_repoMock.Object);
            var command = new DeleteDepartmentCommand(departmentId);

            // Act
            var result = await validator.ValidateAsync(command);

            // Assert
            result.IsValid.Should().BeFalse();
            result.Errors[0].PropertyName.Should().Be("Id");
            result.Errors[0].ErrorMessage.Should()
                .Be("Department cannot be deleted because it has employees1.");
        }
    }
}