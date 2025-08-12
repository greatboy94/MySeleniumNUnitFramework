namespace MySeleniumNUnitFramework.ProjectImages;

public class ImagePathHelper
{
    public static string GetImagePath(string imageFileName)
    {
        string testDirectory = TestContext.CurrentContext.TestDirectory;

        // Optional: subfolder logic (e.g., images inside a subfolder under ProjectImages)
        string relativePath = Path.Combine("ProjectImages", imageFileName);

        string fullPath = Path.Combine(testDirectory, relativePath);

        if (!File.Exists(fullPath))
            throw new FileNotFoundException($"Image not found: {fullPath}");

        return fullPath;
    }
}