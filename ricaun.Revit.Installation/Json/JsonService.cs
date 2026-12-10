namespace ricaun.Revit.Installation.Json;

using System.Linq;
using System.Reflection;

/// <summary>
/// Represents a service for JSON serialization and deserialization.
/// </summary>
internal interface IJsonService
{
    /// <summary>
    /// Deserializes the specified JSON string into an object of type T.
    /// </summary>
    /// <typeparam name="T">The type of the object to deserialize.</typeparam>
    /// <param name="value">The JSON string to deserialize.</param>
    /// <returns>The deserialized object of type T.</returns>
    T Deserialize<T>(string value);

    /// <summary>
    /// Serializes the specified object into a JSON string.
    /// </summary>
    /// <param name="value">The object to serialize.</param>
    /// <returns>The JSON string representation of the serialized object.</returns>
    string Serialize(object value);
}

internal class NewtonsoftJsonService : IJsonService
{
    private readonly MethodInfo deserializeObject;
    private readonly MethodInfo serializeObject;
    public NewtonsoftJsonService()
    {
        var type = System.Type.GetType("Newtonsoft.Json.JsonConvert, Newtonsoft.Json");

        if (type is null)
            throw new System.Exception("Type 'Newtonsoft.Json.JsonConvert' not found. Please ensure that the Newtonsoft.Json library is referenced.");

        deserializeObject = type.GetMethods(BindingFlags.Public | BindingFlags.Static)
            .FirstOrDefault(m => m.Name == "DeserializeObject" && m.IsGenericMethod && m.GetParameters().Length == 1 && m.GetParameters()[0].ParameterType == typeof(string));

        serializeObject = type.GetMethods(BindingFlags.Public | BindingFlags.Static)
            .FirstOrDefault(m => m.Name == "SerializeObject" && m.GetParameters().Length == 1 && m.GetParameters()[0].ParameterType == typeof(object));
    }
    public T Deserialize<T>(string value)
    {
        if (value is null) return default;
        if (value is T v) return v;
        var genericMethod = deserializeObject.MakeGenericMethod(typeof(T));
        return (T)genericMethod.Invoke(null, new object[] { value });
    }

    public string Serialize(object value)
    {
        if (value is null) return null;
        if (value is string v) return v;
        return serializeObject.Invoke(null, new object[] { value }) as string;
    }
}

#if NETFRAMEWORK
internal class JsonService : IJsonService
{
    //public System.Web.Script.Serialization.JavaScriptSerializer Options { get; } = new System.Web.Script.Serialization.JavaScriptSerializer();
    private readonly object options;
    private readonly MethodInfo deserializeObject;
    private readonly MethodInfo serializeObject;
    public JsonService()
    {
        var type = System.Type.GetType("System.Web.Script.Serialization.JavaScriptSerializer, System.Web.Extensions, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35");

        if (type is null)
            throw new System.Exception("Type 'System.Web.Script.Serialization.JavaScriptSerializer' not found. Please ensure that the System.Web.Extensions library is referenced.");

        options = System.Activator.CreateInstance(type);

        deserializeObject = type.GetMethods(BindingFlags.Public | BindingFlags.Instance)
            .FirstOrDefault(m => m.Name == "Deserialize" && m.IsGenericMethod && m.GetParameters().Length == 1 && m.GetParameters()[0].ParameterType == typeof(string));

        serializeObject = type.GetMethods(BindingFlags.Public | BindingFlags.Instance)
            .FirstOrDefault(m => m.Name == "Serialize" && m.GetParameters().Length == 1 && m.GetParameters()[0].ParameterType == typeof(object));
    }
    public T Deserialize<T>(string value)
    {
        if (value is null) return default;
        if (value is T v) return v;
        //return Options.Deserialize<T>(value);
        var genericMethod = deserializeObject.MakeGenericMethod(typeof(T));
        return (T)genericMethod.Invoke(options, new object[] { value });
    }

    public string Serialize(object value)
    {
        if (value is null) return null;
        if (value is string v) return v;
        //return Options.Serialize(value);
        return serializeObject.Invoke(options, new object[] { value }) as string;
    }
}
#elif NET
internal class JsonService : IJsonService
{
    public System.Text.Json.JsonSerializerOptions Options { get; } = new System.Text.Json.JsonSerializerOptions
    {
        PropertyNameCaseInsensitive = true
    };
    public T Deserialize<T>(string value)
    {
        if (value is null) return default;
        if (value is T v) return v;
        return System.Text.Json.JsonSerializer.Deserialize<T>(value, Options);
    }

    public string Serialize(object value)
    {
        if (value is null) return null;
        if (value is string v) return v;
        return System.Text.Json.JsonSerializer.Serialize(value, Options);
    }
}
#else
internal class JsonService : NewtonsoftJsonService {}
#endif