namespace KeyEventLogger;

/// <summary>
/// Ana pencere. Tuş olaylarını yalnızca bu form aktifken (KeyPreview ile) yakalar.
/// Global hook, arka plan çalışması veya ağ gönderimi yoktur.
/// </summary>
public class MainForm : Form
{
    private readonly KeyLogger _logger = new();
    private readonly HashSet<Keys> _pressed = new(); // basılı tutulan tuşun otomatik tekrarını yok saymak için

    private readonly Button _btnStart = new() { Text = "Başlat", Size = new Size(100, 32), TabStop = false };
    private readonly Button _btnStop = new() { Text = "Durdur", Size = new Size(100, 32), TabStop = false };
    private readonly Button _btnClear = new() { Text = "Temizle", Size = new Size(100, 32), TabStop = false };
    private readonly Button _btnSave = new() { Text = "Kaydet (.txt)", Size = new Size(110, 32), TabStop = false };
    private readonly CheckBox _chkKeyUp = new() { Text = "KeyUp olaylarını da kaydet", AutoSize = true, TabStop = false, Margin = new Padding(12, 8, 0, 0) };
    private readonly Label _lblStatus = new();
    private readonly TextBox _txtTest = new() { Multiline = true, Dock = DockStyle.Fill, Font = new Font("Segoe UI", 11) };
    private readonly ListBox _lstLog = new() { Dock = DockStyle.Fill, Font = new Font("Consolas", 10), HorizontalScrollbar = true, TabStop = false };
    private readonly Label _lblStats = new() { Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft };

    public MainForm()
    {
        Text = "YMH219 - Key Event Logger";
        ClientSize = new Size(700, 600);
        MinimumSize = new Size(560, 500);
        StartPosition = FormStartPosition.CenterScreen;
        KeyPreview = true; // alt kontroller odakta olsa bile tuş olaylarını önce form görür

        BuildLayout();
        WireEvents();
        UpdateRecordingUi();
        UpdateStats();
    }

    // ---------- Arayüz ----------

    private void BuildLayout()
    {
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 5,
            Padding = new Padding(10)
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));   // butonlar
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));   // durum göstergesi
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 110));  // test alanı
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));   // kayıt listesi
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));   // istatistik

        var buttons = new FlowLayoutPanel { Dock = DockStyle.Fill };
        buttons.Controls.AddRange(new Control[] { _btnStart, _btnStop, _btnClear, _btnSave, _chkKeyUp });

        _lblStatus.Dock = DockStyle.Fill;
        _lblStatus.TextAlign = ContentAlignment.MiddleCenter;
        _lblStatus.Font = new Font("Segoe UI", 14, FontStyle.Bold);
        _lblStatus.ForeColor = Color.White;

        var testBox = new GroupBox { Text = "Test alanı - tuşlara burada basın (yalnızca bu pencere aktifken kaydedilir)", Dock = DockStyle.Fill };
        testBox.Controls.Add(_txtTest);

        var logBox = new GroupBox { Text = "Tuş kayıtları", Dock = DockStyle.Fill };
        logBox.Controls.Add(_lstLog);

        layout.Controls.Add(buttons, 0, 0);
        layout.Controls.Add(_lblStatus, 0, 1);
        layout.Controls.Add(testBox, 0, 2);
        layout.Controls.Add(logBox, 0, 3);
        layout.Controls.Add(_lblStats, 0, 4);

        Controls.Add(layout);
    }

    private void WireEvents()
    {
        _btnStart.Click += (_, _) => { _logger.Start(); _txtTest.Focus(); };
        _btnStop.Click += (_, _) => { _logger.Stop(); _txtTest.Focus(); };
        _btnClear.Click += BtnClear_Click;
        _btnSave.Click += BtnSave_Click;
        _chkKeyUp.CheckedChanged += (_, _) => _logger.LogKeyUp = _chkKeyUp.Checked;

        _logger.RecordingChanged += (_, _) => UpdateRecordingUi();
        _logger.EntryAdded += Logger_EntryAdded;
    }

    private void UpdateRecordingUi()
    {
        bool rec = _logger.IsRecording;
        _lblStatus.Text = rec ? "● KAYIT AÇIK" : "● KAYIT KAPALI";
        _lblStatus.BackColor = rec ? Color.SeaGreen : Color.Firebrick;
        _btnStart.Enabled = !rec;
        _btnStop.Enabled = rec;
        Text = rec ? "YMH219 - Key Event Logger [KAYIT AÇIK]" : "YMH219 - Key Event Logger [KAYIT KAPALI]";
    }

    private void UpdateStats()
    {
        var top = _logger.GetTopKeys(5);
        string topText = top.Count == 0
            ? "-"
            : string.Join(", ", top.Select(t => $"{t.Key} ({t.Count})"));

        _lblStats.Text =
            $"Toplam tuş basışı: {_logger.TotalKeyDownCount}   |   Toplam kayıt: {_logger.Entries.Count}\n" +
            $"En sık kullanılan tuşlar: {topText}";
    }

    // ---------- Olaylar ----------

    private void Logger_EntryAdded(object? sender, KeyLogEntry entry)
    {
        _lstLog.Items.Add(entry);
        _lstLog.TopIndex = _lstLog.Items.Count - 1; // en yeni kayda kaydır
        UpdateStats();
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);

        // Tuş basılı tutulunca KeyDown tekrar tekrar gelir; ilkini kaydet, tekrarları atla.
        if (!_pressed.Add(e.KeyCode)) return;

        _logger.Record("KeyDown", e.KeyCode, e.Modifiers);
    }

    protected override void OnKeyUp(KeyEventArgs e)
    {
        base.OnKeyUp(e);
        _pressed.Remove(e.KeyCode);
        _logger.Record("KeyUp", e.KeyCode, e.Modifiers);
    }

    protected override void OnDeactivate(EventArgs e)
    {
        base.OnDeactivate(e);
        _pressed.Clear(); // pencere odağı kaybedince KeyUp gelmeyebilir; durumu sıfırla
    }

    private void BtnClear_Click(object? sender, EventArgs e)
    {
        _logger.Clear();
        _lstLog.Items.Clear();
        _txtTest.Clear();
        UpdateStats();
        _txtTest.Focus();
    }

    private void BtnSave_Click(object? sender, EventArgs e)
    {
        if (_logger.Entries.Count == 0)
        {
            MessageBox.Show("Kaydedilecek bir kayıt yok. Önce 'Başlat' deyip test alanına yazın.",
                "Kayıt yok", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var dialog = new SaveFileDialog
        {
            Title = "Kayıtları kaydet",
            Filter = "Metin dosyası (*.txt)|*.txt",
            FileName = $"keylog_{DateTime.Now:yyyyMMdd_HHmmss}.txt"
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;

        try
        {
            _logger.SaveToFile(dialog.FileName);
            MessageBox.Show($"{_logger.Entries.Count} kayıt kaydedildi:\n{dialog.FileName}",
                "Kaydedildi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show($"Dosya kaydedilemedi:\n{ex.Message}",
                "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
