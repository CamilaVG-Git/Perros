using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Perros
{
    public class clsPerro
    {
        public string Nombre;
        public string Raza;

        public clsPerro(string Nombre, string Raza)
        {
            this.Nombre = Nombre;
            this.Raza = Raza;
        }

        public string Ladrar()
        {
            return $"{Nombre} está ladrando.";
        }

        public string Correr()
        {
            return $"{Nombre} está corriendo.";
        }

    }

}