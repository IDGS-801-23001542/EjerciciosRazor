using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EjerciciosRazor.Pages
{
    public class CesarModel : PageModel
    {
        [BindProperty]
        public string Mensaje { get; set; } = "";

        [BindProperty]
        public int N { get; set; }

        public string? Resultado { get; set; }

        private readonly char[] Alfabeto =
            { 'A', 'B', 'C', 'D', 'E', 'F', 'G', 'H', 'I', 'J', 'K', 'L', 'M',
              'N', 'O', 'P', 'Q', 'R', 'S', 'T', 'U', 'V', 'X', 'Y', 'Z' };

        public void OnPost(string accion)
        {
            int movimiento = accion == "codificar" ? N : -N;
            Resultado = ProcesarMensaje(Mensaje.ToUpper(), movimiento);
        }

        private string ProcesarMensaje(string texto, int movimiento)
        {
            string resultado = "";

            foreach (char letra in texto)
            {
                int posicion = Array.IndexOf(Alfabeto, letra);

                if (posicion == -1)
                {
                    resultado += letra;
                }
                else
                {
                    int nuevaPosicion = (posicion + movimiento) % Alfabeto.Length;

                    if (nuevaPosicion < 0)
                    {
                        nuevaPosicion += Alfabeto.Length;
                    }

                    resultado += Alfabeto[nuevaPosicion];
                }
            }

            return resultado;
        }
    }
}