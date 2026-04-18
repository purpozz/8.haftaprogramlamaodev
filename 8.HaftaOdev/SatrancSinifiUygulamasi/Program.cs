using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SatrancSinifiUygulamasi
{
    
    
       
        public class Satranc
        {
        
            public string Ad { get; set; }
            public string Renk { get; set; }
            public string Konum { get; set; }


            public virtual void BilgiYazdir()
            {
                Console.WriteLine($"Taş: {Ad} | Renk: {Renk} | Konum: {Konum}");
            }

            public virtual void HareketKurali()
            {
                Console.WriteLine("Satranç taşı hareket eder.");
            }
        }

        public class Piyon : Satranc
    {
            public bool IlkHamleMi { get; set; }

            public Piyon()
            {
                Ad = "Piyon"; 
            }

            public override void HareketKurali()
            {
                if (IlkHamleMi)
                    Console.WriteLine("Özel Hareket: İleriye doğru 2 kare veya 1 kare gidebilir.");
                else
                    Console.WriteLine("Özel Hareket: İleriye doğru sadece 1 kare gidebilir.");
            }
        }


        public class Kale : Satranc
        {
            public Kale()
            {
                Ad = "Kale";
            }

            public override void HareketKurali()
            {
                Console.WriteLine("Özel Hareket: Yatay ve dikey yönde istediği kadar kare gidebilir.");
            }
        }


        public class Fil : Satranc
        {
            public Fil()
            {
                Ad = "Fil";
            }

            public override void HareketKurali()
            {
                Console.WriteLine("Özel Hareket: Sadece çapraz yönde istediği kadar kare gidebilir.");
            }
        }

 
        public class Vezir : Satranc
        {
            public Vezir()
            {
                Ad = "Vezir";
            }

            public override void HareketKurali()
            {
                Console.WriteLine("Özel Hareket: Yatay, dikey ve çapraz yönde istediği kadar kare gidebilir.");
            }
        }


        class Program
        {
            static void Main(string[] args)
            {
                Console.WriteLine("--- SATRANÇ TAŞLARI BİLGİ SİSTEMİ ---\n");


                Piyon beyazPiyon = new Piyon { Renk = "Beyaz", Konum = "E2", IlkHamleMi = true };
                Kale siyahKale = new Kale { Renk = "Siyah", Konum = "A8" };
                Fil beyazFil = new Fil { Renk = "Beyaz", Konum = "C1" };
                Vezir siyahVezir = new Vezir { Renk = "Siyah", Konum = "D8" };
                beyazPiyon.BilgiYazdir();
                beyazPiyon.HareketKurali();
                Console.WriteLine("-----------------------------------");

                siyahKale.BilgiYazdir();
                siyahKale.HareketKurali();
                Console.WriteLine("-----------------------------------");

                beyazFil.BilgiYazdir();
                beyazFil.HareketKurali();
                Console.WriteLine("-----------------------------------");

                siyahVezir.BilgiYazdir();
                siyahVezir.HareketKurali();
                Console.WriteLine("-----------------------------------");

                Console.ReadLine();
            }
        }
    }

    

