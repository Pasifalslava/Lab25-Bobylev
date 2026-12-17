using System.Collections.Generic;

int count = ReadCount();
List<int> testScores = new List<int>();

try
{
    AddScore(testScores, 0);
    AddScore(testScores, 100);
    AddScore(testScores, -1);
}
catch (ArgumentOutOfRangeException)
{
    Console.WriteLine("Ошибка: результат должен быть от 0 до 100");
}
finally
{
    Console.WriteLine("Попытка ввода завершена");
}

Console.WriteLine($"Запрошено: {count}, сохранено в тесте: {testScores.Count}");

void AddScore(List<int> scores, int score)
{
    if (score < 0 || score > 100)
    {
        throw new ArgumentOutOfRangeException(
            nameof(score), "Результат должен быть от 0 до 100");
    }

    scores.Add(score);
}

int ReadCount()
{
    while (true)
    {
        Console.Write("Сколько результатов сохранить (0–10): ");
        string input = Console.ReadLine() ?? "";

        if (int.TryParse(input, out int count) && count >= 0 && count <= 10)
        {
            return count;
        }

        Console.WriteLine("Введите целое число от 0 до 10");
    }
}

