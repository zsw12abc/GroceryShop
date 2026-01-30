namespace Domain.ValueObjects
{
    public class PackageOption
    {
        public string Name { get; set; }
        public int Capacity { get; set; }
        public Money Price { get; set; }

        public PackageOption(string name, int capacity, Money price)
        {
            Name = name ?? throw new ArgumentNullException(nameof(name));
            Capacity = capacity;
            Price = price ?? throw new ArgumentNullException(nameof(price));
        }

        public override string ToString()
        {
            return $"{Name} (Capacity: {Capacity}, Price: {Price})";
        }

        public override bool Equals(object? obj)
        {
            return obj is PackageOption option &&
                   Name == option.Name &&
                   Capacity == option.Capacity &&
                   Price.Equals(option.Price);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Name, Capacity, Price);
        }
    }
}