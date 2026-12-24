static class AttemptQueue
{
    // Условие: README.md, пункт 1.
    public static List<int> DefenseOrder(List<int> teams, List<int> failFirst)
    {
        Queue<int> queue = new Queue<int>(teams);
        // Копия: из неё убираем команды, чтобы не менять исходный список.
        List<int> notYet = new List<int>(failFirst);
        List<int> order = new List<int>();
        while (queue.Count > 0)
        {
            int team = queue.Dequeue();
            order.Add(team);
            // Remove вернёт true только в первый раз.
            if (notYet.Remove(team)) queue.Enqueue(team);
        }
        return order;
    }
}
