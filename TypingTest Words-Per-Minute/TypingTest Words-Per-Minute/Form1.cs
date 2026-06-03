using System;
namespace TypingTest_Words_Per_Minute;

public partial class Form1 : Form
{
    int timer = 30;
    int selectedDuration = 30;
    bool testStarted = false;
    int lastTypedLength = 0;

    string text = "This is a test text that was made to see how fast can you type " +
        "there is alot of words that are longer than five character this " +
        "was designed and coded by a very professional trust and even " +
        "The spacing and formatting were carefully balanced for read " +
        "Typing longer sentences can improve both speed accuracy " +
        "This layout works and gets the job done";

    public Form1()
    {
        InitializeComponent();
    }

    private void Form1_Load(object sender, EventArgs e)
    {
        label3.Text = selectedDuration.ToString();
        richTextBox1.Text = text;
        richTextBox1.SelectAll();
        richTextBox1.SelectionColor = Color.FromArgb(90, 90, 90);
        richTextBox1.SelectionBackColor = Color.FromArgb(32, 32, 32);
        richTextBox1.DeselectAll();
        lastTypedLength = 0;
        textBox1.Focus();
    }

    private void PaintPrompt(string typed)
    {
        richTextBox1.SuspendLayout();

        int len = Math.Max(typed.Length, lastTypedLength) + 1;
        len = Math.Min(len, text.Length);

        for (int i = 0; i < len; i++)
        {
            richTextBox1.Select(i, 1);

            if (i < typed.Length)
            {
                richTextBox1.SelectionBackColor = Color.FromArgb(32, 32, 32);
                richTextBox1.SelectionColor = typed[i] == text[i]
                    ? Color.White
                    : Color.FromArgb(220, 80, 80);
            }
            else if (i == typed.Length)
            {
                richTextBox1.SelectionBackColor = Color.FromArgb(150, 150, 150);
                richTextBox1.SelectionColor = Color.White;
            }
            else
            {
                richTextBox1.SelectionBackColor = Color.FromArgb(32, 32, 32);
                richTextBox1.SelectionColor = Color.FromArgb(90, 90, 90);
            }
        }

        richTextBox1.DeselectAll();
        richTextBox1.ResumeLayout();
        lastTypedLength = typed.Length;
    }

    private void textBox1_TextChanged(object sender, EventArgs e)
    {
        if (!testStarted && textBox1.Text.Length > 0)
        {
            testStarted = true;
            timer1.Start();
        }

        string typed = textBox1.Text;
        PaintPrompt(typed);

        if (testStarted)
        {
            int correctChars = 0;
            for (int i = 0; i < Math.Min(typed.Length, text.Length); i++)
                if (typed[i] == text[i]) correctChars++;

            int elapsed = selectedDuration - timer;
            if (elapsed > 0)
            {
                int wpm = (int)((correctChars / 5.0) / (elapsed / 60.0));
                label4.Text = wpm.ToString();
            }
        }
    }

    private void timer1_Tick(object sender, EventArgs e)
    {
        timer--;
        label3.Text = timer.ToString();
        if (timer <= 0)
        {
            timer1.Stop();
            ShowResults();
        }
    }

    private void ShowResults()
    {
        string typed = textBox1.Text;
        int correctChars = 0;
        for (int i = 0; i < Math.Min(typed.Length, text.Length); i++)
            if (typed[i] == text[i]) correctChars++;

        int wpm = (int)((correctChars / 5.0) / (selectedDuration / 60.0));
        int accuracy = typed.Length > 0
            ? (int)(correctChars * 100.0 / typed.Length) : 0;

        Form2 results = new Form2(wpm, accuracy, selectedDuration);
        results.Show();
    }

    private void button1_Click(object sender, EventArgs e)
    {
        ResetTest();
    }

    private void button2_Click(object sender, EventArgs e)
    {
        selectedDuration = 10; timer = 10; ResetTest();
    }

    private void button4_Click(object sender, EventArgs e)
    {
        selectedDuration = 30; timer = 30; ResetTest();
    }

    private void button3_Click(object sender, EventArgs e)
    {
        selectedDuration = 60; timer = 60; ResetTest();
    }

    private void button5_Click(object sender, EventArgs e)
    {
        ResetTest();
    }

    private void ResetTest()
    {
        timer1.Stop();
        timer = selectedDuration;
        testStarted = false;
        lastTypedLength = 0;
        label3.Text = selectedDuration.ToString();
        label4.Text = "WPM";
        textBox1.Clear();
        richTextBox1.Text = text;
        richTextBox1.SelectAll();
        richTextBox1.SelectionColor = Color.FromArgb(90, 90, 90);
        richTextBox1.SelectionBackColor = Color.FromArgb(32, 32, 32);
        richTextBox1.DeselectAll();
        textBox1.Focus();
    }

    private void panel1_Paint(object sender, PaintEventArgs e) { }
    private void label4_Click(object sender, EventArgs e) { }
    private void label5_Click(object sender, EventArgs e) { }
}