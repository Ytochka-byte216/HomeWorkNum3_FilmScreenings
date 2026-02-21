using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RazorPages_HomeWork3;

namespace RazorPages_HomeWork3.Pages
{
    public class IndexModel : PageModel
    {
        public void OnGet()
        {
        }
        public List<Film> Films { get; set; }
        public IndexModel()
        {
            Films = new List<Film>();

            // Добавляем фильмы с конструктором (очень компактно!)
            Films.Add(new Film(
                "Аватар: Путь воды",
                "Джеймс Кэмерон",
                "Фантастика",
                "Продолжение истории о мире Пандоры",
                new List<Film.Session>
                {
                new Film.Session(DateTime.Today.AddHours(10), 1, 300),
                new Film.Session(DateTime.Today.AddHours(14), 1, 350),
                new Film.Session(DateTime.Today.AddHours(18), 2, 400)
                }
            ));

            Films.Add(new Film(
                "Оппенгеймер",
                "Кристофер Нолан",
                "Драма",
                "История создателя атомной бомбы",
                new List<Film.Session>
                {
                new Film.Session(DateTime.Today.AddHours(12), 3, 350),
                new Film.Session(DateTime.Today.AddHours(16), 3, 400),
                new Film.Session(DateTime.Today.AddHours(20), 4, 450)
                }
            ));
        }
    }
}
