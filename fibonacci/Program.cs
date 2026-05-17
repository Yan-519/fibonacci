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
        if (string.IsNullOrEmpty(SecLast) || string.IsNullOrEmpty(Lats))
        {
            second_last = 0;
            lastNum = 1;
        }
        else
        {
            second_last = BigInteger.Parse(SecLast);
            lastNum = BigInteger.Parse(Lats);
        }

        BigInteger goal;
        Console.WriteLine($"Current: {res.current}");
        Console.Write("Enter goal: ");

        if (BigInteger.TryParse(Console.ReadLine(), out goal))
            AddFib(path, lastNum, second_last, (int)(goal - res.current));
    }

    private static void AddFib(string path, BigInteger Lats, BigInteger SecLast, int count)
    {
        if (count <= 0)
            return;

        try
        {
            using (StreamWriter stream = new StreamWriter(path, true))
            {
                using (ProgressBar pb = new ProgressBar { Maximum = count })
                {
                    for (; 0 < count; count--)
                    {
                        (SecLast, Lats) = (Lats, Lats + SecLast);
                        stream.Write(Lats.ToString() + "\n");

                        pb.PerformStep();
                    }
                }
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
            using (ProgressBar pb = new ProgressBar())
            {
                foreach (string line in File.ReadLines(path))
                {
                    (SecLast, Last) = (Last, line);
                    pb.PerformStep();
                }
                current = pb.Value;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("\n\n");
            Console.WriteLine(ex);
        }

        return (Last, SecLast, current);
    }
}