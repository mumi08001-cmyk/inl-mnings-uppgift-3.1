using System;
namespace Inlämnings_uppgift_3._1
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("hur gammal är du ?");
            int age = int.Parse(Console.ReadLine());
            if (age < 0)
            {
                Console.WriteLine("ogiltigt värde");
            }
            else if (age < 49)
            {
                Console.WriteLine("du är för ung för att vara med");
                Console.WriteLine("du får inte vara med på seniormästarskapen");
            }
            else if (age < 50)
            {
                Console.WriteLine("du är pensionär");
                Console.WriteLine("du får vara med på seniormästarskapen");
            }
            
            
                
            
        }
    }
}