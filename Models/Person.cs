namespace OnlineStores.Models
{
    public abstract class Person : IEntity
    {
        private readonly int id;
        private string name;

        public int Id
        {
            get { return id; }
        }

        public string Name
        {
            get { return name; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    name = value;
                }
            }
        }

        public Person(int id, string name)
        {
            this.id = id;
            Name = name;
        }

        public abstract void DisplayInfo();
    }
}