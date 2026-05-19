using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EjerciciosRazor.Pages
{
    public class BinomioModel : PageModel
    {
        [BindProperty]
        public int A { get; set; }

        [BindProperty]
        public int B { get; set; }

        [BindProperty]
        public int X { get; set; }

        [BindProperty]
        public int Y { get; set; }

        [BindProperty]
        public int N { get; set; }

        public double? Resultado { get; set; }

        public void OnPost()
        {
            Resultado = Math.Pow((A * X) + (B * Y), N);
        }
    }
}