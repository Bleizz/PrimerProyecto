
// Programa que saluda al usuario, pide 5 números, los ordena usando Bubble Sort y explica cada parte

// Saluda al Ingeniero de Sistemas
Console.WriteLine("¡Hola, Ingeniero de Sistemas! Bienvenido al programa de ordenamiento Bubble Sort.");

// Pedimos 5 números al usuario
int[] numeros = new int[5];
Console.WriteLine("Por favor, ingresa 5 números (uno por uno):");
for (int i = 0; i < numeros.Length; i++)
{
    Console.Write($"Número {i + 1}: ");
    // Convierte la entrada del usuario en un número entero
    // int.Parse asume que el usuario siempre ingresa un número válido
    numeros[i] = int.Parse(Console.ReadLine()!); 
}

// Mostramos los números ingresados
Console.WriteLine("\nNúmeros ingresados:");
foreach (int n in numeros)
{
    Console.Write(n + " ");
}
Console.WriteLine();

// Algoritmo de Bubble Sort
// Comparamos cada par de elementos adyacentes y los intercambiamos si están en el orden incorrecto
for (int i = 0; i < numeros.Length - 1; i++)
{
    // Después de cada pasada, el elemento más grande se acomoda al final del arreglo
    for (int j = 0; j < numeros.Length - i - 1; j++)
    {
        // Comparamos el elemento actual con el siguiente
        if (numeros[j] > numeros[j + 1])
        {
            // Intercambiamos los números si están en el orden incorrecto
            int temp = numeros[j];
            numeros[j] = numeros[j + 1];
            numeros[j + 1] = temp;
        }
    }
}

// Mostramos los números ordenados
Console.WriteLine("\nNúmeros ordenados de menor a mayor:");
foreach (int n in numeros)
{
    Console.Write(n + " ");
}
Console.WriteLine();

// Fin del programa con despedida
Console.WriteLine("\n¡Gracias por usar el programa, Ingeniero de Sistemas!");


