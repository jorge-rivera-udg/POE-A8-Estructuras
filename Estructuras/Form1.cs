using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Estructuras
{
    public partial class Form1 : Form
    {

        private Tarea tarea;
        private Stack<Tarea> pila;
        private Queue<Tarea> fila;
        private LinkedList<Tarea> lista;

        private Tarea cimaPila;
        private Tarea frenteFila;
        private Tarea frenteLista;
        private Tarea ultimoLista;

        public Form1()
        {
            InitializeComponent();
            pila = new Stack<Tarea>();
            fila = new Queue<Tarea>();
            lista = new LinkedList<Tarea>();
        }

        private int textoANumero(string texto)
        {
            int numero;
            if (int.TryParse(texto, out numero))
            {
                return numero;
            }
            return 0;
        }

        private Boolean validarNumero(string texto)
        {
            int numero;
            if (int.TryParse(texto, out numero))
            {
                return true;
            }
            else
            {
                MessageBox.Show("Por favor, ingrese un número válido.");
                return false;
            }
        }

        private void limpiarCampos()
        {
            txtTitulo.Clear();
            txtNumero.Clear();
            txtPonderacion.Clear();
        }

        private Boolean validarCampos()
        {
            if (string.IsNullOrWhiteSpace(txtTitulo.Text) || 
                string.IsNullOrWhiteSpace(txtNumero.Text) || 
                string.IsNullOrWhiteSpace(txtPonderacion.Text))
            {
                MessageBox.Show("Por favor, complete todos los campos.");
                return false;
            }
            if(!validarNumero(txtNumero.Text) || !validarNumero(txtPonderacion.Text))
            {
                return false;
            }
            return true;
        }

        private void btnCrearTarea_Click(object sender, EventArgs e)
        {
            if (validarCampos())
            {
                string titulo = txtTitulo.Text;
                int numero = textoANumero(txtNumero.Text);
                int ponderacion = textoANumero(txtPonderacion.Text);
                tarea = new Tarea(numero, titulo, ponderacion);
                MessageBox.Show($"Tarea creada: {tarea}");
                limpiarCampos();
                return;
            }

            MessageBox.Show("Error creando tarea");
            
        }

        private void btnEnqueue_Click(object sender, EventArgs e)
        {
            fila.Enqueue(tarea);
            actualizaFuenteFila();

            //lbFila.Text += tarea.ToString() + "\n";
        }

        private void btnDequeue_Click(object sender, EventArgs e)
        {
            if(tieneDatos("fila")) 
            {
                fila.Dequeue();
                actualizaFuenteFila();
                return;
            }
        }

        private void actualizaFuenteFila()
        {
            lbFila.Items.Clear();
            foreach ( Tarea item in fila )
            {
                lbFila.Items.Add(item);
            }
        }

        private void btnFilaPeek_Click(object sender, EventArgs e)
        {
            if (tieneDatos("fila"))
                MessageBox.Show($"Frente de la fila: {fila.Peek().ToString()}");
        }

        private void btnFilaClear_Click(object sender, EventArgs e)
        {
            fila.Clear();
            actualizaFuenteFila();
        }

        private Boolean tieneDatos(string estructura)
        {
            Boolean res = false;
            switch(estructura)
            {
                case "fila":
                    res = (fila.Count > 0);
                    break;
                case "pila":
                    res = pila.Count > 0;
                    break;
                case "lista":
                    res = lista.Count > 0;
                    break;
                default:
                    MessageBox.Show("Estructura no valida");
                    return false;
            }
            if (!res)
                MessageBox.Show("La estructura esta vacia");

            return res;
        }

        private void actualizaFuentePila()
        {
            lbPila.Items.Clear();
            foreach (Tarea item in pila)
            {
                lbPila.Items.Add(item);
            }
        }

        private void btnPush_Click(object sender, EventArgs e)
        {
            pila.Push(tarea);
            actualizaFuentePila();
        }

        private void btnPop_Click(object sender, EventArgs e)
        {
            if(tieneDatos("pila")){
                pila.Pop();
                actualizaFuentePila();
            }
        }

        private void btnPilaPeek_Click(object sender, EventArgs e)
        {
            if(tieneDatos("pila"))
                MessageBox.Show($"Cima de la pila: {pila.Peek().ToString()}");
        }

        private void btnPilaClear_Click(object sender, EventArgs e)
        {
            pila.Clear();
            actualizaFuentePila();
        }

        private void actualizaFuenteLista()
        {
            lbLista.Items.Clear();
            foreach (Tarea item in lista)
            {
                lbLista.Items.Add(item);
            }
        }

        private void btnAddFirst_Click(object sender, EventArgs e)
        {
            lista.AddFirst(tarea);
            actualizaFuenteLista();
        }

        private void btnAddLast_Click(object sender, EventArgs e)
        {
            lista.AddLast(tarea);
            actualizaFuenteLista();
        }

        private void btnFirst_Click(object sender, EventArgs e)
        {
            if(tieneDatos("lista"))
                MessageBox.Show($"Frente de la lista: {lista.First.Value.ToString()}");
        }

        private void btnLast_Click(object sender, EventArgs e)
        {
            if (tieneDatos("lista"))
                MessageBox.Show($"Ultimo de la lista: {lista.Last.Value.ToString()}");
        }

        private void btnRemoveFirst_Click(object sender, EventArgs e)
        {
            if (tieneDatos("lista"))
            {
                lista.RemoveFirst();
                actualizaFuenteLista();
            }
        }

        private void btnRemoveLast_Click(object sender, EventArgs e)
        {
            if (tieneDatos("lista"))
            {
                lista.RemoveLast();
                actualizaFuenteLista();
            }
        }

        private void btnListaClear_Click(object sender, EventArgs e)
        {
            lista.Clear();
            actualizaFuenteLista();
        }
    }
}
