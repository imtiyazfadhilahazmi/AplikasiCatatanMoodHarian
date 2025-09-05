using System;
using System.Drawing.Text;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace MoodTracker
{
    public partial class Tanggal : Form
    {
        public Tanggal()
        {
            InitializeComponent();
        }

        // Event button klik
        private void Enter_Click(object sender, EventArgs e)
        {
            string tanggal = IsiYa.Text; // ambil isi textbox

            if (string.IsNullOrWhiteSpace(tanggal))
            {
                MessageBox.Show("Tanggal tidak boleh kosong!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                // buka form kedua, sambil kirim tanggal
                Hari halamanMood = new Hari(tanggal);
                halamanMood.Show();

                // tutup form pertama biar langsung pindah
                this.Hide();
            }
        }

        private void Tanggal_Load(object sender, EventArgs e)
        {
            
        }
    }
}
