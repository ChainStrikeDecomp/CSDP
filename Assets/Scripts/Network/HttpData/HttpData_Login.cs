using static HiveV4Info;
using static UPResourceManager;
using System.Collections.Generic;
using System;
using UnityEngine;
using hive;

public class HttpData_Login : HttpData
{
    public HttpData_Login() : base(true, true, true, 10)
    {
        base.Init();
    }

    protected override void SetSpecificData()
    {
        SystemLanguage AHKBKODAAAJ;
        bool bVar1;
        int iVar2 = 0;
        object pUVar3;
        string pSVar4;
        HerculesManager pAVar5;
        Account pHVar7;
        object pUVar9;
        GameInfo pGVar10;
        SystemLanguage pSVar13;
        string strB;
        string ppSVar15;
        Dictionary<string, object> pDVar16;
        int iStack_88;
        uint uStack_84;
        uint uStack_80;
        uint uStack_7c;
        DateTime DStack_78;
        SystemLanguage SStack_6c;

        SStack_6c = 0;
        DStack_78 = new();
        this.GKKBDGHNDAL["api_name"] = "Login";
        pDVar16 = this.PBMMIGPANOB;
        pDVar16["network_type"] = 1;
        pDVar16 = this.PBMMIGPANOB;
        pSVar4 = SystemInfo.deviceModel;
        pUVar3 = pSVar4.ToLower();
        pDVar16["device_model"] = pUVar3;
        pDVar16 = this.PBMMIGPANOB;
        pAVar5 = HerculesManager.Instance;
        uStack_7c = pAVar5.IsEmulator();
        pDVar16["is_emulator"] = uStack_7c;
        pDVar16 = this.PBMMIGPANOB;
        pAVar5 = HerculesManager.Instance;
        uStack_80 = pAVar5.IsRepackaged();
        pDVar16["is_repackaged"] = uStack_80;
        pDVar16 = this.PBMMIGPANOB;
        pAVar5 = HerculesManager.Instance;
        pUVar3 = pAVar5.GetFunnels();
        pDVar16["funnels"] = pUVar3;
        pAVar5 = HerculesManager.Instance;
        uStack_84 = pAVar5.IsRepackaged();
        pSVar4 = UtilityClass.StrFormat("IsRepackaged: {0}", uStack_84.ToString());
        LogClass.DebugLog(pSVar4, LogClass.EDEBUG_CATEGORY.DEBUG_NONE, 0, null);
        pAVar5 = HerculesManager.Instance;
        pSVar4 = pAVar5.GetFunnels();
        pSVar4 = UtilityClass.StrFormat("GetFunnels: {0}", pSVar4);
        LogClass.DebugLog(pSVar4, LogClass.EDEBUG_CATEGORY.DEBUG_NONE, 0, null);
        pDVar16 = this.PBMMIGPANOB;
        pUVar3 = SystemInfo.operatingSystem;
        pDVar16["os_version"] = pUVar3;
        pDVar16 = this.PBMMIGPANOB;
        pUVar3 = HiveV4Info.GetProviderUserId(AuthV4.ProviderType.GOOGLE);
        pDVar16["idp_pgs"] = pUVar3;
        pDVar16 = this.PBMMIGPANOB;
        pUVar3 = HiveV4Info.GetProviderUserId(AuthV4.ProviderType.APPLE);
        pDVar16["idp_game_center"] = pUVar3;
        pDVar16 = this.PBMMIGPANOB;
        pUVar3 = HiveV4Info.GetProviderUserId(AuthV4.ProviderType.FACEBOOK);
        pDVar16["idp_facebook"] = pUVar3;
        pDVar16 = this.PBMMIGPANOB;
        pUVar3 = HiveV4Info.GetProviderUserId(AuthV4.ProviderType.HIVE);
        pDVar16["idp_hive"] = pUVar3;
        pDVar16 = this.PBMMIGPANOB;
        iStack_88 = UPVersionInfo.GameIndexByAppID;
        if ((pDVar16) != (null))
        {
            pDVar16["game_index"] = iStack_88;
            pDVar16 = this.PBMMIGPANOB;
            pUVar3 = UPVersionInfo.AppVersion;
            pDVar16["app_version"] = pUVar3;
            pDVar16 = this.PBMMIGPANOB;
            pUVar3 = UPVersionInfo.ClientPatchVersion;
            pDVar16["patch_version"] = pUVar3;
            pDVar16 = this.PBMMIGPANOB;
            pUVar3 = EditorGameOption.ServerAppVersion;
            pDVar16["server_version"] = pUVar3;
            bVar1 = EditorGameOption.IsValid_HiveModule;
            pDVar16 = this.PBMMIGPANOB;
            if (bVar1)
            {
                pHVar7 = HiveV4Info.Player;
                pUVar3 = pHVar7.ImageUrl;
            }
            else
            {
                pUVar3 = "unknown";
            }
            pDVar16["hub_picture"] = pUVar3;
            bVar1 = EditorGameOption.IsValid_HiveModule;
            pDVar16 = this.PBMMIGPANOB;
            if (bVar1)
            {
                pHVar7 = HiveV4Info.Player;
                pUVar3 = pHVar7.Token;
            }
            else
            {
                pUVar3 = "unknown";
            }
            pDVar16["access_token"] = pUVar3;
            pDVar16 = this.PBMMIGPANOB;
            SStack_6c = Application.systemLanguage;
            pUVar3 = SStack_6c.ToString();
            if ((pUVar3) != (null))
            {
                pDVar16["device_language"] = pUVar3;
                pUVar9 = this.PBMMIGPANOB["device_language"];
                pSVar4 = Convert.ToString(pUVar9);
                UtilityClass.DeviceTestLogger("[login] language name", pSVar4);
                pGVar10 = GameInfo.Instance;
                pSVar4 = pGVar10.CurrentLanguage;
                bVar1 = string.IsNullOrEmpty(pSVar4);
                if (bVar1)
                {
                    pDVar16 = this.PBMMIGPANOB;
                    pUVar3 = "unknown";
                }
                else
                {
                    pGVar10 = GameInfo.Instance;
                    pSVar4 = pGVar10.CurrentLanguage;
                    pSVar13 = Enum.Parse<SystemLanguage>(pSVar4);
                    AHKBKODAAAJ = pSVar13;
                    pDVar16 = this.PBMMIGPANOB;
                    pUVar3 = UtilityClass.GetSystemLanguage_To_ISO639Code(AHKBKODAAAJ);
                }
                pDVar16["game_language"] = pUVar3;
                pUVar9 = this.PBMMIGPANOB["game_language"];
                pSVar4 = Convert.ToString(pUVar9);
                UtilityClass.DeviceTestLogger("[login] parsed system language", pSVar4);
                bVar1 = EditorGameOption.IsValid_HiveModule;
                pDVar16 = this.PBMMIGPANOB;
                if (bVar1)
                {
                    pUVar3 = Application.identifier;
                }
                else
                {
                    pUVar3 = "no_hive";
                }
                pDVar16["app_id"] = pUVar3;
                bVar1 = EditorGameOption.IsValid_HiveModule;
                pDVar16 = this.PBMMIGPANOB;
                if (bVar1)
                {
                    pHVar7 = HiveV4Info.Player;
                    var uStack_68 = pHVar7.ID;
                    pDVar16["player_id"] = uStack_68;
                    pDVar16 = this.PBMMIGPANOB;
                    pHVar7 = HiveV4Info.Player;
                    pUVar3 = pHVar7.DID;
                }
                else
                {
                    pDVar16["player_id"] = 0;
                    pDVar16 = this.PBMMIGPANOB;
                    uStack_7c = 0;
                    pUVar3 = uStack_7c;
                }
                pDVar16["channel_did"] = pUVar3;
                bVar1 = EditorGameOption.IsValid_HiveModule;
                if ((this.PBMMIGPANOB) != (null))
                {
                    if (bVar1)
                    {
                        ppSVar15 = "hive";
                    }
                    else
                    {
                        ppSVar15 = "hub";
                    }
                    this.PBMMIGPANOB["channel"] = ppSVar15;
                    var pUVar3_s = LocalPlayerData.GetString(LocalPlayerData.Type.ID);
                    bVar1 = EditorGameOption.IsValid_HiveModule;
                    if (bVar1)
                    {
                        pHVar7 = HiveV4Info.Player;
                        strB = pHVar7.ID.ToString();
                        iVar2 = pUVar3_s.CompareTo(strB);
                        pUVar3_s = strB;
                        if ((iVar2) != (0))
                        {
                            UtilityClass.DeviceTestLogger("new ID from login does not match existing ID", "");
                            LocalPlayerData.ResetLocalDataByAccount();
                            pGVar10 = GameInfo.Instance;
                            pGVar10.Init();
                        }
                    }
                    else
                    {
                        bVar1 = string.IsNullOrEmpty(pUVar3_s);
                        if (bVar1)
                        {
                            DStack_78 = DateTime.Now;
                            UnityEngine.Random.InitState(iVar2);
                            iVar2 = UnityEngine.Random.Range(10000000, 99999999);
                            pUVar3_s = UtilityClass.StrFormat("temp{0}", iVar2);
                        }
                    }
                    this.PBMMIGPANOB["channel_id"] = pUVar3_s;
                    LocalPlayerData.SetData_2(LocalPlayerData.Type.ID, pUVar3_s);
                    return;
                }
            }
        }
    }
}