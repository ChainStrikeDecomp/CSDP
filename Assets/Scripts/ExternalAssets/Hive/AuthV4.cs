using System;
using System.Collections.Generic;

namespace hive
{
    public class AuthV4
    {
        internal static string HiveAuthServer { get; set; }
        internal static PlayerInfo HivePlayerInfo { get; set; }

        public class ProfileInfo
        {
            public long playerId;
            public string playerName;
            public string playerImageUrl;
        }

        public class ProviderInfo
        {
            public ProviderType providerType;
            public string providerUserId;
        }

        public class PlayerInfo : ProfileInfo
        {
            public string playerToken;
            public string did;
            public Dictionary<ProviderType, ProviderInfo> providerInfoData;

            public string toString()
            {
                return $"{playerToken} {did} {providerInfoData.Count}";
            }
        }

        internal static void checkMaintenance(bool b, Action<ResultAPI, List<AuthV4MaintenanceInfo>> callback)
        {
            ResultAPI dummy = new();
            dummy.code = ResultAPI.Code.Success;
            dummy.errorCode = ResultAPI.ErrorCode.SUCCESS;
            callback(dummy, new());
        }

        internal static PlayerInfo getPlayerInfo()
        {
            PlayerInfo playerInfo = new();
            playerInfo.playerId = 1;
            playerInfo.playerName = "Internal";
            playerInfo.did = "internal";
            playerInfo.providerInfoData = new Dictionary<ProviderType, ProviderInfo>();
            playerInfo.playerToken = "internal";
            return playerInfo;
        }

        internal static bool isAutoSignIn()
        {
            return false;
        }

        internal static void setProviderChangedListener(Action<ResultAPI, ProviderInfo> onAuthV4SetProviderChangedListener) { }

        internal static void setup(Action<ResultAPI, bool, string, List<ProviderType>> callback)
        {
            ResultAPI dummy = new();
            dummy.code = ResultAPI.Code.Success;
            dummy.errorCode = ResultAPI.ErrorCode.SUCCESS;
            callback(dummy, false, "DID", new() { ProviderType.APPLE, ProviderType.FACEBOOK, ProviderType.GOOGLE });
        }

        internal static void signOut(Action<ResultAPI> callback)
        {
            ResultAPI dummy = new();
            dummy.code = ResultAPI.Code.Success;
            dummy.errorCode = ResultAPI.ErrorCode.SUCCESS;
            callback(dummy);
        }

        internal static void signIn(ProviderType NCPMFIEDBCB, onAuthV4SignIn callback)
        {
            ResultAPI dummy = new();
            dummy.code = ResultAPI.Code.Success;
            dummy.errorCode = ResultAPI.ErrorCode.SUCCESS;

            callback(dummy, getPlayerInfo());
        }

        internal static void checkBlacklist(bool v, Action<ResultAPI, List<AuthV4MaintenanceInfo>> value)
        {
            value.Invoke(new(), new());
        }

        public enum ProviderType
        {
            GUEST = 0,
            HIVE = 1,
            FACEBOOK = 2,
            GOOGLE = 3,
            QQ = 4,
            WEIBO = 5,
            VK = 6,
            WECHAT = 7,
            APPLE = 8,
            SIGNIN_APPLE = 9,
            LINE = 10,
            TWITTER = 11,
            AUTO = 12
        }

        public enum AuthV4MaintenanceActionType
        {
            OPEN_URL = 1,
            EXIT = 2,
            DONE = 3
        }

        public delegate void onAuthV4SignIn(ResultAPI NOOCCCJJMLB, PlayerInfo KDGECNELKLF);
    }
}