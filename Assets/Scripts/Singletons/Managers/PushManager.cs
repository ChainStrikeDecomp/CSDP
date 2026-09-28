using hive;
using System;
using System.Collections.Generic;
using UnityEngine;
using static GameDefine;
using static hive.Push;
using static UPResourceManager;

public class PushManager : SingletonT<PushManager>
{
    private const int MAHLOIENONC = 1002;
    private bool _FNMJCEEDFLP_k__BackingField;
    private bool _BBBGCKBJJAI_k__BackingField;
    private bool _FBLFEEKJBIO_k__BackingField;

    public bool IsAllowPushToGame { get => _FNMJCEEDFLP_k__BackingField; }
    public bool IsAllowPushToNight { get => _FBLFEEKJBIO_k__BackingField; }
    public bool IsAllowPushToNotice { get => _BBBGCKBJJAI_k__BackingField; }

    public enum GAME_PUSH_FLAG
    {
        Use = 1,
        NotUse = 2
    }

    public enum IDs
    {
        PVE_PUSH_ID = 10100,
        PVP_PUSH_ID = 20200,
        FREE_SPECIAL_SUMMON_PUSH_ID = 30301
    }

    public void Init(PushManager.GAME_PUSH_FLAG CIAAJGKPOAP)
    {
        bool bVar1;

        bVar1 = EditorGameOption.IsValid_HiveModule;
        if (bVar1)
        {
            bVar1 = EditorGameOption.IsValid_HiveModule;
            if (bVar1)
            {
                Push.unregisterLocalPush(0x2774);
            }
            bVar1 = EditorGameOption.IsValid_HiveModule;
            if (bVar1)
            {
                Push.unregisterLocalPush(0x4ee8);
            }
            bVar1 = EditorGameOption.IsValid_HiveModule;
            if (bVar1)
            {
                Push.unregisterLocalPush(0x765d);
            }
            this._FNMJCEEDFLP_k__BackingField = (CIAAJGKPOAP) == (PushManager.GAME_PUSH_FLAG.Use);
            Push.getRemotePush((NOOCCCJJMLB, MADOLJBFOCC) =>
            {
                bool bVar1;
                string pSVar2;
                bool auStack_34;

                auStack_34 = false;
                pSVar2 = NOOCCCJJMLB.toString();
                UtilityClass.DeviceTestLogger("ë¦¬ëª¨í?¸ í?¸ì?? ì??í?? ì¡°í?? ê²°ê³¼", pSVar2);
                bVar1 = NOOCCCJJMLB.isSuccess();
                if (bVar1)
                {
                    this._BBBGCKBJJAI_k__BackingField = MADOLJBFOCC.isAgreeNotice;
                    auStack_34 = this._FNMJCEEDFLP_k__BackingField;
                    this._FBLFEEKJBIO_k__BackingField = MADOLJBFOCC.isAgreeNight;
                    pSVar2 = auStack_34.ToString();
                    UtilityClass.DeviceTestLogger("[Init] PushManager backing 1", pSVar2);
                    auStack_34 = this._BBBGCKBJJAI_k__BackingField;
                    pSVar2 = auStack_34.ToString();
                    UtilityClass.DeviceTestLogger("[Init] PushManager isAgreeNotice", pSVar2);
                    auStack_34 = this._FBLFEEKJBIO_k__BackingField;
                    pSVar2 = auStack_34.ToString();
                    UtilityClass.DeviceTestLogger("[Init] PushManager isAgreeNight", pSVar2);
                }
                else
                {
                    this._BBBGCKBJJAI_k__BackingField = false;
                    this._FBLFEEKJBIO_k__BackingField = false;
                }
                return;
            });
            return;
        }
        this._FBLFEEKJBIO_k__BackingField = false;
        this._FNMJCEEDFLP_k__BackingField = false;
        this._BBBGCKBJJAI_k__BackingField = false;
        return;
    }

