using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace proyecto_gym.cs
{
    internal class PlanMembresia
    {
        private string nombrePlan;
        private double cuotaMensual;
        private int mesesContratados;
        private double porcentajeDescuento;
        private double porcentajeImpuesto;

        public PlanMembresia()
        {
            nombrePlan = "Plan Mensual Estándar";
            cuotaMensual = 850.00;
            mesesContratados = 1;
            porcentajeDescuento = 0.0;
            porcentajeImpuesto = 15.0;
        }

        public string GetNombrePlan()
        {
            return nombrePlan;
        }

        public void SetNombrePlan(string valor)
        {
            if (string.IsNullOrWhiteSpace(valor))
            {
                throw new Exception("El nombre del plan no puede estar vacío.");
            }
            nombrePlan = valor.Trim();
        }

        public double GetCuotaMensual()
        {
            return cuotaMensual;
        }

        public void SetCuotaMensual(double valor)
        {
            if (valor <= 0)
            {
                throw new Exception("La cuota mensual debe ser mayor que cero.");
            }
            cuotaMensual = valor;
        }

        public int GetMesesContratados()
        {
            return mesesContratados;
        }

        public void SetMesesContratados(int valor)
        {
            if (valor < 1 || valor > 24)
            {
                throw new Exception("Los meses contratados deben estar entre 1 y 24.");
            }
            mesesContratados = valor;
        }

        public double GetPorcentajeDescuento()
        {
            return porcentajeDescuento;
        }

        public void SetPorcentajeDescuento(double valor)
        {
            if (valor < 0 || valor > 100)
            {
                throw new Exception("El descuento debe estar entre 0% y 100%.");
            }
            porcentajeDescuento = valor;
        }

        public double GetPorcentajeImpuesto()
        {
            return porcentajeImpuesto;
        }

        public void SetPorcentajeImpuesto(double valor)
        {
            if (valor < 0 || valor > 100)
            {
                throw new Exception("El impuesto debe estar entre 0% y 100%.");
            }
            porcentajeImpuesto = valor;
        }

        public double CalcularSubtotal()
        {
            return cuotaMensual * mesesContratados;
        }

        public double CalcularMontoDescuento()
        {
            return CalcularSubtotal() * (porcentajeDescuento / 100.0);
        }

        public double CalcularBaseImponible()
        {
            return CalcularSubtotal() - CalcularMontoDescuento();
        }

        public double CalcularMontoImpuesto()
        {
            return CalcularBaseImponible() * (porcentajeImpuesto / 100.0);
        }

        public double CalcularTotalPagar()
        {
            return CalcularBaseImponible() + CalcularMontoImpuesto();
        }
    }
}
