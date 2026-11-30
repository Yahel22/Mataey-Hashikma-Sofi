using Microsoft.AspNetCore.Mvc;
using ModelsMH;
using ModelsMH.Models;
using ModelsMH.VieModels;
using System.Linq;
using WSMataeyHahikma.ORM;
using WSMataeyHahikma.ORM.Creators;
using WSMataeyHahikma.ORM.Repositories;

namespace WSMataeyHahikma.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class GuestController : ControllerBase
    {
        private DBContext dbContext;
        private UOWRepository uowRepository;

        public GuestController()
        {
            this.dbContext = new DBContext();

            this.uowRepository = new UOWRepository(
                this.dbContext,
                new UOWModelCreator());
        }

        [HttpGet]
        public CatalogViewModel GetCatalogViewModel(
            int selectedTypeID = 0)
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

                Products product =
                    this.uowRepository.ProductRepository.Select(productId);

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
        [HttpGet]
        public List<City> GetCities()
        {
            try
            {
                this.dbContext.OpenConnection();

                return this.uowRepository.CityRepository.SelectAll();
            }
            finally
            {
                this.dbContext.CloseConnection();
            }
        }
        [HttpPost]
        public bool RegisterCustomer([FromBody] Customer customer)
        {
            try
            {
                this.dbContext.OpenConnection();

                return this.uowRepository.CustomerRepository.Insert(customer);
            }  
            catch
            {

                return false;
            }
            finally
            {
                this.dbContext.CloseConnection();
            }
        }
        [HttpPost]
        public string  Login([FromForm] string email, [FromForm] string password)
        {
            try
            {
                this.dbContext.OpenConnection();

                return this.uowRepository.CustomerRepository.Login(
                    email, password);
            }
            finally
            {
                this.dbContext.CloseConnection();
            }
        }




    }
}