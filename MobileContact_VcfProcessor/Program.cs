using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MobileContact_VcfProcessor
{
    class Program
    {
        static void Main(string[] args)
        {
            // ======================================
            // Problem :
            // 1. One vCard can have multiple repeated or unique contacts.
            // 2. Any phone number (WORK, HOME, MOBILE, etc) can be multiple (list) under single vCard. 
            //    and both Phone Numbers (e.g. under Home field) unqiue.

            // Solution :
            // 1. One vCard have only One Contact Name with all unique Phone Numbers.
            // 2. No repeated Phone Numbers.
            // 3. List of same tags (HOME, MOBILE, etc) as in source
            // 4. PREF tags have higher priority over CELL. e.g. "TEL;CELL;PREF:" higher than "TEL;CELL:"
            // ======================================


            Console.WriteLine("This Utility Only Supports vCard 2.1 [VERSION:2.1]");


            vCardProcessor obj = new MobileContact_VcfProcessor.vCardProcessor();
            obj.Process(@"C:\Users\muhammad.raza\Downloads\Vcf_MobileContact_Files\Contacts-2021-01-14.vcf");

            Console.WriteLine();
            Console.WriteLine();

            Console.WriteLine("Press key to exit...");
            Console.ReadKey();
        }
    }
}
