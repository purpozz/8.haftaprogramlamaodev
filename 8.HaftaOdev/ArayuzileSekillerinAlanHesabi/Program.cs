using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArayuzileSekillerinAlanHesabi
{
 
    
        public interface ISekil
        {
            double Alan();
        }
        public class Daire : ISekil
        {
            public double Yaricap { get; set; }
            public double Alan()
            {
                return Math.PI * Yaricap * Yaricap;
            }
        }
        public class Dikdortgen : ISekil
        {
            public double KisaKenar { get; set; }
            public double UzunKenar { get; set; }
            public double Alan()
            {
                return KisaKenar * UzunKenar;
            }
        }
        class Program
        {
            static void Main(string[] args)
            {
                Console.WriteLine("--- ARAYÜZ (INTERFACE) İLE ALAN HESABI ---\n");

                ISekil daireNesnesi = new Daire { Yaricap = 4 };
                ISekil dikdortgenNesnesi = new Dikdortgen { KisaKenar = 5, UzunKenar = 10 };
                Console.WriteLine($"Dairenin Alanı (Yarıçap: 4) : {daireNesnesi.Alan():N2}");
                Console.WriteLine($"Dikdörtgenin Alanı (5x10)   : {dikdortgenNesnesi.Alan()}");
                Console.ReadLine();
            }
        }
    }

    

