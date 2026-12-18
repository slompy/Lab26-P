using System.Collections.Generic;
using System.IO;
using System.Text;

// string dataDirectory = "data";
// Directory.CreateDirectory(dataDirectory);

// string historyExamplePath = Path.Combine(dataDirectory, "history-example.txt");
// File.WriteAllText(historyExamplePath, "Запись 1" + Environment.NewLine, Encoding.UTF8);
// File.AppendAllText(historyExamplePath, "Запись 2" + Environment.NewLine, Encoding.UTF8);
// Console.WriteLine(File.ReadAllText(historyExamplePath, Encoding.UTF8));

// string[] testLines = { "80", "abc", "101", "90", "", "70", "2147483648" };
// List<int> parsedScores = ParseScores(testLines);
// Console.WriteLine($"Принято: {parsedScores.Count}");
// Console.WriteLine($"Пропущено: {testLines.Length - parsedScores.Count}");
// Console.WriteLine();

// string missingPath = Path.Combine(dataDirectory, "missing-example.txt");
// try
// {
//     string missingText = File.ReadAllText(missingPath, Encoding.UTF8);
//     Console.WriteLine(missingText);
// }
// catch (FileNotFoundException)
// {
//     Console.WriteLine("Файл не найден");
// }
// catch (UnauthorizedAccessException)
// {
//     Console.WriteLine("Нет доступа к файлу или папке");
// }
// catch (IOException)
// {
//     Console.WriteLine("Ошибка чтения или записи файла");
// }

// List<int> ParseScores(string[] lines)
// {
//     List<int> scores = new List<int>();

//     foreach (string line in lines)
//     {
//         if (int.TryParse(line, out int score) && score >= 0 && score <= 100)
//         {
//             scores.Add(score);
//         }
//     }

//     return scores;
// }

string dataDirectory = "data";
string inputPath = Path.Combine(dataDirectory, "scores.txt");
string reportPath = Path.Combine(dataDirectory, "report.txt");
string historyPath = Path.Combine(dataDirectory, "history.txt");

try
{
    Directory.CreateDirectory(dataDirectory);
    Console.WriteLine($"Входной файл: {Path.GetFullPath(inputPath)}");

    if (!File.Exists(inputPath))
    {
        Console.WriteLine("Входной файл не найден или недоступен");
        return;
    }

    string[] lines = File.ReadAllLines(inputPath, Encoding.UTF8);
    List<int> scores = ParseScores(lines);
    int skipped = lines.Length - scores.Count;
    List<string> report = BuildReport(scores, skipped);
    string backupPath = Path.Combine(dataDirectory, "scores-backup.txt");
    CopyInputFile(inputPath, backupPath);
    Console.WriteLine($"Резервная копия создана: {Path.GetFullPath(backupPath)}");


    File.WriteAllLines(reportPath, report, Encoding.UTF8);

    string historyEntry = $"Сохранено: {scores.Count}; пропущено: {skipped}; сумма: {SumScores(scores)}";
    File.AppendAllText(historyPath, historyEntry + Environment.NewLine, Encoding.UTF8);

    Console.WriteLine(">>> Отчёт по файлу <<<");

    foreach (string line in report)
    {
        Console.WriteLine(line);
    }

    Console.WriteLine($"Отчёт сохранён: {Path.GetFullPath(reportPath)}");
    Console.WriteLine($"История дополнена: {Path.GetFullPath(historyPath)}");
}
catch (FileNotFoundException)
{
    Console.WriteLine("Файл для чтения не найден");
}
catch (UnauthorizedAccessException)
{
    Console.WriteLine("Нет доступа к файлу или папке");
}
catch (IOException)
{
    Console.WriteLine("Ошибка чтения или записи файла");
}

List<int> ParseScores(string[] lines)
{
    List<int> scores = new List<int>();

    foreach (string line in lines)
    {
        if (int.TryParse(line, out int score) && score >= 0 && score <= 100)
        {
            scores.Add(score);
        }
    }

    return scores;
}

int SumScores(List<int> scores)
{
    int sum = 0;
    for (int i = 0; i < scores.Count; i++)
    {
        sum += scores[i];
    }
    return sum;
}

List<string> BuildReport(List<int> scores, int skipped)
{
    List<string> report = new List<string>();
    int sum = SumScores(scores);

    report.Add($"Сохранено результатов: {scores.Count}");
    report.Add($"Пропущено строк: {skipped}");
    report.Add($"Сумма: {sum}");

    if (scores.Count == 0)
    {
        report.Add("Среднее не вычисляется: список пуст");
        report.Add("Результаты:");
        report.Add("Список пуст");
    }
    else
    {
        double average = (double)sum / scores.Count;
        report.Add($"Среднее: {average}");
        report.Add("Результаты:");

        for (int i = 0; i < scores.Count; i++)
        {
            report.Add(scores[i].ToString());
        }
    }

    return report;
}

void CopyInputFile(string sourcePath, string backupPath)
{
    File.Copy(sourcePath, backupPath, true);
}
