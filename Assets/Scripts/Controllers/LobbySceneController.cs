using Goto;
using hive;
using MiniJSON;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Tutorial;
using UnityEngine;
using static GameDefine;
using static HiveV4Info;
using static MediaPlayerCtrl;
using static UPResourceManager;

public class LobbySceneController : MonoBehaviour
{
    public void Awake()
    {
        bool bVar1;
        string pSVar2;
        LoadingTimeProfiler pPVar3;
        RealTimePvPManager pRVar4;
        ReplayManager this_00;
        UIManager this_01;
        UPTutorialManager pUVar5;
        NetworkManager this_03;
        string KKBDEMFGPKN;
        HttpData_GetRealTimeBattleReplay this_04;
        IEnumerator routine;
        DateTime DStack_48;

        DStack_48 = ServerTimeInfo.TempGetServerTime();
        pSVar2 = Inlined.FUN_013a6648(DStack_48, "yyyy-MM-dd HH:mm:ss");
        pSVar2 = string.Concat("[í??êµ­ì?? ê¸°ì¤?] ì??ë²? í??ì?¬ ì??ê°? : ", pSVar2);
        UtilityClass.DeviceTestLogger(pSVar2, string.Empty);
        DStack_48 = ServerTimeInfo.GetServerCurrentTime(true);
        pSVar2 = Inlined.FUN_013a6648(DStack_48, "yyyy-MM-dd HH:mm:ss");
        pSVar2 = string.Concat("[UTC ê¸°ì¤?] ì??ë²? í??ì?¬ ì??ê°? : ", pSVar2);
        UtilityClass.DeviceTestLogger(pSVar2, string.Empty);
        pPVar3 = LoadingTimeProfiler.Instance;
        pRVar4 = RealTimePvPManager.Instance;
        pRVar4.ResetFriendShipBattle();
        pRVar4 = RealTimePvPManager.Instance;
        pRVar4.ResetThreeGradeBattle();
        bVar1 = EditorGameOption.IsBattleToolMode;
        if (!(bVar1))
        {
            bVar1 = EditorGameOption.IsReplayMode;
            if (bVar1)
            {
                this_00 = ReplayManager.Instance;
                this_00.StartReplayMode();
            }
            else
            {
                pSVar2 = EditorGameOption.ReplayRealTimePvpMatchKey;
                bVar1 = string.IsNullOrEmpty(pSVar2);
                if (!(bVar1))
                {
                    pSVar2 = EditorGameOption.ReplayRealTimePvpUserID;
                    bVar1 = string.IsNullOrEmpty(pSVar2);
                    if (!(bVar1))
                    {
                        this_03 = NetworkManager.Instance;
                        pSVar2 = EditorGameOption.ReplayRealTimePvpUserID;
                        KKBDEMFGPKN = EditorGameOption.ReplayRealTimePvpMatchKey;
                        this_04 = new(pSVar2, KKBDEMFGPKN);
                        this_03.SendPacket<HttpData_GetRealTimeBattleReplay>(this_04, this.ReceiveResult_ReceiveGetRealTimeBattleReplay, true);
                        pPVar3 = LoadingTimeProfiler.Instance;
                        if ((pPVar3) != (null))
                        {
                            return;
                        }
                        return;
                    }
                }
                pPVar3 = LoadingTimeProfiler.Instance;
                this_01 = UIManager.Instance;
                this_01.CreateMainUI(UIManager.eMAIN_UI.UI_Lobby);
                pPVar3 = LoadingTimeProfiler.Instance;
                bVar1 = EditorGameOption.IsValid_HiveModule;
                if (bVar1)
                {
                    AuthV4.checkBlacklist(true, (ResultAPI NOOCCCJJMLB, List<AuthV4MaintenanceInfo> HKAAIBDODHA) =>
                    {
                        string MOBPMGIGFHI;
                        MOBPMGIGFHI = NOOCCCJJMLB.toString();
                        UtilityClass.DeviceTestLogger("check black list", MOBPMGIGFHI);
                        return;
                    });
                }
                bVar1 = this.TryRealTimePvpReconnect();
                if (bVar1)
                {
                    return;
                }
                bVar1 = Flag.IsOpenning;
                if (bVar1)
                {
                    pUVar5 = UPTutorialManager.Instance;
                    if ((pUVar5) != (null))
                    {
                        pUVar5.ShowSkipButtonPrequel(false);
                        this.PlayPrequelEnding();
                        return;
                    }
                }
                SoundHelper.Play("bg_main", 0.0f);
                bVar1 = EditorGameOption.IsValid_HiveModule;
                if (bVar1)
                {
                    routine = this.LoadInviteInfo();
                    this.StartCoroutine(routine);
                }
                ToMove.TryExcute();
                pUVar5 = UPTutorialManager.Instance;
                pUVar5.Check();
            }
        }
        pPVar3 = LoadingTimeProfiler.Instance;
        if ((pPVar3) != (null))
        {
            return;
        }
        return;
    }

