using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace proyecto_gym.cs
{
    internal class SesionGimnasio
    {
        public static SocioGimnasio SocioActual { get; } = new SocioGimnasio();
        public static PlanMembresia PlanActual { get; } = new PlanMembresia();

        public static void AbrirVentana<T>(ref T ventana, Form propietaria) where T : Form, new()
        {
            if (ventana == null || ventana.IsDisposed)
            {
                ventana = new T();
                ventana.StartPosition = FormStartPosition.CenterScreen;
                ventana.Show(propietaria);
            }
            else
            {
                if (ventana.WindowState == FormWindowState.Minimized)
                {
                    ventana.WindowState = FormWindowState.Normal;
                }
                ventana.StartPosition = FormStartPosition.CenterScreen;
                ventana.BringToFront();
                ventana.Focus();
            }
        }
    }
}
