using Lab04.Controlles;
using Lab04.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab04
{
    public partial class Form1 : Form
    {
        private AlumnoController alumnoController = new AlumnoController();
        public Form1()
        {
            InitializeComponent();
        }

        private void MostrarAlumnos(Alumno[] alumnos) 
        {
            dgAlumnos.DataSource = null;
            dgAlumnos.DataSource = alumnos;
        }
        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (tbCodigo.Text == "" || tbNombre.Text == "" || tbPromedio.Text == "") 
            {
                MessageBox.Show("Ingrese todos los campos");
                return;
            }

            Alumno alumno = new Alumno()
            {
                Codigo = tbCodigo.Text,
                Nombre = tbNombre.Text,
                Promedio = double.Parse(tbPromedio.Text)
            };

            alumnoController.Registrar(alumno);

            MostrarAlumnos(alumnoController.ListarTodo());

            limpiarCampos();
        }

        public void limpiarCampos() 
        {
            tbCodigo.Clear();
            tbNombre.Clear();
            tbPromedio.Clear();
            tbBuscar.Clear();
        }

        private void bntEliminar_Click(object sender, EventArgs e)
        {
            if (dgAlumnos.SelectedRows.Count == 0) 
            {
                MessageBox.Show("Seleccione registro para eliminar");
                return;
            }

            String codigo = dgAlumnos.SelectedRows[0].Cells[0].Value.ToString();

            alumnoController.Eliminar(codigo);

            MostrarAlumnos(alumnoController.ListarTodo());


        }

        private void btnOrdenar_Click(object sender, EventArgs e)
        {
            MostrarAlumnos(alumnoController.Ordenar());

        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            if (tbBuscar.Text == "") 
            {
                MessageBox.Show("Ingrese el código a buscar");
                return;
            }

            String codigo = tbBuscar.Text;

            MostrarAlumnos(alumnoController.BuscarPorCodigo(codigo));
        }
    }
}
