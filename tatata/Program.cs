using System;
using System.Collections.Generic;
using System.Numerics;

class Program
{
    // Размеры сетки: n — число строк (меньшая сторона), m — число столбцов
    static int n, m;
    // Текущий обрабатываемый столбец
    static int col;
    // Таблица ДП для следующего столбца
    static Dictionary<int, BigInteger> next;
    // Число способов прийти в текущее состояние
    static BigInteger ways;

    static void Main()
    {
        Console.Write("Введите n: ");
        int rows = int.Parse(Console.ReadLine());
        Console.Write("Введите m: ");
        int cols = int.Parse(Console.ReadLine());

        BigInteger result = CountTilings(rows, cols);
        Console.WriteLine($"Количество способов замостить сетку {rows}x{cols}: {result}");
    }

    /// <summary>
    /// Динамическое программирование по профилю.
    /// Состояние — пара битовых масок (mask1, mask2):
    ///   mask1 — клетки текущего столбца, уже занятые горизонтальными
    ///           плитками, начатыми в предыдущих столбцах;
    ///   mask2 — клетки следующего столбца, занятые горизонтальными
    ///           плитками 1x3, начатыми в предыдущем столбце.
    /// Ключ словаря: (mask1 << n) | mask2.
    /// dp[состояние] = число способов замостить все столбцы левее так,
    /// чтобы «хвосты» горизонтальных плиток образовали данный профиль.
    /// </summary>
    static BigInteger CountTilings(int rows, int cols)
    {
        // Делаем n меньшей стороной, чтобы маски были короче (ответ симметричен)
        if (rows > cols) { int t = rows; rows = cols; cols = t; }
        n = rows;
        m = cols;

        var dp = new Dictionary<int, BigInteger> { [0] = BigInteger.One };
        int full = (1 << n) - 1;

        for (col = 0; col < m; col++)
        {
            next = new Dictionary<int, BigInteger>();

            foreach (var kv in dp)
            {
                int mask1 = kv.Key >> n;      // занятые клетки столбца col
                int mask2 = kv.Key & full;    // занятые клетки столбца col+1
                ways = kv.Value;
                Fill(0, mask1, mask2, 0);     // заполняем столбец col полностью
            }

            dp = next;
        }

        // В конце ничего не должно «торчать» за пределы сетки
        return dp.TryGetValue(0, out var res) ? res : BigInteger.Zero;
    }

    /// <summary>
    /// Рекурсивно заполняет свободные клетки текущего столбца сверху вниз.
    /// row — текущая строка; cur — занятые клетки текущего столбца;
    /// m2, m3 — занятые клетки столбцов col+1 и col+2.
    /// </summary>
    static void Fill(int row, int cur, int m2, int m3)
    {
        if (row == n)
        {
            // Столбец заполнен: переходим в состояние (m2, m3) для столбца col+1
            int key = (m2 << n) | m3;
            next[key] = (next.TryGetValue(key, out var v) ? v : BigInteger.Zero) + ways;
            return;
        }

        int bit = 1 << row;

        // Клетка уже занята — идём дальше
        if ((cur & bit) != 0)
        {
            Fill(row + 1, cur, m2, m3);
            return;
        }

        // 1) Вертикальная плитка 1x2: клетки (row, col) и (row+1, col)
        if (row + 1 < n && (cur & (bit << 1)) == 0)
            Fill(row + 2, cur | bit | (bit << 1), m2, m3);

        // 2) Вертикальная плитка 1x3: клетки (row..row+2, col)
        if (row + 2 < n && (cur & (bit << 1)) == 0 && (cur & (bit << 2)) == 0)
            Fill(row + 3, cur | bit | (bit << 1) | (bit << 2), m2, m3);

        // 3) Горизонтальная плитка 1x2: клетки (row, col) и (row, col+1)
        if (col + 1 < m && (m2 & bit) == 0)
            Fill(row + 1, cur | bit, m2 | bit, m3);

        // 4) Горизонтальная плитка 1x3: клетки (row, col..col+2)
        if (col + 2 < m && (m2 & bit) == 0)
            Fill(row + 1, cur | bit, m2 | bit, m3 | bit);
    }
}
