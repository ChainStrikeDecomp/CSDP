using MiniJSON;
using System;
using System.Collections.Generic;
using System.Net;
using Unity.Services.Authentication;
using Unity.Services.Authentication.PlayerAccounts;
using Unity.Services.Core;
using UnityEngine;
using UnityEngine.Networking;

namespace hive
{
    public class AuthV4
    {
        private static bool autoSignIn = false;
        private static ProviderInfo lastProvider = null;
        private static Action unitySigninHandler = null;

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

        private static PlayerInfo playerInfo;

        public static ResultAPI GetDummyResponse() => new() { code = ResultAPI.Code.Success, errorCode = ResultAPI.ErrorCode.SUCCESS };
        public static ResultAPI GetErrorResponse(ResultAPI.ErrorCode error = ResultAPI.ErrorCode.RESPONSE_FAIL) => new() { code = ResultAPI.Code.AuthV4HIVENetworkError, errorCode = error };

        private static void AuthRequestGet(string endpoint, Action<ResultAPI, Dictionary<string, object>> callback)
        {
            if (string.IsNullOrEmpty(DecompDefine.Instance.AuthUrl))
            {
                LogClass.DebugLogError($"AuthV4 request attempted before decomp paths are initialized: {endpoint}", null);
                callback(GetDummyResponse(), new());
            }
            else
            {
                UnityWebRequest webRequest = UnityWebRequest.Get($"{DecompDefine.Instance.AuthUrl}{endpoint}");
                var operation = webRequest.SendWebRequest();
                operation.completed += (op) =>
                {
                    if (webRequest.result == UnityWebRequest.Result.Success)
                    {
                        var response = Json.Deserialize(webRequest.downloadHandler.text) as Dictionary<string, object>;
                        LogClass.DebugLog($"AuthV4 success {endpoint}: {webRequest.downloadHandler.text}", LogClass.EDEBUG_CATEGORY.DEBUG_NETWORK, 0, null);
                        callback(GetDummyResponse(), response);
                    }
                    else
                    {
                        var resultDetail = webRequest.downloadHandler != null && webRequest.downloadHandler.text != null ? webRequest.downloadHandler.text : "Unknown error";
                        LogClass.DebugLogError($"AuthV4 request failed {endpoint}: {webRequest.downloadHandler.text}", null);
                        callback(GetErrorResponse(), new());
                    }
                    webRequest.Dispose();
                };
            }
        }

        private static void AuthRequestPost(string endpoint, Dictionary<string, object> data, Action<ResultAPI, Dictionary<string, object>> callback)
        {
            if (string.IsNullOrEmpty(DecompDefine.Instance.AuthUrl))
            {
                LogClass.DebugLogError($"AuthV4 request attempted before decomp paths are initialized: {endpoint}", null);
                callback(GetDummyResponse(), new());
            }
            else
            {
                var requestData = Json.Serialize(data);
                LogClass.DebugLog($"AuthV4 request {endpoint}: {requestData}", LogClass.EDEBUG_CATEGORY.DEBUG_NETWORK, 0, null);
                UnityWebRequest webRequest = UnityWebRequest.Post($"{DecompDefine.Instance.AuthUrl}{endpoint}", requestData, "application/json");
                var operation = webRequest.SendWebRequest();
                operation.completed += (op) =>
                {
                    if (webRequest.result == UnityWebRequest.Result.Success)
                    {
                        var response = Json.Deserialize(webRequest.downloadHandler.text) as Dictionary<string, object>;
                        LogClass.DebugLog($"AuthV4 success {endpoint}: {webRequest.downloadHandler.text}", LogClass.EDEBUG_CATEGORY.DEBUG_NETWORK, 0, null);
                        callback(GetDummyResponse(), response);
                    }
                    else
                    {
                        var resultDetail = webRequest.downloadHandler != null && webRequest.downloadHandler.text != null ? webRequest.downloadHandler.text : "Unknown error";
                        LogClass.DebugLogError($"AuthV4 request failed {endpoint}: {webRequest.downloadHandler.text}", null);
                        callback(GetErrorResponse(), new());
                    }
                    webRequest.Dispose();
                };
            }
        }

