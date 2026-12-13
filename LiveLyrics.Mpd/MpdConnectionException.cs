namespace LiveLyrics.Mpd;

public sealed class MpdConnectionException(string message, Exception innerException) : Exception(message, innerException);
