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



        private void button2_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
            listBox2.Items.Clear();
            listBox3.Items.Clear();
            for (int i = 0; i < nome.Length; i++)
            {
                listBox1.Items.Add(nome[i]);
                listBox2.Items.Add(numero[i].ToString("D5"));
                listBox3.Items.Add(saldo[i]);

            }
        }
        private void btn_n1_Click(object sender, EventArgs e)
        {

            for (int i = 0; i < nome.Length; i++)
            {
                if (textBox1.Text == numero[i].ToString())
                {
                    MessageBox.Show("Il nome del conto: " + nome[i] + "\nIl saldo è: " + saldo[i]);
                    return;
                }
            }
            if (textBox1.Text == "")
            {
                MessageBox.Show("Inserire il numero del conto", "Attenzione", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                MessageBox.Show("Conto inesistente", "Attenzione", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btn_n2_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < nome.Length; i++)
            {
                if (textBox2.Text == nome[i].ToString())
                {
                    MessageBox.Show("Il numero del conto: " + numero[i] + "\nIl saldo è: " + saldo[i]);
                    return;
                }
            }
            if (textBox2.Text == "")
            {
                MessageBox.Show("Inserire un nome", "Attenzione", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                MessageBox.Show("Nome inesistente", "Attenzione", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btn_n3_Click(object sender, EventArgs e)
        {
            bool trovato = false;


            for (int i = 0; i < nome.Length; i++)
            {
                if (textBox3.Text == saldo[i].ToString() && saldo[i] < 0)
                {
                    MessageBox.Show("Il nome del conto in rosso: " + nome[i]);
                    return;
                }
            }
            if (textBox3.Text == "")
            {
                MessageBox.Show("Inserire un saldo", "Attenzione", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                MessageBox.Show("Saldo inesistente", "Attenzione", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }



        private void btn_n4_Click(object sender, EventArgs e)
        {
            int posMax = 0;

            for (int i = 1; i < saldo.Length; i++)
            {
                if (saldo[i] > saldo[posMax])
                {
                    posMax = i;
                }
            }

            MessageBox.Show("Il nome con il saldo massimo è: " + nome[posMax]);
        }


        private void btn_n5_Click(object sender, EventArgs e)
        {
            int somma = 0;

            for (int i = 0; i < saldo.Length; i++)
            {
                somma += saldo[i];
            }

            int media = somma / saldo.Length;

            MessageBox.Show("La media dei saldi è: " + media + "€");
        }

        private void btn_n6_Click(object sender, EventArgs e)
        {
            if (textBox6.Text == "")
            {
                MessageBox.Show("Inserire un saldo", "Attenzione", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }




            int limite = int.Parse(textBox6.Text);

            for (int i = 0; i < saldo.Length - 1; i++)
            {
                for (int j = 0; j < saldo.Length - 1; j++)
                {
                    if (saldo[j] > saldo[j + 1])
                    {
                        int temps = saldo[j];
                        saldo[j] = saldo[j + 1];
                        saldo[j + 1] = temps;

                        string tempn = nome[j];
                        nome[j] = nome[j + 1];
                        nome[j + 1] = tempn;

                        int tempnum = numero[j];
                        numero[j] = numero[j + 1];
                        numero[j + 1] = tempnum;
                    }
                }
            }

            string risultato = "";
            for (int i = 0; i < saldo.Length; i++)
            {
                if (saldo[i] > limite)
                {
                    risultato += nome[i] + " (" + saldo[i] + ")\n";
                }
            }

            MessageBox.Show(risultato);


        }
    
        
    }
    
    
    
    
}
