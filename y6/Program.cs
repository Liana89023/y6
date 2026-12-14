namespace Домашнее_задание
{
    class Movie
    {
        public string Title { get; set; }
        public string Genre { get; set; }
        public double Rating { get; set; }

        public Movie() : this("Без названия", "Неизвестен", 0) { }
        public Movie(string title) : this(title, "Неизвестен", 0) { }

        public Movie(string title, string genre, double rating)
        {
            Title = title;
            Genre = genre;
            Rating = rating;
        }

        public void PrintInfo()
        {
            Console.WriteLine($"Название: {Title}, жанр: {Genre}, рейтинг: {Rating}");
        }
    }

    class Device
    {
        public string Name { get; set; }

        public void TurnOn()
        {
            Console.WriteLine("Устройство включено.");
        }

        public virtual void Beep()
        {
            Console.WriteLine("Устройство подаёт сигнал.");
        }
    }

    class Kettle : Device
    {
        public void Boil()
        {
            Console.WriteLine("Чайник кипятит воду.");
        }

        public override void Beep()
        {
            Console.WriteLine("Чайник пикнул: пи-пи!");
        }
    }

    class Toaster : Device
    {
        public void Toast()
        {
            Console.WriteLine("Тостер поджаривает хлеб.");
        }

        public override void Beep()
        {
            Console.WriteLine("Тостер пикнул: динь!");
        }
    }

    class Program
    {
        static void Main()
        {
            var m1 = new Movie();
            var m2 = new Movie("Матрица");
            var m3 = new Movie("Начало", "Фантастика", 9);
            m1.PrintInfo();
            m2.PrintInfo();
            m3.PrintInfo();

            var kettle = new Kettle();
            kettle.Name = "Redmond";
            kettle.TurnOn();
            kettle.Boil();

            var toaster = new Toaster();
            toaster.Name = "philips";
            toaster.TurnOn();
            toaster.Toast();

            var k = new Kettle();
            var t = new Toaster();
            k.Beep();
            t.Beep();
        }
    }
}
