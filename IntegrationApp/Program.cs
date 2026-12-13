using System.Globalization;

namespace IntegrationApp;

public class FileReader
{
    public List<int> ReadNumbersFromFile(string filePath)
    {
        if (!File.Exists(filePath))
            throw new FileNotFoundException("Входной файл не найден.", filePath);

        var numbers = new List<int>();

        foreach (string line in File.ReadAllLines(filePath))
        {
            // Некорректные строки пропускаются; корректные целые числа обрабатываются.
            if (int.TryParse(line.Trim(), NumberStyles.Integer,
                    CultureInfo.InvariantCulture, out int number))
            {
                numbers.Add(number);
            }
        }

        return numbers;
    }
}

public class Calculator
{
    public int CalculateSum(List<int> numbers)
    {
        ArgumentNullException.ThrowIfNull(numbers);
        return numbers.Sum();
    }
}

public class FileWriter
{
    public void WriteSumToFile(string filePath, int sum)
    {
        string? directory = Path.GetDirectoryName(Path.GetFullPath(filePath));
        if (!string.IsNullOrEmpty(directory))
            Directory.CreateDirectory(directory);

        File.WriteAllText(filePath, sum.ToString(CultureInfo.InvariantCulture));
    }
}

public class SumService
{
    private readonly FileReader _reader;
    private readonly Calculator _calculator;
    private readonly FileWriter _writer;

    public SumService(FileReader reader, Calculator calculator, FileWriter writer)
    {
        _reader = reader;
        _calculator = calculator;
        _writer = writer;
    }

    public int ProcessFiles(string inputFile, string outputFile)
    {
        List<int> numbers = _reader.ReadNumbersFromFile(inputFile);
        int sum = _calculator.CalculateSum(numbers);
        _writer.WriteSumToFile(outputFile, sum);
        return sum;
    }
}

public static class Program
{
    // Аргументы командной строки необязательны:
    // IntegrationApp [путь_к_входному_файлу] [путь_к_выходному_файлу]
    public static int Main(string[] args)
    {
        string inputFile = args.Length > 0 ? args[0] : "input.txt";
        string outputFile = args.Length > 1 ? args[1] : "output.txt";

        try
        {
            var service = new SumService(
                new FileReader(),
                new Calculator(),
                new FileWriter());

            int sum = service.ProcessFiles(inputFile, outputFile);
            Console.WriteLine($"Сумма записана в файл: {outputFile}");
            Console.WriteLine($"Результат: {sum}");
            return 0;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Ошибка: {ex.Message}");
            return 1;
        }
    }
}
