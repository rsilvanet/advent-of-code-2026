public class Day01 : Day
{
    public override string Solve1()
    {
        return Ids.Take(3).Aggregate(1, (total, x) => total * x).ToString();
    }

    public override string Solve2()
    {
        return Ids.TakeLast(3).Aggregate(1, (total, x) => total * x).ToString();
    }

    public Day01()
    {
        Ids = Input.Select(int.Parse)
            .GroupBy(x => x)
            .OrderByDescending(x => x.Count())
            .Select(x => x.Key)
            .ToList();
    }

    public List<int> Ids { get; }
}
