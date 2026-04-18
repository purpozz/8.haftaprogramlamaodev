using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DovuscuKarakterlerUygulamasi
{
 
    

        public class Oyuncu
        {
            public string Ad { get; set; }

  
            public virtual void Dovus()
            {
                Console.WriteLine("Sıradan bir dövüş stili kullanıyor.");
            }
        }


  
        public class DemirYumruk : Oyuncu
        {
            public DemirYumruk()
            {
                Ad = "Demir Yumruk";
            }

 
            public override void Dovus()
            {
                Console.WriteLine($"{Ad} saldırıyor: Çok sert ve hızlı yumruk atar, rakibin zırhını kırar!");
            }
        }


        public class UcanTekme : Oyuncu
        {
            public UcanTekme()
            {
                Ad = "Uçan Tekme";
            }


            public override void Dovus()
            {
                Console.WriteLine($"{Ad} saldırıyor: Havada süzülür, menzili uzundur ve çok iyi tekme atar!");
            }
        }

       
        class Program
        {
            static void Main(string[] args)
            {
                Console.WriteLine("--- DÖVÜŞ ARENASINA HOŞ GELDİNİZ ---\n");

                Oyuncu karakter1 = new DemirYumruk();
                Oyuncu karakter2 = new UcanTekme();
                Oyuncu acemiKarakter = new Oyuncu();
                Console.WriteLine("1. Karakter Hamlesi:");
                karakter1.Dovus();
                Console.WriteLine("\n2. Karakter Hamlesi:");
                karakter2.Dovus();
               Console.WriteLine("\nAcemi Karakter Hamlesi:");
                acemiKarakter.Dovus();
                Console.ReadLine();
            }
        }
    }

    

