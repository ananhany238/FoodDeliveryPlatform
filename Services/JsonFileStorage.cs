using System.Text.Json;
using System.Text.Json.Serialization;
using FoodDeliveryPlatform.Exceptions;

namespace FoodDeliveryPlatform.Services;

public class JsonFileStorage
{
    private readonly string _folder;
    private readonly JsonSerializerOptions _options;

    public JsonFileStorage(string folderName = "Data")
    {
        _folder = ResolveFolder(folderName);
        _options = new JsonSerializerOptions
        {
            WriteIndented = true,
            Converters = { new JsonStringEnumConverter() }
        };
    }

    public void Save<T>(string fileName, List<T> items)
    {
        if (items == null)
            throw new ArgumentNullException(nameof(items), "Items cannot be null.");

        string path = Path.Combine(_folder, fileName);

        try
        {
            Directory.CreateDirectory(_folder);
            string json = JsonSerializer.Serialize(items, _options);
            File.WriteAllText(path, json);
        }
        catch (IOException)
        {
            throw new StorageException($"{fileName} could not be saved because of a disk error.");
        }
        catch (UnauthorizedAccessException)
        {
            throw new StorageException($"{fileName} could not be saved because access was denied.");
        }
    }

    public List<T> Load<T>(string fileName)
    {
        string path = Path.Combine(_folder, fileName);

        if (!File.Exists(path))
            return new List<T>();

        try
        {
            string json = File.ReadAllText(path);
            return JsonSerializer.Deserialize<List<T>>(json, _options) ?? new List<T>();
        }
        catch (JsonException)
        {
            throw new StorageException($"{fileName} is damaged and could not be read.");
        }
        catch (InvalidRatingException ex)
        {
            throw new StorageException($"{fileName} contains invalid data: {ex.Message}");
        }
        catch (InvalidReviewException ex)
        {
            throw new StorageException($"{fileName} contains invalid data: {ex.Message}");
        }
        catch (ArgumentException ex)
        {
            throw new StorageException($"{fileName} contains invalid data: {ex.Message}");
        }
        catch (IOException)
        {
            throw new StorageException($"{fileName} could not be read because of a disk error.");
        }
        catch (UnauthorizedAccessException)
        {
            throw new StorageException($"{fileName} could not be read because access was denied.");
        }
    }

    private static string ResolveFolder(string folderName)
    {
        DirectoryInfo? directory = new DirectoryInfo(AppContext.BaseDirectory);

        while (directory != null)
        {
            if (directory.GetFiles("*.csproj").Length > 0)
                return Path.Combine(directory.FullName, folderName);

            directory = directory.Parent;
        }

        return Path.Combine(AppContext.BaseDirectory, folderName);
    }
}
