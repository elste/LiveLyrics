namespace LiveLyrics.Mpd;

public sealed class MpdCommandException : Exception
{
    public string Command { get; }

    public MpdCommandException(string command, string message) : base(message)
    {
        Command = command;
    }
}
