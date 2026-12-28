static class LogLine
{
    public static string Message(string logLine)
    {
        logLine = logLine.Split(':')[1];
        return logLine.Trim();
    }

    public static string LogLevel(string logLine)
    {
        logLine = logLine.TrimStart('[');
        logLine = logLine.Split(']')[0];
        return logLine.ToLower();
    }

    public static string Reformat(string logLine)
    {
        string part1 = Message(logLine);
        string part2 = LogLevel(logLine);
        
        return $"{part1} ({part2})";
    }
}
