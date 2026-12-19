namespace WSMataeyHahikma.ORM.Creators
{
    public class UOWModelCreator
    {
        CityCrator cityCreator;
        CustomerCreator customerCreator;
        PaymentCreator paymentCreator;
        OrderCreator orderCreator;
        ProductsCreator productsCreator;
        ProductTypeCreator productTypeCreator;
        OrderItemsCreator orderItemsCreator;

        public CityCrator CityCreator
        {
            get
            {
                if (cityCreator == null)
                {
                    cityCreator = new CityCrator();
                }

                return cityCreator;
            }
        }

        public CustomerCreator CustomerCreator
        {
            get
            {
                if (customerCreator == null)
                {
                    customerCreator = new CustomerCreator();
                }

                return customerCreator;
            }
        }

        public PaymentCreator PaymentCreator
        {
            get
            {
                if (paymentCreator == null)
                {
                    paymentCreator = new PaymentCreator();
                }

                return paymentCreator;
            }
        }

        public OrderCreator OrderCreator
        {
            get
            {
                if (orderCreator == null)
                {
                    orderCreator = new OrderCreator();
                }

                return orderCreator;
            }
        }

        public ProductsCreator ProductCreator
        {
            get
            {
                if (productsCreator == null)
                {
                    productsCreator = new ProductsCreator();
                }

                return productsCreator;
            }
        }

        public ProductsCreator ProductsCreator
        {
            get
            {
                if (productsCreator == null)
                {
                    productsCreator = new ProductsCreator();
                }

                return productsCreator;
            }
        }

        public ProductTypeCreator ProductTypeCreator
        {
            get
            {
                if (productTypeCreator == null)
                {
                    productTypeCreator = new ProductTypeCreator();
                }

                return productTypeCreator;
            }
        }

        public OrderItemsCreator OrderItemsCreator
        {
            get
            {
                if (orderItemsCreator == null)
                {
                    orderItemsCreator = new OrderItemsCreator();
                }

                return orderItemsCreator;
            }
        }
        private CartItemCreator? cartItemCreator;

        public CartItemCreator CartItemCreator
        {
            get
            {
                if (this.cartItemCreator == null)
                {
                    this.cartItemCreator = new CartItemCreator();
                }

                return this.cartItemCreator;
            }
        }
    }
}