    public void UpdateLocalPush()
    {
        int iVar1;
        bool bVar2;
        TableManager pTVar3;
        UserInfo pUVar4;
        UserGoodsObj pGVar5;
        string pSVar6;
        string pSVar7;
        Dictionary<int, SummonInfoStr> this_00;
        bool uVar8;
        GameTableDataStr GVar10;
        SummonInfoStr GStack_470;
        UserExpStr local_3d0;
        SummonInfoStr local_3d0_sm;
        UserInfoObj GStack_330;
        KeyValuePair<int, SummonInfoStr> auStack_268;
        Dictionary<int, SummonInfoStr>.Enumerator auStack_1c0;
        SummonInfoStr auStack_100;

        bVar2 = EditorGameOption.IsValid_HiveModule;
        if (bVar2)
        {
            Push.unregisterLocalPush(0x2774);
        }
        bVar2 = EditorGameOption.IsValid_HiveModule;
        if (bVar2)
        {
            Push.unregisterLocalPush(0x4ee8);
        }
        if ((this._FNMJCEEDFLP_k__BackingField) != (false))
        {
            pTVar3 = TableManager.Instance;
            pUVar4 = UserInfo.Instance;
            GStack_330 = pUVar4.UserInfoObj;
            local_3d0 = pTVar3.GetUserLevel(GStack_330.mLevel);
            pUVar4 = UserInfo.Instance;
            pGVar5 = pUVar4.Goods;
            iVar1 = pGVar5.mPveTicket;
            pTVar3 = TableManager.Instance;
            GVar10 = pTVar3.GetGameInfo(0x30da8, 0);
            iVar1 = ((local_3d0.mPVE_Ticket_Max) - (iVar1)) * (GVar10.mValue01);
            if ((0) < (iVar1))
            {
                pTVar3 = TableManager.Instance;
                pSVar6 = pTVar3.GetDescription("game_title_001");
                pTVar3 = TableManager.Instance;
                pSVar7 = pTVar3.GetDescription("game_option_039");
                this.RegistLocalPush(PushManager.IDs.PVE_PUSH_ID, pSVar6, pSVar7, "bar", (iVar1) + (300));
            }
            pUVar4 = UserInfo.Instance;
            pGVar5 = pUVar4.Goods;
            iVar1 = pGVar5.mPvpTicket;
            pTVar3 = TableManager.Instance;
            GVar10 = pTVar3.GetGameInfo(0x30da7, 0);
            iVar1 = ((local_3d0.mPVP_Ticket_Max) - (iVar1)) * (GVar10.mValue01);
            if ((0) < (iVar1))
            {
                pTVar3 = TableManager.Instance;
                pSVar6 = pTVar3.GetDescription("game_title_001");
                pTVar3 = TableManager.Instance;
                pSVar7 = pTVar3.GetDescription("game_option_040");
                this.RegistLocalPush(PushManager.IDs.PVP_PUSH_ID, pSVar6, pSVar7, "bar", (iVar1) + (300));
            }
            auStack_100 = new();
            pTVar3 = TableManager.Instance;
            this_00 = pTVar3.GetSummonTableInfo();
            var GStack_330_en = this_00.GetEnumerator();
            auStack_1c0 = GStack_330_en;
            do
            {
                uVar8 = auStack_1c0.MoveNext();
                if (!uVar8)
                {
                    GStack_470 = auStack_100;
                    this.UpdateSummonLocalPush(GStack_470);
                    return;
                }
                var GStack_330_kp = auStack_1c0.Current;
                auStack_268 = GStack_330_kp;
                local_3d0_sm = auStack_268.Value;
            } while ((local_3d0_sm.mId) != (0x3ea));
            var GStack_330_kp2 = auStack_1c0.Current;
            auStack_268 = GStack_330_kp2;
            local_3d0_sm = auStack_268.Value;
            auStack_100 = local_3d0_sm;
            GStack_470 = auStack_100;
            this.UpdateSummonLocalPush(GStack_470);
        }
        return;
    }

    public void RegistLocalPush(PushManager.IDs PFEALHCPLIB, string AHFAENKFOJE, string MFAICJHGAMD, string PAOCFJLIHDE, long GDGMOHJIFDG)
    {
        bool bVar1;
        LocalPush this_00;

        bVar1 = EditorGameOption.IsValid_HiveModule;
        if (bVar1)
        {
            if ((this._FNMJCEEDFLP_k__BackingField) == (false))
            {
                bVar1 = EditorGameOption.IsValid_HiveModule;
                if (bVar1)
                {
                    Push.unregisterLocalPush((int) PFEALHCPLIB);
                    return;
                }
            }
            else
            {
                bVar1 = string.IsNullOrEmpty(AHFAENKFOJE);
                if ((!(bVar1)) && !string.IsNullOrEmpty(MFAICJHGAMD))
                {
                    this_00 = new((int) PFEALHCPLIB, AHFAENKFOJE, MFAICJHGAMD, GDGMOHJIFDG);
                    this_00.type = PAOCFJLIHDE;
                    Push.registerLocalPush(this_00, (NOOCCCJJMLB, ODOIGFBMDFN) =>
                    {
                        bool bVar1;
                        string pSVar2;

                        pSVar2 = NOOCCCJJMLB.toString();
                        UtilityClass.DeviceTestLogger("registerLocalPush result ", pSVar2);
                        bVar1 = NOOCCCJJMLB.isSuccess();
                        if (!(bVar1))
                        {
                            return;
                        }
                        pSVar2 = ODOIGFBMDFN.toString();
                        UtilityClass.DeviceTestLogger("push info", pSVar2);
                        return;
                    });
                    return;
                }
            }
        }
        return;
    }

