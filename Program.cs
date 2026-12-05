try
{
    Console.WriteLine("Start");
    var totalMs = 0d;
    var totalMem = 0L;
    var aocType = typeof(Aoc2026);

    // warmup
    var dayTemplateMethod = aocType.GetMethods(BindingFlags.Static | BindingFlags.Public)
        .First(m => m.Name == "DayTemplate");
    dayTemplateMethod.Invoke(null, null);

    // time overhead
    var startOverhead = Stopwatch.GetTimestamp();
    dayTemplateMethod.Invoke(null, null);
    var endOverhead = Stopwatch.GetTimestamp();
    var overheadMs = (endOverhead - startOverhead) * 1000.0 / Stopwatch.Frequency;
    
    aocType.GetMethods(BindingFlags.Static | BindingFlags.Public)
        .Where(m => m.Name.StartsWith("Day"))
        .Where(m => m.Name != "DayTemplate")
        .OrderByDescending(m => m.Name.Length)
        .ThenByDescending(m => m.Name)
        .ToList()
        .ForEach(m => 
        {
            Console.Write($"{m.Name,5}");
            var memBefore = GC.GetTotalAllocatedBytes();
            var start = Stopwatch.GetTimestamp();

            m.Invoke(null, null);

            var elapsedTicks = Stopwatch.GetTimestamp() - start;
            var elapsedMs = elapsedTicks * 1000.0 / Stopwatch.Frequency;
            elapsedMs -= overheadMs;
            var memAfter = GC.GetTotalAllocatedBytes();

            var mem = memAfter - memBefore;
            Console.WriteLine($" {elapsedMs,5:#,0.0} ms {mem/1024.0/1024,5:#,0.0} MB");
            totalMs += elapsedMs;
            totalMem += mem;
        });
    
    Console.WriteLine($"Total {totalMs,5:#,0.0} ms {totalMem/1024.0/1024,5:#,0.0} MB");
    Console.WriteLine("Done!");
}
catch (Exception e)
{
    while (e.InnerException is not null)
    {
        e = e.InnerException;
    }

    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine(e.Message);
    Console.ResetColor();
    if (e is not FluentAssertions.Execution.AssertionFailedException)
    {
        Console.WriteLine(e.StackTrace);
    }
}