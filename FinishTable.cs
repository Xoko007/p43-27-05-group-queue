static class FinishTable
{
    // Условие: README.md, пункт 2.
    public static Dictionary<int, int> FinishTimes(List<int> attempts, int length)
    {
        Dictionary<int, int> finish = new Dictionary<int, int>();
        int time = 0;
        foreach (int team in attempts)
        {
            time += length;
            finish[team] = time;   // повторная попытка заменит прошлое значение
        }
        return finish;
    }
}
