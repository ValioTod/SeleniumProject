using Infrastructure.Models;
using OpenQA.Selenium;

namespace Infrastructure.Pages
{
    // Page Object Model for the Shopping Cart page
    public class CartPage : BasePage
    {
        // === XPaths for cart page elements (10+ XPaths) ===
        private readonly By _cartItemRows = By.XPath("//table[contains(@class,'cart')]//tbody/tr");
        private readonly By _productNames = By.XPath("//td[@class='product']//a[contains(@class,'product-name')]");
        private readonly By _productPrices = By.XPath("//span[contains(@class,'product-unit-price')]");
        private readonly By _quantityInputs = By.XPath("//input[contains(@class,'qty-input')]");
        private readonly By _removeCheckboxes = By.XPath("//input[@name='removefromcart']");
        private readonly By _updateCartButton = By.XPath("//input[@name='updatecart']");
        private readonly By _orderTotal = By.XPath("//span[contains(@class,'value-summary')]//strong");
        private readonly By _termsOfService = By.XPath("//input[@id='termsofservice']");
        private readonly By _checkoutButton = By.XPath("//button[@id='checkout']");
        private readonly By _emptyCartMessage = By.XPath("//div[@class='order-summary-content']");
        private readonly By _cartQuantityBadge = By.XPath("//span[@class='cart-qty']");
        private readonly By _continueShoppingButton = By.XPath("//input[@name='continueshopping']");

        private const string CartUrl = "http://localhost:5000/cart.html";

        public CartPage(IWebDriver driver) : base(driver) { }

        /// <summary>
        /// Steps: Navigate directly to the cart page.
        /// Expected: Cart page is displayed.
        /// </summary>
        public void GoToCart()
        {
            Driver.Navigate().GoToUrl(CartUrl);
            WaitForPageToLoad();
        }

        // Gets the number of items in the cart
        public int GetCartItemCount()
        {
            if (!ElementExists(_cartItemRows)) return 0;
            return Driver.FindElements(_cartItemRows).Count;
        }

        // Gets all products in the cart as a list of ProductDTOs
        public List<ProductDTO> GetCartProducts()
        {
            var products = new List<ProductDTO>();

            if (!ElementExists(_cartItemRows)) return products;

            var rows = Driver.FindElements(_cartItemRows);

            foreach (var row in rows)
            {
                var name = row.FindElement(By.XPath(".//td[@class='product']//a[contains(@class,'product-name')]")).Text;
                var priceText = row.FindElement(By.XPath(".//span[contains(@class,'product-unit-price')]")).Text;
                var qtyText = row.FindElement(By.XPath(".//input[contains(@class,'qty-input')]")).GetAttribute("value");

                products.Add(new ProductDTO
                {
                    Name = name,
                    Price = decimal.Parse(priceText.Replace(",", ".")),
                    Quantity = int.Parse(qtyText)
                });
            }

            return products;
        }

        /// <summary>
        /// Steps: Check the remove checkbox for a product and click Update Cart.
        /// Expected: The product is removed from the cart.
        /// </summary>
        public void RemoveProductByIndex(int index)
        {
            var checkboxes = Driver.FindElements(_removeCheckboxes);
            if (index < checkboxes.Count)
            {
                ScrollToElement(checkboxes[index]);
                checkboxes[index].Click();
                WaitForClickable(_updateCartButton).Click();
                WaitForPageToLoad();
            }
        }

        /// <summary>
        /// Steps: Change the quantity input for a product and click Update Cart.
        /// Expected: The quantity is updated.
        /// </summary>
        public void UpdateQuantity(int index, int newQuantity)
        {
            var qtyInputs = Driver.FindElements(_quantityInputs);
            if (index < qtyInputs.Count)
            {
                ScrollToElement(qtyInputs[index]);
                qtyInputs[index].Clear();
                qtyInputs[index].SendKeys(newQuantity.ToString());
                WaitForClickable(_updateCartButton).Click();
                WaitForPageToLoad();
            }
        }

        // Checks if the cart is empty
        public bool IsCartEmpty()
        {
            var content = WaitForElement(_emptyCartMessage).Text;
            return content.Contains("Your Shopping Cart is empty!");
        }

        // Gets the cart quantity shown in the header badge (e.g. "(2)")
        public string GetCartBadgeText()
        {
            return WaitForElement(_cartQuantityBadge).Text;
        }

        // Accepts terms of service and clicks checkout
        public void ProceedToCheckout()
        {
            var terms = WaitForClickable(_termsOfService);
            if (!terms.Selected) terms.Click();
            WaitForClickable(_checkoutButton).Click();
            WaitForPageToLoad();
        }
    }
}
