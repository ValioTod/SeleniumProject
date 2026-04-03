using Infrastructure.Models;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace Infrastructure.Pages
{
    // Page Object Model for Search Results page
    public class SearchResultsPage : BasePage
    {
        // === XPaths for search page elements (10+ XPaths) ===
        private readonly By _searchTermInput = By.XPath("//input[@id='q']");
        private readonly By _advancedSearchCheckbox = By.XPath("//input[@id='adv']");
        private readonly By _categoryDropdown = By.XPath("//select[@id='cid']");
        private readonly By _priceFromInput = By.XPath("//input[@id='pf']");
        private readonly By _priceToInput = By.XPath("//input[@id='pt']");
        private readonly By _searchInDescriptions = By.XPath("//input[@id='sid']");
        private readonly By _searchButton = By.XPath("//input[contains(@class,'search-button')]");
        private readonly By _productItems = By.XPath("//div[contains(@class,'product-item')]");
        private readonly By _productTitles = By.XPath("//h2[@class='product-title']/a");
        private readonly By _productPrices = By.XPath("//span[contains(@class,'actual-price')]");
        private readonly By _noResultsMessage = By.XPath("//div[contains(@class,'no-result')]");
        private readonly By _addToCartButtons = By.XPath("//input[contains(@value,'Add to cart')]");
        private readonly By _searchResultsWrapper = By.XPath("//div[contains(@class,'search-results')]");

        private const string SearchUrl = "http://localhost:5000/search.html";

        public SearchResultsPage(IWebDriver driver) : base(driver) { }

        /// <summary>
        /// Steps: Navigate to the search page directly.
        /// Expected: Search page is displayed with advanced options.
        /// </summary>
        public void GoToSearchPage()
        {
            Driver.Navigate().GoToUrl(SearchUrl);
            WaitForPageToLoad();
        }

        /// <summary>
        /// Steps: Fill in search fields based on the SearchDTO and click search.
        /// Expected: Search is performed with the given options.
        /// </summary>
        public void PerformSearch(SearchDTO searchData)
        {
            // Enter the search term
            var searchInput = WaitForElement(_searchTermInput);
            searchInput.Clear();
            searchInput.SendKeys(searchData.SearchTerm);

            // Handle advanced search options
            if (searchData.AdvancedSearch)
            {
                var advCheckbox = WaitForElement(_advancedSearchCheckbox);
                if (!advCheckbox.Selected) advCheckbox.Click();

                // Wait a moment for advanced options to appear
                System.Threading.Thread.Sleep(500);

                // Select category if specified
                if (!string.IsNullOrEmpty(searchData.Category))
                {
                    var categorySelect = new SelectElement(WaitForElement(_categoryDropdown));
                    categorySelect.SelectByText(searchData.Category);
                }

                // Set price range if specified
                if (searchData.PriceFrom.HasValue)
                {
                    var priceFrom = WaitForElement(_priceFromInput);
                    priceFrom.Clear();
                    priceFrom.SendKeys(searchData.PriceFrom.Value.ToString());
                }

                if (searchData.PriceTo.HasValue)
                {
                    var priceTo = WaitForElement(_priceToInput);
                    priceTo.Clear();
                    priceTo.SendKeys(searchData.PriceTo.Value.ToString());
                }

                // Enable search in descriptions if specified
                if (searchData.SearchInDescriptions)
                {
                    var descCheckbox = WaitForElement(_searchInDescriptions);
                    if (!descCheckbox.Selected) descCheckbox.Click();
                }
            }

            // Click the search button
            WaitForClickable(_searchButton).Click();
            WaitForPageToLoad();
        }

        // Gets the number of products found
        public int GetResultCount()
        {
            if (ElementExists(_noResultsMessage)) return 0;
            return Driver.FindElements(_productItems).Count;
        }

        // Gets all product names from search results
        public List<string> GetProductNames()
        {
            var titles = Driver.FindElements(_productTitles);
            return titles.Select(t => t.Text).ToList();
        }

        // Gets all products from search results as DTOs
        public List<ProductDTO> GetSearchResultProducts()
        {
            var products = new List<ProductDTO>();
            var items = Driver.FindElements(_productItems);

            foreach (var item in items)
            {
                var name = item.FindElement(By.XPath(".//h2[@class='product-title']/a")).Text;
                var priceText = item.FindElement(By.XPath(".//span[contains(@class,'actual-price')]")).Text;

                products.Add(new ProductDTO
                {
                    Name = name,
                    Price = decimal.Parse(priceText.Replace(",", ".")),
                    Quantity = 1
                });
            }

            return products;
        }

        // Checks if the "no results" message is displayed
        public bool HasNoResults()
        {
            return ElementExists(_noResultsMessage);
        }

        // Gets the "no results" message text
        public string GetNoResultsMessage()
        {
            return WaitForElement(_noResultsMessage).Text;
        }

        /// <summary>
        /// Steps: Click "Add to cart" on the first product in search results.
        /// Expected: Product is added to the shopping cart.
        /// </summary>
        public void AddFirstProductToCart()
        {
            var buttons = Driver.FindElements(_addToCartButtons);
            if (buttons.Count > 0)
            {
                ScrollToElement(buttons[0]);
                buttons[0].Click();
                WaitForPageToLoad();
                // Wait a moment for the AJAX add-to-cart to complete
                System.Threading.Thread.Sleep(1000);
            }
        }
    }
}
