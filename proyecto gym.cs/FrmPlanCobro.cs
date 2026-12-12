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
    public partial class FrmPlanCobro : Form
    {
        public FrmPlanCobro()
        {
            InitializeComponent();

        this.StartPosition = FormStartPosition.CenterScreen;

            this.Load += FrmPlanCobro_Load;
            btnCalcular.Click += btnCalcular_Click;
            btnMenu.Click += btnMenu_Click;
        }

        private void FrmPlanCobro_Load(object sender, EventArgs e)
        {
            this.StartPosition = FormStartPosition.CenterScreen;
            PlanMembresia p = SesionGimnasio.PlanActual;

            txtNombrePlan.Text = p.GetNombrePlan();
            txtCuotaMensual.Text = p.GetCuotaMensual().ToString("0.00");
            txtMeses.Text = p.GetMesesContratados().ToString();
            txtDescuento.Text = p.GetPorcentajeDescuento().ToString("0.0");
            txtImpuesto.Text = p.GetPorcentajeImpuesto().ToString("0.0");

            MostrarCalculos();
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            try
            {
                double cuota = double.Parse(txtCuotaMensual.Text.Trim());
                int meses = int.Parse(txtMeses.Text.Trim());
                double descuento = double.Parse(txtDescuento.Text.Trim());
                double impuesto = double.Parse(txtImpuesto.Text.Trim());

                SesionGimnasio.PlanActual.SetNombrePlan(txtNombrePlan.Text);
                SesionGimnasio.PlanActual.SetCuotaMensual(cuota);
                SesionGimnasio.PlanActual.SetMesesContratados(meses);
                SesionGimnasio.PlanActual.SetPorcentajeDescuento(descuento);
                SesionGimnasio.PlanActual.SetPorcentajeImpuesto(impuesto);

                MostrarCalculos();

                MessageBox.Show(
                    "Cobro calculado y guardado correctamente.",
                    "Cálculo completado",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (FormatException)
            {
                MessageBox.Show(
                    "Ingrese valores numéricos válidos en cuota, meses, descuento e impuesto.",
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

        private void MostrarCalculos()
        {
            PlanMembresia p = SesionGimnasio.PlanActual;
            lblSubtotal.Text = $"Subtotal: L. {p.CalcularSubtotal():N2}";
            lblMontoDescuento.Text = $"Descuento: L. {p.CalcularMontoDescuento():N2}";
            lblMontoImpuesto.Text = $"Impuesto: L. {p.CalcularMontoImpuesto():N2}";
            lblTotalPagar.Text = $"Total a Pagar: L. {p.CalcularTotalPagar():N2}";
        }

        private void btnMenu_Click(object sender, EventArgs e)
        {
            this.Close();

        }
    }
}