        public static void GenericNotSupported(string name, Action callback)
        {
            CommonMessageBox.Instance.ShowOk($"The '{name}' Hive function is not supported yet.", "", "Invalid Function", (_) => callback.Invoke());
        }

        private static void GenericNotSupported(string name, Action<ResultAPI> callback)
        {
            CommonMessageBox.Instance.ShowOk($"The '{name}' Hive function is not supported yet.", "", "Invalid Function", (_) => callback.Invoke(GetDummyResponse()));
        }

        internal static void checkMaintenance(bool b, Action<ResultAPI, List<AuthV4MaintenanceInfo>> callback)
        {
            AuthRequestGet("/checkMaintenance", (result, data) =>
            {
                if (!result.isSuccess())
                {
                    callback(result, null);
                }
                else
                {
                    if (data.ContainsKey("identity_provider_list"))
                    {
                        var providerList = data["identity_provider_list"] as List<object>;
                        var providers = new List<ProviderType>();
                        foreach(var p in providerList)
                        {
                            providers.Add((ProviderType)Convert.ToInt32(p));
                        }

                        HiveV4Info.SetProviderList(providers);
                    }
                    callback(result, new());
                }
            });
        }

        internal static PlayerInfo getPlayerInfo()
        {
            return playerInfo;
        }

        internal static bool isAutoSignIn()
        {
            if (LocalPlayerData.GetInt(LocalPlayerData.Type.AUTO_LOGIN_TYPE) != 0)
            {
                return true;
            }
            return autoSignIn && lastProvider != null;
        }

        internal static void setProviderChangedListener(Action<ResultAPI, ProviderInfo> onAuthV4SetProviderChangedListener) { }

        internal static void setup(Action<ResultAPI, bool, string, List<ProviderType>> callback)
        {
            // FYI: can't use this for anything. DecompDefine URLs aren't filled until later, because gameserver URL hasn't been determined yet.
            ResultAPI dummy = new();
            dummy.code = ResultAPI.Code.Success;
            dummy.errorCode = ResultAPI.ErrorCode.SUCCESS;
            callback(dummy, false, "DID", new() { ProviderType.HIVE });
        }

        internal static async void signOut(Action<ResultAPI> callback)
        {
            // remove auto-signin
            LocalPlayerData.Clear(LocalPlayerData.Type.AUTO_LOGIN_TYPE);
            // remove cached credentials
            playerInfo = null;
            autoSignIn = false;
            lastProvider = null;
            // remove any Unity signin
            if (UnityServices.State != ServicesInitializationState.Initialized)
            {
                await UnityServices.InitializeAsync();
            }

            PlayerAccountService.Instance.SignOut();
            AuthenticationService.Instance.SignOut(clearCredentials: true);

            callback(GetDummyResponse());
        }

