internal class Program
{
    private static void Main(string[] args)
    {
        //cuantas personas son mayores de edad
        Console.WriteLine("======DATOS ACADEMICOS=====");
        Console.WriteLine("\nNombre: Fatima Gonzalez\nGrado: IVC\n Clave: 14");

        //crear e inicializar el arreglo
        int[] edadPersonas = new int[7];
        int cantidadPM = 0;
        int CantidadMenores = 0;
        int i;
        //llenar el arreglo
        for (i = 0; i < edadPersonas.Length; i++)
        {
            Console.Write("Ingrese la edad de la persona " + (i + 1) + ": ");
            edadPersonas[i] = Convert.ToInt32(Console.ReadLine());

            if (edadPersonas[i] >= 18)
            {
                cantidadPM++;
                //cantidadPM=cantidadPM+1
            }
            else
            {
                CantidadMenores++;
            }
        }
        //Resultado
        Console.WriteLine();
        Console.WriteLine("Cantidad de personas mayores de edad: " +
            cantidadPM);
        Console.WriteLine("Cantidad de personas menores de edad: " +
            CantidadMenores);
        Console.WriteLine("Total de personas: " + i);

    
}
}