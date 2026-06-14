internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("DATOS ACADEMICOS");
        Console.WriteLine("Nombre: Fatima Lourdes González Dávila");
        Console.WriteLine("Grado y Seccion: IVC");
        Console.WriteLine("Clave: 14");
        Console.WriteLine();

        // Arreglo de 8 enteros (índices 0 a 7) y variables de control
        int[] numerosEnteros = new int[8];
        int indice, numeroMayor = 0, posicionMayor = 0;

        // Bucle para leer los números y procesar el mayor
        for (indice = 0; indice < 8; indice++)
        {
            Console.Write("Ingrese el número {0}: ", indice + 1);
            numerosEnteros[indice] = Convert.ToInt32(Console.ReadLine());

            // Si es el primer elemento (índice 0), se toma como el mayor inicial
            if (indice == 0)
            {
                numeroMayor = numerosEnteros[indice];
                posicionMayor = indice + 1; // Guardamos la posición visible (1 a 8)
            }
            else
            {
                // Comparar si el número actual es estrictamente mayor al guardado
                if (numerosEnteros[indice] > numeroMayor)
                {
                    numeroMayor = numerosEnteros[indice];
                    posicionMayor = indice + 1;
                }
            }
        }

        // Mostrar resultados en pantalla
        Console.WriteLine("El número mayor es: " + numeroMayor);
        Console.WriteLine("Se encuentra en la posición: " + posicionMayor);

        Console.ReadKey();
    }
}