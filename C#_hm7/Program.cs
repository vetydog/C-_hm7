namespace C__hm7
{
        internal class Program
    {
        
        static void Main(string[] args)
        {
            //Task 1
            Product p = new Product("Phone", 500, 75);

            p.Show();

            p.Discount(120.50);

            p.Show();

            //Task 2
            Device kettle = new Kettle("Чайник", "Електричний чайник для кип'ятіння води");
            Device microwave = new Microwave("Мікрохвильовка", "Пристрій для швидкого розігріву їжі");
            Device car = new Car("Автомобіль", "Транспортний засіб з двигуном");
            Device ship = new Steamboat("Пароплав", "Водний транспорт для перевезень");

            Device[] devices = { kettle, microwave, car, ship };

            foreach (var d in devices)
            {
                d.Show();
                d.Desc();
                d.Sound();
                Console.WriteLine();
            }
            //Task 3
            MusicalInstrument violin = new Violin(
            "Скрипка",
            "Смичковий музичний інструмент високого звучання",
            "Скрипка з'явилась у Європі в XVI столітті"
        );

            MusicalInstrument trombone = new Trombone(
                "Тромбон",
                "Мідний духовий інструмент з висувною трубкою",
                "Тромбон виник у XV столітті в Європі"
            );

            MusicalInstrument ukulele = new Ukulele(
                "Укулеле",
                "Маленький струнний інструмент з Гаваїв",
                "Укулеле з’явилось у XIX столітті на Гаваях"
            );

            MusicalInstrument cello = new Cello(
                "Віолончель",
                "Великий смичковий інструмент з глибоким звучанням",
                "Віолончель сформувалась у XVI–XVII століттях"

            );

            MusicalInstrument[] instruments =
            {
            violin,
            trombone,
            ukulele,
            cello
        };

            foreach (var i in instruments)
            {
                i.Show();
                i.Desc();
                i.Sound();
                i.History();
                Console.WriteLine("----------------------");
            }

            //Task 4
            Worker[] workers =
       {
            new President("Іван"),
            new Security("Петро"),
            new Manager("Олена"),
            new Engineer("Андрій")
        };

            foreach (var w in workers)
            {
                w.Print();
            }

            //Task 5
            Course course = new Course("C# Basics", 40);
            OnlineCourse online = new OnlineCourse("ASP.NET Core", 60, "Udemy");

            Console.WriteLine(course.ToString());
            Console.WriteLine(online.ToString());

            //Task 6
            Product2[] products = {new Electronics("Laptop", 1000),
            new Electronics("Phone", 500),
            new Furniture("Chair", 200),
            new Furniture("Table", 400)
            };
            foreach (var t in products)
            {
                t.Print();
            }


        }
    }
}
