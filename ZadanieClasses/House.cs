using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace ZadanieClasses
{
    class House
    {

        public string adress;
        public string square;
        public int roomnumber;
        public int price;

        public void Print()
        {
            Console.WriteLine($"Адрес: {adress}\nПлощадь: {square} \nНомер комнаты:{roomnumber} \nЦена: {price}");
        }

        
        public House()
        {
            adress = "Не указан";
            square = "Не указана";
            roomnumber = 0;
            price = 0;
        }

        
        public House(string adress, string square, int roomnumber, int price)
        {
            this.adress = adress;
            this.square = square;
            this.roomnumber = roomnumber;
            this.price = price;
        }

        
        public House(string adress, int price)
        {
            this.adress = adress;
            this.square = "Стандартная";
            this.roomnumber = 1;
            this.price = price;
        }
    }
}
