using System.Threading.Tasks;
namespace Dz_threads_CSharp_Loading
{
    internal class Program
    {
        public static void Load()
        {
            while(true)
            {
                Console.WriteLine("Another thread is working...");
                Thread.Sleep(500);
            }
        }
        static void Main(string[] args)
        {
            Task task1 = Task.Run(Load);
            while (true)
            {
                Console.WriteLine("Main working...");
                Thread.Sleep(200);
            }
        }
    }
}
