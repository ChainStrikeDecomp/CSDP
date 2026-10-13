namespace hive
{
    public class IAPV4
    {
        public enum IAPV4Type
        {
            NOT_SELECTED = 0,
            APPLE_APPSTORE = 1,
            GOOGLE_PLAYSTORE = 2,
            HIVE_LEBI = 3,
            ONESTORE = 4,
            AMAZON_APPSTORE = 5,
            SAMSUNG_GALAXYSTORE = 6,
            HUAWAI_APPGALLERY = 7
        }

        public class IAPV4Product
        {
            public string productType;
            public string marketPid;
            public string currency;
            public double price;
            public string displayPrice;
            public string title;
            public string productDescription;
            public string originalJson;
            public string displayOriginalPrice;
            public double originalPrice;
            public string iconURL;
            public int coinsReward;
        }

        public class IAPV4Receipt
        {
            public IAPV4Type type;
            public IAPV4Product product;
            public string additionalInfo;
            public string hiveiapReceipt;
            public string bypassInfo;
        }
    }
}