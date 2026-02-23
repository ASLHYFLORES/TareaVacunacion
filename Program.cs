using System;
using System.Collections.Generic;

namespace TareaVacunacion
{
    class Program
    {
        static void Main(string[] args)
        {
            // Universo de 500 ciudadanos
            HashSet<string> ciudadanos = new HashSet<string>();
            for (int i = 1; i <= 500; i++) ciudadanos.Add($"Ciudadano {i}");

            // 75 Pfizer (1-75) y 75 AstraZeneca (50-125)
            HashSet<string> pfizer = new HashSet<string>();
            for (int i = 1; i <= 75; i++) pfizer.Add($"Ciudadano {i}");

            HashSet<string> astraZeneca = new HashSet<string>();
            for (int i = 50; i <= 125; i++) astraZeneca.Add($"Ciudadano {i}");

            // OPERACIONES
            HashSet<string> ambasDosis = new HashSet<string>(pfizer);
            ambasDosis.IntersectWith(astraZeneca); // Intersección

            HashSet<string> soloPfizer = new HashSet<string>(pfizer);
            soloPfizer.ExceptWith(astraZeneca); // Diferencia

            HashSet<string> soloAstraZeneca = new HashSet<string>(astraZeneca);
            soloAstraZeneca.ExceptWith(pfizer); // Diferencia

            HashSet<string> vacunados = new HashSet<string>(pfizer);
            vacunados.UnionWith(astraZeneca); // Unión
            HashSet<string> noVacunados = new HashSet<string>(ciudadanos);
            noVacunados.ExceptWith(vacunados); // Diferencia/Complemento

            // MOSTRAR
            Console.WriteLine("REPORTE DE VACUNACIÓN");
            Console.WriteLine("---------------------");
            Console.WriteLine($"No vacunados: {noVacunados.Count}");
            Console.WriteLine($"Ambas dosis: {ambasDosis.Count}");
            Console.WriteLine($"Solo Pfizer: {soloPfizer.Count}");
            Console.WriteLine($"Solo AstraZeneca: {soloAstraZeneca.Count}");
        }
    }
}