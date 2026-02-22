namespace Hesap_Makinesi
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("\n-----HESAP MAKINESI-------");
                Console.WriteLine("1. Toplama");
                Console.WriteLine("2. Cikartma");
                Console.WriteLine("3. Carpma");
                Console.WriteLine("4. Bolme");
                Console.WriteLine("5. Cikis");
                Console.WriteLine("Secimiz: ");
                int secim = Convert.ToInt32(Console.ReadLine());    
                if(secim==0)
                    {
                    Console.WriteLine("Cikis yapiliyor...");
                    break;
                }
                Console.WriteLine("1. sayiyi giriniz: ");
                double sayi1 = Convert.ToDouble(Console.ReadLine());
                Console.WriteLine("2. sayiyi giriniz: ");
                double sayi2 = Convert.ToDouble(Console.ReadLine());
                switch (secim)
                {
                    case 1:
                        Console.WriteLine("Sonuc: " + (sayi1 + sayi2));
                        break;
                        case 2:
                        Console.WriteLine("Sonuc: " + (sayi1 - sayi2));
                        break;  
                        case 3:
                        Console.WriteLine("Sonuc: " + (sayi1 * sayi2));
                        break;
                        case 4:
                        if (sayi2 != 0)
                        {
                            Console.WriteLine("Sonuc: " + (sayi1 / sayi2));
                        }
                        else
                        {
                            Console.WriteLine("Hata: Bir sayi sifira bolunemez.");
                        }
                        break;
                        default:
                        Console.WriteLine("Gecersiz secim");
                        break;
                }
            }
        }
    }
}
