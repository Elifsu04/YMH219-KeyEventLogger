using System.Text;

namespace KeyEventLogger;

/// <summary>
/// Kayıt mantığı: kayıt durumu, kayıt listesi, istatistik ve dosyaya yazma.
/// Arayüzden bağımsızdır; form yalnızca olayları (event) dinler.
/// </summary>
public class KeyLogger
{
    private readonly List<KeyLogEntry> _entries = new();

    /// <summary>Kayıt açık mı? Kapalıyken gelen tuşlar kaydedilmez.</summary>
    public bool IsRecording { get; private set; }

    /// <summary>true ise KeyUp olayları da kaydedilir.</summary>
    public bool LogKeyUp { get; set; }

    public IReadOnlyList<KeyLogEntry> Entries => _entries;

    /// <summary>Kayıt durumu (Başlat/Durdur) değişince tetiklenir.</summary>
    public event EventHandler? RecordingChanged;

    /// <summary>Yeni bir kayıt eklenince tetiklenir.</summary>
    public event EventHandler<KeyLogEntry>? EntryAdded;

    public void Start()
    {
        if (IsRecording) return;
        IsRecording = true;
        RecordingChanged?.Invoke(this, EventArgs.Empty);
    }

    public void Stop()
    {
        if (!IsRecording) return;
        IsRecording = false;
        RecordingChanged?.Invoke(this, EventArgs.Empty);
    }

    public void Clear() => _entries.Clear();

    /// <summary>Bir tuş olayını kaydeder. Kayıt kapalıysa veya filtreye takılırsa null döner.</summary>
    public KeyLogEntry? Record(string eventType, Keys keyCode, Keys modifiers)
    {
        if (!IsRecording) return null;
        if (eventType == "KeyUp" && !LogKeyUp) return null;

        var entry = new KeyLogEntry(DateTime.Now, eventType, keyCode.ToString(), FormatModifiers(modifiers));
        _entries.Add(entry);
        EntryAdded?.Invoke(this, entry);
        return entry;
    }

    private static string FormatModifiers(Keys modifiers)
    {
        var parts = new List<string>();
        if (modifiers.HasFlag(Keys.Control)) parts.Add("Ctrl");
        if (modifiers.HasFlag(Keys.Shift)) parts.Add("Shift");
        if (modifiers.HasFlag(Keys.Alt)) parts.Add("Alt");
        return string.Join("+", parts);
    }

    // ---- İstatistikler (isteğe bağlı geliştirme) ----

    /// <summary>Toplam tuş basışı (yalnızca KeyDown kayıtları sayılır).</summary>
    public int TotalKeyDownCount => _entries.Count(e => e.EventType == "KeyDown");

    /// <summary>En sık basılan tuşlar.</summary>
    public List<(string Key, int Count)> GetTopKeys(int count)
    {
        return _entries
            .Where(e => e.EventType == "KeyDown")
            .GroupBy(e => e.KeyName)
            .Select(g => (Key: g.Key, Count: g.Count()))
            .OrderByDescending(t => t.Count)
            .ThenBy(t => t.Key)
            .Take(count)
            .ToList();
    }

    // ---- Dosya işlemleri ----

    /// <summary>Kayıtları .txt dosyasına yazar. IOException/UnauthorizedAccessException çağırana gider.</summary>
    public void SaveToFile(string path)
    {
        using var writer = new StreamWriter(path, false, Encoding.UTF8);
        writer.WriteLine("Key Event Logger - Eğitsel kayıt (yalnızca uygulama penceresi aktifken)");
        writer.WriteLine($"Oluşturulma zamanı: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
        writer.WriteLine($"Toplam kayıt: {_entries.Count}");
        writer.WriteLine(new string('-', 60));

        foreach (var entry in _entries)
            writer.WriteLine(entry.ToString());
    }
}
