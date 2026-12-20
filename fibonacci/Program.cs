using iluvadev.ConsoleProgressBar;
using System.Numerics;

public class Program
{
    private const string OUTPUT = "output.txt";

    public static void Main()
    {
        string path = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..\\..\\..\\")) + OUTPUT;

        string SecLast, Lats;
        Console.WriteLine("Loading numbers:");

        var res = GetLast(path);
        SecLast = res.SecLast;
        Lats = res.Lats;

        Console.WriteLine("\n\n");

        BigInteger second_last, lastNum;
        if (string.IsNullOrEmpty(Lats))
        {
            second_last = 0;
            lastNum = 1;
        }
        else if(string.IsNullOrEmpty(SecLast))
        {
            second_last = 1;
            lastNum = 1;
        }
        else
        {
            second_last = BigInteger.Parse(SecLast);
            lastNum = BigInteger.Parse(Lats);
        }

        Console.WriteLine($"Current: {res.current}");
        Console.Write("Enter goal: ");

        if (int.TryParse(Console.ReadLine(), out int goal))
            AddFib(path, lastNum, second_last, goal - res.current);
    }

    private static IEnumerator<BigInteger> GenerateFib(BigInteger last, BigInteger secondLast)
    {
        while (true)
        {
            (secondLast, last) = (last, last + secondLast);
            yield return last;
        }
    }

    private static void AddFib(string path, BigInteger Lats, BigInteger SecLast, int count)
    {
        if (count <= 0)
            return;

        try
        {
            using IEnumerator<BigInteger> fibGen = GenerateFib(Lats, SecLast);
            using StreamWriter stream = new StreamWriter(path, true);
            using ProgressBar pb = new ProgressBar { Maximum = count };

            for (; 0 < count && fibGen.MoveNext(); count--)
            {
                stream.Write(fibGen.Current.ToString() + "\n");
                pb.PerformStep();
            }
            Console.WriteLine("\n\n");
        }
        catch (Exception ex)
        {
            Console.WriteLine("\n\n");
            Console.WriteLine(ex.Message);
        }
    }

    private static (string Lats, string SecLast, int current) GetLast(string path)
    {
        string SecLast = string.Empty, Last = string.Empty;
        int current = 0;
        try
        {
            using ProgressBar pb = new();
            foreach (string line in File.ReadLines(path))
            {
                (SecLast, Last) = (Last, line);
                pb.PerformStep();
            }
            current = pb.Value;

        }
        catch (Exception ex)
        {
            Console.WriteLine("\n\n");
            Console.WriteLine(ex);
        }

        return (Last, SecLast, current);
    }
}