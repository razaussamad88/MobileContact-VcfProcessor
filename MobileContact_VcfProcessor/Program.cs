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
            Console.Clear();

            //string vcfFileUrl = @"C:\Users\muhammad.raza\Downloads\Vcf_MobileContact_Files\Contacts-2021-01-14.vcf";
            string vcfFileUrl = (args == null || args.Length == 0) ? System.Configuration.ConfigurationManager.AppSettings["VCF_FileUrl"] : args[0];
            bool preservedContactsOrder = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["Preserved_Contacts_Order"]);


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

            Console.Title = "VCF File Cleaner";

            Console.WriteLine("This Utility Only Supports vCard 2.1 [VERSION:2.1]");
            Console.WriteLine("Developed By : M. Raza-us-Samad");
            Console.WriteLine(new String('=', 50));

            Console.WriteLine("Created On   : 14-Jan-2021");

            Console.WriteLine(new String('#', 50));
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine();



            if (String.IsNullOrEmpty(vcfFileUrl))
            {
                Console.WriteLine("VCF File Not Found!!");
                Console.WriteLine("Please pass .vcf Mobile Contacts file as parameter, or configure in [.CONFIG] file !");
            }
            else
            {
                Console.WriteLine("VCF File Url\t\t[{0}]", vcfFileUrl);

                vCardProcessor obj = new MobileContact_VcfProcessor.vCardProcessor(preservedContactsOrder);
                obj.Process(vcfFileUrl);

                Console.WriteLine();
                Console.WriteLine("VCF Export Url\t\t[{0}{1}]", @"~\", new FileInfo(obj.ExportLocation).Name);
            }

            Console.WriteLine();
            Console.WriteLine(new String('#', 50));

            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine();

            Console.WriteLine("Press key to exit...");
            Console.ReadKey();
        }
    }
}
