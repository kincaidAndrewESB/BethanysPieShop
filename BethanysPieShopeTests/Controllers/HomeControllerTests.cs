using BethanysPieShop.Controllers;
using BethanysPieShop.ViewModels;
using BethanysPieShopTests.Mocks;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using Xunit;

namespace BethanysPieShopTests.Controllers
{
    public class HomeControllerTests
    {

        [Fact]
        public void Index_Use_PieOfTheWeeks_FromRepository()
        {
            var mockPieRepository = RepositoryMocks.GetPieRepository();

            HomeController homeController = new HomeController(mockPieRepository.Object);

            var result = homeController.Index() as ViewResult;
            //.ViewData.Model

            var model = result?.ViewData.Model as HomeViewModel; 
            Assert.NotNull(result);
            Assert.NotNull(model);
            
            //var viewResult = Assert.IsType<ViewResult>(ActionResult);
            var piesOfTheWeek = model?.PiesOfTheWeek?.ToList();
            Assert.NotNull(piesOfTheWeek);
            Assert.True(piesOfTheWeek?.Count() == 3);
            Assert.Equal("Apple Pie", piesOfTheWeek?[0].Name);


        }
    }
}