    public void ReceiveResult_ReceiveGetRealTimeBattleReplay(Dictionary<string, object> GDCDAPAAKAG)
    {
        UIManager this_00;
        TableManager pTVar1;
        GameInfo pGVar2;
        List<StageStr> this_01;
        object pUVar3;
        string pSVar4;
        byte[] DJAGLOHJFKI;
        RealTimePvPManager this_02;
        string POHLJIFLMCP;
        StageStr GStack_450;
        StageStr GStack_358;
        ChapterStr GStack_260;
        ChapterStr GStack_150;

        this_00 = UIManager.Instance;
        this_00.CreateMainUI(UIManager.eMAIN_UI.UI_Lobby);
        pTVar1 = TableManager.Instance;
        GStack_150 = pTVar1.GetChapter(GameDefine.ChapterType.RealTime_PVP, GameDefine.ChapterIndex.None, GameDefine.ComplexType.NONE);
        pGVar2 = GameInfo.Instance;
        GStack_260 = GStack_150;
        pGVar2.CurrentChapter = GStack_260;
        pGVar2 = GameInfo.Instance;
        pTVar1 = TableManager.Instance;
        this_01 = pTVar1.GetStageList(GStack_150.mID);
        GStack_358 = this_01[0];
        GStack_450 = GStack_358;
        pGVar2.CurrentStage = GStack_450;
        pUVar3 = GDCDAPAAKAG["replay_log"];
        if ((pUVar3) == (null))
        {
            LogClass.DebugLogError("ì??ë²?ì??ì?? ë°?ì?? ë¦¬í??ë ?ì?´ ì ?ë³´ê°? ë??ê°?ì?´ë?¤.", null);
        }
        else
        {
            pUVar3 = GDCDAPAAKAG["replay_log"];
            pSVar4 = Convert.ToString(pUVar3);
            DJAGLOHJFKI = Convert.FromBase64String(pSVar4);
            this_02 = RealTimePvPManager.Instance;
            pSVar4 = EditorGameOption.ReplayRealTimePvpUserID;
            POHLJIFLMCP = EditorGameOption.ReplayRealTimePvpMatchKey;
            this_02.ReplayRealTimePvP(pSVar4, DJAGLOHJFKI, POHLJIFLMCP);
        }
        return;
    }

    public bool TryRealTimePvpReconnect()
    {
        bool bVar1;
        UserInfo pUVar2;
        RealTimePvPManager this_00;
        RealTimePvpBattleInfo GStack_70;

        pUVar2 = UserInfo.Instance;
        GStack_70 = pUVar2.RealTimePvpBattleInfo;
        if ((GStack_70.mBattleState) == REAL_TIME_BATTLE_STATE.ING)
        {
            this_00 = RealTimePvPManager.Instance;
            this_00.ReStartRealTimePvP();
            pUVar2 = UserInfo.Instance;
            pUVar2.InitRealTimePvpBattleState();
            bVar1 = true;
        }
        else
        {
            bVar1 = false;
        }
        return bVar1;
    }

    public void OnDestroy()
    {
        this.StopAllCoroutines();
        return;
    }