    public void UpdateSummonLocalPush(SummonInfoStr CAMNACADNEC)
    {
        bool bVar1;
        bool uVar4;
        UserInfo this_00;
        TableManager pTVar6;
        string pSVar7;
        string MFAICJHGAMD;
        object IPJKHGDPJFJ;
        double dVar8;
        SummonInfoStr GStack_180;
        SummonInfoStr auStack_e0;
        TimeSpan local_38;

        bVar1 = EditorGameOption.IsValid_HiveModule;
        if (bVar1)
        {
            Push.unregisterLocalPush(0x765d);
        }
        if ((this._FNMJCEEDFLP_k__BackingField) != (false))
        {
            auStack_e0 = new();
            uVar4 = CAMNACADNEC.Equals(auStack_e0);
            if ((!uVar4) && ((CAMNACADNEC.mId) == (0x3ea)) && ((0) < (CAMNACADNEC.mOfferwallHour)))
            {
                this_00 = UserInfo.Instance;
                auStack_e0 = CAMNACADNEC;
                GStack_180 = auStack_e0;
                local_38 = this_00.GetRemainSummonOfferWallTime(GStack_180);
                dVar8 = local_38.Ticks;
                if ((dVar8) <= (0.0f))
                {
                    bVar1 = EditorGameOption.IsValid_HiveModule;
                    if (bVar1)
                    {
                        Push.unregisterLocalPush(0x765d);
                    }
                    pSVar7 = "summon offer wall time expired";
                }
                else
                {
                    pTVar6 = TableManager.Instance;
                    pSVar7 = pTVar6.GetDescription("game_title_001");
                    pTVar6 = TableManager.Instance;
                    MFAICJHGAMD = pTVar6.GetDescription("game_option_065");
                    dVar8 = local_38.Ticks;
                    this.RegistLocalPush(PushManager.IDs.FREE_SPECIAL_SUMMON_PUSH_ID, pSVar7, MFAICJHGAMD, "bar", ((long)dVar8) + (300));
                    IPJKHGDPJFJ = local_38.ToString();
                    pSVar7 = UtilityClass.StrFormat("{0} offer is valid, push made", IPJKHGDPJFJ);
                }
                UtilityClass.DeviceTestLogger("FREE_SPECIAL_SUMMON_PUSH_ID", pSVar7);
            }
        }
        return;
    }

    public void SetGamePushState(PushManager.GAME_PUSH_FLAG OKGJGMNMFPB)
    {
        bool bVar1;
        NetworkManager this_00;
        HttpData_PushSetting BMNGCPCMGPJ;

        bVar1 = EditorGameOption.IsValid_HiveModule;
        if ((!(bVar1)) || (((OKGJGMNMFPB) == (GAME_PUSH_FLAG.Use)) == ((this._FNMJCEEDFLP_k__BackingField) != (false))))
        {
            return;
        }
        this_00 = NetworkManager.Instance;
        BMNGCPCMGPJ = new((int)OKGJGMNMFPB);
        this_00.SendPacket<HttpData_PushSetting>(BMNGCPCMGPJ, (Dictionary<string, object> IHDIMAPMCNH) =>
        {
            bool bVar1;
            int iVar2;
            object value;

            bVar1 = EditorGameOption.IsValid_HiveModule;
            if (bVar1)
            {
                Push.unregisterLocalPush(0x2774);
            }
            bVar1 = EditorGameOption.IsValid_HiveModule;
            if (bVar1)
            {
                Push.unregisterLocalPush(0x4ee8);
            }
            bVar1 = EditorGameOption.IsValid_HiveModule;
            if (bVar1)
            {
                Push.unregisterLocalPush(0x765d);
            }
            value = IHDIMAPMCNH["push_state"];
            iVar2 = Convert.ToInt32(value);
            this._FNMJCEEDFLP_k__BackingField = (iVar2) == (1);
            if ((iVar2) == (1))
            {
                this.UpdateLocalPush();
                return;
            }
            return;
        }, true);
        return;
    }

