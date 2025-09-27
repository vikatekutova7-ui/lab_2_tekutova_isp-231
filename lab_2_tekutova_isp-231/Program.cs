//namespace Tekutova_Vika_ISP_231_Lab2
//{
//    internal class Program
//    {
//        static void Main(string[] args)
//        {
//            Console.WriteLine("Hello, World!");
//        }
//    }
//}
//double a = 10;
//double b = 3;
//double c = a/b;
//Console.WriteLine($"переменная с = {c}");
//double x = 10 / 3;
//Console.WriteLine($"переменная x = {x}");
//int x1 = 4;
//int y1 = |++x1;
//Console.WriteLine($"x1={x1}, y1={y1}");
//int x2 = 4;
//int y2 = x2++;
//Console.WriteLine($"x2 = {x2}, y2 = {y2}");
//int x1 = 1;
//Console.WriteLine(x1++ + ++x1);
//int x = 10 / 5 * 2;
//Console.WriteLine(x); // cпервым идет деление, ыторым умножение, как и по правилам математики
//double a = 0.1;
//double b = 0.2;
//double c = a + b;
//double d = = 0.3;
//Console.WriteLine(c == d);
//decimal x = 0.1m;
//decimal y = 0.2m;
//decimal yz = x+y;
//decimal e = 0.3m;
//Console.WriteLine(z == e);
//int a = 25;
//int b = 17;
//Console.WriteLine(a == b);
//int a = 45;
//int b = 13;
//Console.WriteLine(a != b);
//Console.WriteLine(a != 45);
//int a = 45;
//int b = 13;
//Console.WriteLine(a < b);
//int a = 45;
//int b = 13;
//Console.WriteLine(a > b);
//int a = 45;
//int b = 13;
//Console.WriteLine(a <= b);
//int a = 45;
//int b = 13;
//Console.WriteLine(a >= b);
//bool x1 = (5 > 6) | (4 < 6);
//bool x2 = (5 > 6) | (4 > 6);
//Console.WriteLine(x1);
//Console.WriteLine(x2);
//bool x1 = (5 > 6) & (4 < 6);
//bool x2 = (5 > 6) & (4 > 6);
//Console.WriteLine(x1);
//Console.WriteLine(x2);
//bool x1 = (5 > 6) || (4 < 6);
//bool x2 = (5 > 6) || (4 > 6);
//Console.WriteLine(x1);
//Console.WriteLine(x2);
//bool x1 = (5 > 6) && (4 < 6);
//bool x2 = (5 > 6) && (4 > 6);
//Console.WriteLine(x1);
//Console.WriteLine(x2);
//bool a = true;
//bool b = !a;
//Console.WriteLine(b);
//bool x1 = (5 > 6) ^ (4 < 6);
//bool x2 = (5 > 6) ^ (4 > 6);
//Console.WriteLine(x1);
//Console.WriteLine(x2);
//int a = 10;
//byte b = (byte)(a + 30);
//byte a = 4; //0000100
//ushort b = a; //000000000000100
//ushort a = 4; 
//byte b = (byte)a;
//ushort a = 4;
//byte b = a;
//sbyte a = 4;
//short b = a;
//sbyte a = -4;
//short b = a;
//int a = 250;
//int b = 10;
//byte c = (byte)(a + b);
//double number = 1234.56789;
//Console.WriteLine("{0:F2}", number);
//Console.WriteLine("{0:C}", number);
//Console.WriteLine("{0:P}", 0.1234);
//int x;
//Console.Write("Введите целое число: ");
//string? input = Console.ReadLine();
//int number  = Convert.ToInt32(input);
//if (number > 0)
//{
//    Console.WriteLine("число положительное");
//}
//else if (number < 0)
//{
//    Console.WriteLine("число отрицательное");
//}
//else
//{
//    Console.WriteLine("это ноль");
//}
//int x = 3;
//int y = 2;
//int z = x < y ? (x + y) : (x - y);
//Console.WriteLine(z);
//string game = "dota 2";
//switch (game)
//{
//    case "dota 2":
//        Console.WriteLine("ваша игра - dota 2");
//        break;
//    case "cs":
//        Console.WriteLine("ваша игра - cs");
//        break;
//    case "minecraft":
//        Console.WriteLine("ваша игра - minecraft");
//        break;
//    default:
//        Console.WriteLine("игра не найдена");
//        break;
//}
//string game = "minecraft";
//switch (game)
//{
//    case "dota 2":
//        Console.WriteLine("ваша игра - dota 2");
//        break;
//    case "cs":
//        Console.WriteLine("ваша игра - cs");
//        break;
//    case "minecraft":
//        Console.WriteLine("ваша игра - minecraft");
//        goto case "dota 2";
//        break;
//    default:
//        Console.WriteLine("игра не найдена");
//        break;
//}
//string game = Console.ReadLine().ToLower;
//Console.WriteLine(game switch
//{
//    "dota 2" => "ваша игра - dota 2",
//    "cs" => "ваша игра - cs",
//    "minecraft" => "ваша игра - minecraft",
//    _ => "игра не найдена"
//});
//дз
//1
//Console.Write("введите число: ");
//string? input = Console.ReadLine();
//int number = Convert.ToInt32(input);
//{
//    if (number % 2 == 0)
//    {
//        Console.WriteLine($"число {number} чётное");
//    }
//    else
//    {
//        Console.WriteLine($"число {number} нечётное");
//    }
//}
//2
//Console.Write("введите пароль: ");
//string password = Console.ReadLine();
//Console.Write("подтвердите пароль: ");
//string password2 = Console.ReadLine();
//if (password == password2)
//{
//    Console.WriteLine("пароль принят");
//}
//else
//{
//    Console.WriteLine("пароль не принят");
//}
//3
//Console.Write("введите четырёхзначное число: ");
//string? input = Console.ReadLine();
//int number = Convert.ToInt32(input);
//int n1 = number / 1000;
//int n2 = (number / 100) % 10;
//int n3 = (number / 10) % 10;
//int n4 = number % 10;
//if (n1 + n4 == n2 - n3)
//{
//    Console.WriteLine("ДА");
//}
//else
//{
//    Console.WriteLine("НЕТ");
//}
//4
//Console.Write("введите ваш возраст: ");
//string? input = Console.ReadLine();
//int age = Convert.ToInt32(input);
//if (age >= 18)
//{
//    Console.WriteLine("доступ разрешен");
//}
//else
//{
//    Console.WriteLine("доступ запрещен");
//}
//5
//Console.Write("введите первое число: ");
//string ? input = Console.ReadLine();
//int number1  = Convert.ToInt32(input);
//Console.Write("введите второе число: ");
//string ? input1 = Console.ReadLine();
//int number2 = Convert.ToInt32(input);
//if (number1 < number2)
//{
//    Console.WriteLine("наименьшее число: " + number1);
//}
//else
//{
//    Console.WriteLine("наименьшее число: " + number2);
//}
//6
//Console.Write("введите первое число: ");
//string input1 = Console.ReadLine();
//double number1 = Convert.ToDouble(input1);
//Console.Write("введите второе число: ");
//string input2 = Console.ReadLine();
//double number2 = Convert.ToDouble(input2);
//Console.Write("введите операцию: ");
//string operation = Console.ReadLine();
//double res = 0;
//if (operation == "+")
//{
//    res = number1 + number2;
//}
//else if (operation == "-")
//{
//    res = number1 - number2;
//}
//else if (operation == "*")
//{
//    res = number1 * number2;
//}
//else if (operation == "/")
//{

