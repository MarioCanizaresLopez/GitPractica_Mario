using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Entornos_de_DesarolloForm
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            // Crear una instancia del segundo formulario
            Form2 segundoFormulario = new Form2();

            // Abrir el formulario
            segundoFormulario.Show(); // Para abrir de manera no modal (puedes seguir usando Form1)
                                      // o
                                      // segundoFormulario.ShowDialog(); // Para abrir de manera modal (Form1 queda bloqueado hasta cerrar Form2)
        }
    }
}
