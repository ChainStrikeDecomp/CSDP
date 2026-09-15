
using hive;
using System;
using System.Collections.Generic;
using UnityEngine;

/**
 * This class is a PLACEHOLDER. DO NOT ATTEMPT TO DECOMP THIS CLASS.
 * This class belongs to a Com2Us asset (for HIVE) so the class here is a placeholder
 * without functionality to facilitate code decomps.
 */
public static class HiveV4Info
{
    public static bool IsIP_China { get => false; }
    public static bool IsShowIDPList { get; set; } = true;
    public static bool IsBlockCreateGuestUser { get; set; }
    public static bool IsGuestUser { get; set; }
    public static bool HasIDPList { get; set; } = true;
    public static bool IsChangedGameServer { get; set; }
    public static AuthV4.ProviderType LastAttemptedProviderType { get; set; }

    private static NetworkManager.ServerType ServerType { get; set; }
    public static HIVE_SERVER HiveServerType { get; set; } = HIVE_SERVER.DEV;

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
        public long ID = 0;
        public string Token = EditorGameOption.LocalKey;
        public string DID = "0";
        public string Name = string.Empty;
        public string ImageUrl = string.Empty;
        public string LangCode = string.Empty;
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

    internal static void SetEngagementListener() { }

    internal static void Init() { }

    internal static void SetProviderList(List<AuthV4.ProviderType> LBOEAHJPDGD) { }

    internal static void ShowUISelectProvider(Action value)
    {
        value();
    }

    internal static void StartSetting() { }

    internal static void SetHiveLanguage() { }

    internal static void SetHiveServerInfo(NetworkManager.ServerType LFEDPDGKNNK) 
    {
        if (string.IsNullOrEmpty(DecompDefine.Instance.AuthUrl))
        {
            NetworkManager.Instance.SendPacket(new HttpData_GetGameUrls(LFEDPDGKNNK), (result) =>
            {
                AuthV4.HiveAuthServer = result["auth_url"] as string;
            }, false);
        }
        else
        {
            AuthV4.HiveAuthServer = DecompDefine.Instance.AuthUrl;
        }

        ServerType = LFEDPDGKNNK;
    }

    internal static bool SetPlayerInfo(AuthV4.PlayerInfo PHCIOFDAIAM) { return true; }

    internal static void CheckValidMarketAccount(RuntimePlatform FPLGEJNOGJI, Action<bool> callback)
    {
        callback(true);
    }

    internal static void InitMarket(Action callback, bool v)
    {
        callback();
    }

    public static int GetProviderUserId(AuthV4.ProviderType p) => 0;

    public static bool IsProvidedType(AuthV4.ProviderType p)
    {
        if (p == AuthV4.ProviderType.HIVE || p == AuthV4.ProviderType.HIVE) return true;
        return false;
    }

    internal static void CustomWebView(CONTENTS_KEY moreGame, object vIEW)
    {
        
    }

    internal static void LoadIapV4ShopInfoInHive(Action value1, Action value2)
    {
        throw new NotImplementedException();
    }

    public static HiveV4Info.Account Player
    {
        get => new();
    }

    public static void UpdateBandBanners(List<object> CLGKDKHODFH)
    {
        return;
    }

    public static List<BandBanner> GetLobbyBandBanners()
    {
        return new();
    }

    public static void TryInappRestore(Action<bool> CLMJEMIFADL, bool DCHEFICIOBB)
    {
        CLMJEMIFADL.Invoke(false);
    }

    public static void CustomWebView_1(string LPBKKHLHGLP, PromotionCustomType LBAFOPDJGID)
    {

    }

    public static string GetShopDisplayPrice(string CDPNFNIPFAL, string DHMGBMLFDAK)
    {
        return "-";
    }

    internal static void ShowPromotion(PromotionType nOTICE, bool v)
    {
    }

    internal static List<BandBanner> GetBandBanners()
    {
        return new();
    }
}