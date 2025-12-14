using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.SymbolStore;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BruteForce
{
    class Program
    {// Массив из всех строчных латинских букв и цифр
        private static char[] _lowerCaseLetterAbdGigits = "abcdefghijklmnopqrstuvwxyzQWERTYUIOPASDFGHJKLZXCVBNM0123456789".ToCharArray();
        private static string _maxLenthofPassword;
        private static int  _maxLenthofPassword2;
      private static int _maxcOM = 0;
        private static bool Ext = true;
      private static  Stopwatch stopwatch = new Stopwatch();
        private static Stopwatch stopwatch1 = new Stopwatch();
        static void Main(string[] args)
        {
           
            Console.WriteLine("1 - все возможные варианты паролей с определённой длинной    2- найти пароль 3 - выход" );

            // int a = int.Parse(Console.ReadLine());
            while (Ext)
            {
                // Ждём нажатия клавиши
                ConsoleKeyInfo keyInfo = Console.ReadKey();
                Console.WriteLine(); // перевод строки после нажатия

                switch (keyInfo.Key)
                {
                    case ConsoleKey.D1:

                        Console.Write("Введи длину пароля: ");
                        _maxLenthofPassword2 = int.Parse(Console.ReadLine());//int.Parse(Console.ReadLine());
                                                                             // Создание и запуск секундомера
       
                        stopwatch.Start();
                        StartBruteForce2();
                        // Остановка и получение результата
                        stopwatch.Stop();
                        Console.WriteLine($"Прошло времени: {stopwatch.Elapsed.TotalMilliseconds} мс");
                        Console.WriteLine($" {stopwatch.Elapsed.Seconds} сек");
                        Console.WriteLine($"Всего {_maxcOM} комбинаций");
                       _maxcOM = 0;
                        stopwatch = 0;
                        break;
                    case ConsoleKey.D2:
                        Console.Write("Введи  пароль: ");
                        _maxLenthofPassword = Console.ReadLine();//int.Parse(Console.ReadLine());
                        // Создание и запуск секундомера
                     
                        stopwatch1.Start();
                        StartBruteForce();
                        stopwatch = 0;
                        break;
                    case ConsoleKey.D3:
                   Ext = false;
                        
                        break;
                    default:
                        Console.WriteLine("Нажмите 1 или 2!");
                        break;
                }

            }
          


           
        }
        private static void StartBruteForce(string result = ""){
        if(result.Length == _maxLenthofPassword.Length)
            {
               // Console.WriteLine(result);
                if (result == _maxLenthofPassword)
                {
                    Console.WriteLine(" пароль " + result +" найден ");
                    //    return;
                    // Остановка и получение результата
                    stopwatch1.Stop();
                    Console.WriteLine($"Прошло времени: {stopwatch1.Elapsed.TotalMilliseconds} мс");
                    Console.WriteLine($"Или: {stopwatch1.Elapsed.Seconds} сек");
                }
            }
            else
            {
                for (int i = 0; i < _lowerCaseLetterAbdGigits.Length; i++)
                {
                    StartBruteForce(result + _lowerCaseLetterAbdGigits[i]);
                }
            }
            


}


        private static void StartBruteForce2(string result = "")
        {
            if (result.Length == _maxLenthofPassword2)
            {
                Console.WriteLine(result);
                _maxcOM++;
            }
            else
            {
                for (int i = 0; i < _lowerCaseLetterAbdGigits.Length; i++)
                {
                    StartBruteForce2(result + _lowerCaseLetterAbdGigits[i]);
                }
            }



        }

    }
}
