namespace Infrastructure.Models
{
    public class SearchDTO
    {
        public string SearchTerm { get; set; }
        public bool AdvancedSearch { get; set; }
        public string Category { get; set; }
        public decimal? PriceFrom { get; set; }
        public decimal? PriceTo { get; set; }
        public bool SearchInDescriptions { get; set; }

        public override bool Equals(object obj)
        {
            if (obj is not SearchDTO other) return false;
            return SearchTerm == other.SearchTerm
                && AdvancedSearch == other.AdvancedSearch
                && Category == other.Category
                && PriceFrom == other.PriceFrom
                && PriceTo == other.PriceTo
                && SearchInDescriptions == other.SearchInDescriptions;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(SearchTerm, AdvancedSearch, Category, PriceFrom, PriceTo, SearchInDescriptions);
        }
    }
}
