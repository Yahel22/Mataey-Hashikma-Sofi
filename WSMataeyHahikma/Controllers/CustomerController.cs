using System.Linq;
using Microsoft.AspNetCore.Mvc;
using ModelsMH.Models;
using ModelsMH.VieModels;
using WSMataeyHahikma.ORM;
using WSMataeyHahikma.ORM.Creators;
using WSMataeyHahikma.ORM.Repositories;

namespace WSMataeyHahikma.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class CustomerController : ControllerBase
    {
        private readonly DBContext dbContext;
        private readonly UOWRepository uowRepository;

        public CustomerController()
        {
            this.dbContext = new DBContext();
            this.uowRepository = new UOWRepository(
                this.dbContext, new UOWModelCreator());
        }

        [HttpGet]
        public CatalogViewModel GetCatalogViewModel(int selectedTypeID = 0)
        {
            CatalogViewModel model = new CatalogViewModel();
            model.SelectedTypeID = selectedTypeID;

            try
            {
                this.dbContext.OpenConnection();
                model.Products = this.uowRepository.ProductRepository.SelectAll();

                if (selectedTypeID != 0)
                {
                    model.Products = model.Products
                        .Where(product => product.ProductType == selectedTypeID)
                        .ToList();
                }

                return model;
            }
            finally
            {
                this.dbContext.CloseConnection();
            }
        }

        [HttpGet]
        public ActionResult<Products> ViewProduct(string productId)
        {
            try
            {
                this.dbContext.OpenConnection();

                Products product =
                    this.uowRepository.ProductRepository.Select(productId);

                if (product == null)
                {
                    return NotFound("Product was not found.");
                }

                return product;
            }
            finally
            {
                this.dbContext.CloseConnection();
            }
        }
    }
}