        internal static void signIn(ProviderType NCPMFIEDBCB, onAuthV4SignIn callback)
        {
            if (NCPMFIEDBCB == ProviderType.AUTO && autoSignIn && lastProvider != null && playerInfo != null)
            {
                playerInfo.providerInfoData = new() { { lastProvider.providerType, lastProvider } };
                callback(GetDummyResponse(), getPlayerInfo());
                return;
            }
            else if (NCPMFIEDBCB == ProviderType.AUTO && LocalPlayerData.GetInt(LocalPlayerData.Type.AUTO_LOGIN_TYPE) != 0)
            {
                var provider = (ProviderType)LocalPlayerData.GetInt(LocalPlayerData.Type.AUTO_LOGIN_TYPE);
                if (provider != ProviderType.UNITY && provider != ProviderType.GUEST)
                {
                    callback(GetErrorResponse(), null);
                    return;
                }
                unitySignIn(unitySignInPost, callback);
                return;
            }

            var commonData = new Dictionary<string, object>() { { "provider_type", (int)NCPMFIEDBCB } };
            // different sign-in methods might pop up a webview.
            if (NCPMFIEDBCB == ProviderType.LOCAL)
            {
                AuthRequestPost($"/signIn", commonData, (result, data) => commonSignInResponse(result, data, callback));
            }
            else if (NCPMFIEDBCB == ProviderType.LOCAL_OTHER)
            {
                var input = UIManager.Instance.CreateSubUI(UIManager.eSUB_UI.UI_InputPlayer) as UI_InputPlayer;
                input.Init((inputId) =>
                {
                    UIManager.Instance.DeleteSubUI(UIManager.eSUB_UI.UI_InputPlayer);
                    commonData["other_user_id"] = inputId;
                    AuthRequestPost($"/signIn", commonData, (result, data) => commonSignInResponse(result, data, callback));
                });
            }
            else if (NCPMFIEDBCB == ProviderType.UNITY)
            {
                unitySignIn(unitySignInPost, callback);
            }
            else if (NCPMFIEDBCB == ProviderType.GUEST)
            {
                guestSignIn(unitySignInPost, callback);
            }
            else
            {
                CommonMessageBox.Instance.ShowOk("The authentication method selected is not supported yet.", "", "Invalid Auth", null);
            }
        }

        private static async void unitySignIn(Action<onAuthV4SignIn> post, onAuthV4SignIn callback)
        {
            try
            {
                if (UnityServices.State != ServicesInitializationState.Initialized)
                {
                    await UnityServices.InitializeAsync();
                }

                if (unitySigninHandler != null)
                {
                    PlayerAccountService.Instance.SignedIn -= unitySigninHandler;
                }
                unitySigninHandler = () => SignInWithUnityAuth(post, callback);
                PlayerAccountService.Instance.SignedIn += unitySigninHandler;

                if (PlayerAccountService.Instance.IsSignedIn)
                {
                    post(callback);
                    return;
                }

                if (AuthenticationService.Instance.SessionTokenExists)
                {
                    await AuthenticationService.Instance.SignInAnonymouslyAsync();
                    post(callback);
                    return;
                }

                await PlayerAccountService.Instance.StartSignInAsync();
            }
            catch (PlayerAccountsException ex)
            {
                Debug.LogException(ex);
                callback(GetErrorResponse(ResultAPI.ErrorCode.INVALID_SESSION), null);
            }
            catch (AuthenticationException ex)
            {
                Debug.LogException(ex);
                callback(GetErrorResponse(ResultAPI.ErrorCode.INVALID_SESSION), null);
            }
            catch (RequestFailedException ex)
            {
                Debug.LogException(ex);
                callback(GetErrorResponse(ResultAPI.ErrorCode.RESPONSE_FAIL), null);
            }
        }

        private static async void guestSignIn(Action<onAuthV4SignIn> post, onAuthV4SignIn callback)
        {
            try
            {
                if (UnityServices.State != ServicesInitializationState.Initialized)
                {
                    await UnityServices.InitializeAsync();
                }

                await AuthenticationService.Instance.SignInAnonymouslyAsync();
                post(callback);
                return;
            }
            catch (PlayerAccountsException ex)
            {
                Debug.LogException(ex);
                callback(GetErrorResponse(ResultAPI.ErrorCode.INVALID_SESSION), null);
            }
            catch (AuthenticationException ex)
            {
                Debug.LogException(ex);
                callback(GetErrorResponse(ResultAPI.ErrorCode.INVALID_SESSION), null);
            }
            catch (RequestFailedException ex)
            {
                Debug.LogException(ex);
                callback(GetErrorResponse(ResultAPI.ErrorCode.RESPONSE_FAIL), null);
            }
        }

