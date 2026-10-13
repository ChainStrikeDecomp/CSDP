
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
    public static int ConnectedIDPCount 
    {
        get => AuthV4.getPlayerInfo().providerInfoData.Keys.Count;
    }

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

    private static List<AuthV4.ProviderType> ProviderList { get; set; } = new() { AuthV4.ProviderType.HIVE };

    public static void SetEngagementReady(bool JHFOKMNKFHA) { }

    internal static void CheckAndRunPurchaseInAppStoreForiOS() { }

    internal static void SetEngagementListener() { }

    internal static void Init() { }

    internal static void SetProviderList(List<AuthV4.ProviderType> LBOEAHJPDGD) 
    {
        ProviderList = LBOEAHJPDGD;
    }

    internal static void ShowUISelectProvider(Action value)
    {
        value();
    }

    internal static void StartSetting() { }

    internal static void SetHiveLanguage() { }

    internal static void SetHiveServerInfo(NetworkManager.ServerType LFEDPDGKNNK) 
    {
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
        return ProviderList.Contains(p);
    }

    internal static void CustomWebView(CONTENTS_KEY key, PromotionCustomType type)
    {
        /*
         * var webview = UIManager.Instance.CreateSubUI(UIManager.eSUB_UI.UI_Webview) as UI_Webview;
            webview.SetCallback("AuthCompleted", DoAuthCallback);
            webview.StartView(url);
        */
        AuthV4.GenericNotSupported("Webview", () => { });
        return;
    }

    private static void DoAuthCallback(Dictionary<string, object> dictionary)
    {
        throw new NotImplementedException();
    }

    internal static void LoadIapV4ShopInfoInHive(Action value1, Action value2)
    {
        throw new NotImplementedException();
    }

    public static HiveV4Info.Account Player
    {
        get
        {
            var playerInfo = AuthV4.getPlayerInfo();
            return new()
            {
                DID = playerInfo.did,
                ID = playerInfo.playerId,
                Name = playerInfo.playerName,
                Token = playerInfo.playerToken
            };
        }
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

    internal static bool IsConnected(AuthV4.ProviderType provider) => AuthV4.getPlayerInfo().providerInfoData.ContainsKey(provider);

    internal static void UpdatePlayer()
    {
    }

    internal static void PurchaseInapp(string pSVar2, Action<IAPV4.IAPV4Receipt> success, Action<ResultAPI> fail)
    {
        AuthV4.GenericNotSupported("In-app Purchases", () => { fail.Invoke(AuthV4.GetDummyResponse()); });
    }

    internal static string ParseIapv4Result(ResultAPI.ErrorCode gGENKBKPLEH)
    {
        return "In-app purchases are not supported.";
    }
}