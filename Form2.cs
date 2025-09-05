using System;
using System.Windows.Forms;

namespace MoodTracker
{
    public partial class Hari : Form
    {
        private string tanggaldariTanggal;

        // Constructor default (buat designer biar nggak error)
        public Hari()
        {
            InitializeComponent();
        }

        // Constructor baru (buat nerima tanggal dari Tanggal)
        public Hari(string tanggal)
        {
            InitializeComponent();
            tanggaldariTanggal = tanggal;
        }

        private void Hari_Load(object sender, EventArgs e)
        {

        }

        private void Enter2_Click(object sender, EventArgs e)
        {
            // Cek minimal satu hari dicentang
            if (!checkBoxSunday.Checked && !checkBoxMonday.Checked && !checkBoxTuesday.Checked &&
                !checkBoxWednesday.Checked && !checkBoxThrusday.Checked && !checkBoxFriday.Checked && !checkBoxSaturday.Checked)
            {
                MessageBox.Show("Pilih salah satu hari dulu!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                Form6 halamanEmosi = new Form6();
                halamanEmosi.Show();
                this.Hide();
            }
        }
    }
}