    public void SetHivePushState(bool KABFFGAGLJH, bool OECBBLIMKHP)
    {
        bool PHEIPHFDFCL;
        bool bVar1;
        RemotePush this_01;

        var use_notice = KABFFGAGLJH;
        var use_night = OECBBLIMKHP;
        bVar1 = EditorGameOption.IsValid_HiveModule;
        if (bVar1)
        {
            bVar1 = use_night;
            PHEIPHFDFCL = use_notice;
            this_01 = new(PHEIPHFDFCL, bVar1);
            var remotePush = this_01;
            Push.setRemotePush(this_01, (ResultAPI NOOCCCJJMLB, RemotePush EBLAKNECBDM) =>
            {
                string pSVar3;
                UIManager pUVar4;
                UI_Popup_Toast pUVar5;
                TableManager pTVar7;
                string ppSVar8;
                DateTime DStack_38;
                string pOVar6;

                pSVar3 = NOOCCCJJMLB.toString();
                UtilityClass.DeviceTestLogger("ë¦¬ëª¨í?¸ í?¸ì?? ì??í?? ì?¤ì ? ê²°ê³¼", pSVar3);
                if (((this._BBBGCKBJJAI_k__BackingField) != (false)) != ((remotePush.isAgreeNotice) != (false)))
                {
                    this._BBBGCKBJJAI_k__BackingField = remotePush.isAgreeNotice;
                    pSVar3 = Inlined.FUN_01240194(use_notice);
                    UtilityClass.DeviceTestLogger("ë¦¬ëª¨í?¸ ì??í?? ì??ì²­(ê³µì§?)", pSVar3);
                    pUVar4 = UIManager.Instance;
                    pUVar5 = pUVar4.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Toast) as UI_Popup_Toast;
                    if ((this._BBBGCKBJJAI_k__BackingField) == (false))
                    {
                        DStack_38 = ServerTimeInfo.GetServerCurrentTime(true);
                        pOVar6 = Inlined.FUN_013a6648(DStack_38, "yyyy.MM.dd HH:mm");
                        pTVar7 = TableManager.Instance;
                        ppSVar8 = "game_option_062";
                    }
                    else
                    {
                        DStack_38 = ServerTimeInfo.GetServerCurrentTime(true);
                        pOVar6 = Inlined.FUN_013a6648(DStack_38, "yyyy.MM.dd HH:mm");
                        pTVar7 = TableManager.Instance;
                        ppSVar8 = "game_option_061";
                    }
                    pSVar3 = pTVar7.GetDescription(ppSVar8);
                    pSVar3 = UtilityClass.StrFormat_1("{0} {1}", pOVar6, pSVar3);
                    pUVar5.Show(pSVar3);
                }
                if (((this._FBLFEEKJBIO_k__BackingField) != (false)) == ((remotePush.isAgreeNight) != (false)))
                {
                    return;
                }
                this._FBLFEEKJBIO_k__BackingField = remotePush.isAgreeNight;
                pSVar3 = Inlined.FUN_01240194(use_night);
                UtilityClass.DeviceTestLogger("ë¦¬ëª¨í?¸ ì??í?? ì??ì²­(ì?¼ê°?)", pSVar3);
                pUVar4 = UIManager.Instance;
                pUVar5 = pUVar4.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Toast) as UI_Popup_Toast;
                if ((this._FBLFEEKJBIO_k__BackingField) == (false))
                {
                    DStack_38 = ServerTimeInfo.GetServerCurrentTime(true);
                    pOVar6 = Inlined.FUN_013a6648(DStack_38, "yyyy.MM.dd HH:mm");
                    pTVar7 = TableManager.Instance;
                    ppSVar8 = "game_option_064";
                }
                else
                {
                    DStack_38 = ServerTimeInfo.GetServerCurrentTime(true);
                    pOVar6 = Inlined.FUN_013a6648(DStack_38, "yyyy.MM.dd HH:mm");
                    pTVar7 = TableManager.Instance;
                    ppSVar8 = "game_option_063";
                }
                pSVar3 = pTVar7.GetDescription(ppSVar8);
                pSVar3 = UtilityClass.StrFormat_1("{0} {1}", pOVar6, pSVar3);
                if ((pUVar5) != (null))
                {
                    pUVar5.Show(pSVar3);
                    return;
                }
            });
            return;
        }
        return;
    }
}