using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;

namespace MobileContact_VcfProcessor
{
    #region vCard Template as per Exported from Phone
    //  COUNTRYISO	:	PK
    //  FN	:	.Welfare - Akhuwat
    //  N	:	.Welfare - Akhuwat
    //  ORG	:	ABC

    //  TEL;CELL	:	+256795295309
    //  TEL;CELL;PREF	:	+260975906390

    //  TEL;HOME	:	+4917647694468
    //  TEL;HOME;FAX	:	+922134915709
    //  TEL;HOME;PREF	:	+923002233534

    //  TEL;PREF	:	+922134915707

    //  TEL;VOICE	:	+922135166574
    //  TEL;VOICE;PREF	:	02135049774

    //  TEL;WORK	:	+922134915706
    //  TEL;WORK;FAX	:	+922134915708
    //  TEL;WORK;PREF	:	02199240802
    #endregion

    public class Telephone
    {
        private List<string> PhoneNumbers = new List<string>();

        public HashSet<string> CELL = new HashSet<string>();
        public string CELL_PREF;

        public HashSet<string> HOME = new HashSet<string>();
        public HashSet<string> HOME_FAX = new HashSet<string>();
        public string HOME_PREF;

        public string PREF;

        public HashSet<string> VOICE = new HashSet<string>();
        public string VOICE_PREF;

        public HashSet<string> WORK = new HashSet<string>();
        public HashSet<string> WORK_FAX = new HashSet<string>();
        public string WORK_PREF;

        public HashSet<string> OTHER = new HashSet<string>();
    }


    class vCardTag
    {
        public const string BEGIN = "BEGIN:VCARD";
        public const string VERSION = "VERSION:2.1";
        public const string END = "END:VCARD";

        public const string FN = "FN";
        public const string N = "N";
        public const string ORG = "ORG";
        public const string COUNTRYISO = "COUNTRYISO";
        public const string CATEGORIES = "CATEGORIES";

        public const string PREF = "TEL;PREF";
        public const string PREF_TYPE = "TEL;TYPE=PREF";

        public const string CELL = "TEL;CELL";
        public const string CELL_PREF = "TEL;CELL;PREF";
        public const string CELL_TYPE = "TEL;TYPE=CELL";

        public const string HOME = "TEL;HOME";
        public const string HOME_PREF = "TEL;HOME;PREF";
        public const string HOME_FAX = "TEL;HOME;FAX";
        public const string HOME_TYPE = "TEL;TYPE=HOME";

        public const string VOICE = "TEL;VOICE";
        public const string VOICE_PREF = "TEL;VOICE;PREF";
        public const string VOICE_TYPE = "TEL;TYPE=VOICE";

        public const string WORK = "TEL;WORK";
        public const string WORK_PREF = "TEL;WORK;PREF";
        public const string WORK_FAX = "TEL;WORK;FAX";
        public const string WORK_TYPE = "TEL;TYPE=WORK";

        public const string OTHER = "TEL;OTHER";
        public const string OTHER_TYPE = "TEL;TYPE=OTHER";
    }

    class vCard
    {
        #region Properties

        public string COUNTRYISO;
        public string FULLNAME;
        public string NAME;
        public string ORGANIZATION;
        public string CATEGORIES;

        public Telephone TELEPHONE = new Telephone();

        public HashSet<string> Unique_PhoneNumbers { get { return this.m_Unique_PhoneNum; } }
        public List<string> Repeated_PhoneNumbers { get { return this.m_Repeated_PhoneNum; } }
        #endregion

        #region Members

        private const string EXPORT_FIELD_FMT = "{0}:{1}";
        private HashSet<string> m_Unique_PhoneNum = new HashSet<string>();
        private List<string> m_Repeated_PhoneNum = new List<string>();
        private static bool m_IsExportEmptyFields = false;
        #endregion

        static vCard()
        {
            m_IsExportEmptyFields = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["Export_Empty_Fields"]);
        }

        private string ParseContactNumber(string phoneNum)
        {
            string cleanContact = phoneNum.Trim();

            // is started with +92 (Only Mobile #)
            if (cleanContact.StartsWith("+92") && cleanContact.Length == 13)
                cleanContact = String.Concat("0", cleanContact.Substring(3));

            return cleanContact;
        }

        private void AddUnique(HashSet<string> unique_Contacts, string phoneNum)
        {
            //string parsedContact = String.Empty;

            //if (!String.IsNullOrEmpty(currField) && !unique_Contacts.ContainsKey(parsedContact = this.ParseContactNumber(currField)))
            //    unique_Contacts.Add(parsedContact);


            if (!String.IsNullOrEmpty(phoneNum))
                unique_Contacts.Add(this.ParseContactNumber(phoneNum));
        }

