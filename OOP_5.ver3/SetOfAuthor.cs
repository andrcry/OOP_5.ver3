using Lab5_Version2;

namespace Lab5_Version3
{
    public class SetOfAuthor
    {
        // Прихований масив авторів
        private Author[] _authors;

        public SetOfAuthor(int size)
        {
            _authors = new Author[size];
        }

        // Властивість для отримання розміру (знадобиться в циклі)
        public int Length => _authors.Length;

        // ІНДЕКСАТОР
        // Завдяки йому ми зможемо писати mySet[0] замість mySet.GetAuthor(0)
        public Author this[int index]
        {
            get
            {
                if (index >= 0 && index < _authors.Length)
                    return _authors[index];
                return null; // Якщо індекс вийшов за межі
            }
            set
            {
                if (index >= 0 && index < _authors.Length)
                    _authors[index] = value;
            }
        }
    }
}