using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EjerciciosRazor.Pages
{
    public class IMCModel : PageModel
    {
        [BindProperty]
        public double Peso { get; set; }

        [BindProperty]
        public double Altura { get; set; }

        public double IMC { get; set; }
        public string? Resultado { get; set; }
        public string? Recomendacion { get; set; }

        public void OnPost()
        {
            IMC = Peso / (Altura * Altura);

            if (IMC < 18)
            {
                Resultado = "Peso Bajo";
                Recomendacion = "Se recomienda mejorar la alimentación y consultar a un especialista.";
            }
            else if (IMC < 25)
            {
                Resultado = "Peso Normal";
                Recomendacion = "Mantén tus hábitos saludables.";
            }
            else if (IMC < 27)
            {
                Resultado = "Sobrepeso";
                Recomendacion = "Se recomienda mejorar la alimentación y realizar actividad física.";
            }
            else if (IMC < 30)
            {
                Resultado = "Obesidad grado I";
                Recomendacion = "Es recomendable acudir con un especialista.";
            }
            else if (IMC < 40)
            {
                Resultado = "Obesidad grado II";
                Recomendacion = "Se recomienda atención médica y cambios en el estilo de vida.";
            }
            else
            {
                Resultado = "Obesidad grado III";
                Recomendacion = "Es importante recibir atención médica profesional.";
            }
        }
    }
}