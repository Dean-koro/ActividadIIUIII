namespace actividadIUI
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int CantidadPersonas = 0, edadP;
            bool valid = false, Comp = false;
            string Nombrepersona;

            Console.WriteLine("Bienvenido");

            
            CantidadPersonas = LeerNumeroPositivo("Ingresa la cantidad de personas: ");

            if (CantidadPersonas == 1)
            {
                Console.Write("Ingrese el nombre de la persona: ");
                Nombrepersona = Console.ReadLine();

                
                edadP = LeerNumeroPositivo("Ingrese la edad de la persona: ");

                
                if (EsMayorDeEdad(edadP))
                {
                    Console.WriteLine("El nombre de la persona es " + Nombrepersona +
                        " y su edad es " + edadP + ", por lo tanto es mayor de edad");
                }
                else
                {
                    Console.WriteLine("El nombre de la persona es " + Nombrepersona +
                        " y su edad es " + edadP + " por lo tanto es menor de edad");
                }
            }
            else
            {
                List<int> edadPmenores = new List<int>();
                List<int> edadGen = new List<int>();
                List<int> edadPmayores = new List<int>();
                List<string> NombrePmayores = new List<string>();
                List<string> NombrePmenores = new List<string>();
                List<string> NombreGen = new List<string>();

                for (int i = 1; i <= CantidadPersonas; i++)
                {
                    Console.Write("Ingresa el nombre de la persona " + i + " : ");
                    Nombrepersona = Console.ReadLine();

                   
                    edadP = LeerNumeroPositivo("Ingrese la edad de la persona " + i + " : ");

                    edadGen.Add(edadP);
                    NombreGen.Add(Nombrepersona);

                    
                    if (EsMayorDeEdad(edadP))
                    {
                        edadPmayores.Add(edadP);
                        NombrePmayores.Add(Nombrepersona);
                    }
                    else
                    {
                        edadPmenores.Add(edadP);
                        NombrePmenores.Add(Nombrepersona);
                    }
                }

                
                MostrarLista("Nombre y edades de la lista general", NombreGen, edadGen);
                MostrarLista("Edades y nombres personas menores", NombrePmenores, edadPmenores);
                MostrarLista("Edades y nombres personas mayores", NombrePmayores, edadPmayores);
            }
        }

        
        static int LeerNumeroPositivo(string mensaje)
        {
            int numero;
            bool valido;

            do
            {
                Console.Write(mensaje);
                valido = int.TryParse(Console.ReadLine(), out numero);

                if (!valido || numero <= 0)
                {
                    Console.WriteLine("Ingrese un número válido mayor a cero.");
                    valido = false;
                }

            } while (!valido);

            return numero;
        }

        
        static bool EsMayorDeEdad(int edadP)
        {
            return edadP >= 18;
        }

        
        static void MostrarLista(string titulo, List<string> nombres, List<int> edades)
        {
            Console.WriteLine(titulo);

            for (int i = 0; i < edades.Count; i++)
            {
                Console.WriteLine(nombres[i] + " ----> " + edades[i]);
            }
        }
    }
}