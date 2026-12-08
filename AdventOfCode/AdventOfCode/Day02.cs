public class Day02 : Day
{
    private const string OrderMap = "roygbv";

    public override string Solve1()
    {
        return CountSteps(Instructions).ToString();
    }

    public override string Solve2()
    {
        var newInstructions = new List<char>();
        
        foreach (var c in "rvbgyo")
        {
            newInstructions.AddRange(Enumerable.Repeat(c, Instructions.Count(x => x == c)));
        }

        return CountSteps(newInstructions).ToString();
    }

    private int CountSteps(List<char> instructions)
    {
        var steps = 0;
        var current = 'r';

        foreach (var next in instructions)
        {
            var nextNumber = OrderMap.IndexOf(next);
            var currentNumber = OrderMap.IndexOf(current);

            if (nextNumber > currentNumber)
            {
                steps += nextNumber - currentNumber;
            }
            else
            {
                steps += nextNumber + 6 - currentNumber;
            }

            current = next;
        }

        return steps;
    }

    public Day02()
    {
        Instructions = Input.First().Select(x => x).ToList();
    }

    public List<char> Instructions { get; }
}
