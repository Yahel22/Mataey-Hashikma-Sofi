using System.Collections.Generic;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ModelsMH.Models;
using WSMataeyHahikma.ORM;
using WSMataeyHahikma.ORM.Creators;
using WSMataeyHahikma.ORM.Repositories;

namespace WSMataeyHahikma.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class AdminController : ControllerBase
    {
        private readonly DBContext dbContext;
        private readonly UOWRepository uowRepository;

        public AdminController()
        {
            this.dbContext = new DBContext();
            this.uowRepository = new UOWRepository(
                this.dbContext, new UOWModelCreator());
        }

        [HttpGet]
        public List<Products> GetProducts()
        {
            this.dbContext.OpenConnection();

            try
            {
                return this.uowRepository.ProductRepository.SelectAll();
            }
            finally
            {
                this.dbContext.CloseConnection();
            }
        }

        [HttpPost]
        public bool UpdateStock(int productId, int? stockQuantity)
        {
            if (productId < 1 || stockQuantity == null || stockQuantity < 0)
            {
                return false;
            }

            this.dbContext.OpenConnection();

            try
            {
                return this.uowRepository.ProductRepository
                    .UpdateStock(productId, stockQuantity.Value);
            }
            finally
            {
                this.dbContext.CloseConnection();
            }
        }
        [HttpPost]
        public bool AddStock(int productId, int amount)
        {
            if (productId < 1 || amount < 1)
            {
                return false;
            }

            this.dbContext.OpenConnection();

            try
            {
                return this.uowRepository.ProductRepository.AddStock(productId, amount);
            }
            finally
            {
                this.dbContext.CloseConnection();
            }
        }
    }
}