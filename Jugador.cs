using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamenProm1
{
    internal class Jugador
    {
        public string Nombre;
        public int Vida;
        public int Daño;

        public Jugador(string nombre, int vida, int daño)
        {
            Nombre = nombre;
            Vida = vida;
            Daño = daño;
        }

        public void recibirDaño(int cantidad)
        {
            Vida -= cantidad;
            if (Vida < 0)
            {
                Vida = 0;
            }
        }

        public int causarDaño()
        {
            return Daño;
        }
    }
}