        private void AddUnique(HashSet<string> unique_Contacts, HashSet<string> phoneNumbers)
        {
            foreach (var item in phoneNumbers)
            {
                //string parsedContact = String.Empty;

                //if (!String.IsNullOrEmpty(item) && !unique_Contacts.ContainsKey(parsedContact = this.ParseContactNumber(item)))
                //unique_Contacts.Add(parsedContact);

                if (String.IsNullOrEmpty(item))
                    continue;

                unique_Contacts.Add(this.ParseContactNumber(item));
            }
        }

        private void AddRepeat(List<string> repeated_Contacts, string phoneNum)
        {
            if (!String.IsNullOrEmpty(phoneNum))
            {
                //string parsedContact = String.Empty;

                //if (!repeated_Contacts.ContainsKey(parsedContact = this.ParseContactNumber(currField)))
                //    repeated_Contacts.Add(parsedContact, new List<vCard>());

                //repeated_Contacts[parsedContact].Add(this);

                repeated_Contacts.Add(this.ParseContactNumber(phoneNum));
            }
        }

        private void AddRepeat(List<string> repeated_Contacts, HashSet<string> phoneNumbers)
        {
            foreach (var item in phoneNumbers)
            {
                //if (!String.IsNullOrEmpty(item))
                //{
                //string parsedContact = String.Empty;

                //if (!repeated_Contacts.ContainsKey(parsedContact = this.ParseContactNumber(item)))
                //    repeated_Contacts.Add(parsedContact, new List<vCard>());

                //repeated_Contacts[parsedContact].Add(this);
                //}

                if (String.IsNullOrEmpty(item))
                    continue;

                repeated_Contacts.Add(this.ParseContactNumber(item));
            }
        }

        private void SetFieldValue(ref string currField, string fieldNewValue, bool isPhoneNumber = true)
        {
            if (String.IsNullOrEmpty(currField))
            {
                currField = fieldNewValue;

                if (!isPhoneNumber && !currField.StartsWith("CHARSET=UTF-8;"))
                    currField = currField.Trim().Replace(";", String.Empty);

                else if (isPhoneNumber)
                    currField = this.ParseContactNumber(currField);
            }
        }

        private void SetFieldValue(ref HashSet<string> currFields, string fieldNewValue, bool isPhoneNumber = true)
        {
            if (currFields != null)
            {
                string tmpStr = fieldNewValue;

                if (!isPhoneNumber && !tmpStr.StartsWith("CHARSET=UTF-8;"))
                    tmpStr = tmpStr.Trim().Replace(";", String.Empty);

                else if (isPhoneNumber)
                    tmpStr = this.ParseContactNumber(tmpStr);

                currFields.Add(tmpStr);
            }
        }

        private string GetFieldValue(string key, string value)
        {
            string str = null;

            // export only non-empty fields
            if (!m_IsExportEmptyFields && String.IsNullOrEmpty(value))
                return str;


            if (!String.IsNullOrEmpty(value) && (value.ToUpper().StartsWith("CHARSET") || value.ToUpper().StartsWith("CHARSET")))
                str = String.Format("{0};{1}", key, value);
            else
                str = String.Format(EXPORT_FIELD_FMT, key, value);


            return str;
        }

        private string GetFieldValue(string key, HashSet<string> values)
        {
            StringBuilder sb = new StringBuilder();

            foreach (var item in values)
            {
                sb.AppendLine(String.Format(EXPORT_FIELD_FMT, key, item));
            }

            return sb.ToString();
        }

        private void Process(string phoneNum)
        {
            string parsedContact = String.Empty;

            if (!String.IsNullOrEmpty(phoneNum) && !this.m_Unique_PhoneNum.Contains(parsedContact = this.ParseContactNumber(phoneNum)))
                this.m_Unique_PhoneNum.Add(parsedContact);

            else
                this.AddRepeat(this.m_Repeated_PhoneNum, parsedContact);
        }

        private void Process(HashSet<string> phoneNumbers)
        {
            string parsedContact = String.Empty;

            foreach (var item in phoneNumbers)
            {
                if (!String.IsNullOrEmpty(item) && !this.m_Unique_PhoneNum.Contains(parsedContact = this.ParseContactNumber(item)))
                    this.m_Unique_PhoneNum.Add(parsedContact);

                else
                    this.AddRepeat(this.m_Repeated_PhoneNum, parsedContact);
            }
        }


