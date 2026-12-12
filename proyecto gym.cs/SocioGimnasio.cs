using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace proyecto_gym.cs
{
    internal class SocioGimnasio
    {
        private string codigoSocio;
        private string nombreCompleto;
        private int edad;
        private int diasPorSemana;

        public SocioGimnasio()
        {
            codigoSocio = "SOC-001";
            nombreCompleto = "Socio General";
            edad = 18;
            diasPorSemana = 3;
        }

        public string GetCodigoSocio()
        {
            return codigoSocio;
        }

        public void SetCodigoSocio(string valor)
        {
            if (string.IsNullOrWhiteSpace(valor))
            {
                throw new Exception("El código de socio no puede estar vacío.");
            }
            codigoSocio = valor.Trim();
        }

        public string GetNombreCompleto()
        {
            return nombreCompleto;
        }

        public void SetNombreCompleto(string valor)
        {
            if (string.IsNullOrWhiteSpace(valor))
            {
                throw new Exception("El nombre completo no puede estar vacío.");
            }
            nombreCompleto = valor.Trim();
        }

        public int GetEdad()
        {
            return edad;
        }

        public void SetEdad(int valor)
        {
            if (valor < 14 || valor > 100)
            {
                throw new Exception("La edad debe estar entre 14 y 100 años.");
            }
            edad = valor;
        }

        public int GetDiasPorSemana()
        {
            return diasPorSemana;
        }

        public void SetDiasPorSemana(int valor)
        {
            if (valor < 1 || valor > 7)
            {
                throw new Exception("Los días por semana deben estar entre 1 y 7.");
            }
            diasPorSemana = valor;
        }

        public int CalcularSesionesMensualesEstimadas()
        {
            return diasPorSemana * 4;
        }
    }
}