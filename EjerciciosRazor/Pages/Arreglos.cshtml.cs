using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EjerciciosRazor.Pages
{
    public class ArreglosModel : PageModel
    {
        public int[] Numeros { get; set; } = new int[20];
        public int[] Ordenados { get; set; } = new int[20];
        public int Suma { get; set; }
        public double Promedio { get; set; }
        public List<int> Moda { get; set; } = new List<int>();
        public double Mediana { get; set; }

        public void OnGet()
        {
            Random random = new Random();

            for (int i = 0; i < Numeros.Length; i++)
            {
                Numeros[i] = random.Next(0, 101);
            }

            Suma = Numeros.Sum();
            Promedio = Numeros.Average();

            Ordenados = Numeros.OrderBy(n => n).ToArray();

            var grupos = Numeros.GroupBy(n => n);
            int maxRepeticiones = grupos.Max(g => g.Count());

            Moda = grupos
                .Where(g => g.Count() == maxRepeticiones)
                .Select(g => g.Key)
                .OrderBy(n => n)
                .ToList();

            Mediana = (Ordenados[9] + Ordenados[10]) / 2.0;
        }
    }
}