        #region Public Methods

        public void SetField(string fieldKey, string fieldNewValue)
        {
            switch (fieldKey)
            {
                case vCardTag.N: SetFieldValue(ref this.NAME, fieldNewValue, false); break;
                case vCardTag.FN: SetFieldValue(ref this.FULLNAME, fieldNewValue, false); break;
                case vCardTag.ORG: SetFieldValue(ref this.ORGANIZATION, fieldNewValue, false); break;

                case vCardTag.COUNTRYISO: SetFieldValue(ref this.COUNTRYISO, fieldNewValue, false); break;

                case vCardTag.CATEGORIES: SetFieldValue(ref this.CATEGORIES, fieldNewValue, false); break;


                #region Phone Numbers

                case vCardTag.PREF_TYPE:
                case vCardTag.PREF: SetFieldValue(ref this.TELEPHONE.PREF, fieldNewValue); break;

                case vCardTag.CELL_TYPE:
                case vCardTag.CELL: SetFieldValue(ref this.TELEPHONE.CELL, fieldNewValue); break;
                case vCardTag.CELL_PREF: SetFieldValue(ref this.TELEPHONE.CELL_PREF, fieldNewValue); break;

                case vCardTag.HOME_TYPE:
                case vCardTag.HOME: SetFieldValue(ref this.TELEPHONE.HOME, fieldNewValue); break;
                case vCardTag.HOME_PREF: SetFieldValue(ref this.TELEPHONE.HOME_PREF, fieldNewValue); break;
                case vCardTag.HOME_FAX: SetFieldValue(ref this.TELEPHONE.HOME_FAX, fieldNewValue); break;

                case vCardTag.VOICE_TYPE:
                case vCardTag.VOICE: SetFieldValue(ref this.TELEPHONE.VOICE, fieldNewValue); break;
                case vCardTag.VOICE_PREF: SetFieldValue(ref this.TELEPHONE.VOICE_PREF, fieldNewValue); break;

                case vCardTag.WORK_TYPE:
                case vCardTag.WORK: SetFieldValue(ref this.TELEPHONE.WORK, fieldNewValue); break;
                case vCardTag.WORK_FAX: SetFieldValue(ref this.TELEPHONE.WORK_FAX, fieldNewValue); break;
                case vCardTag.WORK_PREF: SetFieldValue(ref this.TELEPHONE.WORK_PREF, fieldNewValue); break;

                case vCardTag.OTHER_TYPE:
                case vCardTag.OTHER: SetFieldValue(ref this.TELEPHONE.OTHER, fieldNewValue); break;
                #endregion

                default: break;
            }
        }

        public string GetField(string fieldKey)
        {
            string sLine = null;

            switch (fieldKey)
            {
                case vCardTag.N: sLine = GetFieldValue(fieldKey, this.NAME); break;
                case vCardTag.FN: sLine = GetFieldValue(fieldKey, this.FULLNAME); break;
                case vCardTag.ORG: sLine = GetFieldValue(fieldKey, this.ORGANIZATION); break;

                case vCardTag.COUNTRYISO: sLine = GetFieldValue(fieldKey, this.COUNTRYISO); break;

                case vCardTag.CATEGORIES: sLine = GetFieldValue(fieldKey, this.CATEGORIES); break;


                #region Phone Numbers

                case vCardTag.PREF_TYPE:
                case vCardTag.PREF: sLine = GetFieldValue(fieldKey, this.TELEPHONE.PREF); break;

                case vCardTag.CELL_TYPE:
                case vCardTag.CELL: sLine = GetFieldValue(fieldKey, this.TELEPHONE.CELL); break;
                case vCardTag.CELL_PREF: sLine = GetFieldValue(fieldKey, this.TELEPHONE.CELL_PREF); break;

                case vCardTag.HOME_TYPE:
                case vCardTag.HOME: sLine = GetFieldValue(fieldKey, this.TELEPHONE.HOME); break;
                case vCardTag.HOME_PREF: sLine = GetFieldValue(fieldKey, this.TELEPHONE.HOME_PREF); break;
                case vCardTag.HOME_FAX: sLine = GetFieldValue(fieldKey, this.TELEPHONE.HOME_FAX); break;

                case vCardTag.VOICE_TYPE:
                case vCardTag.VOICE: sLine = GetFieldValue(fieldKey, this.TELEPHONE.VOICE); break;
                case vCardTag.VOICE_PREF: sLine = GetFieldValue(fieldKey, this.TELEPHONE.VOICE_PREF); break;

                case vCardTag.WORK_TYPE:
                case vCardTag.WORK: sLine = GetFieldValue(fieldKey, this.TELEPHONE.WORK); break;
                case vCardTag.WORK_FAX: sLine = GetFieldValue(fieldKey, this.TELEPHONE.WORK_FAX); break;
                case vCardTag.WORK_PREF: sLine = GetFieldValue(fieldKey, this.TELEPHONE.WORK_PREF); break;

                case vCardTag.OTHER_TYPE:
                case vCardTag.OTHER: sLine = GetFieldValue(fieldKey, this.TELEPHONE.OTHER); break;
                #endregion

                default: break;
            }

            return sLine;
        }

