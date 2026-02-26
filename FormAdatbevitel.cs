using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace csokolade
{
    public partial class FormAdatbevitel : Form
    {
        public Csokolade UjCsokolade { get; private set; }

        public FormAdatbevitel()
        {
            InitializeComponent();
        }

        private void FormAdatbevitel_Load(object sender, EventArgs e)
        {
            button1.Enabled = false;

            textBox1.TextChanged += TextBox1_TextChanged;
        }

        private void TextBox1_TextChanged(object sender, EventArgs e)
        {
            button1.Enabled = !string.IsNullOrWhiteSpace(textBox1.Text);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("A név mező nem lehet üres!", "Hiba", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            UjCsokolade = new Csokolade
            {
                Nev = textBox1.Text.Trim(),
                Iz = textBox2.Text.Trim(),
                Kategoria = comboBox1.Text,
                Tomeg = (int)numericUpDown1.Value,
                Ar = (double)numericUpDown2.Value,
                Alkoholos = checkBox1.Checked,
                Vegans = checkBox2.Checked
            };

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
