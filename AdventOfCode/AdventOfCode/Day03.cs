using System.Numerics;

public class Day03 : Day
{
    public override string Solve1()
    {
        var count = 0;
        var trees = Map.Where(x => x.Value == '#').Select(x => x.Key).ToList();

        foreach (var topLeft in trees)
        {
            foreach (var topRight in trees.Where(p => p.Y == topLeft.Y && p.X > topLeft.X))
            {
                var distance = (int)topRight.X - (int)topLeft.X;
                var bottomLeft = new Vector2(topLeft.X, topLeft.Y + distance);
                var bottomRight = new Vector2(topRight.X, topRight.Y + distance);

                if (trees.Contains(bottomLeft) && trees.Contains(bottomRight))
                {
                    count++;
                }
            }
        }

        return count.ToString();
    }

    public override string Solve2()
    {
        var count = 0;
        var trees = Map.Where(x => x.Value == '#').Select(x => x.Key).ToHashSet();
        var visited = new HashSet<Vector2>();

        foreach (var tree1 in trees)
        {
            visited.Add(tree1);

            foreach (var tree2 in trees.Except(visited))
            {
                var distance = tree1 - tree2;
                var possibleTree3 = new Vector2(tree1.X - distance.Y, tree1.Y + distance.X);
                var possibleTree4 = new Vector2(tree2.X - distance.Y, tree2.Y + distance.X);

                if (visited.Contains(possibleTree3) || visited.Contains(possibleTree4))
                {
                    continue;
                }

                if (trees.Contains(possibleTree3) && trees.Contains(possibleTree4))
                {
                    count++;
                }
            }
        }

        return count.ToString();
    }

    public Day03()
    {
        Map = new Matrix(Input);
    }

    public Matrix Map { get; }
}
