using System.Linq;
using System.Text.Json;

namespace Wherlog.Helpers
{
    public static class JsonElementHelper
    {
        extension(in JsonElement element)
        {
            public JsonElement? this[string value] => element.TryGetProperty(value, out JsonElement property) ? property : null;

            public long? GetInt64() => element.TryGetInt64(out long value) ? value : null;

            public JsonElement? FirstOrDefault() => element.EnumerateArray().OfType<JsonElement?>().FirstOrDefault();
        }
    }
}