        public void Process()
        {
            // insert in unique list
            // (otherwise) if repeats, the insert in repeat list

            this.Process(this.TELEPHONE.CELL);
            this.Process(this.TELEPHONE.HOME);
            this.Process(this.TELEPHONE.HOME_FAX);

            this.Process(this.TELEPHONE.VOICE);
            this.Process(this.TELEPHONE.WORK);
            this.Process(this.TELEPHONE.WORK_FAX);

            this.Process(this.TELEPHONE.CELL_PREF);
            this.Process(this.TELEPHONE.HOME_PREF);
            this.Process(this.TELEPHONE.PREF);
            this.Process(this.TELEPHONE.WORK_PREF);
            this.Process(this.TELEPHONE.VOICE_PREF);

            this.Process(this.TELEPHONE.OTHER);
        }

        public void Dispose_Name()
        {
            // 3. First FULL NAME, then NAME, then ORGANIZATION. 
            //    this is the priority level Contact Name.
            //    only one Contact Name should be present.

            if ((!String.IsNullOrEmpty(this.NAME) && this.NAME.StartsWith("CHARSET=UTF-8;")) ||
                (!String.IsNullOrEmpty(this.FULLNAME) && this.FULLNAME.StartsWith("CHARSET=UTF-8;")))
            {
                return;
            }

            if (String.IsNullOrEmpty(this.FULLNAME))
            {
                this.ORGANIZATION = (String.IsNullOrEmpty(this.ORGANIZATION)) ? "[NO_NAME_FOUND]" : this.ORGANIZATION;
                this.NAME = (String.IsNullOrEmpty(this.NAME)) ? this.ORGANIZATION : this.NAME;
                this.FULLNAME = (String.IsNullOrEmpty(this.FULLNAME)) ? this.NAME : this.FULLNAME;
            }

            if (!String.IsNullOrEmpty(this.NAME) && this.FULLNAME.Trim().Length < this.NAME.Trim().Length)
                this.FULLNAME = this.NAME;

            this.ORGANIZATION = this.NAME = null;
        }

        public string Generate()
        {
            StringBuilder sLines = new StringBuilder();

            sLines.AppendLine(vCardTag.BEGIN);
            sLines.AppendLine(vCardTag.VERSION);

            sLines.AppendLine(this.GetField(vCardTag.N));
            sLines.AppendLine(this.GetField(vCardTag.FN));
            sLines.AppendLine(this.GetField(vCardTag.ORG));
            sLines.AppendLine(this.GetField(vCardTag.COUNTRYISO));

            sLines.AppendLine(this.GetField(vCardTag.CELL));
            sLines.AppendLine(this.GetField(vCardTag.CELL_PREF));

            sLines.AppendLine(this.GetField(vCardTag.HOME));
            sLines.AppendLine(this.GetField(vCardTag.HOME_FAX));

            sLines.AppendLine(this.GetField(vCardTag.HOME_PREF));
            sLines.AppendLine(this.GetField(vCardTag.PREF));

            sLines.AppendLine(this.GetField(vCardTag.VOICE));
            sLines.AppendLine(this.GetField(vCardTag.VOICE_PREF));

            sLines.AppendLine(this.GetField(vCardTag.WORK));
            sLines.AppendLine(this.GetField(vCardTag.WORK_FAX));
            sLines.AppendLine(this.GetField(vCardTag.WORK_PREF));

            sLines.AppendLine(this.GetField(vCardTag.OTHER));

            sLines.AppendLine(this.GetField(vCardTag.CATEGORIES));

            sLines.AppendLine(vCardTag.END);

            //return sLines.ToString();

            //sLines = sLines.Replace(String.Concat(Environment.NewLine, Environment.NewLine), Environment.NewLine);
            string result = Regex.Replace(sLines.ToString(), @"^\s*$[\r\n]*", string.Empty, RegexOptions.Multiline);

            return result;
        }
        #endregion
    }
}
