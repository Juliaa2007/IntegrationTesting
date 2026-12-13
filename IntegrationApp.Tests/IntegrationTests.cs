using IntegrationApp;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace IntegrationApp.Tests;

[TestClass]
public class IntegrationTests
{
    private string _testDirectory = null!;
    private string _inputFile = null!;
    private string _outputFile = null!;

    [TestInitialize]
    public void Setup()
    {
        _testDirectory = Path.Combine(Path.GetTempPath(), "IntegrationAppTests",
            Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_testDirectory);
        _inputFile = Path.Combine(_testDirectory, "integration_input.txt");
        _outputFile = Path.Combine(_testDirectory, "integration_output.txt");
    }

    [TestCleanup]
    public void Cleanup()
    {
        if (Directory.Exists(_testDirectory))
            Directory.Delete(_testDirectory, recursive: true);
    }

    [TestMethod]
    public void ProcessFiles_ReadsNumbersCalculatesSumAndWritesResult()
    {
        // Arrange
        File.WriteAllLines(_inputFile, new[] { "1", "2", "3", "4", "5" });
        var service = CreateService();

        // Act
        int sum = service.ProcessFiles(_inputFile, _outputFile);

        // Assert
        Assert.AreEqual(15, sum);
        Assert.IsTrue(File.Exists(_outputFile));
        Assert.AreEqual("15", File.ReadAllText(_outputFile));
    }

    [TestMethod]
    public void ProcessFiles_EmptyInput_WritesZero()
    {
        // Arrange
        File.WriteAllText(_inputFile, string.Empty);
        var service = CreateService();

        // Act
        int sum = service.ProcessFiles(_inputFile, _outputFile);

        // Assert
        Assert.AreEqual(0, sum);
        Assert.AreEqual("0", File.ReadAllText(_outputFile));
    }

    [TestMethod]
    public void ProcessFiles_InvalidLines_SumsOnlyValidIntegers()
    {
        // Arrange
        File.WriteAllLines(_inputFile, new[] { "1", "abc", "3", "не число" });
        var service = CreateService();

        // Act
        int sum = service.ProcessFiles(_inputFile, _outputFile);

        // Assert
        Assert.AreEqual(4, sum);
        Assert.AreEqual("4", File.ReadAllText(_outputFile));
    }

    [TestMethod]
    public void ProcessFiles_MissingInput_ThrowsFileNotFoundException()
    {
        // Arrange
        var service = CreateService();

        // Act + Assert
        Assert.ThrowsException<FileNotFoundException>(
            () => service.ProcessFiles(_inputFile, _outputFile));
        Assert.IsFalse(File.Exists(_outputFile));
    }

    private SumService CreateService() =>
        new(new FileReader(), new Calculator(), new FileWriter());
}
