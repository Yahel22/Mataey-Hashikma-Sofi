using Microsoft.AspNetCore.Mvc;
using WSMataeyHahikma.ORM;
using WSMataeyHahikma.ORM.Creators;
using WSMataeyHahikma.ORM.Repositories;
using ModelsMH.VieModels;
using ModelsMH.Models;
using System;
using System.Collections.Generic;
using System.Linq;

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
        public ActionResult<Orders> GetActiveOrder(string customerId)
        {
            try
            {
                this.dbContext.OpenConnection();

                Orders order =
                    this.uowRepository.OrderRepository
                       .SelectActiveOrder(customerId);

                if (order == null)
                {
                    return NotFound("No active cart found.");
                }

                return order;
            }
            finally
            {
                this.dbContext.CloseConnection();
            }
        }

        [HttpPost]
        [HttpPost]
        [HttpPost]
        public bool AddOrder(string customerId, List<OrderItems> items)
        {
            bool transactionStarted = false;

            try
            {
                if (string.IsNullOrWhiteSpace(customerId) ||
                    items == null || items.Count == 0)
                {
                    return false;
                }

                List<int> productIds = new List<int>();

                foreach (OrderItems item in items)
                {
                    if (item == null ||
                        item.Amount < 1 || item.Amount > 10000 ||
                        productIds.Contains(item.ProductsID))
                    {
                        return false;
                    }

                    productIds.Add(item.ProductsID);
                }

                this.dbContext.OpenConnection();
                this.dbContext.openTransaction();
                transactionStarted = true;

                foreach (OrderItems item in items)
                {
                    Products product =
                        this.uowRepository.ProductRepository.Select(
                            Convert.ToString(item.ProductsID));

                    if (product == null)
                    {
                        this.dbContext.rollback();
                        transactionStarted = false;
                        return false;
                    }

                    item.Price = product.Price;
                }

                Orders order =
                    this.uowRepository.OrderRepository
                        .SelectActiveOrder(customerId);

                if (order == null)
                {
                    order = new Orders()
                    {
                        CustomerID = customerId,
                        OrderDate = DateTime.Now,
                        Ifpaid = false
                    };

                    if (!this.uowRepository.OrderRepository.Insert(order))
                    {
                        this.dbContext.rollback();
                        transactionStarted = false;
                        return false;
                    }
                }

                foreach (OrderItems item in items)
                {
                    item.Ordersid = order.Ordersid;

                    if (!this.uowRepository.OrderItemsRepository.AddToCart(item))
                    {
                        this.dbContext.rollback();
                        transactionStarted = false;
                        return false;
                    }
                }

                this.dbContext.commit();
                transactionStarted = false;

                return true;
            }
            catch
            {
                if (transactionStarted)
                {
                    this.dbContext.rollback();
                }

                throw;
            }
            finally
            {
                this.dbContext.closeTransaction();
                this.dbContext.CloseConnection();
            }
        }

        [HttpGet]
        public ActionResult<Orders_ViewModel> GetCart(string customerId)
        {
            try
            {
                this.dbContext.OpenConnection();

                Orders order =
                    this.uowRepository.OrderRepository
                        .SelectActiveOrder(customerId);

                Orders_ViewModel model = new Orders_ViewModel();

                if (order == null)
                {
                    return model;
                }

                model.Order = order;

                List<OrderItems> items =
                    this.uowRepository.OrderItemsRepository
                        .SelectByOrder(order.Ordersid);

                foreach (OrderItems item in items)
                {
                    Products product =
                        this.uowRepository.ProductRepository.Select(
                            Convert.ToString(item.ProductsID));

                    if (product == null)
                    {
                        return NotFound("A product in the cart was not found.");
                    }

                    OrderItem_ViewModel cartItem = new OrderItem_ViewModel()
                    {
                        Product = product,
                        Amount = item.Amount,
                        Price = item.Price
                    };

                    model.Items.Add(cartItem);
                }

                return model;
            }
            finally
            {
                this.dbContext.CloseConnection();
            }
        }
    }
}