using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace proyecto_gym.cs
{
    public partial class FrmDatosSocio : Form
    {
        public FrmDatosSocio()
        {
            InitializeComponent();

            
                this.StartPosition = FormStartPosition.CenterScreen;

                this.Load += FrmDatosSocio_Load;
                btnGuardar.Click += btnGuardar_Click;
                btnLimpiar.Click += btnLimpiar_Click;
                btnMenu.Click += btnMenu_Click;
            }

        private void FrmDatosSocio_Load(object sender, EventArgs e)
        {
            this.StartPosition = FormStartPosition.CenterScreen;
            SocioGimnasio s = SesionGimnasio.SocioActual;

            txtCodigo.Text = s.GetCodigoSocio();
            txtNombre.Text = s.GetNombreCompleto();
            txtEdad.Text = s.GetEdad().ToString();
            txtDiasSemana.Text = s.GetDiasPorSemana().ToString();
            lblSesionesMes.Text = $"Sesiones Estimadas al Mes: {s.CalcularSesionesMensualesEstimadas()} sesiones";
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                int edad = int.Parse(txtEdad.Text.Trim());
                int dias = int.Parse(txtDiasSemana.Text.Trim());

                SesionGimnasio.SocioActual.SetCodigoSocio(txtCodigo.Text);
                SesionGimnasio.SocioActual.SetNombreCompleto(txtNombre.Text);
                SesionGimnasio.SocioActual.SetEdad(edad);
                SesionGimnasio.SocioActual.SetDiasPorSemana(dias);

                lblSesionesMes.Text =
                    $"Sesiones Estimadas al Mes: {SesionGimnasio.SocioActual.CalcularSesionesMensualesEstimadas()} sesiones";

                MessageBox.Show(
                    "Datos del socio guardados correctamente.",
                    "Registro guardado",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (FormatException)
            {
                MessageBox.Show(
                    "Ingrese números enteros válidos en edad y días por semana.",
                    "Entrada inválida",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Error de validación",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtCodigo.Clear();
            txtNombre.Clear();
            txtEdad.Clear();
            txtDiasSemana.Clear();
            lblSesionesMes.Text = "Sesiones Estimadas al Mes: 0 sesiones";
            txtCodigo.Focus();
        }

        private void btnMenu_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
