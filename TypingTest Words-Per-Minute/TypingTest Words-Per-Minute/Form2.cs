using System;
namespace TypingTest_Words_Per_Minute;

public partial class Form2 : Form
{
    public Form2(int wpm, int accuracy, int duration)
    {
        InitializeComponent();

        this.Text = "Results";
        this.Size = new Size(400, 300);
        this.BackColor = Color.FromArgb(64, 64, 64);
        this.StartPosition = FormStartPosition.CenterScreen;

        var lblWpm = new Label
        {
            Text = $"WPM: {wpm}",
            Font = new Font("Segoe UI", 24f, FontStyle.Bold),
            ForeColor = Color.White,
            AutoSize = true,
            Location = new Point(130, 50)
        };

        var lblAcc = new Label
        {
            Text = $"   Accuracy: {accuracy}%",
            Font = new Font("Segoe UI", 14f),
            ForeColor = Color.LightGray,
            AutoSize = true,
            Location = new Point(110, 110)
        };

        var lblDur = new Label
        {
            Text = $"  Duration: {duration}s",
            Font = new Font("Segoe UI", 12f),
            ForeColor = Color.LightGray,
            AutoSize = true,
            Location = new Point(130, 150)
        };

        var btnClose = new Button
        {
            Text = "Close",
            Size = new Size(120, 40),
            Location = new Point(130, 210),
            BackColor = Color.FromArgb(50, 50, 50),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat
        };
        btnClose.FlatAppearance.BorderSize = 0;
        btnClose.Click += (s, e) => this.Close();

        this.Controls.AddRange(new Control[] { lblWpm, lblAcc, lblDur, btnClose });
    }

    private void Form2_Load(object sender, EventArgs e)
    {

    }

    private void label3_Click(object sender, EventArgs e)
    {

    }

    private void label2_Click(object sender, EventArgs e)
    {

    }
}