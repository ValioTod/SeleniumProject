using Infrastructure.Models;

namespace Infrastructure.Factories
{
    public static class SearchFactory
    {
        // Simple search for "computer"
        public static SearchDTO BasicComputerSearch()
        {
            return new SearchDTO
            {
                SearchTerm = "computer",
                AdvancedSearch = false
            };
        }

        // Search for something that doesn't exist
        public static SearchDTO NoResultsSearch()
        {
            return new SearchDTO
            {
                SearchTerm = "xyznonexistent123",
                AdvancedSearch = false
            };
        }

        // Advanced search in the Books category
        public static SearchDTO AdvancedBookSearch()
        {
            return new SearchDTO
            {
                SearchTerm = "book",
                AdvancedSearch = true,
                Category = "Books"
            };
        }

        // Advanced search with price range
        public static SearchDTO PriceRangeSearch()
        {
            return new SearchDTO
            {
                SearchTerm = " ",
                AdvancedSearch = true,
                Category = "Books",
                PriceFrom = 5,
                PriceTo = 20
            };
        }

        // Search with "search in descriptions" enabled
        public static SearchDTO SearchInDescriptions()
        {
            return new SearchDTO
            {
                SearchTerm = "computing",
                AdvancedSearch = true,
                SearchInDescriptions = true
            };
        }

        // Data-driven: returns search term and expected minimum results
        public static SearchDTO SearchFor(string term)
        {
            return new SearchDTO
            {
                SearchTerm = term,
                AdvancedSearch = false
            };
        }
    }
}
