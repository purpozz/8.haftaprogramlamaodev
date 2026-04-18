using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbstrackSinifileSekillerinAlanHesabi
{

    
       
        public abstract class Sekil
        {
            public abstract double Alan();
        }
        public class Daire : Sekil
        {
            public double Yaricap { get; set; }
            public override double Alan()
            {
                return Math.PI * Yaricap * Yaricap;
            }
        }
        public class Dikdortgen : Sekil
        {
            public double KisaKenar { get; set; }
            public double UzunKenar { get; set; }
            public override double Alan()
            {
                return KisaKenar * UzunKenar;
            }
        }
        class Program
        {
            static void Main(string[] args)
            {
                Console.WriteLine("--- ABSTRACT SINIF İLE ALAN HESABI ---\n");
                Sekil daireNesnesi = new Daire { Yaricap = 5 };
                Sekil dikdortgenNesnesi = new Dikdortgen { KisaKenar = 6, UzunKenar = 8 };
                Console.WriteLine($"Dairenin Alanı (Yarıçap: 5) : {daireNesnesi.Alan():N2}");
                Console.WriteLine($"Dikdörtgenin Alanı (6x8)    : {dikdortgenNesnesi.Alan()}");
                Console.ReadLine();
            }
        }
    }

    

