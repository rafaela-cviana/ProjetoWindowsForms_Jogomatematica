using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp14
{
    public partial class Form1 : Form
    {
        Random random = new Random();
        int num1;
        int num2;
        int resCerto;
        int operadorRandom;
        int contCertas = 0;
        int contErradas = 0;

        public Form1()
        {
            InitializeComponent();
            comboBox1.SelectedIndex = 0;

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            nivel();
        }
        void nivel()
        {
            lblAviso.Text = "";

            if (comboBox1.Text == "Fácil (1 a 9)")
            {
                num1 = random.Next(1, 10);
                num2 = random.Next(1, 10);
            }
            else
            {
                num1 = random.Next(10, 100);
                num2 = random.Next(10, 100);
            }

            operadorRandom = random.Next(0, 4);

            if (operadorRandom == 0)
            {
                lblOperador.Text = "+";
                resCerto = num1 + num2;
            }
            else if (operadorRandom == 1)
            {
                lblOperador.Text = "-";
                resCerto = num1 - num2;
            }
            else if (operadorRandom == 2)
            {
                lblOperador.Text = "x";
                resCerto = num1 * num2;
            }
            else
            {
                if (comboBox1.Text == "Fácil (1 a 9)")
                {
                    num1 = random.Next(1, 5) * 2;
                    num2 = random.Next(1, 5) * 2;
                }
                else
                {
                    num1 = random.Next(5, 50) * 2;
                    num2 = random.Next(1, 6) * 2;
                }

                if (num1 < num2)
                {
                    int par = num1;
                    num1 = num2;
                    num2 = par;
                }

                lblOperador.Text = "÷";
                resCerto = num1 / num2;
                num1 = num2 * resCerto;
            }

            lblNum1.Text = num1.ToString();
            lblNum2.Text = num2.ToString();

            txtResp.Clear();
        }

        private void Calcular_Click(object sender, EventArgs e)
        {
            bool valido;

            for (int i = 0; i < txtResp.Text.Length; i++)
            {
                if (txtResp.Text[i] >= '0' && txtResp.Text[i] <= '9')
                { valido = true; }
                else { valido = false; }

                if (valido == false)
                {
                    lblAviso.Text = "Escreva um número\nantes de calcular!";
                    lblAviso.ForeColor = Color.Orange;
                    return;
                }

                else
                {
                    int resCrianca = Convert.ToInt16(txtResp.Text);

                    if (resCrianca == resCerto)
                    {
                        lstHistorico.Items.Add(num1 + " " + lblOperador.Text + " " + num2 + " = " + resCrianca + " (Certo)");
                        lblAviso.Text = "Você acertou! \n Vamos para a próxima conta!";
                        lblAviso.ForeColor = Color.DarkGreen;
                        contCertas++;
                    }
                    else
                    {
                        lblAviso.Text = "Ops! a resposta certa é  " + resCerto + " \n Vamos tentar novamente!";
                        lstHistorico.Items.Add(num1 + " " + lblOperador.Text + " " + num2 + " = " + resCrianca + " (Errado)");
                        lblAviso.ForeColor = Color.Red;
                        contErradas++;
                    }
                }
            }
        }
            
        private void buttonReturn_Click(object sender, EventArgs e)
        {
            txtResp.Clear();
            lblAviso.Text = "";

        }

        private void buttonProx_Click(object sender, EventArgs e)
        {
            nivel();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Certas: " + contCertas + "\nErradas: " + contErradas);
        }
    }
}
