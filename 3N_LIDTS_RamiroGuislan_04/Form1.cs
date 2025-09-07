using System;
using System.Windows.Forms;

namespace _3N_RamiroGuislan_04
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Opcional: poner el foco en el primer campo al cargar
            tbNombre.Focus();
        }

        private void btBorrar_Click(object sender, EventArgs e)
        {
            tbEdad.Clear();
            tbNombre.Clear();
            tbApellidos.Clear();
            tbTelefono.Clear();
            tbEstatura.Clear();
            rbFemenino.Checked = false;
            rbMasculino.Checked = false;

            tbNombre.Focus();
        }

        private void btGuardar_Click(object sender, EventArgs e)
        {
            string nombre = tbNombre.Text.Trim();
            string apellidos = tbApellidos.Text.Trim();
            string edad = tbEdad.Text.Trim();
            string estatura = tbEstatura.Text.Trim();
            string telefono = tbTelefono.Text.Trim();

            string genero = "No especificado";
            if (rbMasculino.Checked)
            {
                genero = "Masculino";
            }
            else if (rbFemenino.Checked)
            {
                genero = "Femenino";
            }

            if (string.IsNullOrWhiteSpace(nombre) ||
                string.IsNullOrWhiteSpace(apellidos) ||
                string.IsNullOrWhiteSpace(edad) ||
                string.IsNullOrWhiteSpace(estatura) ||
                string.IsNullOrWhiteSpace(telefono))
            {
                MessageBox.Show("Por favor completa todos los campos.",
                    "Campos incompletos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string datos =
                "Nombre: " + nombre + "\r\n" +
                "Apellidos: " + apellidos + "\r\n" +
                "Edad: " + edad + "\r\n" +
                "Estatura: " + estatura + "\r\n" +
                "Telefono: " + telefono + "\r\n" +
                "Genero: " + genero + "\r\n";

            MessageBox.Show(datos, "Valores registrados",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}

