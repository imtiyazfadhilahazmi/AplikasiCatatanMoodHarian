namespace MoodTracker
{
    partial class Tanggal
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.Judul = new System.Windows.Forms.Label();
            this.AskDate = new System.Windows.Forms.Label();
            this.Enter = new System.Windows.Forms.Button();
            this.IsiYa = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // Judul
            // 
            this.Judul.AutoSize = true;
            this.Judul.Font = new System.Drawing.Font("Bell MT", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Judul.ForeColor = System.Drawing.Color.Black;
            this.Judul.Location = new System.Drawing.Point(129, 21);
            this.Judul.Name = "Judul";
            this.Judul.Size = new System.Drawing.Size(276, 46);
            this.Judul.TabIndex = 0;
            this.Judul.Text = "Mood Tracker";
            this.Judul.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // AskDate
            // 
            this.AskDate.AutoSize = true;
            this.AskDate.Font = new System.Drawing.Font("Lucida Handwriting", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AskDate.Location = new System.Drawing.Point(69, 225);
            this.AskDate.Name = "AskDate";
            this.AskDate.Size = new System.Drawing.Size(393, 36);
            this.AskDate.TabIndex = 1;
            this.AskDate.Text = "What\'s the date today?";
            // 
            // Enter
            // 
            this.Enter.Font = new System.Drawing.Font("Bell MT", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Enter.Location = new System.Drawing.Point(208, 357);
            this.Enter.Name = "Enter";
            this.Enter.Size = new System.Drawing.Size(107, 41);
            this.Enter.TabIndex = 4;
            this.Enter.Text = "OKAY";
            this.Enter.UseVisualStyleBackColor = true;
            this.Enter.Click += new System.EventHandler(this.Enter_Click);
            // 
            // IsiYa
            // 
            this.IsiYa.Location = new System.Drawing.Point(137, 288);
            this.IsiYa.Multiline = true;
            this.IsiYa.Name = "IsiYa";
            this.IsiYa.Size = new System.Drawing.Size(244, 38);
            this.IsiYa.TabIndex = 3;
            this.IsiYa.Text = "      ";
            // 
            // Tanggal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DarkSeaGreen;
            this.ClientSize = new System.Drawing.Size(528, 644);
            this.Controls.Add(this.IsiYa);
            this.Controls.Add(this.Enter);
            this.Controls.Add(this.AskDate);
            this.Controls.Add(this.Judul);
            this.Name = "Tanggal";
            this.Text = "Tanggal";
            this.Load += new System.EventHandler(this.Tanggal_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label Judul;
        private System.Windows.Forms.Label AskDate;
        private System.Windows.Forms.Button Enter;
        private System.Windows.Forms.TextBox IsiYa;
    }
}

