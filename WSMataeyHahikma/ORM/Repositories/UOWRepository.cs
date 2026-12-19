using WSMataeyHahikma.ORM.Creators;

namespace WSMataeyHahikma.ORM.Repositories
{
    public class UOWRepository
    {
        private DBContext dbContext;
        private UOWModelCreator modelCreator;

        private CityRepository cityRepository;
        private CustomerRepository customerRepository;
        private OrderRepository orderRepository;
        private PaymentRepository paymentRepository;
        private ProductRepository productRepository;
        private OrderItemsRepository orderItemsRepository;

        public UOWRepository(
            DBContext dbContext,
            UOWModelCreator modelCreator)
        {
            this.dbContext = dbContext;
            this.modelCreator = modelCreator;
        }

        public CityRepository CityRepository
        {
            get
            {
                if (cityRepository == null)
                {
                    cityRepository =
                        new CityRepository(dbContext, modelCreator);
                }

                return cityRepository;
            }
        }

        public CustomerRepository CustomerRepository
        {
            get
            {
                if (customerRepository == null)
                {
                    customerRepository =
                        new CustomerRepository(dbContext, modelCreator);
                }

                return customerRepository;
            }
        }

        public OrderRepository OrderRepository
        {
            get
            {
                if (orderRepository == null)
                {
                    orderRepository =
                        new OrderRepository(dbContext, modelCreator);
                }

                return orderRepository;
            }
        }

        public PaymentRepository PaymentRepository
        {
            get
            {
                if (paymentRepository == null)
                {
                    paymentRepository =
                        new PaymentRepository(dbContext, modelCreator);
                }

                return paymentRepository;
            }
        }

        public ProductRepository ProductRepository
        {
            get
            {
                if (productRepository == null)
                {
                    productRepository =
                        new ProductRepository(dbContext, modelCreator);
                }

                return productRepository;
            }
        }

        public OrderItemsRepository OrderItemsRepository
        {
            get
            {
                if (orderItemsRepository == null)
                {
                    orderItemsRepository =
                        new OrderItemsRepository(dbContext, modelCreator);
                }

                return orderItemsRepository;
            }
        }
        private CartItemRepository? cartItemRepository;

        public CartItemRepository CartItemRepository
        {
            get
            {
                if (this.cartItemRepository == null)
                {
                   
                  this.cartItemRepository = new CartItemRepository(this.dbContext, this.modelCreator);


                }

                return this.cartItemRepository;
            }
        }
    }
}