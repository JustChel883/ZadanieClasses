using System;

namespace ZadanieClasses
{
    class ImprovedHouse : House
    {
        
        public ImprovedHouse(string adress, string square, int roomnumber, int price)
            : base(adress, square, roomnumber, price)
        {
        }

        
        public void ShowInfo()
        {
            Console.WriteLine($"Домик по адресу: {adress}");
        }

        
        public bool IsExpensive()
        {
            return price > 1000; 
        }

        
        public void MakeCheaper()
        {
            price = price - 100;
        }
    }
}