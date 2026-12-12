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
    public partial class Form1 : Form
    {// Instancias privadas para evitar abrir ventanas duplicadas
        private FrmDatosSocio formSocio;
        private FrmPlanCobro formPlan;
        private FrmResumenMembresia formResumen;

        public Form1()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;

            // Enlace de eventos del formulario y los 4 botones
            this.Load += Form1_Load;
            this.Activated += Form1_Activated;
            btnSocio.Click += btnSocio_Click;
            btnPlan.Click += btnPlan_Click;
            btnResumen.Click += btnResumen_Click;
            btnSalir.Click += btnSalir_Click;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.StartPosition = FormStartPosition.CenterScreen;
            RefrescarEstado();
        }

        private void Form1_Activated(object sender, EventArgs e)
        {
            // Se ejecuta cada vez que regresas al menú para mostrar los datos actualizados
            RefrescarEstado();
        }

        private void RefrescarEstado()
        {
            double total = SesionGimnasio.PlanActual.CalcularTotalPagar();
            lblEstadoGimnasio.Text =
                $"Socio: {SesionGimnasio.SocioActual.GetNombreCompleto()} | " +
                $"Plan: {SesionGimnasio.PlanActual.GetNombrePlan()} | " +
                $"Total: L. {total:N2}";
        }

        private void btnSocio_Click(object sender, EventArgs e)
        {
            SesionGimnasio.AbrirVentana(ref formSocio, this);
        }

        private void btnPlan_Click(object sender, EventArgs e)
        {
            SesionGimnasio.AbrirVentana(ref formPlan, this);
        }

        private void btnResumen_Click(object sender, EventArgs e)
        {
            SesionGimnasio.AbrirVentana(ref formResumen, this);
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            DialogResult op = MessageBox.Show(
                "¿Desea salir del sistema de gimnasio?",
                "Confirmar salida",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (op == DialogResult.Yes)
            {
                Application.Exit();
            }

        }
    }
}
