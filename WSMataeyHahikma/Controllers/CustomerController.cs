using Microsoft.AspNetCore.Mvc;
using WSMataeyHahikma.ORM;
using WSMataeyHahikma.ORM.Creators;
using WSMataeyHahikma.ORM.Repositories;
using ModelsMH.VieModels;
using System.Linq;
using ModelsMH.Models;

namespace WSMataeyHahikma.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class CustomerController : ControllerBase
    {
        private DBContext dbContext;
        private UOWRepository uowRepository;

        public CustomerController()
        {
            this.dbContext = new DBContext();

            this.uowRepository = new UOWRepository(
                this.dbContext,
                new UOWModelCreator());
        }


        [HttpGet]
        public CatalogViewModel GetCatalogViewModel(int selectedTypeID = 0)
        {
            CatalogViewModel model = new CatalogViewModel();
            model.SelectedTypeID = selectedTypeID;

            try
            {
                this.dbContext.OpenConnection();

                model.Products =
                    this.uowRepository.ProductRepository.SelectAll();

                if (selectedTypeID != 0)
                {
                    model.Products = model.Products
                        .Where(product =>
                            product.ProductType == selectedTypeID)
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

                Products product = this.uowRepository.ProductRepository.Select(productId);


                if (product == null)
                {
                    return NotFound();
                }

                return product;
            }
            finally
            {
                this.dbContext.CloseConnection();
            }
        }
        [HttpPost]
        public bool AddOrder(string customerId, string productId, int amount)
        {
            try
            {
                if (amount < 1 || amount > 10000)
                {
                    return false;
                }

                this.dbContext.OpenConnection();

                Products product =
                    this.uowRepository.ProductRepository.Select(productId);

                if (product == null)
                {
                    return false;
                }

                Orders order = new Orders()
                {
                    CustomerID = customerId,
                    ProductsID = product.ProductID,
                    Amount = amount,
                    Price = product.Price * amount,
                    OrderDate = DateTime.Now,
                    Ifpaid = false
                };

                return this.uowRepository.OrderRepository.Insert(order);
            }
            catch
            {
                throw;
            }

            finally
            {
                this.dbContext.CloseConnection();
            }
        }
    }
}
    