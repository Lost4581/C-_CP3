namespace CP3_3year
{
    internal class Book<T>
    {
        private T _id;
        private string _name;
        private int _pagesCount;
        private string _author;

        public Book(T id, string name, string author, int pagesCount)
        {
            _id = id;
            _name = name;
            _author = author;
            _pagesCount = pagesCount;
        }

        public override string ToString() => $"{_id} {_name}, {_author}, {_pagesCount} страниц";
    }
}
