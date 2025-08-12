using Newtonsoft.Json.Linq;

namespace MySeleniumNUnitFramework.TestDataReaders;

public class BaseTestDataJsonReader
{
    protected static JObject ReadTestData(string filePath)
    {
        // Combine base directory with relative path to get full path
        string fullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, filePath);

        // Read JSON file
        string jsonContent = File.ReadAllText(fullPath);

        // Parse JSON content
        JObject testData = JObject.Parse(jsonContent);

        return testData;
    }
}