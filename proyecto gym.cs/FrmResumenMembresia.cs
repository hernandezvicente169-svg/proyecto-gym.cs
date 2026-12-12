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
    public partial class FrmResumenMembresia : Form
    {
        public FrmResumenMembresia()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;

            this.Load += FrmResumenMembresia_Load;
            this.Activated += FrmResumenMembresia_Activated;
            btnActualizar.Click += btnActualizar_Click;
            btnMenu.Click += btnMenu_Click;
        }

        private void FrmResumenMembresia_Load(object sender, EventArgs e)
        {
            this.StartPosition = FormStartPosition.CenterScreen;
            MostrarResumen();
        }

        private void FrmResumenMembresia_Activated(object sender, EventArgs e)
        {
            MostrarResumen();
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            MostrarResumen();
        }

        private void MostrarResumen()
        {
            SocioGimnasio s = SesionGimnasio.SocioActual;
            PlanMembresia p = SesionGimnasio.PlanActual;

            lblResumen.Text =
                $"Código de Socio: {s.GetCodigoSocio()}\n" +
                $"Nombre Completo: {s.GetNombreCompleto()}\n" +
                $"Edad: {s.GetEdad()} años\n" +
                $"Días por Semana: {s.GetDiasPorSemana()} días\n" +
                $"Sesiones Mensuales Estimadas: {s.CalcularSesionesMensualesEstimadas()} sesiones\n\n" +
                $"Plan: {p.GetNombrePlan()}\n" +
                $"Cuota Mensual: L. {p.GetCuotaMensual():N2}\n" +
                $"Meses Contratados: {p.GetMesesContratados()}\n" +
                $"Subtotal: L. {p.CalcularSubtotal():N2}\n" +
                $"Descuento ({p.GetPorcentajeDescuento():N1}%): L. {p.CalcularMontoDescuento():N2}\n" +
                $"Impuesto ({p.GetPorcentajeImpuesto():N1}%): L. {p.CalcularMontoImpuesto():N2}\n" +
                $"Total a Pagar: L. {p.CalcularTotalPagar():N2}";
        }

        private void btnMenu_Click(object sender, EventArgs e)
        {
            this.Close();
            {

            }
        }
    }
}
    

