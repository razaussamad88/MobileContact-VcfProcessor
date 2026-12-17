using System;
using System.Collections.Generic;
using System.Reflection;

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

    public class Telephone_
    {
        private List<string> PhoneNumbers = new List<string>();

        public string CELL;
        public string CELL_PREF;

        public string HOME;
        public string HOME_FAX;
        public string HOME_PREF;

        public string PREF;

        public string VOICE;
        public string VOICE_PREF;

        public string WORK;
        public string WORK_FAX;
        public string WORK_PREF;

        //public List<Tuple<string, string>> GetPhoneNumbers(Telephone obj)
        //{
        //    Type objType = typeof(Telephone);

        //    //// using GetProperties() Method 
        //    ////PropertyInfo[] type = objType.GetMembers();
        //    //MemberInfo[] members = objType.GetMembers(BindingFlags.Public | BindingFlags.Instance);
        //    //var tma = obj.GetType().GetMembers(BindingFlags.Public);


        //    //foreach (var mem in members)
        //    //{
        //    //    mem.()

        //    //    //line.Add(new Tuple<string, string>(prop.Name, Convert.ToString(prop.GetValue(obj, null))));

        //    //    //Console.WriteLine("{0}={1}", prop.Name, prop.GetValue(foo, null));
        //    //}






        //    List<Tuple<string, string>> line = new List<Tuple<string, string>>();

        //    foreach (var prop in obj.GetType().GetProperties(BindingFlags.Public))
        //    {
        //        line.Add(new Tuple<string, string>(prop.Name, Convert.ToString(prop.GetValue(obj, null))));

        //        //Console.WriteLine("{0}={1}", prop.Name, prop.GetValue(foo, null));
        //    }

        //    return line;
        //}
    }


    public class Telephone
    {
        private List<string> PhoneNumbers = new List<string>();

        public List<string> CELL = new List<string>();
        public string CELL_PREF;

        public List<string> HOME = new List<string>();
        public List<string> HOME_FAX = new List<string>();
        public string HOME_PREF;

        public string PREF;

        public List<string> VOICE = new List<string>();
        public string VOICE_PREF;

        public List<string> WORK = new List<string>();
        public List<string> WORK_FAX = new List<string>();
        public string WORK_PREF;
    }


    class vCardTag
    {
        public const string FN = "FN";
        public const string N = "N";
        public const string ORG = "ORG";
        public const string COUNTRYISO = "COUNTRYISO";

        public const string PREF = "TEL;PREF";

        public const string CELL = "TEL;CELL";
        public const string CELL_PREF = "TEL;CELL;PREF";

        public const string HOME = "TEL;HOME";
        public const string HOME_PREF = "TEL;HOME;PREF";
        public const string HOME_FAX = "TEL;HOME;FAX";

        public const string VOICE = "TEL;VOICE";
        public const string VOICE_PREF = "TEL;VOICE;PREF";

        public const string WORK = "TEL;WORK";
        public const string WORK_PREF = "TEL;WORK;PREF";
        public const string WORK_FAX = "TEL;WORK;FAX";
    }

    class vCard
    {
        public string COUNTRYISO;
        public string FULLNAME;
        public string NAME;
        public string ORGANIZATION;

        public Telephone TELEPHONE = new Telephone();


        private string ParseContactNumber(string phoneNum)
        {
            string cleanContact = phoneNum.Trim();

            // is started with +92
            if (cleanContact.StartsWith("+92"))
                cleanContact = String.Concat("0", cleanContact.Substring(3));

            return cleanContact;
        }

        private void AddUnique(Dictionary<string, vCard> unique_Contacts, string currField)
        {
            string parsedContact = String.Empty;

            if (!String.IsNullOrEmpty(currField) && !unique_Contacts.ContainsKey(parsedContact = this.ParseContactNumber(currField)))
                unique_Contacts.Add(parsedContact, this);
        }

        private void AddUnique(Dictionary<string, vCard> unique_Contacts, List<string> currFields)
        {
            foreach (var item in currFields)
            {
                string parsedContact = String.Empty;

                if (!String.IsNullOrEmpty(item) && !unique_Contacts.ContainsKey(parsedContact = this.ParseContactNumber(item)))
                    unique_Contacts.Add(parsedContact, this);
            }
        }

        private void AddRepeat(Dictionary<string, List<vCard>> repeated_Contacts, string currField)
        {
            if (!String.IsNullOrEmpty(currField))
            {
                string parsedContact = String.Empty;

                if (!repeated_Contacts.ContainsKey(parsedContact = this.ParseContactNumber(currField)))
                    repeated_Contacts.Add(parsedContact, new List<vCard>());

                repeated_Contacts[parsedContact].Add(this);
            }
        }

        private void AddRepeat(Dictionary<string, List<vCard>> repeated_Contacts, List<string> currFields)
        {
            foreach (var item in currFields)
            {
                if (!String.IsNullOrEmpty(item))
                {
                    string parsedContact = String.Empty;

                    if (!repeated_Contacts.ContainsKey(parsedContact = this.ParseContactNumber(item)))
                        repeated_Contacts.Add(parsedContact, new List<vCard>());

                    repeated_Contacts[parsedContact].Add(this);
                }
            }
        }

        private void SetFieldValue(ref string currField, string fieldNewValue, bool isPhoneNumber = true)
        {
            if (String.IsNullOrEmpty(currField))
            {
                currField = fieldNewValue;

                if (!isPhoneNumber && !currField.StartsWith("CHARSET=UTF-8;"))
                    currField = currField.Trim().Replace(";", String.Empty);
            }
        }

        private void SetFieldValue(ref List<string> currFields, string fieldNewValue, bool isPhoneNumber = true)
        {
            if (currFields != null)
            {
                string tmpStr = fieldNewValue;

                if (!isPhoneNumber && !tmpStr.StartsWith("CHARSET=UTF-8;"))
                    tmpStr = tmpStr.Trim().Replace(";", String.Empty);

                currFields.Add(tmpStr);
            }
        }

        //public void SetField_(string fieldKey, string fieldNewValue)
        //{
        //    switch (fieldKey.ToUpper())
        //    {
        //        case vCardTag.N: SetFieldValue(ref this.NAME, fieldNewValue, false); break;
        //        case vCardTag.FN: SetFieldValue(ref this.FULLNAME, fieldNewValue, false); break;
        //        case vCardTag.ORG: SetFieldValue(ref this.ORGANIZATION, fieldNewValue, false); break;

        //        case vCardTag.COUNTRYISO: SetFieldValue(ref this.COUNTRYISO, fieldNewValue, false); break;


        //        #region Phone Numbers

        //        //case vCardTag.CELL: SetFieldValue(ref this.TELEPHONE.CELL, fieldNewValue); break;
        //        //case vCardTag.CELL_PREF: SetFieldValue(ref this.TELEPHONE.CELL_PREF, fieldNewValue); break;

        //        //case vCardTag.HOME: SetFieldValue(ref this.TELEPHONE.HOME, fieldNewValue); break;
        //        //case vCardTag.HOME_FAX: SetFieldValue(ref this.TELEPHONE.HOME_FAX, fieldNewValue); break;
        //        //case vCardTag.HOME_PREF: SetFieldValue(ref this.TELEPHONE.HOME_PREF, fieldNewValue); break;

        //        //case vCardTag.PREF: SetFieldValue(ref this.TELEPHONE.PREF, fieldNewValue); break;
        //        //case vCardTag.VOICE: SetFieldValue(ref this.TELEPHONE.VOICE, fieldNewValue); break;
        //        //case vCardTag.VOICE_PREF: SetFieldValue(ref this.TELEPHONE.VOICE_PREF, fieldNewValue); break;

        //        //case vCardTag.WORK: SetFieldValue(ref this.TELEPHONE.WORK, fieldNewValue); break;
        //        //case vCardTag.WORK_FAX: SetFieldValue(ref this.TELEPHONE.WORK_FAX, fieldNewValue); break;
        //        //case vCardTag.WORK_PREF: SetFieldValue(ref this.TELEPHONE.WORK_PREF, fieldNewValue); break;
        //        #endregion

        //        default: break;
        //    }
        //}


        public void SetField(string fieldKey, string fieldNewValue)
        {
            switch (fieldKey)
            {
                case vCardTag.N: SetFieldValue(ref this.NAME, fieldNewValue, false); break;
                case vCardTag.FN: SetFieldValue(ref this.FULLNAME, fieldNewValue, false); break;
                case vCardTag.ORG: SetFieldValue(ref this.ORGANIZATION, fieldNewValue, false); break;

                case vCardTag.COUNTRYISO: SetFieldValue(ref this.COUNTRYISO, fieldNewValue, false); break;


                #region Phone Numbers

                case vCardTag.PREF: SetFieldValue(ref this.TELEPHONE.PREF, fieldNewValue); break;

                case vCardTag.CELL: SetFieldValue(ref this.TELEPHONE.CELL, fieldNewValue); break;
                case vCardTag.CELL_PREF: SetFieldValue(ref this.TELEPHONE.CELL_PREF, fieldNewValue); break;

                case vCardTag.HOME: SetFieldValue(ref this.TELEPHONE.HOME, fieldNewValue); break;
                case vCardTag.HOME_PREF: SetFieldValue(ref this.TELEPHONE.HOME_PREF, fieldNewValue); break;
                case vCardTag.HOME_FAX: SetFieldValue(ref this.TELEPHONE.HOME_FAX, fieldNewValue); break;

                case vCardTag.VOICE: SetFieldValue(ref this.TELEPHONE.VOICE, fieldNewValue); break;
                case vCardTag.VOICE_PREF: SetFieldValue(ref this.TELEPHONE.VOICE_PREF, fieldNewValue); break;

                case vCardTag.WORK: SetFieldValue(ref this.TELEPHONE.WORK, fieldNewValue); break;
                case vCardTag.WORK_FAX: SetFieldValue(ref this.TELEPHONE.WORK_FAX, fieldNewValue); break;
                case vCardTag.WORK_PREF: SetFieldValue(ref this.TELEPHONE.WORK_PREF, fieldNewValue); break;
                #endregion

                default: break;
            }
        }

        public bool AddUnique(Dictionary<string, vCard> unique_Contacts)
        {
            int lastUniqCount = unique_Contacts.Count;

            this.AddUnique(unique_Contacts, this.TELEPHONE.CELL);
            this.AddUnique(unique_Contacts, this.TELEPHONE.HOME);
            this.AddUnique(unique_Contacts, this.TELEPHONE.HOME_FAX);

            this.AddUnique(unique_Contacts, this.TELEPHONE.VOICE);
            this.AddUnique(unique_Contacts, this.TELEPHONE.WORK);
            this.AddUnique(unique_Contacts, this.TELEPHONE.WORK_FAX);

            this.AddUnique(unique_Contacts, this.TELEPHONE.CELL_PREF);
            this.AddUnique(unique_Contacts, this.TELEPHONE.HOME_PREF);
            this.AddUnique(unique_Contacts, this.TELEPHONE.PREF);
            this.AddUnique(unique_Contacts, this.TELEPHONE.WORK_PREF);
            this.AddUnique(unique_Contacts, this.TELEPHONE.VOICE_PREF);


            return lastUniqCount != unique_Contacts.Count;
        }

        public void AddRepeated(Dictionary<string, List<vCard>> repeated_Contacts)
        {
            this.AddRepeat(repeated_Contacts, this.TELEPHONE.CELL);
            this.AddRepeat(repeated_Contacts, this.TELEPHONE.HOME);
            this.AddRepeat(repeated_Contacts, this.TELEPHONE.HOME_FAX);

            this.AddRepeat(repeated_Contacts, this.TELEPHONE.VOICE);
            this.AddRepeat(repeated_Contacts, this.TELEPHONE.WORK);
            this.AddRepeat(repeated_Contacts, this.TELEPHONE.WORK_FAX);

            this.AddRepeat(repeated_Contacts, this.TELEPHONE.CELL_PREF);
            this.AddRepeat(repeated_Contacts, this.TELEPHONE.HOME_PREF);
            this.AddRepeat(repeated_Contacts, this.TELEPHONE.PREF);
            this.AddRepeat(repeated_Contacts, this.TELEPHONE.WORK_PREF);
            this.AddRepeat(repeated_Contacts, this.TELEPHONE.VOICE_PREF);
        }




        private Dictionary<string, vCard> m_Unique_PhoneNum = new Dictionary<string, vCard>();
        private Dictionary<string, List<vCard>> m_Repeated_PhoneNum = new Dictionary<string, List<vCard>>();

        public Dictionary<string, vCard> Unique_PhoneNumbers { get { return this.m_Unique_PhoneNum; } }
        public Dictionary<string, List<vCard>> Repeated_PhoneNumbers { get { return this.m_Repeated_PhoneNum; } }

        public void Process()
        {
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
        }

        private void Process(string currField)
        {
            string parsedContact = String.Empty;

            if (!String.IsNullOrEmpty(currField) && !this.m_Unique_PhoneNum.ContainsKey(parsedContact = this.ParseContactNumber(currField)))
                this.m_Unique_PhoneNum.Add(parsedContact, this);

            else
                this.AddRepeat(this.m_Repeated_PhoneNum, parsedContact);
        }

        private void Process(List<string> currFields)
        {
            string parsedContact = String.Empty;

            foreach (var item in currFields)
            {
                if (!String.IsNullOrEmpty(item) && !this.m_Unique_PhoneNum.ContainsKey(parsedContact = this.ParseContactNumber(item)))
                    this.m_Unique_PhoneNum.Add(parsedContact, this);

                else
                    this.AddRepeat(this.m_Repeated_PhoneNum, parsedContact);
            }
        }


        public void Dispose_Name()
        {
            // 3. First FULL NAME, then NAME, then ORGANIZATION. 
            //    this is the priority level Contact Name.
            //    only one Contact Name should be present.


            //this.FULLNAME = (String.IsNullOrEmpty(this.FULLNAME)) ? this.NAME : this.FULLNAME;

            //this.NAME = this.NAME = (String.IsNullOrEmpty(this.NAME)) ? this.ORGANIZATION : this.NAME;

            //this.FULLNAME = this.NAME = this.ORGANIZATION = (String.IsNullOrEmpty(this.ORGANIZATION)) ? "[NO_NAME_FOUND]" : this.ORGANIZATION;

            //if (String.IsNullOrEmpty(this.FULLNAME))
            //{
            //    this.FULLNAME = this.NAME;
            //}

            //if (String.IsNullOrEmpty(this.NAME))
            //{
            //    this.NAME = this.ORGANIZATION;
            //}

            //if (String.IsNullOrEmpty(this.ORGANIZATION))
            //{
            //    this.ORGANIZATION ==
            //}


            //if (String.IsNullOrEmpty(this.FULLNAME))
            //{
            //    this.FULLNAME = this.NAME;
            //}


            //--------- working
            //if (String.IsNullOrEmpty(this.FULLNAME))
            //{
            //    if (!String.IsNullOrEmpty(this.NAME))
            //    {
            //        this.FULLNAME = this.NAME;
            //    }
            //    else if (!String.IsNullOrEmpty(this.ORGANIZATION))
            //    {
            //        this.NAME = this.ORGANIZATION;
            //    }
            //    else
            //    {

            //    }
            //}
            //else
            //{
            //    this.NAME = this.ORGANIZATION = String.Empty;
            //}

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

            if (this.FULLNAME.Trim().Length < this.NAME.Trim().Length)
                this.FULLNAME = this.NAME;

            this.ORGANIZATION = this.NAME = null;
        }
    }
}
