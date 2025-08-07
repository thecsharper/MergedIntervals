var solution = new MergedIntervals();
var intervals = new List<(int, int)>
        {
            (1, 3),
            (5, 8),
            (4, 10),
            (20, 25)
        };

var merged = solution.MergeIntervals(intervals);
Console.WriteLine("Merged Intervals:");
foreach (var interval in merged)
{
    // Output: [1, 3], [4, 10], [20, 25]
    Console.WriteLine($"[{interval.Start}, {interval.End}]");
}

public class MergedIntervals
{
    public List<(int Start, int End)> MergeIntervals(List<(int Start, int End)> intervals)
    {
        if (intervals == null || intervals.Count == 0)
            return [];

        // Step 1: Sort intervals by start time, then by end time if starts are equal
        var sortedIntervals = intervals.OrderBy(x => x.Start).ThenBy(x => x.End).ToList();

        // Step 2: Merge overlapping intervals
        var result = new List<(int Start, int End)>
        {
            sortedIntervals[0] // Add first interval
        };

        foreach (var current in sortedIntervals.Skip(1))
        {
            var last = result[result.Count - 1];
            // Check for overlap: current.Start <= last.End
            if (current.Start <= last.End)
            {
                // Merge by updating the end of the last interval
                result[result.Count - 1] = (last.Start, Math.Max(last.End, current.End));
            }
            else
            {
                // No overlap, add current interval
                result.Add(current);
            }
        }

        return result;
    }
}