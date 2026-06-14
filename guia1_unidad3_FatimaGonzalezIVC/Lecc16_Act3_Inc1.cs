internal class Program
{
    private static void Main(string[] args)
    {
        // Datos Académicos
        Console.WriteLine("Nombre: Fatima Lourdes González Dávila");
        Console.WriteLine("Grado y Seccion: IVC");
        Console.WriteLine("Clave: 14");
        Console.WriteLine();

        // Definición de arreglo para 15 números (índices 0 a 14)
        int[] numerosEnteros = new int[15];
        int indice, comparador;
        bool existeRepetido = false; // "Logico" en PSeInt se convierte en "bool" en C#

        // Primer ciclo: Lectura de datos
        for (indice = 0; indice < 15; indice++)
        {
            Console.Write("Ingrese el número {0}: ", indice + 1);
            numerosEnteros[indice] = Convert.ToInt32(Console.ReadLine());
        }

        // Ciclos anidados básicos para comparar duplicados sin salirnos de los límites del arreglo
        for (indice = 0; indice < 14; indice++)
        {
            for (comparador = indice + 1; comparador < 15; comparador++)
            {
                if (numerosEnteros[indice] == numerosEnteros[comparador])
                {
                    existeRepetido = true;
                }
            }
        }

        // Evaluar la bandera lógica y dar respuesta final
        if (existeRepetido == true)
        {
            Console.WriteLine("Si existe al menos un número repetido.");
        }
        else
        {
            Console.WriteLine("No existe ningún número repetido.");
        }

        Console.ReadKey();
    }
}