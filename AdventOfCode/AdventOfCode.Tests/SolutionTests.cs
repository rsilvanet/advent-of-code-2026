public class SolutionTests
{
    [Fact]
    public void Day01()
    {
        var day = new Day01();
        Assert.Equal("236505828", day.Solve1());
        Assert.Equal("275757876", day.Solve2());
    }
}
