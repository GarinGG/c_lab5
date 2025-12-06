namespace Nazarenko_IRSPO_Laba5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //SayHello();
            //Game();
            //Lang();
            //Console.Write("Как тебяч зовут?\nВведи свое имя:");
            //string? name1 = Console.ReadLine();
            //Print($"Твое имя {name1}");
            //Sum(10, 20);
            //Console.Write("Введите первое число: ");
            //int a = Convert.ToInt32(Console.ReadLine());
            //Console.Write("Введите второе число: ");
            //int b = Convert.ToInt32(Console.ReadLine());
            //Sum(a, b);
            //Person("Александр");
            //Person("Иван", 30);
            //Person("Дмитрий", 20, "МГУ");


            //void SayHello()
            //{
            //    Console.WriteLine("Hello");
            //}
            //void SayHelloShort() => Console.WriteLine("Hello");
            //void Game()
            //{
            //    string myGame = "GTA V";
            //    Console.WriteLine(myGame);
            //}
            //void Lang(){
            //    Console.Write("Ваше имя:");
            //    string? name = Console.ReadLine();
            //    Console.Write("Ваш язык:");
            //    string? lan = Console.ReadLine();
            //    void Ru() => Console.WriteLine($"Привет {name}");
            //    void En() => Console.WriteLine($"Hello {name}");
            //    void De() => Console.WriteLine($"Guten tag {name}");
            //    switch (lan)
            //    {
            //        case "инглиш": En(); break;
            //        case "ру": Ru(); break;
            //        case "немец": De(); break;
            //    }
            //}
            //void Print(string message)
            //{
            //    Console.WriteLine(message);
            //}
            //void Sum(int x, int y)
            //{
            //    int result = x + y;
            //    Console.WriteLine($"{x} + {y} = {result}");
            //}
            //void Person(string name, int age = 18, string vuz = "ВолГУ")
            //{
            //    Console.WriteLine($"Имя: {name}\nВозраст: {age}\nВуз: {vuz}\n");
            //}





            //Console.WriteLine(GetMessage());
            //Sum(10, 20);
            //int number = Convert.ToInt32(Console.ReadLine());
            //CheckValue(number);
            //PrintMessage(GetMessage());
            //PrintPerson("Алексей", 32);


            //string GetMessage()
            //{
            //    return "Hello";
            //}
            //static int Sum(int a, int b)
            //{
            //    return a + b;
            //}
            //void CheckValue(int number)
            //{
            //    if (number < 0)
            //    {
            //        Console.WriteLine("Отрицательное число");
            //        return;
            //    }
            //    Console.WriteLine("Положительное число");
            //}
            //void PrintMessage(string message)
            //{
            //    Console.WriteLine(message);
            //}
            //string GetMessageShort() => "hello";
            //int SumShort(int x, int y) => x + y;
            //void PrintPerson(string name, int age)
            //{
            //    if (age > 120 || age < 1)
            //    {
            //        Console.WriteLine("Недопустимый возраст");
            //        return;
            //    }
            //    Console.WriteLine($"Имя: {name}  Возраст: {age}");
            //}




            //Random random = new Random();
            //int number = random.Next(0, 100);
            //Console.WriteLine($"Случайное число: {number}");
            //double randomDouble = random.NextDouble();
            //Console.WriteLine($"Случайное число: {randomDouble}");





            //ShowWelcomeMessage();
            //string currentWeather = GetWeather();
            //Console.WriteLine($"Погода на сегодня: {currentWeather}");
            //ShowGoodbyeMessage();

            //void ShowWelcomeMessage() => Console.WriteLine("Добро пожаловать в консольный прогноз погоды!");
            //void ShowGoodbyeMessage() => Console.WriteLine("Спасибо за использование нашего прогноза! Хорошего дня!");
            //string GetWeather()
            //{
            //    string[] weathers = ["Солнечно", "Облачно", "Дождь", "Снег", "Гроза"];
            //    Random random = new Random();
            //    int index = random.Next(weathers.Length);
            //    return weathers[index];
            //}


            //int factorial4 = Factorial(4);
            //int factorial5 = Factorial(5);
            //int factorial6 = Factorial(6);

            //Console.WriteLine($"Факториал числа 4 = {factorial4}");
            //Console.WriteLine($"Факториал числа 5 = {factorial5}");
            //Console.WriteLine($"Факториал числа 6 = {factorial6}");


            //static int Factorial(int n)
            //{
            //    if (n == 1) return 1;
            //    return n * Factorial(n - 1);
            //}





            //void Compare(int[] numbers1, int[] numbers2)
            //{
            //    int numbers1Sum = numbers1.Sum();
            //    int numbers2Sum = numbers2.Sum();

            //    if (numbers1Sum > numbers2Sum)
            //    {
            //        Console.WriteLine("Сумма чисел из массива numbers1 больше");
            //    }
            //    else if (numbers1Sum < numbers2Sum)
            //    {
            //        Console.WriteLine("Сумма чисел из массива numbers2 больше");
            //    }
            //    else
            //    {
            //        Console.WriteLine("Суммы чисел обоих массивов равны");
            //    }
            //}
            //int[] numbers1 = [1, 2, 3];
            //int[] numbers2 = [3, 4, 5, 6, 7];
            //Compare(numbers1, numbers2);
            //int numbers1Sum = 0; 
            //foreach (int number in numbers1)
            //{ 
            //    numbers1Sum += number; 
            //}
            //oid Compare(int[] numbers1, int[] numbers2)
            //{
            //    int numbers1Sum = Sum(numbers1); 
            //    int numbers2Sum = Sum(numbers2); 

            //    if (numbers1Sum > numbers2Sum)
            //    {
            //        Console.WriteLine("Сумма чисел из массива numbers1 больше");
            //    }
            //    else if (numbers1Sum < numbers2Sum)
            //    {
            //        Console.WriteLine("Сумма чисел из массива numbers2 больше");
            //    }
            //    else
            //    {
            //        Console.WriteLine("Суммы чисел обоих массивов равны");
            //    }
            //}

            //int Sum(int[] numbers)
            //{
            //    int result = 0; 
            //    foreach (int number in numbers)
            //    { 
            //        result += number; 
            //    }
            //    return result; 
            //}



            int[] numbers1 = { -3, -2, -1, 0, 1, 2, 3 };
            int[] numbers2 = { 3, -4, 5, -6, 7 };
            int Sum(int[] numbers)
            {
                int limit = 0;
                int result = 0;

                foreach (int number in numbers)
                {
                    if (IsPassed(number, limit))
                    {
                        result += number;
                    }
                }
                return result;
            }
            bool IsPassed(int number, int limit)
            {
                return number > limit;
            }
            

            Console.WriteLine(Sum(numbers1));
            Console.WriteLine(Sum(numbers2));
            static bool IsPassed(int number, int lim)
            {
                return number > lim;
            }
            foreach (int number in numbers)
            {
                if (IsPassed(number, limit)) result += number;
            }
            
        }

    }
}
