using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PolimorfizmIleAlanHesabi
{



    
      
        public class Sekil
        {
            public double Genislik { get; set; }
            public double Yukseklik { get; set; }

            public virtual double Alan()
            {
                Console.WriteLine("Tanımsız şekil alanı hesaplanamaz.");
                return 0;
            }
        }

    
        public class Ucgen : Sekil
        {
            public override double Alan()
            {
                return (Genislik * Yukseklik) / 2;
            }
        }
        public class Kare : Sekil
        {
            public override double Alan()
            {
                return Genislik * Genislik;
            }
        }
        public class Dikdortgen : Sekil
        {
            public override double Alan()
            {
                return Genislik * Yukseklik;
            }
        }
        class Program
        {
            static void Main(string[] args)
            {
                Console.WriteLine("--- POLİMORFİZM İLE ALAN HESABI ---\n");
                Sekil ucgenObj = new Ucgen { Genislik = 10, Yukseklik = 5 };
                Sekil kareObj = new Kare { Genislik = 4, Yukseklik = 4 };
                Sekil dikdortgenObj = new Dikdortgen { Genislik = 5, Yukseklik = 8 };
                Console.WriteLine($"Üçgenin Alanı: {ucgenObj.Alan()}");
                Console.WriteLine($"Karenin Alanı: {kareObj.Alan()}");
                Console.WriteLine($"Dikdörtgenin Alanı: {dikdortgenObj.Alan()}");
                Console.ReadLine();
            }
        }
    }

    

