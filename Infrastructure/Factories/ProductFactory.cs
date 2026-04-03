using Infrastructure.Models;

namespace Infrastructure.Factories
{
    public static class ProductFactory
    {
        // A known book product from the demo shop
        public static ProductDTO ComputingBook()
        {
            return new ProductDTO
            {
                Name = "Computing and Internet",
                Price = 10.00m,
                Quantity = 1
            };
        }

        // A known fiction book from the demo shop
        public static ProductDTO FictionBook()
        {
            return new ProductDTO
            {
                Name = "Fiction",
                Price = 25.00m,
                Quantity = 1
            };
        }

        // Product with a specific quantity (for update cart tests)
        public static ProductDTO ComputingBookWithQuantity(int qty)
        {
            return new ProductDTO
            {
                Name = "Computing and Internet",
                Price = 10.00m,
                Quantity = qty
            };
        }
    }
}
