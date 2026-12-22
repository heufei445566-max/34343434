using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ArabiziConverter;

public sealed class MainForm : Form
{
    private readonly TextBox inputBox = new();
    private readonly TextBox outputBox = new();
    private readonly Label statusLabel = new();

    private static readonly Dictionary<char, string> Map = new()
    {
        ['ء'] = "2", ['أ'] = "a", ['إ'] = "e", ['آ'] = "aa",
        ['ؤ'] = "2", ['ئ'] = "2", ['ا'] = "a",
        ['ب'] = "b", ['ت'] = "t", ['ث'] = "th", ['ج'] = "j",
        ['ح'] = "7", ['خ'] = "5", ['د'] = "d", ['ذ'] = "dh",
        ['ر'] = "r", ['ز'] = "z", ['س'] = "s", ['ش'] = "sh",
        ['ص'] = "9", ['ض'] = "9'", ['ط'] = "6", ['ظ'] = "6'",
        ['ع'] = "3", ['غ'] = "3'", ['ف'] = "f", ['ق'] = "8",
        ['ك'] = "k", ['ل'] = "l", ['م'] = "m", ['ن'] = "n",
        ['ه'] = "h", ['ة'] = "a", ['و'] = "w", ['ى'] = "a",
        ['ي'] = "y", ['پ'] = "p", ['چ'] = "ch", ['ڤ'] = "v",
        ['گ'] = "g"
    };

    public MainForm()
    {
        Text = "Arabizi Dönüştürücü";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(650, 540);
        ClientSize = new Size(780, 620);
        BackColor = Color.FromArgb(16, 24, 39);
        ForeColor = Color.White;
        Font = new Font("Segoe UI", 10F);

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(26),
            ColumnCount = 1,
            RowCount = 8,
            BackColor = BackColor
        };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 45));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 45));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 46));
        Controls.Add(layout);

        layout.Controls.Add(new Label
        {
            Text = "ARABİZİ DÖNÜŞTÜRÜCÜ",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 21F, FontStyle.Bold),
            ForeColor = Color.White,
            TextAlign = ContentAlignment.MiddleLeft
        }, 0, 0);

        layout.Controls.Add(new Label
        {
            Text = "Arapça metninizi kolayca Franco-Arabic'e dönüştürün.",
            Dock = DockStyle.Fill,
            ForeColor = Color.FromArgb(170, 182, 202),
            TextAlign = ContentAlignment.MiddleLeft
        }, 0, 1);

        layout.Controls.Add(SectionLabel("ARAPÇA METİN"), 0, 2);

        ConfigureTextBox(inputBox, false);
        inputBox.RightToLeft = RightToLeft.Yes;
        inputBox.Text = "مرحبا، كيف حالك؟";
        layout.Controls.Add(inputBox, 0, 3);

        var actions = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            Padding = new Padding(0, 9, 0, 0),
            BackColor = BackColor
        };
        actions.Controls.Add(MakeButton("DÖNÜŞTÜR", Color.FromArgb(118, 87, 232), ConvertText));
        actions.Controls.Add(MakeButton("TEMİZLE", Color.FromArgb(41, 54, 75), ClearText));
        layout.Controls.Add(actions, 0, 4);

        layout.Controls.Add(SectionLabel("FRANCO-ARABIC SONUCU"), 0, 5);

        ConfigureTextBox(outputBox, true);
        outputBox.ForeColor = Color.FromArgb(143, 227, 192);
        outputBox.RightToLeft = RightToLeft.No;
        layout.Controls.Add(outputBox, 0, 6);

        var footer = new Panel { Dock = DockStyle.Fill, BackColor = BackColor };
        statusLabel.Text = "Hazır";
        statusLabel.AutoSize = true;
        statusLabel.ForeColor = Color.FromArgb(145, 160, 184);
        statusLabel.Location = new Point(0, 14);
        footer.Controls.Add(statusLabel);

        var copyButton = MakeButton("SONUCU KOPYALA", Color.FromArgb(41, 54, 75), CopyResult);
        copyButton.Dock = DockStyle.Right;
        copyButton.Height = 38;
        footer.Controls.Add(copyButton);
        layout.Controls.Add(footer, 0, 7);

        KeyPreview = true;
        KeyDown += (_, e) =>
        {
            if (e.Control && e.KeyCode == Keys.Enter)
            {
                ConvertText();
                e.SuppressKeyPress = true;
            }
        };
    }

    private static Label SectionLabel(string text) => new()
    {
        Text = text,
        Dock = DockStyle.Fill,
        ForeColor = Color.FromArgb(217, 225, 240),
        Font = new Font("Segoe UI", 9F, FontStyle.Bold),
        TextAlign = ContentAlignment.MiddleLeft
    };

    private static void ConfigureTextBox(TextBox box, bool readOnly)
    {
        box.Multiline = true;
        box.Dock = DockStyle.Fill;
        box.ScrollBars = ScrollBars.Vertical;
        box.AcceptsReturn = true;
        box.WordWrap = true;
        box.ReadOnly = readOnly;
        box.BorderStyle = BorderStyle.FixedSingle;
        box.BackColor = Color.FromArgb(27, 39, 57);
        box.ForeColor = Color.White;
        box.Font = new Font("Segoe UI", 13F);
    }

    private static Button MakeButton(string text, Color color, Action action)
    {
        var button = new Button
        {
            Text = text,
            AutoSize = true,
            Height = 40,
            FlatStyle = FlatStyle.Flat,
            BackColor = color,
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
            Padding = new Padding(12, 4, 12, 4),
            Cursor = Cursors.Hand,
            Margin = new Padding(0, 0, 10, 0)
        };
        button.FlatAppearance.BorderSize = 0;
        button.Click += (_, _) => action();
        return button;
    }

    private void ConvertText()
    {
        var source = inputBox.Text.Normalize(NormalizationForm.FormC);
        var result = new StringBuilder();

        foreach (char c in source)
        {
            if ((c >= '\u064B' && c <= '\u065F') || c == '\u0670' || c == '\u0640')
                continue;

            result.Append(Map.TryGetValue(c, out var replacement) ? replacement : c.ToString());
        }

        outputBox.Text = result.ToString();
        statusLabel.Text = "Dönüştürme tamamlandı";
    }

    private void ClearText()
    {
        inputBox.Clear();
        outputBox.Clear();
        statusLabel.Text = "Alanlar temizlendi";
        inputBox.Focus();
    }

    private void CopyResult()
    {
        if (string.IsNullOrEmpty(outputBox.Text))
        {
            statusLabel.Text = "Kopyalanacak sonuç yok";
            return;
        }

        Clipboard.SetText(outputBox.Text);
        statusLabel.Text = "Sonuç panoya kopyalandı";
    }
}
