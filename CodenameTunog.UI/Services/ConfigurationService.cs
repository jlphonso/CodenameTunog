using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using System.Threading;
using System.Threading.Tasks;
using Avalonia.Styling;

namespace CodenameTunog.UI.Services;

[JsonSourceGenerationOptions(WriteIndented = false)]
[JsonSerializable(typeof(Dictionary<string, JsonElement>))]
[JsonSerializable(typeof(bool))]
[JsonSerializable(typeof(int))]
[JsonSerializable(typeof(float))]
[JsonSerializable(typeof(double))]
[JsonSerializable(typeof(string))]
internal partial class ConfigurationContext : JsonSerializerContext;

public interface IConfigurationService
{
    Task LoadConfiguration();
    Task SaveConfiguration();

    T GetValue<T>(string key);
    T GetValueOrDefault<T>(string key, T defaultValue);
    bool TryGetValue<T>(string key, [NotNullWhen(true)] out T? value);
    bool SetValue<T>(string key, T value);
}

public class ConfigurationService : IConfigurationService
{
    readonly string path = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "Audiora", "config.json"
    );
    
    readonly Dictionary<string, JsonElement> data = [];
    readonly Lock dataGate = new();

    static JsonTypeInfo<T> GetValueTypeInfo<T>() =>
        (JsonTypeInfo<T>?)ConfigurationContext.Default.GetTypeInfo(typeof(T))
        ?? throw new InvalidOperationException($"{typeof(T)} isn't registered as JsonSerializable in ConfigurationContext.");

    public async Task LoadConfiguration()
    {
        if (!File.Exists(path)) return;

        Dictionary<string, JsonElement>? loadedData = default;

        try
        {
            await using var stream = File.OpenRead(path);
            loadedData = await JsonSerializer.DeserializeAsync(stream, ConfigurationContext.Default.DictionaryStringJsonElement);
        }
        finally
        {
            if (loadedData is not null)
            {
                lock (dataGate)
                {
                    data.Clear();
                    foreach (var (k, v) in loadedData) data[k] = v;
                }
            }
        }
    }

    public async Task SaveConfiguration()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);

        var tmp = path + ".tmp";
        await using (var stream = File.Create(tmp))
            await JsonSerializer.SerializeAsync(stream, data, ConfigurationContext.Default.DictionaryStringJsonElement);

        File.Move(tmp, path, overwrite: true);
    }

    public T GetValue<T>(string key) => TryGetValue<T>(key, out var value) ? value : throw new KeyNotFoundException(key);

    public T GetValueOrDefault<T>(string key, T defaultValue) => TryGetValue<T>(key, out var value) ? value : defaultValue;
    public bool TryGetValue<T>(string key, [NotNullWhen(true)] out T? value)
    {
        value = default;
        if (!data.TryGetValue(key, out var element)) return false;

        try
        {
            value = element.Deserialize(GetValueTypeInfo<T>());
        }
        catch (JsonException)
        {
            return false;
        }

        return value is not null;
    }

    public bool SetValue<T>(string key, T value)
    {
        var element = JsonSerializer.SerializeToElement(value, GetValueTypeInfo<T>());

        lock (dataGate)
        {
            if (data.TryGetValue(key, out var existing) &&
                existing.GetRawText() == element.GetRawText())
                return false;

            data[key] = element;
            return true;
        }
    }
}
