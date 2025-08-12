using MySeleniumNUnitFramework.Models;
using Newtonsoft.Json.Linq;

namespace MySeleniumNUnitFramework.TestDataReaders;

public class LoginTestDataReader : BaseTestDataJsonReader
{
    public static IEnumerable<object[]> GetValidLoginData()
    {
        // Read test data from JSON file using a provided file path ####-> Make sure loginData.json file properties set to "Copy always" or "Copy if newer" <-####
        JObject testData = ReadTestData(Path.Combine("TestData", "loginData.json"));
        var validLoginData = testData["LoginData"]["validCredentials"];

        foreach (var item in validLoginData)
        {
            yield return new object[]
            {
                new UserModel
                {
                    Email = item["Email"].ToString(),
                    Password = item["Password"].ToString()
                }
            };
        }
    }
}