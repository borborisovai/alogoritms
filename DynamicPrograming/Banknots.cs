namespace DynamicPrograming;

public static class Banknots
{
    public static List<(int, int)> CountBancknots(List<int> nominal, int sum)
    {
        if (sum < 0) throw new Exception("Сумма не может быть отрицательной");
        if (sum == 0) return new();

        List<(int, int)> result = new();
        int count = 0;
        int currentNominal = nominal[0];

        int moneyLeft = sum;
        for (; moneyLeft >= currentNominal; moneyLeft -= currentNominal)
        {
            count++;
        }

        nominal.RemoveAt(0);
        if (nominal.Count != 0)
            result = CountBancknots(nominal, moneyLeft);
        result.Add((currentNominal, count));

        if (moneyLeft != 0) throw new Exception("Твои деньги не получилось разложить по купюрам. Осталось " + moneyLeft.ToString());
        return result;
    }

}


