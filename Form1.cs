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
    public partial class Form1 : Form
    {
        private BindingList<Csokolade> list;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            list = new BindingList<Csokolade>(new Csokolade().ReadAll());

            listBox1.DataSource = list;
            
            FrissitStatisztikak();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            FormAdatbevitel formAdatbevitel = new FormAdatbevitel();
            
            if (formAdatbevitel.ShowDialog() == DialogResult.OK)
            {
                if (list == null)
                {
                    list = new BindingList<Csokolade>();
                    listBox1.DataSource = list;
                }

                list.Add(formAdatbevitel.UjCsokolade);
                
                FrissitStatisztikak();
            }
        }

        private void FrissitStatisztikak()
        {
            if (list != null && list.Count > 0)
            {
                int veganDb = list.Count(c => c.Vegans);
                labelVegan.Text = $"Vegán csokoládék: {veganDb} db";

                double maxAr = list.Max(c => c.Ar);
                labelLegdragabb.Text = $"Legdrágább: {maxAr} EUR";
            }
            else
            {
                labelVegan.Text = "Vegán csokoládék: 0 db";
                labelLegdragabb.Text = "Legdrágább: - EUR";
            }
        }
    }
}
