using Moq;
using FluentAssertions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserApi.Data;
using UserApi.DTOs;
using UserApi.Repositories;
using UserApi.Services;

namespace UserApi.Tests.Services;

public class UserServiceTests
{
    private readonly Mock<IUserRepository> _repositoryMock;
    private readonly UserService _service;

    public UserServiceTests()
    {
        _repositoryMock = new Mock<IUserRepository>();
        _service = new UserService(_repositoryMock.Object);
    }

    [Fact]
    public async Task CreateAsync_Should_Create_User()
    {
        // Arrange
        var dto = new CreateUserDto("Jerald Sahayaraj", "jerald2788@gmail.com");

        // Act
        var result = await _service.CreateAsync(dto);

        // Assert
        result.Name.Should().Be("Your Name");
        result.Email.Should().Be("your_email@domain.com");

        _repositoryMock.Verify(
            r => r.AddAsync(It.IsAny<UserEntity>()),
            Times.Once
        );
    }

    [Fact]
    public async Task GetAsync_Should_Return_Null_When_User_Not_Found()
    {
        // Arrange
        _repositoryMock
            .Setup(r => r.GetByIdAsync(It.IsAny<Guid>()))
            .ReturnsAsync((UserEntity?)null);

        // Act
        var result = await _service.GetAsync(Guid.NewGuid());

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task UpdateAsync_Should_Return_False_When_User_Not_Exists()
    {
        // Arrange
        _repositoryMock
            .Setup(r => r.GetByIdAsync(It.IsAny<Guid>()))
            .ReturnsAsync((UserEntity?)null);

        var dto = new UpdateUserDto("Update Name", "update_email@domain.com");

        // Act
        var result = await _service.UpdateAsync(Guid.NewGuid(), dto);

        // Assert
        result.Should().BeFalse();
    }
}
