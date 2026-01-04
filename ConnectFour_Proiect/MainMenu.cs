using System;
using System.Drawing;
using System.Windows.Forms;

namespace SimpleCheckers
{
    public class MainMenu : Form
    {
        private ComboBox cmbSize;
        private ComboBox cmbDifficulty;
        private Button btnStart;

        public MainMenu()
        {
            this.Text = "Meniu Connect Four";
            this.Size = new Size(350, 300);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            Label lblSize = new Label() { Text = "Dimensiune Joc:", Location = new Point(30, 30), AutoSize = true };
            cmbSize = new ComboBox() { Location = new Point(30, 55), Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbSize.Items.Add("5 x 6 (Mic)");
            cmbSize.Items.Add("6 x 7 (Standard)");
            cmbSize.Items.Add("8 x 9 (Mare)");
            cmbSize.SelectedIndex = 1;

            Label lblDiff = new Label() { Text = "Dificultate (Adancime Minimax):", Location = new Point(30, 100), AutoSize = true };
            cmbDifficulty = new ComboBox() { Location = new Point(30, 125), Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbDifficulty.Items.Add("Ușor (Depth 2)");
            cmbDifficulty.Items.Add("Mediu (Depth 4)");
            cmbDifficulty.Items.Add("Greu (Depth 6)");
            cmbDifficulty.SelectedIndex = 1;

            btnStart = new Button() { Text = "Start Joc", Location = new Point(80, 180), Width = 150, Height = 40 };
            btnStart.Click += BtnStart_Click;

            this.Controls.Add(lblSize);
            this.Controls.Add(cmbSize);
            this.Controls.Add(lblDiff);
            this.Controls.Add(cmbDifficulty);
            this.Controls.Add(btnStart);
        }

        private void BtnStart_Click(object sender, EventArgs e)
        {
            int rows = 6, cols = 7;

            switch (cmbSize.SelectedIndex)
            {
                case 0: rows = 5; cols = 6; break;
                case 1: rows = 6; cols = 7; break;
                case 2: rows = 8; cols = 9; break;
            }

            int depth = 4;
            switch (cmbDifficulty.SelectedIndex)
            {
                case 0: depth = 2; break;
                case 1: depth = 4; break;
                case 2: depth = 6; break;
            }

            this.Hide();

            MainForm gameForm = new MainForm(rows, cols, depth);
            gameForm.FormClosed += (s, args) => this.Hide();
            gameForm.ShowDialog();

            this.Show();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ClientSize = new System.Drawing.Size(284, 261);
            this.Name = "MenuForm";
            this.Load += new System.EventHandler(this.MenuForm_Load);
            this.ResumeLayout(false);

        }

        private void MenuForm_Load(object sender, EventArgs e)
        {

        }
    }
}