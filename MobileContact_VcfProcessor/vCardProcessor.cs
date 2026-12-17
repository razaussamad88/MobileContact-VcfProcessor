using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace MobileContact_VcfProcessor
{
    class vCardProcessor
    {
        private bool m_IsSortByFullName = false;
        private string m_InputFileName = null;

        public vCardProcessor(bool isMaintain_VCF_Content_Order = true)
        {
            m_IsSortByFullName = !isMaintain_VCF_Content_Order;
        }

        public void Process(string sInputFileName)
        {
            this.m_InputFileName = sInputFileName;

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

                var all_vCards = (this.m_IsSortByFullName) ?
                    vCards.ToList()
                        .Select(p => new vCard
                        {
                            NAME = p.NAME,
                            FULLNAME = p.FULLNAME,
                            TELEPHONE = p.TELEPHONE,
                            ORGANIZATION = p.ORGANIZATION,
                            CATEGORIES = p.CATEGORIES
                        })
                        .OrderBy(o => o.FULLNAME).ThenBy(o => o.NAME).ThenBy(o => o.ORGANIZATION)
                        .ToList()
                        :
                    vCards.ToList()
                        .Select(p => new vCard
                        {
                            NAME = p.NAME,
                            FULLNAME = p.FULLNAME,
                            TELEPHONE = p.TELEPHONE,
                            ORGANIZATION = p.ORGANIZATION,
                            CATEGORIES = p.CATEGORIES
                        })
                        .ToList();

                #region unused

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
                #endregion

                foreach (var vCard in all_vCards)
                {
                    vCard.Process();
                }

                var unique_PhoneNumbers = (from n in all_vCards where n.Unique_PhoneNumbers.Count > 0 select n).ToList();
                var repeated_PhoneNumbers = (from n in all_vCards where n.Repeated_PhoneNumbers.Count > 0 select n).ToList();

                var tmp = (from n in all_vCards where n.Unique_PhoneNumbers.Count > 0 select n.Unique_PhoneNumbers).ToList();


                foreach (var phoneNum in unique_PhoneNumbers)
                {
                    phoneNum.Process();
                    phoneNum.Dispose_Name();
                }

                this.Export(unique_PhoneNumbers, this.ExportLocation);
            }
            catch (Exception ex)
            {
                Console.WriteLine("{0} | {1}", "Error...", ex.Message);
            }
            finally
            {
                Console.WriteLine();

                Console.WriteLine("Successfully Parsed Contacts : {0}", vCards.Count);
            }
        }

        public string ExportLocation
        {
            get
            {
                FileInfo fi = new FileInfo(this.m_InputFileName);

                string expVcfFile =
                    String.Format(@"{2}\{0} @ EXPORT_{1}.vcf",
                        fi.Name.Remove(fi.Name.Length - fi.Extension.Length),
                        DateTime.Now.ToString("ddMMyyyy_24Hmmss"),
                        Directory.GetParent(fi.FullName));

                return expVcfFile;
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
                objReader = new StreamReader(sFileName);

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

                    sCols[0] = sCols[0].ToUpper();

                    switch (sCols[0])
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

        private void Export(List<vCard> vCards, string sExportFileName)
        {
            StreamWriter objWriter = null;

            try
            {
                List<vCard> cards = (this.m_IsSortByFullName) ?
                    (from crd in vCards orderby crd.FULLNAME select crd).ToList() : vCards;

                StringBuilder str_VCF = new StringBuilder();

                foreach (vCard vCard in cards)
                {
                    str_VCF.AppendLine(vCard.Generate());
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
        }
    }
}
