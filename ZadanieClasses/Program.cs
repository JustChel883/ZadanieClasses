using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZadanieClasses
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Задание 1:\n");


            House my = new House();
            my.adress = "Жуковского 106";
            my.square = "Ленина";
            my.roomnumber = 2;
            my.price = 1000;
            my.Print();
            Console.WriteLine("Кликните для перехода к заданию 2");
            Console.ReadKey();
            Console.Clear();
            Console.WriteLine("Задание 2:\n");

            
            House house1 = new House();
            Console.WriteLine("1. Дом, созданный конструктором по умолчанию:");
            house1.Print();

            
            House house2 = new House("Жуковского 106", "Ленина", 2, 1000);
            Console.WriteLine("2. Дом, созданный конструктором со всеми параметрами:");
            house2.Print();

            
            House house3 = new House("Пушкина 15", 1500);
            Console.WriteLine("3. Дом, созданный конструктором с частичными параметрами:");
            house3.Print();

            Console.WriteLine("Нажмите любую клавишу для выхода...");
            Console.ReadKey();


            Console.WriteLine("Кликните для перехода к заданию 3");
            Console.ReadKey();
            Console.Clear();
            Console.WriteLine("Задание 3:\n");


            ImprovedHouse myHouse = new ImprovedHouse("Ленина 10", "Большая", 3, 200);

      
            Console.WriteLine("1. Метод ShowInfo():");
            myHouse.ShowInfo();

  
            Console.WriteLine("\n2. Метод IsExpensive():");
            bool expensive = myHouse.IsExpensive();
            if(expensive == true)
            {
                Console.WriteLine("Да, дорогой");
            }
            else
            {
                Console.WriteLine("Не, дешевый");
            }


            Console.WriteLine("\n3. Метод MakeCheaper():");
            Console.WriteLine($"Цена до: {myHouse.price}");
            myHouse.MakeCheaper();
            Console.WriteLine($"Цена после: {myHouse.price}");


            Console.WriteLine("Кликните для перехода к заданию 4");
            Console.ReadKey();
            Console.Clear();
            Console.WriteLine("Задание 4:\n");

            
            Triangle t = new Triangle();
            Square s = new Square();

            
            Console.WriteLine($"Треугольник:{t.GetArea()}");
            Console.WriteLine($"Квадрат: {s.GetArea()}");

            Console.WriteLine("Кликните для перехода к заданию 5");
            Console.ReadKey();
            Console.Clear();
            Console.WriteLine("Задание 5:\n");


            Console.WriteLine("Начальное состояние:");
            GameManager.ShowInfo();

            Console.WriteLine("\nДобавляем очки:");
            GameManager.AddScore(100);  
            GameManager.AddScore(50);   

            Console.WriteLine("После добавления очков:");
            GameManager.ShowInfo();

            Console.WriteLine("\nПовышаем уровень:");
            GameManager.NextLevel();
            GameManager.ShowInfo();

            Console.WriteLine("\nЕще очков:");
            GameManager.AddScore(200);
            GameManager.ShowInfo();

            
            Console.WriteLine("\nКонец!");

            Console.ReadKey();
        }
    }
}