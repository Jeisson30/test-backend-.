using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Moq;
using RealEstate.Application.Services;
using RealEstate.Application.DTOs;
using RealEstate.Infrastructure.Models;
using RealEstate.Infrastructure.Repositories;
using Xunit;

namespace RealEstate.Tests
{
    public class PropertyServiceTests
    {
        [Fact]
        public async Task GetPropertiesAsync_ReturnsMappedDtos()
        {
            // Arrange
            var repoMock = new Mock<IPropertyRepository>();
            repoMock.Setup(r => r.GetAsync(It.IsAny<PropertyFilter>()))
                    .ReturnsAsync(new List<Property>
                    {
                        new Property { Id = "1", IdOwner = "o1", Name = "Casa", Address = "Cll 1", Price = 100, ImageUrl = "img" }
                    });

            var service = new PropertyService(repoMock.Object);

            // Act
            var result = await service.GetPropertiesAsync(new PropertyFilterDto());

            // Assert
            Assert.NotNull(result);
            Assert.Single(result);
        }
    }
}
