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
        [HttpPost]
        public bool AddToCart([FromBody] CartItem item)
        {
            this.dbContext.OpenConnection();

            try
            {
                CartItemRepository repository = this.uowRepository.CartItemRepository;

                foreach (CartItem existingItem in repository.SelectByCustomer(item.CustomerID))
                {
                    if (existingItem.ProductID == item.ProductID)
                    {
                        int newAmount = existingItem.Amount + item.Amount;

                        if (newAmount > 10000)
                        {
                            return false;
                        }

                        existingItem.Amount = newAmount;
                        return repository.Update(existingItem);
                    }
                }

                return repository.Insert(item);
            }
            finally
            {
                this.dbContext.CloseConnection();
            }
        }
        [HttpGet]
        public ActionResult<Orders_ViewModel> GetCart(string customerId)
        {
            Orders_ViewModel cart = new Orders_ViewModel();

            this.dbContext.OpenConnection();

            try
            {
                var items = this.uowRepository.CartItemRepository
                    .SelectByCustomer(customerId);

                foreach (CartItem item in items)
                {
                    Products product = this.uowRepository.ProductRepository
                        .Select(item.ProductID.ToString());

                    if (product == null)
                    {
                        return NotFound("Product was not found.");
                    }

                    cart.Items.Add(new OrderItem_ViewModel()
                    {
                        Product = product,
                        Amount = item.Amount,
                        Price = product.Price
                    });
                }

                return cart;
            }
            finally
            {
                this.dbContext.CloseConnection();
            }
        }
        [HttpPost]
        public bool UpdateCartItem(string customerId, int productId, string operation, int? amount)

        {
            if (string.IsNullOrWhiteSpace(customerId))
            {
                return false;
            }

            if (productId < 1)
            {
                return false;
            }

            if (amount == null)
            {
                return false;
            }

            int requestedAmount = amount.Value;

            if (requestedAmount < 0 || requestedAmount > 10000)
            {
                return false;
            }

            this.dbContext.OpenConnection();

            try
            {
                CartItemRepository repository = this.uowRepository.CartItemRepository;

                foreach (CartItem item in repository.SelectByCustomer(customerId))
                {
                    if (item.ProductID == productId)
                    {
                        int newAmount = requestedAmount;

                        if (operation == "add")
                        {
                            newAmount = item.Amount + requestedAmount;
                        }
                        else if (operation == "sub")
                        {
                            newAmount = item.Amount - requestedAmount;
                        }
                        else if (operation != "set")
                        {
                            return false;
                        }

                        if (newAmount < 0 || newAmount > 10000)
                        {
                            return false;
                        }

                        if (newAmount == 0)
                        {
                            return repository.Delete(customerId, productId);
                        }

                        item.Amount = newAmount;
                        return repository.Update(item);
                    }
                }

                return false;
            }
            finally
            {
                this.dbContext.CloseConnection();
            }
        }
        [HttpPost]
        public bool Payment(string customerId, [FromBody] Payment_ViewModel payment)
        {
            if (string.IsNullOrWhiteSpace(customerId))
            {
                return false;
            }

            if (payment.ExpirationDate == null)
            {
                return false;
            }

            DateTime expiration = payment.ExpirationDate.Value;
            DateTime today = DateTime.Today;

            if (expiration.Year < today.Year ||
                (expiration.Year == today.Year && expiration.Month < today.Month))
            {
                return false;
            }

            foreach (char digit in payment.CVV)
            {
                if (digit < '0' || digit > '9')
                {
                    return false;
                }
            }

            this.dbContext.OpenConnection();

            try
            {
                this.dbContext.openTransaction();

                CartItemRepository cartRepository = this.uowRepository.CartItemRepository;
                var cartItems = cartRepository.SelectByCustomer(customerId);

                if (cartItems.Count == 0)
                {
                    this.dbContext.rollback();
                    return false;
                }

                Orders order = new Orders()
                {
                    CustomerID = customerId,
                    OrderDate = DateTime.Now,
                    Ifpaid = true
                };

                if (!this.uowRepository.OrderRepository.Insert(order))
                {
                    this.dbContext.rollback();
                    return false;
                }

                int orderId = Convert.ToInt32(
                    this.dbContext.GetValue("SELECT @@IDENTITY"));

                foreach (CartItem item in cartItems)
                {
                    if (!this.uowRepository.ProductRepository.ReduceStock(item.ProductID, item.Amount))

                    {
                        this.dbContext.rollback();
                        return false;

                    }
                    Products product = this.uowRepository.ProductRepository
                        .Select(item.ProductID.ToString());

                    if (product == null)
                    {
                        this.dbContext.rollback();
                        return false;
                    }

                    OrderItems orderItem = new OrderItems()
                    {
                        Ordersid = orderId,
                        ProductsID = item.ProductID,
                        Amount = item.Amount,
                        Price = product.Price
                    };

                    if (!this.uowRepository.OrderItemsRepository.Insert(orderItem))
                    {
                        this.dbContext.rollback();
                        return false;
                    }

                    if (!cartRepository.Delete(customerId, item.ProductID))
                    {
                        this.dbContext.rollback();
                        return false;
                    }
                }

                this.dbContext.commit();
                return true;
            }
            finally
            {
                this.dbContext.closeTransaction();
                this.dbContext.CloseConnection();
            }
        }
    }
}