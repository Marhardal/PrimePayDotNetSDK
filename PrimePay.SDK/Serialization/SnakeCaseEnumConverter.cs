using System.Text.Json;
using System.Text.Json.Serialization;

namespace PrimePay.SDK.Serialization
{
    /// <summary>
    /// Sends an enum to PrimePay as snake_case text (OwnAccount or own_Account becomes "own_account") instead of a
    /// number, and reads it back the same way. Put [JsonConverter(typeof(SnakeCaseEnumConverter&lt;MyEnum&gt;))] on the enum.
    /// </summary>
    public sealed class SnakeCaseEnumConverter<TEnum> : JsonStringEnumConverter<TEnum>
        where TEnum : struct, Enum
    {
        public SnakeCaseEnumConverter()
            : base(JsonNamingPolicy.SnakeCaseLower, allowIntegerValues: false)
        {
        }
    }
}
