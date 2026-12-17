using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace MobileContact_VcfProcessor
{
    class vCardProcessor
    {
        public void Process(string sInputFileName)
        {
            List<vCard> vCards = new List<vCard>();

            try
            {
                // 1. Load all vCards from vcf file.
                // 2. Make two lists of Repeated and Unique Phone Numbers.
                // 
                // Now, only focusing Unique Phone Numbers, belongs to one vCard.
                // 3. First FULL NAME, then NAME, then ORGANIZATION. 
                //    this is the priority level Contact Name.
                //    only one Contact Name should be present.

                vCards = ParsedFromFile(sInputFileName);

                var all_vCards = vCards.ToList()
                    .Select(p => new vCard
                    {
                        NAME = p.NAME,
                        FULLNAME = p.FULLNAME,
                        TELEPHONE = p.TELEPHONE,
                        ORGANIZATION = p.ORGANIZATION
                    })
                    //.OrderBy(o => o.FULLNAME).ThenBy(o => o.NAME).ThenBy(o => o.ORGANIZATION)
                    .ToList();

                //var non_empty_contacts = vCards.ToList()
                //    .Where(x =>
                //    {
                //        return !String.IsNullOrEmpty(x.TELEPHONE.CELL);
                //    })
                //    .Select(p => new vCard
                //    {
                //        NAME = p.NAME,
                //        FULLNAME = p.FULLNAME,
                //        TELEPHONE = p.TELEPHONE,
                //        ORGANIZATION = p.ORGANIZATION
                //    })
                //    .OrderBy(o => o.FULLNAME).ThenBy(o => o.NAME).ThenBy(o => o.ORGANIZATION).ToList();

                //var empty_contacts = vCards.ToList()
                //    .Where(x =>
                //    {
                //        return String.IsNullOrEmpty(x.NAME) || String.IsNullOrEmpty(x.FULLNAME);
                //    })
                //    .Select(p => new vCard
                //    {
                //        NAME = p.NAME,
                //        FULLNAME = p.FULLNAME,
                //        TELEPHONE = p.TELEPHONE,
                //        ORGANIZATION = p.ORGANIZATION
                //    })
                //    .OrderBy(o => o.FULLNAME).ThenBy(o => o.NAME).ThenBy(o => o.ORGANIZATION).ToList();

                //Dictionary<string, vCard> unique_PhoneNum = new Dictionary<string, vCard>();
                //Dictionary<string, List<vCard>> repeated_PhoneNum = new Dictionary<string, List<vCard>>();

                foreach (var vCard in all_vCards)
                {
                    // insert in unique list
                    // (otherwise) if repeats, the insert in repeat list

                    //if (!contact.AddUnique(unique_PhoneNum))
                    //    contact.AddRepeated(repeated_PhoneNum);
                    //vCard.Process(unique_PhoneNum, repeated_PhoneNum);
                    vCard.Process();
                }

                var unique_Phones = (from n in all_vCards where n.Unique_PhoneNumbers.Count > 0 select n).ToList();
                var repeated_Phones = (from n in all_vCards where n.Repeated_PhoneNumbers.Count > 0 select n).ToList();

                foreach (var phoneNum in unique_Phones)
                {
                    phoneNum.Process();
                    phoneNum.Dispose_Name();
                }

                FileInfo fi = new FileInfo(sInputFileName);

                string expVcfFile = String.Format(@"{2}\{0} - EXPORT_{1}.vcf", fi.Name, DateTime.Now.ToString("ddMMyyyy_24Hmmss"), Directory.GetParent(fi.FullName));

                this.ExportVcf(unique_Phones, expVcfFile);
            }
            catch (Exception ex)
            {
                Console.WriteLine("{0} | {1}", "Error...", ex.Message);
            }
            finally
            {
                Console.WriteLine();
                Console.WriteLine();

                Console.WriteLine("Successfully Parsed Contacts : {0}", vCards.Count);
            }
        }

        private List<vCard> ParsedFromFile(string sFileName)
        {
            string sLine = String.Empty;
            string[] sCols = null;
            StreamReader objReader = null;

            List<vCard> vCards = new List<vCard>();
            vCard card = null;
            string fieldValue = String.Empty;

            try
            {
                objReader = new System.IO.StreamReader(sFileName);

                while (objReader.Peek() >= 1)
                {
                    sLine = objReader.ReadLine();

                    if (sLine.StartsWith("N;") || sLine.StartsWith("FN;"))
                    {
                        int ind = sLine.IndexOf(';');
                        string splitter_fieldKey = sLine.Substring(0, ind + 1);
                        string[] str_splitter = new string[] { splitter_fieldKey };
                        sCols = sLine.Split(str_splitter, StringSplitOptions.None);
                        sCols[0] = splitter_fieldKey.Substring(0, ind);
                    }
                    else
                    {
                        sCols = sLine.Split(':');
                    }

                    if (sCols == null || sCols.Length < 2)
                        continue;

                    else if (sCols == null || sCols.Length > 2)
                        continue;

                    switch (sCols[0].ToUpper())
                    {
                        case "BEGIN": card = new vCard(); break;
                        case "END": vCards.Add(card); break;

                        default: card.SetField(sCols[0], Convert.ToString(sCols[1])); break;
                    }

                    sLine = String.Empty;
                    sCols = null;
                }

                objReader.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine("{0} | {1}", "Error...", ex.Message);
            }
            finally
            {
                objReader.Dispose();
            }

            return vCards;
        }

        private void ExportVcf(List<vCard> vCards, string sExportFileName)
        {
            StreamWriter objWriter = null;

            try
            {
                //var vCards_sorted = (from crd in vCards orderby crd.FULLNAME select crd).ToList();

                StringBuilder str_VCF = new StringBuilder();

                //foreach (vCard vCard in vCards_sorted)
                foreach (vCard vCard in vCards)
                {
                    str_VCF.AppendLine("BEGIN:VCARD");
                    str_VCF.AppendLine("VERSION:2.1");

                    if (vCard.FULLNAME.ToUpper().StartsWith("CHARSET") || vCard.FULLNAME.ToUpper().StartsWith("CHARSET"))
                    {
                        str_VCF.AppendLine(String.Format("{0};{1}", vCardTag.N, vCard.NAME));
                        str_VCF.AppendLine(String.Format("{0};{1}", vCardTag.FN, vCard.FULLNAME));
                    }
                    else
                    {
                        str_VCF.AppendLine(String.Format("{0}:{1}", vCardTag.N, vCard.NAME));
                        str_VCF.AppendLine(String.Format("{0}:{1}", vCardTag.FN, vCard.FULLNAME));
                    }

                    str_VCF.AppendLine(String.Format("{0}:{1}", vCardTag.ORG, vCard.ORGANIZATION));
                    str_VCF.AppendLine(String.Format("{0}:{1}", vCardTag.COUNTRYISO, vCard.COUNTRYISO));

                    str_VCF.AppendLine(String.Format("{0}:{1}", vCardTag.CELL, vCard.TELEPHONE.CELL));
                    str_VCF.AppendLine(String.Format("{0}:{1}", vCardTag.CELL_PREF, vCard.TELEPHONE.CELL_PREF));
                    str_VCF.AppendLine(String.Format("{0}:{1}", vCardTag.HOME, vCard.TELEPHONE.HOME));
                    str_VCF.AppendLine(String.Format("{0}:{1}", vCardTag.HOME_FAX, vCard.TELEPHONE.HOME_FAX));
                    str_VCF.AppendLine(String.Format("{0}:{1}", vCardTag.HOME_PREF, vCard.TELEPHONE.HOME_PREF));

                    str_VCF.AppendLine(String.Format("{0}:{1}", vCardTag.PREF, vCard.TELEPHONE.PREF));
                    str_VCF.AppendLine(String.Format("{0}:{1}", vCardTag.VOICE, vCard.TELEPHONE.VOICE));
                    str_VCF.AppendLine(String.Format("{0}:{1}", vCardTag.VOICE_PREF, vCard.TELEPHONE.VOICE_PREF));

                    str_VCF.AppendLine(String.Format("{0}:{1}", vCardTag.WORK, vCard.TELEPHONE.WORK));
                    str_VCF.AppendLine(String.Format("{0}:{1}", vCardTag.WORK_FAX, vCard.TELEPHONE.WORK_FAX));
                    str_VCF.AppendLine(String.Format("{0}:{1}", vCardTag.WORK_PREF, vCard.TELEPHONE.WORK_PREF));


                    //foreach (var sak in vCard.TELEPHONE.GetPhoneNumbers(vCard.TELEPHONE))
                    {

                    }

                    str_VCF.AppendLine("END:VCARD");
                }

                objWriter = new StreamWriter(sExportFileName);
                objWriter.Write(str_VCF.ToString());

                objWriter.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine("{0} | {1}", "Error...", ex.Message);
            }
            finally
            {
                objWriter.Dispose();
            }

            //return vCards;
        }
    }
}