//    res = number1 / number2;
//}
//Console.WriteLine($"{number1} {operation} {number2} = {res}");
//7
//Console.Write("введите номер дня недели: ");
//string? input = Console.ReadLine();
//int number = Convert.ToInt32(input);
//string day;
//switch (number)
//{
//    case 1:
//        day = "понедельник";
//        Console.WriteLine(day);
//        break;
//    case 2:
//        day = "вторник";
//        Console.WriteLine(day);
//        break;
//    case 3:
//        day = "среда";
//        Console.WriteLine(day); break;
//    case 4:
//        day = "четверг";
//        Console.WriteLine(day);
//        break;

//    case 5:
//        day = "пятница";
//        Console.WriteLine(day);
//        break;

//    case 6:
//        day = "суббота";
//        Console.WriteLine(day);
//        break;

//    case 7:
//        day = "воскресенье";
//        Console.WriteLine(day);
//        break;
//}
//8
//Console.Write("введите первое число: ");
//string input1 = Console.ReadLine();
//double number1 = Convert.ToDouble(input1);
//Console.Write("введите второе число: ");
//string input2 = Console.ReadLine();
//double number2 = Convert.ToDouble(input2);
//Console.Write("введите операцию: ");
//string operation = Console.ReadLine();
//double res;
//switch (operation)
//{
//    case "+":
//        res = number1 + number2;
//        Console.WriteLine($"{number1} + {number2} = {res}");
//        break;
//    case "-":
//        res = number1 - number2;
//        Console.WriteLine($"{number1} - {number2} = {res}");
//        break;
//    case "*":
//        res = number1 * number2;
//        Console.WriteLine($"{number1} * {number2} = {res}");
//        break;
//    case "/":
//        res = number1 / number2;
//        Console.WriteLine($"{number1} / {number2} = {res}");
//        break;
//}
//9
//Console.Write("введите номер уровня сложности (1,2,3): ");
//int level = Convert.ToInt32(Console.ReadLine());
//switch (level)
//{
//    case 1:
//        Console.WriteLine("вы выбрали легкий уровень");
//        break;
//    case 2:
//        Console.WriteLine("вы выбрали средний уровень");
//        break;
//    case 3:
//        Console.WriteLine("вы выбрали сложный уровень");
//        break;
//}
//10
//namespace Program //cоздание пространства, чтобы организовать код
//{
//    internal class Person //создание класса Person, который будет описывать персонажа
//    {
//        static int health = 100; //объявление переменной health, которая хранит здоровье персонажа и изначально равна 100
//        static void Main(string[] args) //главный метод, с которого начинается программа
//        {
//            Console.WriteLine("здоровье персонажа: {health}"); //показываем здоровье персонажа на экране
//            TakeDamage(30); //вызывает метод TakeDamage и передает ему значение 30, чтобы уменьшить здоровье
//        }
//        static void TakeDamage(int damage) //этот метод хранит количество урона, который персонаж получает
//        {
//            health -= damage; //уменьшаем здоровье на значение damage
//            Console.WriteLine($"персонаж получил {damage} урона. текущее здоровье: {health}"); //показываем, сколько урона получил персонаж и сколько у него здоровья
//        }
//    }
//}
//11
//Console.WriteLine("введите персонажа (воин, маг, разбойник, паладин, варвар, охотник, друид, жрец):");
//string player = Console.ReadLine().ToLower();
//switch (player)
//{
//    case "воин":
//    case "разбойник":
//    case "паладин":
//    case "варвар":
//    case "друид":
//        Console.WriteLine($"{player} - ближний боец");
//        break;

