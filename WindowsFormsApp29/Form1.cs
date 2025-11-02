using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp29
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {

            int para, s200 = 0, s100 = 0, s50 = 0, s20 = 0, s10 = 0;
            para = Convert.ToInt32(textBox1.Text);
           listBox1.Items.Clear();
            textBox1.Text = "";
            if ((para % 10) > 0)
            {
                MessageBox.Show("Lütfen 10 un katı kadar bir tutaar giriniz.");
            }
            else
            {


                while (para != 0)
                {
                    if (para >= 200)
                    {
                        s200++;
                        para = para - 200;

                    }
                    else if (para >= 100)
                    {
                        s100++;
                        para = para - 100;

                    }
                    else if (para >= 50)
                    {
                        s50++;
                        para = para - 50;

                    }
                    else if (para >= 20)
                    {
                        s20++;
                        para = para - 20;


                    }
                    else if (para >= 10)
                    {
                        s10++;
                        para = para - 10;

                    }

                }
                if (s200 > 0)
                {
                    listBox1.Items.Add(s200 + " adet 200tl");
                }
                if (s100 > 0)
                {
                    listBox1.Items.Add(s100 + " adet 100tl");
                }
                if (s50 > 0)
                {
                    listBox1.Items.Add(s50 + " adet 50tl");
                }
                if (s20 > 0)
                {
                    listBox1.Items.Add(s20 + " adet 20tl");
                }
                if (s10 > 0)
                {
                    listBox1.Items.Add(s10 + " adet 10 tl");
                }
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)

        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
