namespace DynamicPrograming;

public static class Program
{
    public static void Main()
    {
        Console.WriteLine("Стартуем: \n1: Фибоначи \n2: банкноты \n3: Одинокий король \n4: Тетрис");
        Console.Write("> ");

        switch (Console.ReadLine())
        {
            case "1":
                _finanachi();
                break;
            case "2":
                _bankrots();
                break;
            case "3":
                _king();
                break;
            case "4":
                _teto();
                break;
            default:
                Console.WriteLine("O_o");
                break;
        }

    }

    private static void _finanachi()
    {
        Console.Write("Выберете числишко: ");
        Console.WriteLine(Fibonachi.FindFibonacci(int.Parse(Console.ReadLine()!)));
    }

    private static void _bankrots()
    {
        Console.Write("Сколько банкнот?: ");
        int howManyBanknotes = int.Parse(Console.ReadLine()!);
        List<int> nominals = new();
        Console.WriteLine("Введите столько вариаций банкнот, сколько указали");
        while (howManyBanknotes >= 1)
        {
            nominals.Add(int.Parse(Console.ReadLine()!));
            howManyBanknotes--;
        }
        nominals.Sort();
        Console.Write("Введите сумму: ");
        List<(int, int)> result = Banknots.CountBancknots(nominals, int.Parse(Console.ReadLine()!));

        foreach ((int a, int b) in result)
        {
            Console.WriteLine($"Номинал: {a}.   Кол-во: {b}");
        }
    }

    private static void _king()
    {
        Console.Write("Сколько строк: ");
        int n = int.Parse(Console.ReadLine()!);
        Console.Write("Сколько столбцов: ");
        int m = int.Parse(Console.ReadLine()!);

        Console.WriteLine($"1) Ходы вниз и вправо:  {KingBoard.CountDownRight(n, m)}");
        Console.WriteLine($"2) С диагональю:        {KingBoard.CountWithDiagonal(n, m)}");
    }

    private static void _teto()
    {
        Console.WriteLine("Числишка пожалуйста (M, N)");
        Console.WriteLine("Кол-во способов: " + Tetos.Calculate(int.Parse(Console.ReadLine()!), int.Parse(Console.ReadLine()!)));
    }
}

