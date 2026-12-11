using System;
using System.Collections.Generic;
using System.Windows.Forms;
using UniversidadApp.Modelo;
using UniversidadApp.Presentadores;
using UniversidadApp.Repositories;
using UniversidadApp.Views;

namespace UniversidadApp
{
    public partial class Form1 : Form, IEstudianteView
    {
        private readonly IEstudianteRepository _estudianteRepository;
        private readonly EstudiantePresenter _presenter;

        public Form1()
        {
            InitializeComponent();

            string connString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=Universidad;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;Application Intent=ReadWrite;Multi Subnet Failover=False;Command Timeout=30";

            _estudianteRepository = new EstudianteRepository(connString);
            _presenter = new EstudiantePresenter(this, _estudianteRepository);

            btnCargar.Click += BtnCargar_Click;
            btnAgregar.Click += BtnAgregar_Click;
        }

        public string NombreEstudiante => txtNombre.Text;
        public string ApellidoEstudiante => txtApellido.Text;
        public string CorreoEstudiante => txtCorreo.Text;

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void BtnCargar_Click(object? sender, EventArgs e)
        {
            _presenter.CargarEstudiantes();
        }

        private void BtnAgregar_Click(object? sender, EventArgs e)
        {
            _presenter.AgregarEstudiante();
        }

        public void MostrarEstudiantes(List<Estudiante> estudiantes)
        {
            dgvEstudiante.DataSource = null;
            dgvEstudiante.DataSource = estudiantes;
        }

        public void MostrarError(string mensaje)
        {
            MessageBox.Show(mensaje, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        public void MostrarMensaje(string mensaje)
        {
            MessageBox.Show(mensaje, "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public void LimpiarCampos()
        {
            txtNombre.Clear();
            txtApellido.Clear();
            txtCorreo.Clear();
            txtNombre.Focus();
        }

        private void btnAgregar_Click_1(object sender, EventArgs e)
        {

        }
    }
}