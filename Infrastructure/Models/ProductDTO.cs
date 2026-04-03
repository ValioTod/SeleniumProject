namespace Infrastructure.Models
{
    public class ProductDTO
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }

        public override bool Equals(object obj)
        {
            if (obj is not ProductDTO other) return false;
            return Name == other.Name && Price == other.Price && Quantity == other.Quantity;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Name, Price, Quantity);
        }

        public override string ToString()
        {
            return $"Product: {Name}, Price: {Price}, Qty: {Quantity}";
        }
    }
}
