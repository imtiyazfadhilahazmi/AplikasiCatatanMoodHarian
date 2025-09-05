using System;
using System.Windows.Forms;

namespace MoodTracker
{
    public partial class Form6 : Form
    {
        public Form6()
        {
            InitializeComponent();
        }

        private void Form6_Load(object sender, EventArgs e)
        {
            // Bisa tambahin logic kalau mau otomatis fokus
        }

        private void radioButtonHappy1_CheckedChanged(object sender, EventArgs e)
        {
            // Ini contoh aja, misalnya kalau klik salah satu RadioButton
            RadioButton rb = sender as RadioButton;
            if (rb != null && rb.Checked)
            {
                Console.WriteLine("Kamu pilih: " + rb.Text);
            }
        }
    }
}