    public IEnumerator LoadInviteInfo()
    {
        // note: this was edited away from JSONObject to MiniJSON.
        // this is to avoid a decomp on a Hive class.
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        bool bVar2;
        int iVar3;
        ZoneType ZVar4;
        int iVar5;
        int LNENGBAHBKI;
        string pSVar6;
        string json;
        Dictionary<string, object> pDVar7;
        object pUVar8;
        Dictionary<string, object> this_00;
        Account pHVar9;
        Encoding pEVar11;
        byte[] postData;
        WWW this_01;
        List<object> this_02;
        GameInfo pGVar14;
        string ppSVar15;
        int iStack_6c;
        int iStack_68;
        HIVE_SERVER HStack_64;

        WWW JHIOLEAGGEG = null;

        while (true)
        {
            HStack_64 = HiveV4Info.HIVE_SERVER.QA;
            if ((DKPPOLODFOJ) == (0))
            {
                DKPPOLODFOJ = -(1);
                this_00 = new();
                pHVar9 = HiveV4Info.Player;
                this_00["vid"] = pHVar9.ID;
                HStack_64 = HiveV4Info.HiveServerType;
                pSVar6 = HStack_64.ToString();
                this_00["server_id"] = pSVar6;
                pSVar6 = Application.identifier;
                this_00["appid"] = pSVar6;
                pSVar6 = Json.Serialize(this_00);
                UtilityClass.DeviceTestLogger("Load Invite Infos", pSVar6);
                ZVar4 = EditorGameOption.HiveServerZoneType;
                ppSVar15 = "https://sandbox-promotion.qpyou.cn/api/get/companion";
                if ((ZVar4) != (ZoneType.SANDBOX))
                {
                    ZVar4 = EditorGameOption.HiveServerZoneType;
                    if ((ZVar4) != (ZoneType.TEST))
                    {
                        ppSVar15 = "https://promotion.qpyou.cn/api/get/companion";
                    }
                }
#if CSDP_EXTEND_URLS
                ppSVar15 = DecompDefine.Instance.GetPromotionUrl("get/companion");
#endif
                pSVar6 = ppSVar15;
                pEVar11 = Encoding.UTF8;
                var uVar12 = this_00.ToString();
                if ((pEVar11) != (null))
                {
                    postData = pEVar11.GetBytes(uVar12);
                    this_01 = new(pSVar6, postData);
                    JHIOLEAGGEG = this_01;
                    DKPPOLODFOJ = -(3);
                    pGVar14 = GameInfo.Instance;
                    if ((pGVar14) != (null))
                    {
                        pGVar14.InvitedUserCount = 0;
                        DKPPOLODFOJ = 1;
                        HNDLHAEMIJF = JHIOLEAGGEG;
                        yield return HNDLHAEMIJF; continue;
                    }
                }
            }
            if ((DKPPOLODFOJ) != (1))
            {
                yield break;
            }
            DKPPOLODFOJ = -(3);
            pSVar6 = JHIOLEAGGEG.error;
            bVar2 = string.IsNullOrEmpty(pSVar6);
            if (!(bVar2))
            {
                UtilityClass.DeviceTestLogger("Failed Load Invite Infos", JHIOLEAGGEG.error);
                JHIOLEAGGEG.Dispose();
                JHIOLEAGGEG = null;
                yield break;
            }
            pSVar6 = String.Empty;
            json = JHIOLEAGGEG.text;
            pDVar7 = Json.Deserialize(json) as Dictionary<string, object>;
            bVar2 = pDVar7.ContainsKey("result_code");
            if (bVar2)
            {
                pUVar8 = pDVar7["result_code"];
                iVar3 = Convert.ToInt32(pUVar8);
            }
            else
            {
                iVar3 = 0;
            }
            bVar2 = pDVar7.ContainsKey("result_message");
            if (bVar2)
            {
                pUVar8 = pDVar7["result_message"];
                pSVar6 = Convert.ToString(pUVar8);
            }
            bVar2 = pDVar7.ContainsKey("count");
            if (bVar2)
            {
                pUVar8 = pDVar7["count"];
                iVar5 = Convert.ToInt32(pUVar8);
            }
            else
            {
                iVar5 = 0;
            }
            iStack_68 = iVar3;
            iStack_6c = iVar5;
            var method_00 = UtilityClass.StrFormat("result_code({0}), result_message({1}), count({2}) ", iStack_68, pSVar6, iStack_6c);
            UtilityClass.DeviceTestLogger("Load Invite Infos", method_00);
            if ((((iVar3) != (200)) || ((iVar5) < (1))) || !pDVar7.ContainsKey("companion"))
	        {
                JHIOLEAGGEG.Dispose();
                JHIOLEAGGEG = null;
                yield break;
            }
            pDVar7 = pDVar7["companion"] as Dictionary<string, object>;
            //pDVar7.ContainsKey("sender");
            bVar2 = pDVar7.ContainsKey("receiver");
            if (!(bVar2))
            {
                JHIOLEAGGEG.Dispose();
                JHIOLEAGGEG = null;
                yield break;
            }
            this_02 = pDVar7["receiver"] as List<object>;
            pGVar14 = GameInfo.Instance;
            LNENGBAHBKI = this_02.Count;
            pGVar14.InvitedUserCount = LNENGBAHBKI;
            JHIOLEAGGEG.Dispose();
            JHIOLEAGGEG = null;
            yield break;
        }
    }

    public void PlayPrequelEnding()
    {
        string NODFIHIECAB;
        string AIAGJMGMGMO;
        UPSceneManager this_00;
        UIManager pUVar3;
        UI_Video this_01;
        Vector2 VVar6;

        this_00 = UPSceneManager.Instance;
        this_00.EndFade(null, 0.5f);
        pUVar3 = UIManager.Instance;
        VVar6 = pUVar3.GetFullScreenSize();
        pUVar3 = UIManager.Instance;
        this_01 = pUVar3.CreateSubUI(UIManager.eSUB_UI.UI_Video) as UI_Video;
        AIAGJMGMGMO = "intro_2";
        NODFIHIECAB = "intro_2.mp4";
        this_01.PlayVideo(NODFIHIECAB, AIAGJMGMGMO, true, (int)VVar6.x, (int)VVar6.y, () =>
        {
            UPSceneManager this_00;

            this_00 = UPSceneManager.Instance;
            this_00.BeginFade(() =>
            {
                UIManager this_00;

                MarketAnalytics.SendEvent(MarketAnalytics.Event.Tutorial_Complete_0);
                Flag.IsOpenning = false;
                Flag.EnumBattleResult = GameDefine.EBATTLE_RESULT_TYPE.NONE;
                this_00 = UIManager.Instance;
                this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Video);
                SoundHelper.Play("bg_main", 0.0f);
                ToMove.TryExcute();
                HiveV4Info.CheckAndRunPurchaseInAppStoreForiOS();
                return;
            }, 0.1f, false, GameDefine.ELOADING_DESCRIPTION_TYPE.NONE);
            return;
        });
        return;
    }
}