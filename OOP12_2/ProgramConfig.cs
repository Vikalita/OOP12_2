using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP12_2
{
    internal class ProgramConfig
    {
        public const string ProgramVersion = "21.9.3.";
        public const string DeveloperName = "Viktoria Sicret";

        public static void ShowProgramInfo()
        {
            Console.WriteLine($"Версия программы: {ProgramVersion}");
            Console.WriteLine($"Разработчик: {DeveloperName}");
        }
    }
}

