using Quest.Enum;
using System;

namespace Quest.Struct
{
    public class CountSet
    {
        public int mValue;
        public int mID;
        public int mCondType;
        public int mCondValue; 
        public WorkType mWorkType;

        public CountSet(int DACPJPKFMAG, int LNENGBAHBKI, int GIPDKOCDANE, int BMANPJIDLIO, WorkType BJNMJLJEPAF)
        {
            mValue = LNENGBAHBKI;
            mID = DACPJPKFMAG;
            mCondType = GIPDKOCDANE;
            mCondValue = BMANPJIDLIO;
            mWorkType = BJNMJLJEPAF;
        }

        public void ResetValue()
        {
            this.mValue = 0;
            return;
        }

        public void Count(int LNENGBAHBKI)
        {
            this.mValue = (this.mValue) + (LNENGBAHBKI);
            return;
        }

        public void Update(int LNENGBAHBKI)
        {
            this.mValue = LNENGBAHBKI;
            return;
        }
    }
}