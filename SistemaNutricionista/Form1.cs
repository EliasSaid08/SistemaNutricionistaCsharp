using System;
using System.Windows.Forms;

namespace SistemaNutricionista
{
    public partial class Form1 : Form
    {
        private Paciente paciente;

        public Form1()
        {
            InitializeComponent();
            ConfigurarComboBoxes();
        }

        private void ConfigurarComboBoxes()
        {
            // Configurar ComboBox de Sexo
            cmbSexo.Items.Add("Masculino");
            cmbSexo.Items.Add("Femenino");

            // Configurar ComboBox de Actividad
            cmbActividad.Items.Add("Sedentario (poco o ningún ejercicio)");
            cmbActividad.Items.Add("Ligera actividad (ejercicio ligero 1-3 días/semana)");
            cmbActividad.Items.Add("Moderada actividad (ejercicio moderado 3-5 días/semana)");
            cmbActividad.Items.Add("Intensa actividad (ejercicio fuerte 6-7 días/semana)");
            cmbActividad.Items.Add("Muy intensa actividad (ejercicio muy fuerte, trabajo físico)");
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            if (!ValidarDatos())
            {
                return;
            }

            try
            {
                // Obtener datos del formulario
                int documento = int.Parse(txtDocumento.Text);
                string apellido = txtApellido.Text.Trim();
                string nombre = txtNombre.Text.Trim();
                double peso = double.Parse(txtPeso.Text);
                double altura = double.Parse(txtAltura.Text);
                int edad = int.Parse(txtEdad.Text);
                char sexo = cmbSexo.SelectedItem.ToString() == "Masculino" ? 'M' : 'F';
                int nivelActividad = cmbActividad.SelectedIndex + 1;

                // Crear el paciente
                paciente = new Paciente(documento, apellido, nombre, peso, altura, edad, sexo);

                // Mostrar resultados completos
                string resultado = paciente.MostrarInformacionCompleta(nivelActividad);
                txtResultados.Text = resultado;

                // Mensaje de éxito
                MessageBox.Show("✓ Cálculos realizados correctamente\n\nRevise los resultados en el panel inferior.", 
                              "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (FormatException)
            {
                MessageBox.Show("❌ Error de formato\n\nPor favor, verifique que todos los campos numéricos tengan valores válidos.", 
                              "Error de formato", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ Error inesperado: {ex.Message}", "Error", 
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            // Limpiar todos los campos
            txtDocumento.Clear();
            txtApellido.Clear();
            txtNombre.Clear();
            txtPeso.Clear();
            txtAltura.Clear();
            txtEdad.Clear();
            cmbSexo.SelectedIndex = -1;
            cmbActividad.SelectedIndex = -1;
            txtResultados.Clear();

            // Enfocar el primer campo
            txtDocumento.Focus();

            MessageBox.Show("✓ Formulario limpiado correctamente", "Información", 
                          MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private bool ValidarDatos()
        {
            // Validar campos de texto obligatorios
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("⚠️ El nombre es obligatorio", "Error de validación", 
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtApellido.Text))
            {
                MessageBox.Show("⚠️ El apellido es obligatorio", "Error de validación", 
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtApellido.Focus();
                return false;
            }

            // Validar documento
            if (!int.TryParse(txtDocumento.Text, out int doc) || doc <= 0)
            {
                MessageBox.Show("⚠️ El documento debe ser un número entero mayor a 0", "Error de validación", 
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDocumento.Focus();
                return false;
            }

            // Validar peso
            if (!double.TryParse(txtPeso.Text, out double peso) || peso <= 0 || peso > 500)
            {
                MessageBox.Show("⚠️ El peso debe ser un número entre 1 y 500 kg", "Error de validación", 
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPeso.Focus();
                return false;
            }

            // Validar altura
            if (!double.TryParse(txtAltura.Text, out double altura) || altura <= 0 || altura > 3)
            {
                MessageBox.Show("⚠️ La altura debe ser un número entre 0.1 y 3 metros\n\n📝 Ejemplo: 1.75 para 1.75m", 
                              "Error de validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAltura.Focus();
                return false;
            }

            // Validar edad
            if (!int.TryParse(txtEdad.Text, out int edad) || edad <= 0 || edad > 120)
            {
                MessageBox.Show("⚠️ La edad debe estar entre 1 y 120 años", "Error de validación", 
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEdad.Focus();
                return false;
            }

            // Validar sexo
            if (cmbSexo.SelectedIndex == -1)
            {
                MessageBox.Show("⚠️ Debe seleccionar el sexo", "Error de validación", 
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbSexo.Focus();
                return false;
            }

            // Validar nivel de actividad
            if (cmbActividad.SelectedIndex == -1)
            {
                MessageBox.Show("⚠️ Debe seleccionar el nivel de actividad", "Error de validación", 
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbActividad.Focus();
                return false;
            }

            return true;
        }

        // Validación en tiempo real para campos numéricos
        private void txtPeso_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Solo permite números, punto decimal y backspace
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }

            // Solo permite un punto decimal
            if ((e.KeyChar == '.') && ((sender as TextBox).Text.IndexOf('.') > -1))
            {
                e.Handled = true;
            }
        }

        private void txtAltura_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Misma validación que peso
            txtPeso_KeyPress(sender, e);
        }

        private void txtDocumento_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Solo permite números y backspace
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtEdad_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Solo permite números y backspace
            txtDocumento_KeyPress(sender, e);
        }
    }
}