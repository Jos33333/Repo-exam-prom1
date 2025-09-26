using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamenProm1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool jugando = true;

            while (jugando)
            {
                Jugador jugador = null;
                while (jugador == null)
                {
                    Console.Write("Introduce tu nombre de jugador: ");
                    string nombre = Console.ReadLine();
                    Console.Write("Vida del jugador (max 100): ");
                    int vida = int.Parse(Console.ReadLine());
                    Console.Write("Daño del jugador (max 100): ");
                    int daño = int.Parse(Console.ReadLine());

                    if (vida > 0 && daño > 0)
                    {
                        if (vida <= 100 && daño <= 100)
                        {
                            jugador = new Jugador(nombre, vida, daño);
                            Console.WriteLine($"Bienvenido a movistar {jugador.Nombre} xd. Actualmente tienes: {jugador.Vida} de vida y haces {jugador.Daño} de daño.");
                        }
                        else
                        {
                            Console.WriteLine("La vida y el daño NO deben superar 100, Crea tu pj nuevamente.");
                        }
                    }
                    else 
                    {
                        Console.WriteLine("La vida y el daño NO pueden ser valores negativos");
                    }
                }

                List<Enemigo> enemigos = new List<Enemigo>();
                Console.Write("Cantidad de enemigos: ");
                int cantidad = int.Parse(Console.ReadLine());

                for (int i = 0; i < cantidad; i++)
                {
                    Console.Write($"Vida del enemigo {i + 1} (max 100): ");
                    int vida = int.Parse(Console.ReadLine());
                    Console.Write($"Daño del enemigo {i + 1} (max 100): ");
                    int daño = int.Parse(Console.ReadLine());


                    if (vida > 0 && daño > 0)
                    {
                        if (vida <= 100 && daño <= 100)
                        {
                            enemigos.Add(new Enemigo(vida, daño));
                        }
                        else
                        {
                            Console.WriteLine("Los valores NO deben ser MAYORES a 100, se asignarán 20 por defecto para vida y daño. (castigado por no leer :v)");
                            enemigos.Add(new Enemigo(20, 20));
                        }
                    }
                    else
                    {
                        Console.WriteLine("La vida y el daño NO pueden ser valores NEGATIVOS. Se te asignarán 20 por defecto para vida y daño (castigado por no leer :v)");
                        enemigos.Add(new Enemigo(20, 20));
                    }
                }

                Random aleatorio = new Random();
                while (jugador.Vida > 0 && enemigos.Exists(e => e.taVivo()))
                {
                    Console.WriteLine($"\n--- Turno de {jugador.Nombre} ---");
                    Console.WriteLine("Elige el enemigo que quieras atacar: ");
                    for (int i = 0; i < enemigos.Count; i++)
                    {
                        Console.WriteLine($"{i + 1}. Enemigo {i + 1} - Vida: {enemigos[i].Vida}");
                    }

                    int opcion = int.Parse(Console.ReadLine()) - 1;
                    if (opcion >= 0 && opcion < enemigos.Count && enemigos[opcion].taVivo())
                    {
                        enemigos[opcion].recibirDaño(jugador.causarDaño());
                        Console.WriteLine($"Atacaste al enemigo {opcion + 1}. Vida restante: {enemigos[opcion].Vida}");
                    }
                    else
                    {
                        Console.WriteLine("Atacaste a un enemigo muerto, tu ataque fallo. Elige otro target");
                    }

                    List<Enemigo> vivos = enemigos.FindAll(e => e.taVivo());
                    if (vivos.Count > 0)
                    {
                        Enemigo atacante = vivos[aleatorio.Next(vivos.Count)];
                        jugador.recibirDaño(atacante.causarDaño());
                        Console.WriteLine($"Un enemigo te a atacado. tu vida actual es de: {jugador.Vida}");
                    }
                }


                if (jugador.Vida <= 0)
                {
                    Console.WriteLine($"\nHas sido derrotado {jugador.Nombre}... GAME OVER");
                }
                else
                {
                    Console.WriteLine("\n¡Mataste a todos los enemigos! Victoria.");
                }


                Console.WriteLine("¿Quieres jugar de nuevo? (si - no): ");
                string respuesta = Console.ReadLine().ToLower();
                if (respuesta != "si")
                {
                    jugando = false;
                }
            }
        }
    }
}
  
