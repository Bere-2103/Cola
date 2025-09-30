using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cola
{
    public partial class MainForm : Form
    {
        private Cola<string> cola;

        public MainForm()
        {
            InitializeComponent();
            cola = new Cola<string>(10); // Cola con capacidad de 10 elementos
        }
        

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnEncolar_Click(object sender, EventArgs e)
        {
            string valor = txtElemento.Text;
            if (cola.Encolar(valor))
            {
                MessageBox.Show("Elemento encolado");
                ActualizarLista();
            }
            else
            {
                MessageBox.Show("La cola está llena");
            }
        }

        private void btnDesencolar_Click(object sender, EventArgs e)
        {
            try
            {
                string eliminado = cola.Desencolar();
                MessageBox.Show($"Elemento desencolado: {eliminado}");
                ActualizarLista();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnPeek_Click(object sender, EventArgs e)
        {
            try
            {
                string primero = cola.Peek();
                MessageBox.Show($"Primer elemento: {primero}");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnVerificar_Click(object sender, EventArgs e)
        {
            MessageBox.Show(cola.EstaVacia() ? "La cola está vacía" : "La cola tiene elementos");
        }

        private void ActualizarLista()
        {
            lstCola.Items.Clear();
            foreach (var item in cola.Listar())
            {
                lstCola.Items.Add(item);
            }
        }
    }
}
