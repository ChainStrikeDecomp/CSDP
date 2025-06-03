
using System;

/**
 * This class is a PLACEHOLDER. DO NOT ATTEMPT TO DECOMP THIS CLASS.
 * This class belongs to a Com2Us asset (for HIVE) so the class here is a placeholder
 * without functionality to facilitate code decomps.
 */
public static class HiveV4Info
{
    public enum CONTENTS_KEY
    {
        MoreGame = 1,
        PublicCafe = 2,
        SummonProbability = 3,
        ShopWithdrawal = 4,
        JapenAnalysisBook = 5
    }

    public enum HIVE_SERVER
    {
        QA = 0,
        DEV = 1,
        GLOBAL = 2,
        EU = 3,
        SEA = 4,
        KR = 5,
        JP = 6,
        CN = 7
    }

    public class Account
    {
        public long ID;
        public string Token;
        public string DID;
        public string Name;
        public string ImageUrl;
        public string LangCode;
    }

    public struct BandBanner
    {
        public int pid;
        public string image;
        public string link;
        public string start_date;
        public string end_date;
        public string type_link;
        public string type_banner;
    }

    public static void SetEngagementReady(bool JHFOKMNKFHA) { }

    internal static void CheckAndRunPurchaseInAppStoreForiOS() { }
}