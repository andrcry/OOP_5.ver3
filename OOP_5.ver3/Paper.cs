namespace Lab5_Version3
{
    public class Paper
    {
        public string Title { get; set; }
        public int PagesCount { get; set; }
        public int ReferencesCount { get; set; }
        public double UniquenessLevel { get; set; }

        // Звичайний конструктор
        public Paper(string title, int pages, int references, double uniqueness)
        {
            Title = title;
            PagesCount = pages;
            ReferencesCount = references;
            UniquenessLevel = uniqueness;
        }

        // КОНСТРУКТОР КОПІЇ
        // Приймає інший об'єкт Paper і копіює його дані
        public Paper(Paper originalPaper)
        {
            Title = originalPaper.Title + " (Копія)"; // Додаємо маркер для наочності
            PagesCount = originalPaper.PagesCount;

            // За умовою завдання №7: без посилань та унікальності (обнуляємо)
            ReferencesCount = 0;
            UniquenessLevel = 0.0;
        }
    }
}