        private async static void SignInWithUnityAuth(Action<onAuthV4SignIn> post, onAuthV4SignIn callback)
        {
            try
            {
                await AuthenticationService.Instance.SignInWithUnityAsync(PlayerAccountService.Instance.AccessToken);
                post(callback);
            }
            catch (AuthenticationException ex)
            {
                Debug.LogException(ex);
                callback(GetErrorResponse(ResultAPI.ErrorCode.INVALID_SESSION), null);
            }
            catch (RequestFailedException ex)
            {
                Debug.LogException(ex);
                callback(GetErrorResponse(ResultAPI.ErrorCode.RESPONSE_FAIL), null);
            }
        }

        private static async void unitySignInPost(onAuthV4SignIn callback)
        {
            var commonData = new Dictionary<string, object>() { { "provider_type", (int)ProviderType.UNITY }, { "access_token", AuthenticationService.Instance.AccessToken } };
            AuthRequestPost($"/signIn", commonData, (result, data) => commonSignInResponse(result, data, callback));
        }

        private static async void unityConnectPost(onAuthV4SignIn callback)
        {
            NetworkManager.Instance.SendPacket<HttpData_ConnectUnity>(new(AuthenticationService.Instance.AccessToken), (result) =>
            {
                var providerId = result["provider_id"] as string;
                playerInfo.providerInfoData[ProviderType.UNITY] = new() { providerType = ProviderType.UNITY, providerUserId = providerId };
                callback(GetDummyResponse(), getPlayerInfo());
            }, true);
        }

        private static void commonSignInResponse(ResultAPI result, Dictionary<string, object> data, onAuthV4SignIn callback)
        {
            if (!result.isSuccess())
            {
                autoSignIn = false;
                lastProvider = null;
                callback(result, null);
            }
            else
            {
                var providerType = (ProviderType)Convert.ToInt32(data["provider_type"]);
                playerInfo = new()
                {
                    playerId = Convert.ToInt64(data["player_id"]),
                    playerName = data["player_name"] as string,
                    did = data["did"] as string,
                    providerInfoData = new()
                            {
                                { providerType, new() { providerType = providerType, providerUserId = data["provider_user"] as string } }
                            },
                    playerToken = data["player_token"] as string
                };

                LocalPlayerData.SetData_3(LocalPlayerData.Type.AUTO_LOGIN_TYPE, (int)providerType);

                lastProvider = playerInfo.providerInfoData[providerType];
                autoSignIn = true;

                callback(GetDummyResponse(), getPlayerInfo());
            }
        }

        internal static void checkBlacklist(bool v, Action<ResultAPI, List<AuthV4MaintenanceInfo>> value)
        {
            value.Invoke(new(), new());
        }

        internal static void showProfile(long id, Action<ResultAPI> callback) => GenericNotSupported("Profile Display", callback);

        internal static void showInquiry(Action<ResultAPI> callback) => GenericNotSupported("User Inquiry", callback);

        internal static void showTerms(Action<ResultAPI> callback) => GenericNotSupported("Terms of Service", callback);

        internal static void showConflictSelection(object o, JSONObject j, Action<ResultAPI, PlayerInfo> callback) => callback.Invoke(GetDummyResponse(), getPlayerInfo());
        internal static void resolveConflict(Action<ResultAPI> callback) => callback.Invoke(GetDummyResponse());

        internal static void connect(ProviderType type, Action<ResultAPI, PlayerInfo> callback)
        {
            if (type == ProviderType.UNITY)
            {
                unitySignIn(unityConnectPost, (r, p) => callback.Invoke(r, p));
            }
            else
            {
                GenericNotSupported("Connect Non Unity Provider", (r) => callback.Invoke(r, null));
                return;
            }
        }
        internal static void disconnect(ProviderType type, Action<ResultAPI> callback) => GenericNotSupported("Disconnect Provider", callback);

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
            AUTO = 12,
#if CSDP_CUSTOM_SERVER_LIST
            LOCAL = 13,
            LOCAL_OTHER = 14,
            UNITY = 15
#endif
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