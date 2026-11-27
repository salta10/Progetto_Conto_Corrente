using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TreeView;

namespace Progetto_conto_corrente
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

        }
        string[] nome = {"Rossi Mario",
                             "Bianchi Luigi",
                             "Belli Giulia",
                             "Dotti Fabio",
                             "Merli Gianna",
                             "Zeri Giulio",
                             "Botti Maria"
            };
        int[] numero = {11264,
                            99780,
                            00342,
                            03419,
                            34562,
                            09887,
                            02341
            };
        int[] saldo = {11534,
                           -2345,
                           3451,
                           127,
                           45673,
                           -13,
                           3452
            };

         

private void btn_n1_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
            listBox2.Items.Clear();
            listBox3.Items.Clear();
            for (int i = 0; i < nome.Length; i++)
            {
                listBox1.Items.Add(nome[i]);
                listBox2.Items.Add(numero[i].ToString("D5"));
                listBox3.Items.Add(saldo[i]);
                if (textBox1.Text == numero[i].ToString())
                {
                    MessageBox.Show("Il nome del conto:" + nome[i] + " Il saldo è:" + saldo[i]);
                }
            }
            
            
            


        }

      
    }
}
