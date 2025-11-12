int cantidadNotas = 0;
double sumaNotas = 0;
double promedio = 0;

// Paso 1: Solicitar la cantidad de notas
do
{
    try
    {
        Console.Write("Ingrese la cantidad de notas a promediar: ");
        cantidadNotas = Convert.ToInt32(Console.ReadLine());

        if (cantidadNotas <= 0)
        {
            throw new Exception("El número de notas debe ser mayor que cero.");
        }
    }
    catch (FormatException)
    {
        Console.WriteLine(" Error: Ingrese solo números enteros.");
    }
    catch (Exception ex)
    {
        Console.WriteLine($" {ex.Message}");
    }

} while (cantidadNotas <= 0);

// Paso 2: Solicitar cada nota individualmente
for (int i = 1; i <= cantidadNotas; i++)
{
    double nota = 0;
    bool notaValida = false;

    while (!notaValida)
    {
        try
        {
            Console.Write($"Ingrese la nota #{i}: ");
            nota = Convert.ToDouble(Console.ReadLine());

            if (nota < 0 || nota > 100)
            {
                throw new Exception("La nota debe estar entre 0 y 100.");
            }

            notaValida = true;
            sumaNotas += nota;
        }
        catch (FormatException)
        {
            Console.WriteLine(" Error: Ingrese un valor numérico válido.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($" {ex.Message}");
        }
    }
}

// Paso 3: Calcular y mostrar el promedio
try
{
    promedio = sumaNotas / cantidadNotas;
    Console.WriteLine($"\n El promedio de las {cantidadNotas} notas es: {promedio:F2}");
}
catch (DivideByZeroException)
{
    Console.WriteLine(" Error: No se puede dividir entre cero.");
}
catch (Exception ex)
{
    Console.WriteLine($" Ocurrió un error inesperado: {ex.Message}");
}
