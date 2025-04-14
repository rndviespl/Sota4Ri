using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sota4Ri.Controllers;
using Sota4Ri.Models;
using Sota4Ri.Data;
using Xunit;
using Assert = Xunit.Assert;

public class TypePositionsControllerTests
{
    [Fact]
    public async Task GetAllTypePositions_ReturnsOkResult()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<ApplicationContext>()
            .UseInMemoryDatabase(databaseName: "TestDatabase")
            .Options;

        using (var context = new ApplicationContext(options))
        {
            var controller = new TypePositionController(context);

            // Act
            var result = await controller.GetAllTypePositions();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var typePositions = Assert.IsType<List<TypePosition>>(okResult.Value);
            Assert.Empty(typePositions); // Предполагается, что база данных пуста
        }
    }

    [Fact]
    public async Task GetAllTypePositions_ReturnsCorrectNumberOfTypePositions()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<ApplicationContext>()
            .UseInMemoryDatabase(databaseName: "TestDatabase")
            .Options;

        using (var context = new ApplicationContext(options))
        {
            context.TypePositions.AddRange(
                new TypePosition { TypeId = 1, Name = "Position1" },
                new TypePosition { TypeId = 2, Name = "Position2" }
            );
            context.SaveChanges();

            var controller = new TypePositionController(context);

            // Act
            var result = await controller.GetAllTypePositions();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnedTypePositions = Assert.IsType<List<TypePosition>>(okResult.Value);
            Assert.Equal(2, returnedTypePositions.Count);
        }
    }

    [Fact]
    public async Task GetAllTypePositions_ReturnsEmptyListWhenNoTypePositions()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<ApplicationContext>()
            .UseInMemoryDatabase(databaseName: "TestDatabase")
            .Options;

        using (var context = new ApplicationContext(options))
        {
            var controller = new TypePositionController(context);

            // Act
            var result = await controller.GetAllTypePositions();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnedTypePositions = Assert.IsType<List<TypePosition>>(okResult.Value);
            Assert.Empty(returnedTypePositions);
        }
    }
}
