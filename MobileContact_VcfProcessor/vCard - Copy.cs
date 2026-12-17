using System;
using System.Collections.Generic;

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

    class Telephone
    {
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
    }

    class vCardTag
    {
        public const string COUNTRYISO = "COUNTRYISO";
        public const string FN = "FN";
        public const string N = "N";
        public const string ORG = "ORG";

        public const string CELL = "TEL;CELL";
        public const string CELL_PREF = "TEL;CELL;PREF";

        public const string HOME = "TEL;HOME";
        public const string HOME_FAX = "TEL;HOME;FAX";
        public const string HOME_PREF = "TEL;HOME;PREF";

        public const string PREF = "TEL;PREF";

        public const string VOICE = "VOICE";
        public const string VOICE_PREF = "TEL;VOICE;PREF";

        public const string WORK = "TEL;WORK";
        public const string WORK_FAX = "TEL;WORK;FAX";
        public const string WORK_PREF = "TEL;WORK;PREF";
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

        private void SetFieldValue(ref string currField, string fieldNewValue, bool isPhoneNumber = true)
        {
            if (String.IsNullOrEmpty(currField))
            {
                currField = fieldNewValue;

                if (!isPhoneNumber)
                    currField = currField.Trim().Replace(";", String.Empty);
            }
        }

        public void SetField(string fieldKey, string fieldNewValue)
        {
            switch (fieldKey.ToUpper())
            {
                case vCardTag.N: SetFieldValue(ref this.NAME, fieldNewValue, false); break;
                case vCardTag.FN: SetFieldValue(ref this.FULLNAME, fieldNewValue, false); break;
                case vCardTag.ORG: SetFieldValue(ref this.ORGANIZATION, fieldNewValue, false); break;

                case vCardTag.COUNTRYISO: SetFieldValue(ref this.COUNTRYISO, fieldNewValue, false); break;

                case vCardTag.CELL: SetFieldValue(ref this.TELEPHONE.CELL, fieldNewValue); break;
                case vCardTag.CELL_PREF: SetFieldValue(ref this.TELEPHONE.CELL_PREF, fieldNewValue); break;

                case vCardTag.HOME: SetFieldValue(ref this.TELEPHONE.HOME, fieldNewValue); break;
                case vCardTag.HOME_FAX: SetFieldValue(ref this.TELEPHONE.HOME_FAX, fieldNewValue); break;
                case vCardTag.HOME_PREF: SetFieldValue(ref this.TELEPHONE.HOME_PREF, fieldNewValue); break;

                case vCardTag.VOICE: SetFieldValue(ref this.TELEPHONE.PREF, fieldNewValue); break;
                case vCardTag.VOICE_PREF: SetFieldValue(ref this.TELEPHONE.VOICE_PREF, fieldNewValue); break;

                case vCardTag.WORK: SetFieldValue(ref this.TELEPHONE.WORK, fieldNewValue); break;
                case vCardTag.WORK_FAX: SetFieldValue(ref this.TELEPHONE.WORK_FAX, fieldNewValue); break;
                case vCardTag.WORK_PREF: SetFieldValue(ref this.TELEPHONE.WORK_PREF, fieldNewValue); break;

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




        Dictionary<string, vCard> m_Unique_PhoneNum = new Dictionary<string, vCard>();
        Dictionary<string, List<vCard>> m_Repeated_PhoneNum = new Dictionary<string, List<vCard>>();

        //public bool Process(Dictionary<string, vCard> unique_Contacts, Dictionary<string, List<vCard>> repeated_Contacts)
        public bool Process(Dictionary<string, vCard> unique_Contacts, Dictionary<string, List<vCard>> repeated_Contacts)
        {
            int lastUniqCount = unique_Contacts.Count;

            this.Process(unique_Contacts, repeated_Contacts, this.TELEPHONE.CELL);
            this.Process(unique_Contacts, repeated_Contacts, this.TELEPHONE.HOME);
            this.Process(unique_Contacts, repeated_Contacts, this.TELEPHONE.HOME_FAX);

            this.Process(unique_Contacts, repeated_Contacts, this.TELEPHONE.VOICE);
            this.Process(unique_Contacts, repeated_Contacts, this.TELEPHONE.WORK);
            this.Process(unique_Contacts, repeated_Contacts, this.TELEPHONE.WORK_FAX);

            this.Process(unique_Contacts, repeated_Contacts, this.TELEPHONE.CELL_PREF);
            this.Process(unique_Contacts, repeated_Contacts, this.TELEPHONE.HOME_PREF);
            this.Process(unique_Contacts, repeated_Contacts, this.TELEPHONE.PREF);
            this.Process(unique_Contacts, repeated_Contacts, this.TELEPHONE.WORK_PREF);
            this.Process(unique_Contacts, repeated_Contacts, this.TELEPHONE.VOICE_PREF);


            return lastUniqCount != unique_Contacts.Count;
        }

        private void Process(Dictionary<string, vCard> unique_Contacts, Dictionary<string, List<vCard>> repeated_Contacts, string currField)
        {
            string parsedContact = String.Empty;

            if (!String.IsNullOrEmpty(currField) && !unique_Contacts.ContainsKey(parsedContact = this.ParseContactNumber(currField)))
                unique_Contacts.Add(parsedContact, this);

            else
                this.AddRepeat(repeated_Contacts, parsedContact);
        }
    }
}
