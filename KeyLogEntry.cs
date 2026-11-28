namespace KeyEventLogger;

/// <summary>Tek bir tuş olayının kaydı: zaman, olay türü, tuş adı ve basılı değiştirici tuşlar.</summary>
public record KeyLogEntry(DateTime Timestamp, string EventType, string KeyName, string Modifiers)
{
    /// <summary>ListBox'ta ve .txt dosyasında görünen satır biçimi.</summary>
    public override string ToString()
    {
        string mods = string.IsNullOrEmpty(Modifiers) ? "" : $"  [{Modifiers}]";
        return $"{Timestamp:yyyy-MM-dd HH:mm:ss.fff}  {EventType,-7}  {KeyName}{mods}";
    }
}
