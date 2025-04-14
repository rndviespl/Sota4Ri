using System.Text.Json;
using System.Text.Json.Serialization;

namespace Sota4Ri
{
    public class CustomDateOnlyConverter : JsonConverter<DateOnly>
    {
        private const string Format = "dd.MM.yyyy";

        public override DateOnly Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            var value = reader.GetString();
            var formats = new[] { "dd.MM.yyyy", "yyyy-MM-dd" };
            foreach (var format in formats)
            {
                if (DateOnly.TryParseExact(value, format, null, System.Globalization.DateTimeStyles.None, out var date))
                {
                    return date;
                }
            }
            throw new JsonException($"Unable to convert \"{value}\" to DateOnly.");
        }



        public override void Write(Utf8JsonWriter writer, DateOnly value, JsonSerializerOptions options)
        {
            writer.WriteStringValue(value.ToString(Format));
        }
    } 

}
