using System.Security.Cryptography.X509Certificates;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter Your Name :    ");
            string name = Console.ReadLine();
            Console.WriteLine();
            Console.WriteLine($" <<<<<<< HI! {name} I hope you have a good day with RAMADAN vibes ......>>>>>>> " );
            Console.WriteLine();
            Console.Write(" Choose number FROM 1 TO 10 to Complete Your Day :   ");
            int m = int.Parse ( Console.ReadLine() );
            Massege(m);
            Console.WriteLine($" Welcome {name} to Ramadan Organizer : " );
            Console.WriteLine();
            Choose();


        }
        static void PrayerTime()
        {
            Console.WriteLine("        ____________  Prayer Times ____________          ");
            Console.WriteLine();
            Console.WriteLine();
            string[] prayer = { " Fajr :      ", " Dhuhr :     ", " Asr :       ", " Maghrib :   ", " Isha :      " };
            string[] times = { " 4:45  AM ", " 12:05 PM ", " 3:30  PM ", " 6:10  PM  ", " 7:30  PM " };
            for(int i = 0; i < prayer.Length; i++)
            {
                Console.WriteLine(prayer[i] + times[i]);
                Console.WriteLine();
               
            }
            Choose();
        }
        static void Qiyam()
        {
            Console.WriteLine("        ____________  Best Time for Qiyam AL-Layl ____________          ");
            Console.WriteLine();
            Console.WriteLine();
            Console.Write(" Best time for Qiyam AL-Layl :  The last Third of the night befor FAJR ..... ");
            Console.WriteLine();
            Choose();
        }
        static void TasbeehCounter()
        {
            Console.WriteLine();
            Console.WriteLine("        ____________  Tasbeeh Guide  ____________          ");
            Console.WriteLine();
            Console.WriteLine();
            Console.Write("Press Enter to Tasbeeh , Type EXIT to exit  :    ");
            int score = 0;
            while (true)
            {
                
                string tas = Console.ReadLine();
                if (tas == "EXIT" || tas == "exit" || tas == "Exit")
                {
                    Console.WriteLine($" Your final SCORE  : {score}");
                    break;
                }
                else
                {
                    score++;
                    Console.WriteLine($" Your Score for NOW is   :     {score} ");
                }
            }
            Choose();
        }
            static void Tacker ()
            {
                Console.WriteLine();
                Console.WriteLine("        ____________  Rmadan Tacker   ____________          ");
                Console.WriteLine();
                Console.WriteLine();
                int count = 0;
                Console.WriteLine("     <<<<   Please answer the following questions HONESTLY   >>>> ........");
                Console.WriteLine();
                Console.WriteLine();
                Console.Write(" How many Prayers did you perform ON TIME today from 1 TO 5  ?  ");
                int prayer=int.Parse(Console.ReadLine());
                count += prayer;
                Console.WriteLine();
                Console.Write(" How many parts of QURAN did ypu read today ?    ");
                int parts = int.Parse(Console.ReadLine());
                count += parts;
                Console.WriteLine();
                Console.Write(" Did you make TASBEEH today ? (Yes / No)     ");
                string tasbeeh = Console.ReadLine();
                if( tasbeeh == "Yes" || tasbeeh =="Yes"||tasbeeh=="YES")
                {
                    count += 5;
                } 
                Console.WriteLine();
                Console.WriteLine($" WOW  ! Your SCORE for YOUR DAY  is {count}  KEEP GOING ......... ");
            Console.WriteLine();
            Choose();
        }
        static void Massege(int i )
        {
           Console.WriteLine();
            Console.WriteLine("        ____________  YOUR MASSEGE   ____________          ");
            Console.WriteLine();
            Console.WriteLine();
            string[] massege = { "Ramadan is not just about fasting; it's about feeding the soul with prayer and devotion", "Ramadan is not just about fasting; it's about feeding the soul with prayer and devotion", "Pray more, worry less", "Let your Quran be your best friend this month", "Ramadan is the month to mend what is broken in your heart", "Ramadan: A restart for your heart" , "Make this Ramadan your turning point" , "Fast from sins, feast on rewards", "Less of this world, more of the Hereafter", "Seek Allah, and you will find peace" };
            Console.WriteLine($"       ........<<<<<<<<<<  {massege[i +1]}   >>>>>>>>>>........        ");
        }
        static void Reuse()
        {
            Console.WriteLine();
            Console.WriteLine("-----------------------------------------------------------");
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine(" 1 - Press 1 for Prayer Times ");
            Console.WriteLine();
            Console.WriteLine(" 2 - Press 2 for Qiyam Al-Layl Time ");

            Console.WriteLine();
            Console.WriteLine(" 3 - Press 3 for Tasbeeh Counter ");
            Console.WriteLine();
            Console.WriteLine(" 4 - Press 4 for Daily Ramadan Tracker ");
            Console.WriteLine();
            Console.WriteLine(" 5 - Press 5 For EXIT");
            Console.WriteLine();
            Console.Write(" The Number You CHOOSE :     ");
            int number = int.Parse(Console.ReadLine());
            if (number == 1)
            {

                PrayerTime();

            }
            else if (number == 2)
            {
                Qiyam();
            }
            else if (number == 3)
            {
                TasbeehCounter();

            }
            else if (number == 4)
            {
                Tacker();
            }
            else if (number == 5)
            {
                return;
            }
            else
            {
                Console.WriteLine();
                Console.WriteLine("${name}! Choose Number FROM 1 TO 5 ");
            } 
        }
        static void Exit()
        {

                return;
            }
        static void Choose()
        {
            Console.WriteLine();
            Console.WriteLine();
            Console.Write(" IF You Want to CONTINUE , Press 1. IF you Want to EXIT , press 0 :    ");
            int choose = int.Parse(Console.ReadLine());
            if (choose == 0)
            {
                Exit();
            }
            else
            {
                Reuse();
            }
        }
        }
   
    }

