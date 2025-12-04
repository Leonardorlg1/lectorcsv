using System;
using System.IO;

class Program
{
    static void Main()
    {
        string presupuestado = "presupuestado.csv";
        string ejecutado = "ejecutado.csv";
        string salida = "resultado.csv";

        if (File.Exists(presupuestado) && File.Exists(ejecutado))
        {
            string[] lineasPres = File.ReadAllLines(presupuestado);
            string[] lineasEjec = File.ReadAllLines(ejecutado);

            using (StreamWriter writer = new StreamWriter(salida))
            {
                writer.WriteLine("Nombre,Presupuestado,Ejecutado,Diferencia");

                for (int i = 1; i < lineasPres.Length && i < lineasEjec.Length; i++)
                {
                    string[] colPres = lineasPres[i].Split(',');
                    string[] colEjec = lineasEjec[i].Split(',');

                    if (colPres.Length >= 2 && colEjec.Length >= 2)
                    {
                        string nombre = colPres[0];
                       if (decimal.TryParse(colPres[1], out decimal valorPres) &&
                            decimal.TryParse(colEjec[1], out decimal valorEjec))
                        {
                            decimal diferencia = valorEjec - valorPres;
                            writer.WriteLine($"{nombre},{valorPres},{valorEjec},{diferencia}");
                        }
                        else
                        {
                            Console.WriteLine($"Error al convertir valores numéricos en la línea {i + 1}");
                        }
                    }
                }
            }

            Console.WriteLine($"Comparación generada en el archivo: {salida}");
        }
        else
        {
            Console.WriteLine("Uno de los archivos CSV no fue encontrado.");
        }
    }
}
