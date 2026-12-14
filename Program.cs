using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace csomagok
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int taskaS = 0;
            int taskaM = 0;
            int taskaL = 0;

            bool beker = true;

            bool ellenoriz(int suj)
            {


                if (suj <= 5) { taskaS++; }
                else if (suj <= 15 && suj < 5) { taskaM++; }
                else if (suj <= 30 && suj > 15) { taskaL++; }
                else { return false; }
                return true;
            }

            while (beker)
            {

            }
            Console.WriteLine("hany kiló a taska? ");
            int taskasuj = int.Parse(Console.ReadLine());
            if (taskasuj <= 0) { beker = false; Console.WriteLine($"Táskák száma\n S-es:{taskaS}\n M-es:{taskaM}\n L-es:{taskaL}"); }

            if (!ellenoriz(taskasuj)) { Console.WriteLine("elutasitva"); }

            

        }
    }
}