//    case "маг":
//    case "охотник":
//    case "жрец":
//        Console.WriteLine($"{player} - дальнобойщик");
//        break;
//}
//12
//Console.WriteLine("введите три целых числа:");
//int number1 = Convert.ToInt32(Console.ReadLine());
//int number2 = Convert.ToInt32(Console.ReadLine());
//int number3 = Convert.ToInt32(Console.ReadLine());
//int sum = 0;
//if (number1 > 0)
//{
//    sum += number1;
//}
//if (number2 > 0)
//{
//    sum += number2;
//}
//if (number3 > 0)
//{
//    sum += number3;
//}
//Console.WriteLine("сумма положительных чисел: " + sum);
//13
//Console.WriteLine("Вы — отважный искатель приключений, отправившийся в Темный Лабиринт,чтобы найти легендарного Dungeon Master’а. Вам предстоит пройти через несколько комнат, каждая из которых может иметь свои опасности и сокровища.");
//Console.WriteLine("Вы стоите перед первой дверью. Перед вами два пути:");
//Console.WriteLine("Путь А: Войти в комнату с огромным драконом.");
//Console.WriteLine("Путь B: Пойти по темному коридору");
//Console.Write("выберите путь: ");
//string choice = Console.ReadLine();
//if (choice == "A")
//{
//    Console.WriteLine("Вам нужно будет ответить на загадку дракона");
//    Console.WriteLine("Кто не дышит, но живет; хоть не нужно — много пьет; и в жизни, и в смерти тело как лед.");
//    string answer = Console.ReadLine().ToLower();
//    if (answer == "рыба")
//    {
//        Console.WriteLine("дракон открывает дверь в следующую комнату");
//    }
//    else
//    {
//        Console.WriteLine("игра окончена");
//    }
//}
//else if (choice == "B")
//{
//    Console.WriteLine("Вас ждет темная комната с двумя дверями:");
//    Console.Write("выберите дверь(1 или 2): ");
//    string door = Console.ReadLine();

//    if (door == "1")
//    {
//        Console.WriteLine(": За ней скрыты сокровища Dungeon Master’а");
//    }
//    else if (door == "2")
//    {
//        Console.WriteLine("За ней — ловушка с ядовитыми шипами");
//    }
//}


