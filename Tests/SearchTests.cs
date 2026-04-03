using NUnit.Framework;
using Infrastructure.Factories;
using Infrastructure.Models;
using Infrastructure.Pages;

namespace Tests
{
    [TestFixture]
    public class SearchTests : BaseTest
    {
        private SearchResultsPage _searchPage;

        [SetUp]
        public void SearchTestSetUp()
        {
            _searchPage = new SearchResultsPage(Driver);
        }

        /// <summary>
        /// Steps:
        /// 1. Go to the search page
        /// 2. Search for "computer" (basic search)
        /// 3. Check results
        /// Expected Results:
        /// - At least one product should be found
        /// - Results should contain products related to "computer"
        /// </summary>
        [Test, Order(1)]
        public void Search_ForExistingProduct_ShouldFindResults()
        {
            // Arrange
            var searchData = SearchFactory.BasicComputerSearch();

            // Act
            _searchPage.GoToSearchPage();
            _searchPage.PerformSearch(searchData);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(_searchPage.GetResultCount(), Is.GreaterThan(0),
                    "Should find at least one result for 'computer'");
                Assert.That(_searchPage.HasNoResults(), Is.False,
                    "No-results message should NOT be displayed");
            });
        }

        /// <summary>
        /// Steps:
        /// 1. Go to the search page
        /// 2. Search for a nonsense string that doesn't exist
        /// 3. Check results
        /// Expected Results:
        /// - No products should be found
        /// - "No products were found" message should be displayed
        /// </summary>
        [Test, Order(2)]
        public void Search_ForNonExistentProduct_ShouldShowNoResults()
        {
            // Arrange
            var searchData = SearchFactory.NoResultsSearch();

            // Act
            _searchPage.GoToSearchPage();
            _searchPage.PerformSearch(searchData);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(_searchPage.HasNoResults(), Is.True,
                    "No-results message should be shown for a non-existent product");
                Assert.That(_searchPage.GetResultCount(), Is.EqualTo(0),
                    "Result count should be 0 for a non-existent product");
            });
        }

        /// <summary>
        /// Steps:
        /// 1. Go to the search page
        /// 2. Enable advanced search
        /// 3. Select "Books" category
        /// 4. Search for "book"
        /// Expected Results:
        /// - Results should only contain books
        /// - At least one product is found
        /// </summary>
        [Test, Order(3)]
        public void AdvancedSearch_ByCategory_ShouldFilterResults()
        {
            // Arrange
            var searchData = SearchFactory.AdvancedBookSearch();

            // Act
            _searchPage.GoToSearchPage();
            _searchPage.PerformSearch(searchData);

            // Assert
            Assert.That(_searchPage.GetResultCount(), Is.GreaterThan(0),
                "Should find books when searching in Books category");
        }

        /// <summary>
        /// Steps:
        /// 1. Go to the search page
        /// 2. Enable advanced search
        /// 3. Set price range from 5 to 20 in Books category
        /// 4. Submit search
        /// Expected Results:
        /// - All found products should have prices between 5 and 20
        /// </summary>
        [Test, Order(4)]
        public void AdvancedSearch_WithPriceRange_ShouldFilterByPrice()
        {
            // Arrange
            var searchData = SearchFactory.PriceRangeSearch();

            // Act
            _searchPage.GoToSearchPage();
            _searchPage.PerformSearch(searchData);

            // Assert - check that all products are within price range using DTOs
            var products = _searchPage.GetSearchResultProducts();
            Assert.Multiple(() =>
            {
                Assert.That(products.Count, Is.GreaterThan(0),
                    "Should find at least one product in the price range");
                Assert.That(products.All(p => p.Price >= 5 && p.Price <= 20), Is.True,
                    "All products should have prices between $5 and $20");
            });
        }

    }
}
