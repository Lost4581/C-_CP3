namespace CP3_3year
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Задание 1

            Task1 task1 = new();
            task1.FillList(15);
            Console.WriteLine(task1.CalculateSum());

            Console.WriteLine("");

            //Задание 2

            Book<string> book1 = new Book<string>("261", "Маленький принц", "Антуан де Сент-Экзюпери", 93);
            Book<int> book2 = new Book<int>(111, "Мёртвые души", "Н. В. Гоголь", 206);

            Console.WriteLine(book1.ToString());
            Console.WriteLine(book2.ToString());

            Console.WriteLine("");

            //Задание 3

            var task3Int = new Task3<int>(7);
            var task3Book = new Task3<Book<int>>(book2);

            Console.WriteLine(task3Int.Value);
            Console.WriteLine(task3Book.Value);

            task3Int.Reset();
            task3Book.Reset();

            Console.WriteLine(task3Int.Value);
            Console.WriteLine(task3Book.Value);

            Console.WriteLine("");

            //Задание 4

            var circle1 = new Circle<int>(1, 1, 5);
            var circle2 = new Circle<string>(1, 1, "7");
            var circle3 = new Circle<double>(1, 1, 3.2);
            var circle4 = new Circle<float>(1, 1, 2.4f);

            circle1.SetRadius(14);       
            circle2.SetRadius("5");     
            circle3.SetRadius(3.1);      
            circle4.SetRadius(9.5f);

            Console.WriteLine("Радиусы");
            Console.WriteLine(circle1.Radius);
            Console.WriteLine(circle2.Radius);
            Console.WriteLine(circle3.Radius);
            Console.WriteLine(circle4.Radius);

            Console.WriteLine("Площади");
            Console.WriteLine(circle1.Area);
            Console.WriteLine(circle2.Area);
            Console.WriteLine(circle3.Area);
            Console.WriteLine(circle4.Area);

            Console.WriteLine("");

            //Задание 5

            var rectangle1 = new Rectangle<string, int>(0, 0, "4", 2);
            var rectangle2 = new Rectangle<double, float>(1.5, 2.5, 2.5, 3.3f);
            var rectangle3 = new Rectangle<string, float>(-2, 3, "3", 4.2f);

            Console.WriteLine("MinPoint");
            Console.WriteLine(rectangle1.MinPoint);
            Console.WriteLine(rectangle2.MinPoint);
            Console.WriteLine(rectangle3.MinPoint);

            Console.WriteLine("MaxPoint");
            Console.WriteLine(rectangle1.MaxPoint);
            Console.WriteLine(rectangle2.MaxPoint);
            Console.WriteLine(rectangle3.MaxPoint);
        }
    }
}
