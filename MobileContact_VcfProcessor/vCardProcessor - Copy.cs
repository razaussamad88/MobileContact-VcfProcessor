using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace MobileContact_VcfProcessor
{
    class vCardProcessor
    {
        public void Process(string sFileName)
        {
            string sLine = String.Empty;
            string[] sCols = null;
            StreamReader objReader = null;

            Dictionary<string, vCard> _vCard = new Dictionary<string, vCard>();
            List<vCard> vCards = new List<vCard>();
            vCard card = null;
            string fieldValue = String.Empty;

            try
            {
                objReader = new System.IO.StreamReader(sFileName);

                while (objReader.Peek() >= 1)
                {
                    sLine = objReader.ReadLine();

                    if (sLine.StartsWith("N;CHARSET") || sLine.StartsWith("FN;CHARSET"))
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

                    fieldValue = Convert.ToString(sCols[1]);

                    switch (sCols[0].ToUpper())
                    {
                        case "BEGIN": card = new vCard(); break;

                        case "N": card.NAME = GetNameField(fieldValue); break;
                        case "FN": card.FULLNAME = GetNameField(fieldValue); break;
                        case "ORG": card.ORGANIZATION = card.SetField(card.ORGANIZATION, fieldValue); break;
                        case "COUNTRYISO": card.COUNTRYISO = fieldValue; break;

                        case "TEL;CELL": card.TELEPHONE.CELL = fieldValue; break;
                        case "TEL;CELL;PREF": card.TELEPHONE.CELL_PREF = fieldValue; break;

                        case "TEL;HOME": card.TELEPHONE.HOME = fieldValue; break;
                        case "TEL;HOME;FAX": card.TELEPHONE.HOME_FAX = fieldValue; break;
                        case "TEL;HOME;PREF": card.TELEPHONE.HOME_PREF = fieldValue; break;

                        case "TEL;PREF": card.TELEPHONE.PREF = fieldValue; break;

                        case "TEL;VOICE;PREF": card.TELEPHONE.VOICE_PREF = fieldValue; break;

                        case "TEL;WORK": card.TELEPHONE.WORK = fieldValue; break;
                        case "TEL;WORK;FAX": card.TELEPHONE.WORK_FAX = fieldValue; break;
                        case "TEL;WORK;PREF": card.TELEPHONE.WORK_PREF = fieldValue; break;

                        case "END": vCards.Add(card); break;


                        default:
                            continue;
                    }
                }

                sLine = String.Empty;
                sCols = null;

                objReader.Close();

                ;
                var non_empty_numbers = vCards.ToList()
                    //.Where(x =>
                    //{
                    //    return !String.IsNullOrEmpty(x.TELEPHONE.CELL);
                    //})
                    .Select(p => new vCard
                    {
                        NAME = p.NAME,
                        FULLNAME = p.FULLNAME,
                        TELEPHONE = p.TELEPHONE
                    })
                    .OrderBy(ap => ap.FULLNAME).ToList();

                var non_empty_numbers2 = vCards.ToList()
                    .Where(x =>
                    {
                        return String.IsNullOrEmpty(x.NAME) || String.IsNullOrEmpty(x.FULLNAME);
                    })
                    .Select(p => new vCard
                    {
                        NAME = p.NAME,
                        FULLNAME = p.FULLNAME,
                        TELEPHONE = p.TELEPHONE,
                        ORGANIZATION = p.ORGANIZATION
                    })
                    .OrderBy(ap => ap.FULLNAME).ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine("{0} | {1}", "Error...", ex.Message);
            }
            finally
            {
                objReader.Dispose();

                Console.WriteLine();
                Console.WriteLine();

                Console.WriteLine("Successfully Parsed Contacts : {0}", vCards.Count);
            }
        }

        private string GetNameField(string fieldValue)
        {
            if (String.IsNullOrEmpty(fieldValue))
                return "[NO_NAME]";

            return fieldValue;
        }
    }
}
