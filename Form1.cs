using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Proyecto
{
    public partial class Form1 : Form
    {
        private ListaDoble listaLibros = new ListaDoble();
        private colaSolicitudes colaSolicitudes = new colaSolicitudes();
        private pilaDevoluciones pilaDevoluciones = new pilaDevoluciones();

        public Form1()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cbCampoOrden.Items.AddRange(new string[] { "Título", "Año" });
            cbAlgoritmo.Items.AddRange(new string[] { "Burbuja", "Inserción", "Selección" });
            cbCampoOrden.SelectedIndex = 0;
            cbAlgoritmo.SelectedIndex = 0;
            ActualizarTabla(listaLibros.ToArray());
        }
        private void ActualizarTabla(Libro[] libros)
        {
            if (dgvLibros.Columns.Count == 0)
            {
                dgvLibros.ColumnCount = 5;
                dgvLibros.Columns[0].Name = "Título";
                dgvLibros.Columns[1].Name = "Autor";
                dgvLibros.Columns[2].Name = "Año";
                dgvLibros.Columns[3].Name = "ISBN";
                dgvLibros.Columns[4].Name = "Disponible";
            }

            dgvLibros.Rows.Clear();

            foreach (var l in libros)
            {
                dgvLibros.Rows.Add(l.Titulo, l.Autor, l.Año, l.id, l.Disponible ? "Sí" : "No");
            }
        }
        private void LimpiarCamposLibro()
        {
            txtTitulo.Text = "";
            txtAutor.Text = "";
            txtAnio.Text = "";
            txtISBN.Text = "";
        }


        private void lblCampoOrden_Click(object sender, EventArgs e)
        {

        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitulo.Text) ||
       string.IsNullOrWhiteSpace(txtAutor.Text) ||
       string.IsNullOrWhiteSpace(txtAnio.Text))
            {
                MessageBox.Show("Completa todos los campos del libro.", "Aviso");
                return;
            }

            if (!int.TryParse(txtAnio.Text, out int año))
            {
                MessageBox.Show("El año debe ser un número válido.", "Error");
                return;
            }

            Libro libro = new Libro(txtTitulo.Text.Trim(), txtAutor.Text.Trim(), año, txtISBN.Text.Trim());
            listaLibros.InsertarFinal(libro);
            ActualizarTabla(listaLibros.ToArray());
            LimpiarCamposLibro();
            MessageBox.Show("Libro registrado correctamente.");
        }

        private void btnMostrar_Click(object sender, EventArgs e)
        {
            ActualizarTabla(listaLibros.ToArray());
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            string termino = txtBuscar.Text.Trim();
            if (termino == "")
            {
                MessageBox.Show("Escribe algo para buscar.");
                return;
            }

            var resultados = listaLibros.Buscar(termino);
            if (resultados.Length == 0)
                MessageBox.Show("No se encontraron coincidencias.");
            else
                ActualizarTabla(resultados);
        }

        private void btnOrdenar_Click(object sender, EventArgs e)
        {
            string campo = cbCampoOrden.SelectedItem.ToString();
            string algoritmo = cbAlgoritmo.SelectedItem.ToString();

            if (campo == "Título")
            {
                if (algoritmo == "Burbuja") listaLibros.OrdenarPorTitulo_Burbuja();
                else if (algoritmo == "Inserción") listaLibros.OrdenarPorTitulo_Insercion();
                else listaLibros.OrdenarPorAno_Seleccion();
            }
            else if (campo == "Año")
            {
                listaLibros.OrdenarPorAno_Seleccion();
            }

            ActualizarTabla(listaLibros.ToArray());
            MessageBox.Show($"Libros ordenados por {campo} usando {algoritmo}.");
        }

        private void btnSolicitarPrestamo_Click(object sender, EventArgs e)
        {
            if (txtUsuarioPrestamo.Text == "" || txtTituloPrestamo.Text == "")
            {
                MessageBox.Show("Completa los campos de usuario y título.");
                return;
            }

            solicitud solicitud = new solicitud
            {
                Usuario = txtUsuarioPrestamo.Text,
                Titulo = txtTituloPrestamo.Text
            };
            colaSolicitudes.Encolar(solicitud);

            txtUsuarioPrestamo.Text = "";
            txtTituloPrestamo.Text = "";

            MessageBox.Show("Solicitud de préstamo encolada correctamente.");
        }

        private void btnAtenderPrestamo_Click(object sender, EventArgs e)
        {
            solicitud s = colaSolicitudes.Desencolar();
            if (s == null)
            {
                MessageBox.Show("No hay solicitudes en la cola.");
                return;
            }

            MessageBox.Show($"Atendiendo solicitud:\n\nUsuario: {s.Usuario}\nLibro: {s.Titulo}");
        }

        private void btnRegistrarDevolucion_Click(object sender, EventArgs e)
        {
            if (txtTituloDevolucion.Text == "")
            {
                MessageBox.Show("Escribe el título del libro devuelto.");
                return;
            }

            Libro libro = new Libro(txtTituloDevolucion.Text, "Desconocido", 0, "");
            registroDevolucion registro = new registroDevolucion
            {
                LibroDevuelto = libro,
                Observaciones = txtObsDevolucion.Text
            };

            pilaDevoluciones.Apilar(registro);

            txtTituloDevolucion.Text = "";
            txtObsDevolucion.Text = "";

            MessageBox.Show("Devolución registrada (apilada).");
        }

        private void btnMostrarHistorial_Click(object sender, EventArgs e)
        {
            var devoluciones = pilaDevoluciones.ToArray();
            if (devoluciones.Length == 0)
            {
                MessageBox.Show("No hay devoluciones registradas.");
                return;
            }

            string msg = "Historial de devoluciones:\n\n";
            foreach (var d in devoluciones)
            {
                msg += $"{d.LibroDevuelto.Titulo} - {d.Fecha.ToShortDateString()} ({d.Observaciones})\n";
            }

            MessageBox.Show(msg, "Pila de Devoluciones");
        }

        private void lblLista_Click(object sender, EventArgs e)
        {

        }

        private void txtTituloPrestamo_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {

        }
    }
}