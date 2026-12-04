namespace Lab3Uml
{
    internal class LibraryBook
    {
        public string Title { get; }
        public string Author { get; }
        public bool IsBorrowed { get; private set; }

        public LibraryBook(string title, string author)
        {
            Title = title;
            Author = author;
        }

        public bool Borrow()
        {
            if (IsBorrowed)
            {
                return false;
            }

            IsBorrowed = true;
            return true;
        }

        public bool Return()
        {
            if (!IsBorrowed)
            {
                return false;
            }

            IsBorrowed = false;
            return true;
        }
    }
}
