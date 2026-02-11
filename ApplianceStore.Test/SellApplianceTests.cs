using ApplianceStore.BL.Interfaces;
using ApplianceStore.DL.Interfaces;
using ApplianceStore.Models.Dto;
using Moq;

namespace ApplianceStore.Test
{
    public class SellApplianceTests
    {
        private Mock<IApplianceCrudService> _applianceCrudServiceMock = null!;
        private Mock<IClientRepository> _clientRepositoryMock = null!;

        [Fact]
        public void Sell_Return_Ok()
        {
            _applianceCrudServiceMock = new Mock<IApplianceCrudService>();
            _clientRepositoryMock = new Mock<IClientRepository>();
            var expectedPrice = 1500m;

            _applianceCrudServiceMock.Setup(x => x.GetById(It.IsAny<Guid>())).Returns(new Models.Dto.Appliance
            {
                Id = Guid.NewGuid(),
                Model = "Liebherr",
                Year = 2023,
                BasePrice = 1500m
            });

            _clientRepositoryMock.Setup(x => x.GetById(It.IsAny<Guid>())).Returns(new Models.Dto.Client
            {
                Id = Guid.NewGuid(),
                Email = "vv87@isellcredit.com",
                Discount = 450,
                Name = "Veselin Vestnikarski"
            });

            var sellApplianceStore = new BL.Services.SellAppliance(_applianceCrudServiceMock.Object, _clientRepositoryMock.Object);

            var result = sellApplianceStore.Sell(Guid.NewGuid(), Guid.NewGuid());

            Assert.NotNull(result);
            Assert.Equal(expectedPrice, result.Price);
        }

        [Fact]
        public void Sell_When_Customer_Missing()
        {
            _applianceCrudServiceMock = new Mock<IApplianceCrudService>();
            _clientRepositoryMock = new Mock<IClientRepository>();

            _applianceCrudServiceMock.Setup(x => x.GetById(It.IsAny<Guid>())).Returns(new Models.Dto.Appliance
            {
                Id = Guid.NewGuid(),
                Model = "Zanussi",
                Year = 2021,
                BasePrice = 1000m
            });

            _clientRepositoryMock.Setup(x => x.GetById(It.IsAny<Guid>())).Returns((Client?)null);

            var sellApplianceStore = new BL.Services.SellAppliance(_applianceCrudServiceMock.Object, _clientRepositoryMock.Object);

            var ex = Assert.Throws<ArgumentException>(() => sellApplianceStore.Sell(Guid.NewGuid(), Guid.NewGuid()));
        }
    }
}
