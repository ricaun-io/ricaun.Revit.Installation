namespace ricaun.Revit.Installation.Json;

/// <summary>
/// Provides extension methods for JSON serialization and deserialization.
/// </summary>
internal static class JsonExtension
{
    /// <summary>
    /// Gets or sets the JSON service used for serialization and deserialization.
    /// </summary>
    public static IJsonService JsonService { get; set; } = CreateJsonService();

    /// <summary>
    /// Creates an instance of <see cref="IJsonService"/>.
    /// </summary>
    /// <returns>An instance of <see cref="IJsonService"/>.</returns>
    /// <remarks>
    /// Attempts to create an instance of <see cref="NewtonsoftJsonService"/>.
    /// If it fails, falls back to <see cref="JsonService"/>.
    /// </remarks>
    private static IJsonService CreateJsonService()
    {
        try
        {
            return new NewtonsoftJsonService();
        }
        catch { }
        return new JsonService();
    }

    /// <summary>
    /// Deserializes a JSON string into an object of type <typeparamref name="T"/>.
    /// </summary>
    /// <typeparam name="T">The type of the object to deserialize.</typeparam>
    /// <param name="value">The JSON string to deserialize.</param>
    /// <returns>An object of type <typeparamref name="T"/>.</returns>
    public static T FromJson<T>(this string value)
    {
        return JsonService.Deserialize<T>(value);
    }

    /// <summary>
    /// Serializes an object of type <typeparamref name="T"/> into a JSON string.
    /// </summary>
    /// <typeparam name="T">The type of the object to serialize.</typeparam>
    /// <param name="value">The object to serialize.</param>
    /// <returns>A JSON string representation of the object.</returns>
    public static string ToJson<T>(this T value)
    {
        return JsonService.Serialize(value);
    }
}