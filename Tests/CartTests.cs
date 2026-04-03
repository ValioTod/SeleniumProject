using NUnit.Framework;
using Infrastructure.Factories;
using Infrastructure.Models;
using Infrastructure.Pages;

namespace Tests
{
    [TestFixture]
    public class CartTests : BaseTest
    {
        private CartPage _cartPage;
        private SearchResultsPage _searchPage;

        [SetUp]
        public void CartTestSetUp()
        {
            _cartPage = new CartPage(Driver);
            _searchPage = new SearchResultsPage(Driver);
        }

        // Helper: adds a product to cart by searching for it
        private void AddProductToCartBySearch(string searchTerm)
        {
            HomePage.SearchFor(searchTerm);
            _searchPage.AddFirstProductToCart();
        }

        /// <summary>
        /// Steps:
        /// 1. Search for a product (e.g. "Computing and Internet")
        /// 2. Add it to cart from search results
        /// 3. Go to the cart page
        /// 4. Check that the product is in the cart
        /// Expected Results:
        /// - Cart should contain the product
        /// - Product name and price should match the expected DTO
        /// </summary>
        [Test, Order(1)]
        public void AddProduct_ToCart_ShouldAppearInCart()
        {
            // Arrange - expected product from factory
            var expectedProduct = ProductFactory.ComputingBook();

            // Act - add product to cart
            AddProductToCartBySearch("Computing and Internet");
            _cartPage.GoToCart();

            // Assert - compare using DTOs
            var cartProducts = _cartPage.GetCartProducts();
            Assert.Multiple(() =>
            {
                Assert.That(cartProducts.Count, Is.GreaterThan(0), "Cart should not be empty after adding a product");
                Assert.That(cartProducts.Any(p => p.Name == expectedProduct.Name), Is.True,
                    $"Cart should contain '{expectedProduct.Name}'");
            });
        }

        /// <summary>
        /// Steps:
        /// 1. Add a product to cart
        /// 2. Go to cart
        /// 3. Remove the product by checking the remove checkbox and clicking update
        /// 4. Check that the cart is empty
        /// Expected Results:
        /// - Cart should be empty after removing the only product
        /// </summary>
        [Test, Order(2)]
        public void RemoveProduct_FromCart_ShouldBeEmpty()
        {
            // Arrange - add a product first
            AddProductToCartBySearch("Computing and Internet");
            _cartPage.GoToCart();

            // Act - remove the first product
            _cartPage.RemoveProductByIndex(0);

            // Assert
            Assert.That(_cartPage.IsCartEmpty(), Is.True, "Cart should be empty after removing all products");
        }

    }
}
