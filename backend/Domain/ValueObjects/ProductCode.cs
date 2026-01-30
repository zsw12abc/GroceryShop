using System.Text.Json.Serialization;

namespace Domain.ValueObjects
{
    public record ProductCode(string Code)
    {
        public static implicit operator string(ProductCode productCode) => productCode.Code;
        public static implicit operator ProductCode(string code) => new(code);
    }
}