using System;

namespace HesapMakinesi
{
    class Hesapm
    {
        static void Main(string[] args)
        {
            Console.WriteLine("yapacağınız işlemi giriniz(+,-,/,*)-->");
            char islem = Convert.ToChar(Console.ReadLine()!);

            int adet;
            Console.WriteLine("kaç sayı ile işlem yapacağınızı giriniz (maksimum 10 adet sayı kabul edilir)");
            adet = Convert.ToInt32(Console.ReadLine());
            if (adet < 1 || adet > 10)
            {
                Console.WriteLine("en fazla 10 adet sayı girilebilir");
                return;
            }
            int sonuc = 0;
            for (int i = 1; i <= adet; i++)
            {
                Console.WriteLine($"{i}.sayıyı giriniz");
                int sayi = Convert.ToInt32(Console.ReadLine());
                if (i == 1) 
                {
                    sonuc = sayi;
                }
                else
                {
                switch(islem)
                    {
                        case '+':
                            sonuc += sayi;
                            break;
                        case '-':
                            sonuc -= sayi;
                            break;
                        case '*':
                            sonuc *= sayi;
                            break;
                        case '/':
                            if (sayi != 0)
                            {
                                sonuc /= sayi;
                            }
                            break;
                    }
                }
            }
            Console.WriteLine("Sonuç= " + sonuc);

           
            }
        }
    }

    




