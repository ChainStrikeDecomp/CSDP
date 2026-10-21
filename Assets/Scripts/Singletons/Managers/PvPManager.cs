using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;
using static GameDefine;
using static UIManager;
using static UPResourceManager;

public class PvPManager : MonoSingletonT<PvPManager>
{
    private GameDefine.BattleListData _JGMOBEGCIAD_k__BackingField;
    private int _DIAMFJCEPBC_k__BackingField;
    private GameDefine.BattleInfo _JJICOIFNMMB_k__BackingField;
    private GameDefine.BattleRankInfo _BDCFGGBCFOA_k__BackingField;
    private List<GameDefine.BattleDeckObj> NKENIOAGGJJ;
    private List<GameDefine.BattleDeckObj> NIFECDLEBCN;
    private bool FCFJIFLCMHN;
    private int _AMAPHILEEOC_k__BackingField;
    private GameDefine.EPVP_STATE _EJANINIIPCL_k__BackingField;
    private bool _JJKCBPJAFNH_k__BackingField;
    private List<GameDefine.SeasonObj> FECJONMKAJJ;
    public bool mIsLobbyMenuNexus;

    public GameDefine.BattleInfo mBattleInfo { get => _JJICOIFNMMB_k__BackingField; }
    public BattleListData mSelectedEnemyBattleList { get => _JGMOBEGCIAD_k__BackingField; }
    public int mPrevHonorPoint { get => _AMAPHILEEOC_k__BackingField; set => _AMAPHILEEOC_k__BackingField = value; }
    public EPVP_STATE mPvpState { get => _EJANINIIPCL_k__BackingField; set => _EJANINIIPCL_k__BackingField = value; }
    public bool mShowRefreshList { get => _JJKCBPJAFNH_k__BackingField; set => _JJKCBPJAFNH_k__BackingField = value; }
    public BattleRankInfo mBattleRankInfo { get => _BDCFGGBCFOA_k__BackingField; set => _BDCFGGBCFOA_k__BackingField = value; }

    public int mDefense_idx { get => _DIAMFJCEPBC_k__BackingField; set => _DIAMFJCEPBC_k__BackingField = value; }

    public void Awake()
    {
        GameObject target;
        target = this.gameObject;
        DontDestroyOnLoad(target);
        return;
    }

    public void ShowPvpUI(bool CAAEMJPJKCJ)
    {
        eMAIN_UI UVar1;
        UIManager pUVar2;
        NetworkManager this_00;
        HttpData_GetBattleRankInfo BMNGCPCMGPJ;
        this.FCFJIFLCMHN = CAAEMJPJKCJ;

        pUVar2 = UIManager.Instance;
        UVar1 = pUVar2.GetCurrentMainUiType();
        if ((UVar1) != (UIManager.eMAIN_UI.UI_Pvp))
        {
            pUVar2 = UIManager.Instance;
            pUVar2.CreateMainUI(UIManager.eMAIN_UI.UI_Pvp);
        }
        pUVar2 = UIManager.Instance;
        pUVar2.CreateSubUI(UIManager.eSUB_UI.UI_Loading_Server);
        this_00 = NetworkManager.Instance;
        BMNGCPCMGPJ = new();
        this_00.SendPacket<HttpData_GetBattleRankInfo>(BMNGCPCMGPJ, (Dictionary<string, object> IHMGNHGAFOE) =>
        {
            bool bVar1;
            int iVar2;
            UIManager this_01;
            GameDefine.EBATTLE_RANK_REQUEST_TYPE EODEHPPLFGM;
            List<BattleListData> this_02;
            BattleRankInfo GStack_e8;

            GStack_e8 = this.ParseGetBattleRankInfo(IHMGNHGAFOE);
            this._BDCFGGBCFOA_k__BackingField = GStack_e8;
            this.NIFECDLEBCN = this.NKENIOAGGJJ;
            bVar1 = this.IsSeason();
            if (!(bVar1))
            {
                this.ReceiveBattleInfo(IHMGNHGAFOE);
                if ((this.mIsLobbyMenuNexus) != (false))
                {
                    this.mIsLobbyMenuNexus = false;
                    this_01 = UIManager.Instance;
                    this_01.CreateSubUI(UIManager.eSUB_UI.UI_Nexus_Setting);
                }
                return;
            }
            var uVar5 = this._JJICOIFNMMB_k__BackingField.Equals(new BattleInfo());
            if (!uVar5)
            {
                this_02 = this._JJICOIFNMMB_k__BackingField.mBattleListDatas;
                iVar2 = this_02.Count;
                if ((iVar2) == (0))
                {
                    EODEHPPLFGM = EBATTLE_RANK_REQUEST_TYPE.NORMAL;
                }
                else
                {
                    EODEHPPLFGM = EBATTLE_RANK_REQUEST_TYPE.COMPLETE;
                }
            }
            else
            {
                EODEHPPLFGM = EBATTLE_RANK_REQUEST_TYPE.NORMAL;
            }
            this.SendBattleInfo(EODEHPPLFGM);
            if ((this.mIsLobbyMenuNexus) != (false))
            {
                this.mIsLobbyMenuNexus = false;
                this_01 = UIManager.Instance;
                this_01.CreateSubUI(UIManager.eSUB_UI.UI_Nexus_Setting);
            }
            return;
        }, true);
        return;
    }

    public void SetSeasons(List<object> NPCGMCIPLPE)
    {
        int iVar2;
        List<SeasonObj> this_00;
        object pDVar3;
        Dictionary<string, object> LKOBEGMOCCD;
        int index;
        SeasonObj GStack_80;

        this_00 = new();
        this.FECJONMKAJJ = this_00;
        index = 0;
        while (true)
        {
            iVar2 = NPCGMCIPLPE.Count;
            if ((iVar2) <= (index))
            {
                break;
            }
            pDVar3 = NPCGMCIPLPE[index];
            if ((pDVar3) != (null))
            {
                LKOBEGMOCCD = NPCGMCIPLPE[index] as Dictionary<string, object>;
                GStack_80 = ServerObjectParser.ParseSeasonObj(LKOBEGMOCCD);
                if ((GStack_80.mId) == (2))
                {
                    GStack_80.mId = 2;
                    this.FECJONMKAJJ.Add(GStack_80);
                }
            }
            index = (index) + (1);
        }
        return;
    }

    public void SendGetBattleDeck()
    {
        NetworkManager this_00;
        HttpData_GetBattleDeck this_01;

        this_00 = NetworkManager.Instance;
        this_01 = new(-1);
        this_00.SendPacket<HttpData_GetBattleDeck>(this_01, (JPEKCBHCIFE) =>
        {
            List<BattleDeckObj> pLVar1;
            pLVar1 = this.ParseBattleDeck(JPEKCBHCIFE);
            this.NKENIOAGGJJ = pLVar1;
            return;
        }, false);
        return;
    }

    public List<BattleDeckObj> ParseBattleDeck(Dictionary<string, object> BHPBBCJHJLN)
    {
        bool bVar2;
        int iVar3;
        List<BattleDeckObj> this_00;
        List<object> this_01;
        Dictionary<string, object> GDCDAPAAKAG;
        int index;
        BattleDeckObj auStack_88;
        BattleDeckObj auStack_70;

        this_00 = new();
        bVar2 = BHPBBCJHJLN.ContainsKey("deck_list");
        if (bVar2)
        {
            this_01 = BHPBBCJHJLN["deck_list"] as List<object>;
            index = 0;
            while (true)
            {
                iVar3 = this_01.Count;
                if ((iVar3) <= (index))
                {
                    break;
                }
                GDCDAPAAKAG = this_01[index] as Dictionary<string, object>;
                auStack_88 = ServerObjectParser.ParseBattleDeckObj(GDCDAPAAKAG);
                auStack_70 = auStack_88;
                this_00.Add(auStack_70);
                index = (index) + (1);
            }
        }
        return this_00;
    }

    public void CheckRefreshList(EBATTLE_RESULT_TYPE ABGAJNCDLLL)
    {
        bool bVar1;
        TableManager pTVar2;
        DateTime d1;
        DateTime d2;
        TimeSpan t1;
        GameTableDataStr GVar4;
        TimeSpan local_38;

        pTVar2 = TableManager.Instance;
        GVar4 = pTVar2.GetGameInfo(0x927ea, 0);
        bVar1 = false;
        if (((ABGAJNCDLLL) == (EBATTLE_RESULT_TYPE.FAIL)) && ((GVar4.mValue01) == (1)))
        {
            if (this._EJANINIIPCL_k__BackingField == EPVP_STATE.NORMAL || this._EJANINIIPCL_k__BackingField == EPVP_STATE.REVENGE)
            {
                pTVar2 = TableManager.Instance;
                GVar4 = pTVar2.GetGameInfo(0x927d8, 0);
                local_38 = new();
                Inlined.FUN_00faf9bc(out local_38, 0, 0, GVar4.mValue01);
                d1 = ServerTimeInfo.TempGetServerTime();
                d2 = ServerTimeInfo.TempTimestampToDateTime(this._JJICOIFNMMB_k__BackingField.mMyRank.mBattle_list_reset_time);
                t1 = d1 - d2;
                bVar1 = t1 < local_38;
            }
            else
            {
                bVar1 = false;
            }
        }
        this._JJKCBPJAFNH_k__BackingField = bVar1;
        return;
    }

    public int GetNeedPvpTicket()
    {
        int iVar1;
        TableManager pTVar2;
        List<StageStr> this_00;
        int index;
        StageStr local_138;

        pTVar2 = TableManager.Instance;
        var local_138_1 = pTVar2.GetChapter(GameDefine.ChapterType.PVP, GameDefine.ChapterIndex.None, GameDefine.ComplexType.NONE);
        pTVar2 = TableManager.Instance;
        this_00 = pTVar2.GetStageList(local_138_1.mID);
        index = 0;
        while (true)
        {
            iVar1 = this_00.Count;
            if ((iVar1) <= (index))
            {
                return 0;
            }
            local_138 = this_00[index];
            if ((local_138.mStage_type) == ESTAGE_TYPE.PVP_STAGE)
            {
                break;
            }
            index = (index) + (1);
        }
        if ((this_00) != (null))
        {
            local_138 = this_00[index];
            return local_138.mTicket_value;
        }
        return 0;
    }

    public List<BattleDeckObj> GetBattleDeckObjs()
    {
        return this.NKENIOAGGJJ;
    }

    public bool IsSeason()
    {
        bool bVar1;
        double dVar2;
        SeasonObj GStack_50;
        TimeSpan local_30;
        TimeSpan local_28;

        GStack_50 = this.GetCurSeason();
        local_28 = ServerTimeInfo.TempGetRemainTimeSpan(GStack_50.mStart_time);
        local_30 = ServerTimeInfo.TempGetRemainTimeSpan(GStack_50.mEnd_time);
        dVar2 = local_28.Ticks;
        if ((0.0) <= (dVar2))
        {
            bVar1 = false;
        }
        else
        {
            dVar2 = local_30.Ticks;
            bVar1 = (0.0) < (dVar2);
        }
        return bVar1;
    }

    public SeasonObj GetCurSeason()
    {
        long INDNKFEEBAG;
        int iVar1;
        int index;
        double dVar2;
        SeasonObj GStack_70;
        TimeSpan local_48;

        index = 0;
        while (true)
        {
            iVar1 = this.FECJONMKAJJ.Count;
            if ((iVar1) <= (index))
            {
                return new();
            }
            GStack_70 = this.FECJONMKAJJ[index];
            INDNKFEEBAG = GStack_70.mEnd_time;
            local_48 = ServerTimeInfo.TempGetRemainTimeSpan(INDNKFEEBAG);
            dVar2 = local_48.Ticks;
            if ((0.0) < (dVar2))
            {
                break;
            }
            index = (index) + (1);
        }
        if ((this.FECJONMKAJJ) != (null))
        {
            return this.FECJONMKAJJ[index];
        }
        return new();
    }

    public bool IsChangedSeason()
    {
        bool bVar1;
        int iVar2;
        SeasonObj GStack_40;

        iVar2 = LocalPlayerData.GetInt(LocalPlayerData.Type.LAST_PVP_SEASON);
        GStack_40 = this.GetCurSeason();
        if (((iVar2) < (GStack_40.mSeason)) && this.IsSeason())
        {
            bVar1 = true;
        }
        else
        {
            bVar1 = false;
        }
        return bVar1;
    }

    public bool IsNotPlacement()
    {
        int iVar1;
        int index;
        int iVar2;
        BattleDeckObj GStack_58;

        index = 0;
        iVar2 = 0;
        while (true)
        {
            iVar1 = this.NIFECDLEBCN.Count;
            if ((iVar1) <= (index))
            {
                break;
            }
            GStack_58 = this.NIFECDLEBCN[index];
            index = (index) + (1);
            if ((GStack_58.mType) == (0))
            {
                iVar2 = (iVar2) + (1);
            }
        }
        return (iVar2) == (0);
    }

    public void SaveBattleDeck()
    {
        NetworkManager this_00;
        HttpData_SetPvPBattleDeck BMNGCPCMGPJ;
        List<BattleDeckObj> pLVar2;

        pLVar2 = this.NKENIOAGGJJ;
        var uVar1 = pLVar2.Equals(this.NIFECDLEBCN);
        if (uVar1)
        {
            return;
        }
        this_00 = NetworkManager.Instance;
        pLVar2 = this.NIFECDLEBCN;
        BMNGCPCMGPJ = new(pLVar2);
        this_00.SendPacket<HttpData_SetPvPBattleDeck>(BMNGCPCMGPJ, (Dictionary<string, object> IHDIMAPMCNH) =>
        {
            UserInfo this_00;

            this_00 = UserInfo.Instance;
            this_00.ResetBattleDeck(this.NIFECDLEBCN, DECK_TYPE.PVP);
            this.NKENIOAGGJJ = this.NIFECDLEBCN;
            return;
        }, true);
        return;
    }

    public void ShowIsNotSeason(Action EECPGLNCLJL)
    {
        CommonMessageBox this_01;
        TableManager this_02;
        string NIALLLEJJJA;
        
        var onOk = EECPGLNCLJL;
        this_01 = CommonMessageBox.Instance;
        this_02 = TableManager.Instance;
        NIALLLEJJJA = this_02.GetDescription("arena_0010");
        this_01.ShowOk(NIALLLEJJJA, string.Empty, string.Empty, (UI_MessageBox.Action IHDIMAPMCNH) =>
        {
            if ((onOk) != (null))
            {
                onOk.Invoke();
                return;
            }
            return;
        });
        return;
    }

    public void SendRankBattleMatching(Action ACNMKHLKKMF)
    {
        NetworkManager this_01;
        HttpData_StartRankBattleMatching BMNGCPCMGPJ;
        
        var onFinish = ACNMKHLKKMF;
        this_01 = NetworkManager.Instance;
        BMNGCPCMGPJ = new();
        this_01.SendPacket<HttpData_StartRankBattleMatching>(BMNGCPCMGPJ, (Dictionary<string, object> KPKFOPLHEJN) =>
        {
            bool bVar3;
            int iVar4;
            int iVar5;
            List<BattleListData> this_01;
            string value;
            Dictionary<string, object> pDVar7;
            object pUVar8;
            List<object> this_02;
            List<PvPBattleCharacterInfoStr> this_03;
            Dictionary<int, List<int>> ACOPOLGGMPD;
            Dictionary<string, object> this_04;
            List<object> GDCDAPAAKAG;
            List<object> this_05;
            List<EquipmentObj> pLVar9;
            Dictionary<string, object> pDVar10;
            PvPManager this_06;
            int index;
            int index_00;

            var this_00 = KPKFOPLHEJN["battle_list_data"] as Dictionary<string, object>;
            if ((this_00) != (null))
            {
                var auStack_1b0 = this_00.GetEnumerator();
                var pDStack_1e0 = auStack_1b0;
                this_01 = new();
                var uVar6 = pDStack_1e0.MoveNext();
                if (uVar6)
                {
                    do
                    {
                        var auVar11 = pDStack_1e0.Current;
                        var auStack_300 = auVar11;
                        value = auStack_300.Key;
                        iVar4 = Convert.ToInt32(value);
                        auVar11 = pDStack_1e0.Current;
                        auStack_300 = auVar11;
                        pDVar7 = auStack_300.Value as Dictionary<string, object>;
                        bVar3 = pDVar7.ContainsKey("rank");

                        BattleListData auStack_1b0_00 = new();
                        if (bVar3)
                        {
                            pUVar8 = pDVar7["rank"];
                            auStack_1b0_00.mRank = Convert.ToInt32(pUVar8);
                        }
                        else
                        {
                            auStack_1b0_00.mRank = 0;
                        }
                        bVar3 = pDVar7.ContainsKey("score");
                        if (bVar3)
                        {
                            pUVar8 = pDVar7["score"];
                            auStack_1b0_00.mScore = Convert.ToInt32(pUVar8);
                        }
                        else
                        {
                            auStack_1b0_00.mScore = 0;
                        }
                        bVar3 = pDVar7.ContainsKey("level");
                        if (bVar3)
                        {
                            pUVar8 = pDVar7["level"];
                            auStack_1b0_00.mLevel = Convert.ToInt32(pUVar8);
                        }
                        else
                        {
                            auStack_1b0_00.mLevel = 0;
                        }
                        bVar3 = pDVar7.ContainsKey("nickname");
                        if (bVar3)
                        {
                            pUVar8 = pDVar7["nickname"];
                            auStack_1b0_00.mGameNickName = Convert.ToString(pUVar8);
                        }
                        else
                        {
                            auStack_1b0_00.mGameNickName = null;
                        }
                        bVar3 = pDVar7.ContainsKey("battle_state");
                        if (bVar3)
                        {
                            pUVar8 = pDVar7["battle_state"];
                            auStack_1b0_00.mBattleState = (EPvPBattleResultType)Convert.ToInt32(pUVar8);
                        }
                        else
                        {
                            auStack_1b0_00.mBattleState = 0;
                        }
                        PvpBattleNexusInfo auStack_2f0 = new();
                        bVar3 = pDVar7.ContainsKey("battle_char_info_list");
                        if (bVar3)
                        {
                            this_02 = pDVar7["battle_char_info_list"] as List<object>;
                            ACOPOLGGMPD = ServerObjectParser.CharGroupIDDirectionSetting(pDVar7);
                            index = 0;
                            this_03 = new();
                            while (true)
                            {
                                iVar5 = this_02.Count;
                                if ((iVar5) <= (index))
                                {
                                    break;
                                }
                                PvPBattleCharacterInfoStr auStack_410 = new();
                                this_04 = this_02[index] as Dictionary<string, object>;
                                bVar3 = this_04.ContainsKey("char");
                                if (bVar3)
                                {
                                    pDVar10 = this_04["char"] as Dictionary<string, object>;
                                    var auStack_1b0_01 = ServerObjectParser.ParseCharacterObj(pDVar10, ACOPOLGGMPD);
                                    auStack_410.mCharObj = auStack_1b0_01;
                                }
                                bVar3 = this_04.ContainsKey("costume_list");
                                if (bVar3)
                                {
                                    GDCDAPAAKAG = this_04["costume_list"] as List<object>;
                                    var auStack_1b0_01 = ServerObjectParser.ParseCostumeObj_1(GDCDAPAAKAG);
                                    var pDStack_440 = auStack_1b0_01;
                                    Inlined.FUN_01a25360(ref auStack_410, pDStack_440);
                                }
                                bVar3 = this_04.ContainsKey("equipment");
                                if (bVar3)
                                {
                                    this_05 = this_04["equipment"] as List<object>;
                                    pLVar9 = new();
                                    index_00 = 0;
                                    auStack_410.mEquipments = pLVar9;
                                    while (true)
                                    {
                                        iVar5 = this_05.Count;
                                        if ((iVar5) <= (index_00))
                                        {
                                            break;
                                        }
                                        pDVar10 = this_05[index_00] as Dictionary<string, object>;
                                        var aGStack_5e8_00 = ServerObjectParser.ParseEquipmentObj(pDVar10);
                                        pLVar9 = auStack_410.mEquipments;
                                        var auStack_4d8 = aGStack_5e8_00;
                                        var auStack_1b0_01 = auStack_4d8;
                                        pLVar9.Add(auStack_1b0_01);
                                        index_00 = (index_00) + (1);
                                    }
                                }
                                bVar3 = this_04.ContainsKey("deck_location");
                                if (bVar3)
                                {
                                    pDVar10 = this_04["deck_location"] as Dictionary<string, object>;
                                    var auStack_1b0_01 = ServerObjectParser.ParseBattleDeckObj(pDVar10);
                                    auStack_410.mDeckLocation = auStack_1b0_01;
                                }
                                var aGStack_5e8_01 = auStack_410;
                                var auStack_1b0_02 = aGStack_5e8_01;
                                this_03.Add(auStack_1b0_02);
                                index = (index) + (1);
                            }
                            bVar3 = pDVar7.ContainsKey("battle_nexus_info");
                            if (bVar3)
                            {
                                pDVar7 = pDVar7["battle_nexus_info"] as Dictionary<string, object>;
                                bVar3 = pDVar7.ContainsKey("nexus");
                                if (bVar3)
                                {
                                    pDVar10 = pDVar7["nexus"] as Dictionary<string, object>;
                                    var auStack_1b0_01 = ServerObjectParser.ParseNexusObj(pDVar10);
                                    auStack_2f0.mNexus = auStack_1b0_01;
                                }
                                bVar3 = pDVar7.ContainsKey("deck_location");
                                if (bVar3)
                                {
                                    pDVar10 = pDVar7["deck_location"] as Dictionary<string, object>;
                                    var auStack_1b0_01 = ServerObjectParser.ParseBattleDeckObj(pDVar10);
                                    auStack_2f0.mDeckLocation = auStack_1b0_01;
                                }
                            }
                        }
                        else
                        {
                            this_03 = null;
                        }
                        var aGStack_5e8 = auStack_2f0;
                        auStack_1b0_00.mIndex = 0;
                        auStack_1b0_00.mGuild_name = null;
                        auStack_1b0_00.mUser_id = iVar4;
                        auStack_1b0_00.mCharacterInfos = this_03;
                        auStack_1b0_00.mNexusInfo = auStack_2f0;
                        this_01.Add(auStack_1b0_00);
                        uVar6 = pDStack_1e0.MoveNext();
                    } while (uVar6);
                }
                this._EJANINIIPCL_k__BackingField = 0;
                var auStack_1b0_03 = this_01[0];
                var GStack_738 = auStack_1b0_03;
                this.SetPvpInfo(GStack_738, 0);
                onFinish.Invoke();
            }
            return;
        }, true);
        return;
    }

    public void UpdateMyBattleDeck(List<BattleDeckObj> JAAGCAMDDFL)
    {
        this.NIFECDLEBCN = JAAGCAMDDFL;
        return;
    }

    public void SendBattleInfo(GameDefine.EBATTLE_RANK_REQUEST_TYPE EODEHPPLFGM)
    {
        bool bVar1;
        UIManager pUVar2;
        BaseSubUI x;
        NetworkManager this_00;
        HttpData_GetBattleInfo BMNGCPCMGPJ;

        pUVar2 = UIManager.Instance;
        x = pUVar2.GetSubUI(UIManager.eSUB_UI.UI_Loading_Server);
        bVar1 = x == null;
        if (bVar1)
        {
            pUVar2 = UIManager.Instance;
            var _ = pUVar2.CreateSubUI(UIManager.eSUB_UI.UI_Loading_Server) as UI_Loading_Server;
        }
        this_00 = NetworkManager.Instance;
        BMNGCPCMGPJ = new(EODEHPPLFGM);
        this_00.SendPacket<HttpData_GetBattleInfo>(BMNGCPCMGPJ, this.ReceiveBattleInfo, false);
        return;
    }

    public void ReceiveBattleInfo(Dictionary<string, object> GDCDAPAAKAG)
    {
        BattleInfo pGVar1;
        int HHHAAPFAKPI;
        bool bVar3;
        UIManager this_00;
        UIManager pUVar4;
        UI_Pvp this_01;
        UI_Popup_Reward this_02;
        TableManager pTVar9;
        string JOPFAMBEBEI;
        BattleInfo GStack_278;
        BattleInfo GStack_168;

        this_00 = UIManager.Instance;
        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Loading_Server);
        GStack_168 = this.ParseBattleInfo(GDCDAPAAKAG);
        this._JJICOIFNMMB_k__BackingField = GStack_168;
        pGVar1 = this._JJICOIFNMMB_k__BackingField;
        pUVar4 = UIManager.Instance;
        this_01 = pUVar4.GetCurrentMainUI() as UI_Pvp;
        var aGStack_1f0 = pGVar1;
        GStack_278 = aGStack_1f0;
        this_01.SetData(GStack_278);
        SoundHelper.Play("bg_adventure", 0.0f);
        if ((this.FCFJIFLCMHN) != (false))
        {
            pUVar4 = UIManager.Instance;
            pUVar4.CreateSubUI(UIManager.eSUB_UI.UI_Ready_Pvp);
        }
        var auStack_e0 = pGVar1;
        var auVar13 = auStack_e0.mRewardItemObj.Equals(new RewardItemObj());
        if (!auVar13)
        {
            pUVar4 = UIManager.Instance;
            this_02 = pUVar4.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Reward) as UI_Popup_Reward;
            pTVar9 = TableManager.Instance;
            var pMVar10 = pTVar9.GetDescription("arena_0044");
            pTVar9 = TableManager.Instance;
            JOPFAMBEBEI = pTVar9.GetDescription("rankgame_0023");
            this_02.Init(pMVar10, JOPFAMBEBEI, this._JJICOIFNMMB_k__BackingField.mRewardItemObj, null, 0, string.Empty);
        }
        bVar3 = this.IsChangedSeason();
        if (bVar3)
        {
            var aGStack_1f0_00 = this.GetCurSeason();
            HHHAAPFAKPI = aGStack_1f0_00.mSeason;
            LocalPlayerData.SetData_3(LocalPlayerData.Type.LAST_PVP_SEASON, HHHAAPFAKPI);
        }
        return;
    }

    public BattleRankInfo ParseGetBattleRankInfo(Dictionary<string, object> GDCDAPAAKAG)
    {
        bool bVar2;
        int iVar3;
        List<BattleRankObj> this_00;
        List<object> pLVar4;
        Dictionary<int, List<BattleRankObj>> this_01;
        Dictionary<string, object> this_02;
        string pSVar5;
        List<BattleRankObj> pLVar6;
        List<BattleRankObj> this_03;
        Dictionary<string, object> pDVar7;
        int iVar8;

        this_00 = new();
        bVar2 = GDCDAPAAKAG.ContainsKey("battle_top_rank_list");
        if (bVar2)
        {
            pLVar4 = GDCDAPAAKAG["battle_top_rank_list"] as List<object>;
            iVar8 = 0;
            while (true)
            {
                iVar3 = pLVar4.Count;
                if ((iVar3) <= (iVar8))
                {
                    break;
                }
                pDVar7 = pLVar4[iVar8] as Dictionary<string, object>;
                var auStack_c0 = ServerObjectParser.ParseBattleRankObj(pDVar7);
                var auStack_90 = auStack_c0;
                this_00.Add(auStack_90);
                iVar8 = (iVar8) + (1);
            }
        }
        this_01 = new();
        bVar2 = GDCDAPAAKAG.ContainsKey("battle_grade_rank_list");
        if (bVar2)
        {
            this_02 = GDCDAPAAKAG["battle_grade_rank_list"] as Dictionary<string, object>;
            if ((this_02) != (null))
            {
                var iStack_94 = 1;
                do
                {
                    pSVar5 = Inlined.FUN_024e61d4(iStack_94);
                    bVar2 = this_02.ContainsKey(pSVar5);
                    iVar3 = iStack_94;
                    if (bVar2)
                    {
                        pLVar6 = new();
                        this_01.Add(iVar3, pLVar6);
                        pSVar5 = Inlined.FUN_024e61d4(iStack_94);
                        pLVar4 = this_02[pSVar5] as List<object>;
                        iVar8 = 0;
                        while (true)
                        {
                            iVar3 = pLVar4.Count;
                            if ((iVar3) <= (iVar8))
                            {
                                break;
                            }
                            pLVar6 = this_01[iStack_94];
                            pDVar7 = pLVar4[iVar8] as Dictionary<string, object>;
                            var auStack_c0 = ServerObjectParser.ParseBattleRankObj(pDVar7);
                            var auStack_90 = auStack_c0;
                            pLVar6.Add(auStack_90);
                            iVar8 = (iVar8) + (1);
                        }
                    }
                    iStack_94 = (iStack_94) + (1);
                } while ((iStack_94) < (0xb));
            }
        }
        pLVar6 = new();
        bVar2 = GDCDAPAAKAG.ContainsKey("battle_friend_rank_list");
        if (bVar2)
        {
            pLVar4 = GDCDAPAAKAG["battle_friend_rank_list"] as List<object>;
            iVar8 = 0;
            while (true)
            {
                iVar3 = pLVar4.Count;
                if ((iVar3) <= (iVar8))
                {
                    break;
                }
                pDVar7 = pLVar4[iVar8] as Dictionary<string, object>;
                var auStack_c0 = ServerObjectParser.ParseBattleRankObj(pDVar7);
                var auStack_90 = auStack_c0;
                pLVar6.Add(auStack_90);
                iVar8 = (iVar8) + (1);
            }
        }
        this_03 = new();
        bVar2 = GDCDAPAAKAG.ContainsKey("battle_guild_rank_list");
        if (bVar2)
        {
            pLVar4 = GDCDAPAAKAG["battle_guild_rank_list"] as List<object>;
            iVar8 = 0;
            while (true)
            {
                iVar3 = pLVar4.Count;
                if ((iVar3) <= (iVar8))
                {
                    break;
                }
                pDVar7 = pLVar4[iVar8] as Dictionary<string, object>;
                var auStack_c0 = ServerObjectParser.ParseBattleRankObj(pDVar7);
                var auStack_90 = auStack_c0;
                this_03.Add(auStack_90);
                iVar8 = (iVar8) + (1);
            }
        }
        var __return_storage_ptr__ = new BattleRankInfo
        {
            mTopRanks = this_00,
            mGradeRanks = this_01,
            mFriendRanks = pLVar6,
            mGuildRanks = this_03
        };
        return __return_storage_ptr__;
    }

    public BattleInfo ParseBattleInfo(Dictionary<string, object> HEACBBGJIHJ)
    {
        bool bVar4;
        int iVar5;
        int uVar6;
        Dictionary<string, object> pDVar7;
        List<object> pLVar8;
        List<BattleListData> this_00;
        string value;
        Dictionary<string, object> pDVar10;
        object pUVar11;
        Dictionary<int, List<int>> ACOPOLGGMPD;
        Dictionary<string, object> this_03;
        List<object> GDCDAPAAKAG;
        List<object> this_04;
        List<EquipmentObj> pLVar12;
        int iVar13;
        int index;
        List<TotalBattleStatsObj> this_05;
        RewardItemObj GVar15;

        UserBattleRankObj pDStack_1e0 = new();
        BattleDailyMissionObj pDStack_200 = new();
        List<BattleDefenseLogObj> pLStack_660 = new();
        BattleRankStatsObj pDStack_220 = new();

        bVar4 = HEACBBGJIHJ.ContainsKey("my_rank");
        if (bVar4)
        {
            pDVar7 = HEACBBGJIHJ["my_rank"] as Dictionary<string, object>;
            var auStack_1b0 = ServerObjectParser.ParseUserBattleRankObj(pDVar7);
            pDStack_1e0 = auStack_1b0;
        }
        bVar4 = HEACBBGJIHJ.ContainsKey("battle_defense_log_list");
        if (bVar4)
        {
            pLVar8 = HEACBBGJIHJ["battle_defense_log_list"] as List<object>;
            pLStack_660 = new();
            iVar13 = 0;
            while (true)
            {
                iVar5 = pLVar8.Count;
                if ((iVar5) <= (iVar13))
                {
                    break;
                }
                pDVar7 = pLVar8[iVar13] as Dictionary<string, object>;
                var aGStack_658 = ServerObjectParser.ParseBattleDefenseLogObj(pDVar7);
                var auStack_1b0 = aGStack_658;
                pLStack_660.Add(auStack_1b0);
                iVar13 = (iVar13) + (1);
            }
        }
        else
        {
            pLStack_660 = null;
        }
        this_00 = new();
        bVar4 = HEACBBGJIHJ.ContainsKey("battle_list_data");
        if (bVar4)
        {
            var this_01 = HEACBBGJIHJ["battle_list_data"] as Dictionary<string, object>;
            if ((this_01) != (null))
            {
                var auStack_1b0 = this_01.GetEnumerator();
                var pDStack_250 = auStack_1b0;
                var uVar9 = pDStack_250.MoveNext();
                if (uVar9)
                {
                    do
                    {
                        BattleListData VStack_6a0 = new();
                        var this_02 = new List<PvPBattleCharacterInfoStr>();
                        var auVar14 = pDStack_250.Current;
                        var auStack_370 = auVar14;
                        value = auStack_370.Key;
                        uVar6 = Convert.ToInt32(value);
                        auVar14 = pDStack_250.Current;
                        auStack_370 = auVar14;
                        pDVar10 = auStack_370.Value as Dictionary<string, object>;
                        bVar4 = pDVar10.ContainsKey("user_id");
                        if (bVar4)
                        {
                            pUVar11 = pDVar10["user_id"];
                            iVar5 = Convert.ToInt32(pUVar11);
                            VStack_6a0.mUser_id = iVar5;
                        }
                        else
                        {
                            VStack_6a0.mUser_id = 0;
                        }
                        bVar4 = pDVar10.ContainsKey("rank");
                        if (bVar4)
                        {
                            pUVar11 = pDVar10["rank"];
                            VStack_6a0.mRank = Convert.ToInt32(pUVar11);
                        }
                        else
                        {
                            VStack_6a0.mRank = 0;
                        }
                        bVar4 = pDVar10.ContainsKey("score");
                        if (bVar4)
                        {
                            pUVar11 = pDVar10["score"];
                            VStack_6a0.mScore = Convert.ToInt32(pUVar11);
                        }
                        else
                        {
                            VStack_6a0.mScore = 0;
                        }
                        bVar4 = pDVar10.ContainsKey("level");
                        if (bVar4)
                        {
                            pUVar11 = pDVar10["level"];
                            VStack_6a0.mLevel = Convert.ToInt32(pUVar11);
                        }
                        else
                        {
                            VStack_6a0.mLevel = 0;
                        }
                        bVar4 = pDVar10.ContainsKey("nickname");
                        if (bVar4)
                        {
                            pUVar11 = pDVar10["nickname"];
                            VStack_6a0.mGameNickName = Convert.ToString(pUVar11);
                        }
                        else
                        {
                            VStack_6a0.mGameNickName = null;
                        }
                        bVar4 = pDVar10.ContainsKey("battle_state");
                        if (bVar4)
                        {
                            pUVar11 = pDVar10["battle_state"];
                            VStack_6a0.mBattleState = (EPvPBattleResultType)Convert.ToInt32(pUVar11);
                        }
                        else
                        {
                            VStack_6a0.mBattleState = 0;
                        }
                        bVar4 = pDVar10.ContainsKey("guild_name");
                        if (bVar4)
                        {
                            pUVar11 = pDVar10["guild_name"];
                            VStack_6a0.mGuild_name = Convert.ToString(pUVar11);
                        }
                        else
                        {
                            VStack_6a0.mGuild_name = null;
                        }
                        bVar4 = pDVar10.ContainsKey("battle_char_info_list");
                        if (bVar4)
                        {
                            pLVar8 = pDVar10["battle_char_info_list"] as List<object>;
                            ACOPOLGGMPD = ServerObjectParser.CharGroupIDDirectionSetting(pDVar10);
                            iVar13 = 0;
                            while (true)
                            {
                                iVar5 = pLVar8.Count;
                                if ((iVar5) <= (iVar13))
                                {
                                    break;
                                }
                                this_03 = pLVar8[iVar13] as Dictionary<string, object>;
                                PvPBattleCharacterInfoStr auStack_480 = new();
                                bVar4 = this_03.ContainsKey("char");
                                if (bVar4)
                                {
                                    pDVar7 = this_03["char"] as Dictionary<string, object>;
                                    var auStack_1b0_00 = ServerObjectParser.ParseCharacterObj(pDVar7, ACOPOLGGMPD);
                                    auStack_480.mCharObj = auStack_1b0_00;
                                }
                                bVar4 = this_03.ContainsKey("costume_list");
                                if (bVar4)
                                {
                                    GDCDAPAAKAG = this_03["costume_list"] as List<object>;
                                    var auStack_1b0_00 = ServerObjectParser.ParseCostumeObj_1(GDCDAPAAKAG);
                                    var pDStack_4b0 = auStack_1b0_00;
                                    Inlined.FUN_01a25360(ref auStack_480, pDStack_4b0);
                                }
                                bVar4 = this_03.ContainsKey("equipment");
                                if (bVar4)
                                {
                                    this_04 = this_03["equipment"] as List<object>;
                                    pLVar12 = new();
                                    index = 0;
                                    auStack_480.mEquipments = pLVar12;
                                    while (true)
                                    {
                                        iVar5 = this_04.Count;
                                        if ((iVar5) <= (index))
                                        {
                                            break;
                                        }
                                        pDVar7 = this_04[index] as Dictionary<string, object>;
                                        var aGStack_658_00 = ServerObjectParser.ParseEquipmentObj(pDVar7);
                                        pLVar12 = auStack_480.mEquipments;
                                        var auStack_548 = aGStack_658_00;
                                        var auStack_1b0_00 = auStack_548;
                                        pLVar12.Add(auStack_1b0_00);
                                        index = (index) + (1);
                                    }
                                }
                                bVar4 = this_03.ContainsKey("deck_location");
                                if (bVar4)
                                {
                                    pDVar7 = this_03["deck_location"] as Dictionary<string, object>;
                                    var auStack_1b0_00 = ServerObjectParser.ParseBattleDeckObj(pDVar7);
                                    auStack_480.mDeckLocation = auStack_1b0_00;
                                }
                                var aGStack_658 = auStack_480;
                                var auStack_1b0_01 = aGStack_658;
                                this_02.Add(auStack_1b0_01);
                                iVar13 = (iVar13) + (1);
                            }
                            bVar4 = pDVar10.ContainsKey("battle_nexus_info");
                            if (bVar4)
                            {
                                pDVar10 = pDVar10["battle_nexus_info"] as Dictionary<string, object>;
                                PvpBattleNexusInfo pDStack_500 = new();
                                bVar4 = pDVar10.ContainsKey("nexus");
                                if (bVar4)
                                {
                                    pDVar7 = pDVar10["nexus"] as Dictionary<string, object>;
                                    var auStack_1b0_00 = ServerObjectParser.ParseNexusObj(pDVar7);
                                    pDStack_500.mNexus = auStack_1b0_00;
                                }
                                bVar4 = pDVar10.ContainsKey("deck_location");
                                if (bVar4)
                                {
                                    pDVar7 = pDVar10["deck_location"] as Dictionary<string, object>;
                                    var auStack_1b0_00 = ServerObjectParser.ParseBattleDeckObj(pDVar7);
                                    pDStack_500.mDeckLocation = auStack_1b0_00;
                                }
                                VStack_6a0.mNexusInfo = pDStack_500;
                            }
                        }
                        else
                        {
                            this_02 = null;
                        }
                        VStack_6a0.mIndex = uVar6;
                        VStack_6a0.mCharacterInfos = this_02;
                        this_00.Add(VStack_6a0);
                        uVar9 = pDStack_250.MoveNext();
                    } while (uVar9);
                }
            }
        }
        bVar4 = HEACBBGJIHJ.ContainsKey("battle_stats");
        if (bVar4)
        {
            pLVar8 = HEACBBGJIHJ["battle_stats"] as List<object>;
            this_05 = new();
            iVar5 = pLVar8.Count;
            if ((0) < (iVar5))
            {
                iVar13 = 0;
                do
                {
                    pDVar7 = pLVar8[iVar13] as Dictionary<string, object>;
                    var aGStack_658 = ServerObjectParser.ParseTotalBattleStatsObj(pDVar7);
                    var auStack_1b0 = aGStack_658;
                    this_05.Add(auStack_1b0);
                    iVar13 = (iVar13) + (1);
                    iVar5 = pLVar8.Count;
                } while ((iVar13) < (iVar5));
            }
        }
        else
        {
            this_05 = null;
        }
        GVar15 = new();
        bVar4 = HEACBBGJIHJ.ContainsKey("battle_list_complete_reward");
        if (bVar4)
        {
            pDVar7 = HEACBBGJIHJ["battle_list_complete_reward"] as Dictionary<string, object>;
            if ((pDVar7) != (null))
            {
                GVar15 = ServerObjectParser.ParseRewardItemObj(pDVar7, false);
            }
        }
        bVar4 = HEACBBGJIHJ.ContainsKey("battle_daily_mission");
        if (bVar4)
        {
            pDVar7 = HEACBBGJIHJ["battle_daily_mission"] as Dictionary<string, object>;
            var auStack_1b0 = ServerObjectParser.ParseBattleDailyMissionObj(pDVar7);
            pDStack_200 = auStack_1b0;
        }
        if ((HEACBBGJIHJ) != (null))
        {
            bVar4 = HEACBBGJIHJ.ContainsKey("battle_rank_stats");
            if (bVar4)
            {
                pDVar7 = HEACBBGJIHJ["battle_rank_stats"] as Dictionary<string, object>;
                var auStack_1b0 = ServerObjectParser.ParseBattleRankStatsObj(pDVar7);
                pDStack_220 = auStack_1b0;
            }
        }
        BattleInfo __return_storage_ptr__ = new()
        {
            mBattleListDatas = this_00,
            mTotalBattleStatsObjs = this_05,
            mMyRank = pDStack_1e0,
            mBattleDailMissionObj = pDStack_200,
            mRewardItemObj = GVar15,
            mBattleDefenseLogObjs = pLStack_660,
            mBattleRankStatsObj = pDStack_220
        };
        return __return_storage_ptr__;
    }

    public void SetPvpInfo(BattleListData BNMJIEOGOEG, int IDLICKMIMLB)
    {
        int iVar1;
        TableManager pTVar2;
        List<StageStr> this_00;
        GameInfo pGVar3;
        int index;
        BattleListData GStack_5d8;
        StageStr GStack_488;
        StageStr GStack_390;
        StageStr GStack_240;
        StageStr GStack_148;

        this._JGMOBEGCIAD_k__BackingField = BNMJIEOGOEG;
        this._DIAMFJCEPBC_k__BackingField = IDLICKMIMLB;
        pTVar2 = TableManager.Instance;
        var GStack_390_00 = pTVar2.GetChapter(ChapterType.PVP, ChapterIndex.None, ComplexType.NONE);
        pTVar2 = TableManager.Instance;
        this_00 = pTVar2.GetStageList(GStack_390_00.mID);
        index = 0;
        do
        {
            iVar1 = this_00.Count;
            if ((iVar1) <= (index))
            {
                pTVar2 = TableManager.Instance;
                pGVar3 = GameInfo.Instance;
                GStack_240 = pGVar3.CurrentStage;
                var GStack_390_01 = BNMJIEOGOEG;
                GStack_488 = GStack_240;
                GStack_5d8 = GStack_390_01;
                pTVar2.SetPlacementTableForPvP(GStack_488, GStack_5d8);
                return;
            }
            GStack_390 = this_00[index];
            if ((GStack_390.mStage_type) == ESTAGE_TYPE.PVP_STAGE)
            {
                pGVar3 = GameInfo.Instance;
                GStack_390 = this_00[index];
                GStack_148 = GStack_390;
                pGVar3.CurrentStage = GStack_148;
                pTVar2 = TableManager.Instance;
                pGVar3 = GameInfo.Instance;
                GStack_240 = pGVar3.CurrentStage;
                var GStack_390_01 = BNMJIEOGOEG;
                GStack_488 = GStack_240;
                GStack_5d8 = GStack_390_01;
                pTVar2.SetPlacementTableForPvP(GStack_488, GStack_5d8);
                return;
            }
            index = (index) + (1);
        } while (true);
    }

    public BattleListData GetBattleListData(Dictionary<string, object> GDCDAPAAKAG, string BDOOGMIMDAM, int ABHFMFJJJKM)
    {
        bool bVar3;
        int iVar4;
        Dictionary<int, List<int>> ACOPOLGGMPD;
        List<object> this_00;
        List<PvPBattleCharacterInfoStr> this_01;
        List<object> this_02;
        List<EquipmentObj> this_03;
        Dictionary<string, object> pDVar5;
        Dictionary<string, object> pDVar6;
        int index;
        int index_00;
        CharacterObj auStack_398;
        BattleDeckObj iStack_3b0;

        PvpBattleNexusInfo auStack_2a8 = new();

        ACOPOLGGMPD = ServerObjectParser.CharGroupIDDirectionSetting(GDCDAPAAKAG);
        bVar3 = GDCDAPAAKAG.ContainsKey("battle_char_info_list");
        if (!(bVar3))
        {
            ABHFMFJJJKM = 0;
            BDOOGMIMDAM = null;
            this_01 = null;
            goto LAB_02087cac;
        }
        this_00 = GDCDAPAAKAG["battle_char_info_list"] as List<object>;
        this_01 = new();
        index_00 = 0;
        while (true)
        {
            iVar4 = this_00.Count;
            if ((iVar4) <= (index_00))
            {
                break;
            }
            pDVar5 = this_00[index_00] as Dictionary<string, object>;
            auStack_398 = new();
            iStack_3b0 = new();
            bVar3 = pDVar5.ContainsKey("char");
            if (bVar3)
            {
                pDVar6 = pDVar5["char"] as Dictionary<string, object>;
                var auStack_170 = ServerObjectParser.ParseCharacterObj(pDVar6, ACOPOLGGMPD);
                auStack_398 = auStack_170;
            }
            bVar3 = pDVar5.ContainsKey("equipment");
            if (bVar3)
            {
                this_02 = pDVar5["equipment"] as List<object>;
                this_03 = new();
                index = 0;
                while (true)
                {
                    iVar4 = this_02.Count;
                    if ((iVar4) <= (index))
                    {
                        break;
                    }
                    pDVar6 = this_02[index] as Dictionary<string, object>;
                    var aGStack_540_00 = ServerObjectParser.ParseEquipmentObj(pDVar6);
                    var iStack_450 = aGStack_540_00;
                    var auStack_170 = iStack_450;
                    this_03.Add(auStack_170);
                    index = (index) + (1);
                }
            }
            else
            {
                this_03 = null;
            }
            bVar3 = pDVar5.ContainsKey("deck_location");
            if (bVar3)
            {
                pDVar6 = pDVar5["deck_location"] as Dictionary<string, object>;
                var auStack_170 = ServerObjectParser.ParseBattleDeckObj(pDVar6);
                iStack_3b0 = auStack_170;
            }
            var aGStack_540 = auStack_398;
            var auStack_170_00 = new PvPBattleCharacterInfoStr()
            {
                mCharObj = aGStack_540,
                mDeckLocation = iStack_3b0,
                mEquipments = this_03,
                mNexusObj = new()
            };
            this_01.Add(auStack_170_00);
            index_00 = (index_00) + (1);
        }
    LAB_02087cac:
        bVar3 = GDCDAPAAKAG.ContainsKey("battle_nexus_info");
        if (bVar3)
        {
            pDVar5 = GDCDAPAAKAG["battle_nexus_info"] as Dictionary<string, object>;
            if ((pDVar5) != (null))
            {
                BattleDeckObj iStack_3d0 = new();
                NexusObj iStack_400 = new();
                bVar3 = pDVar5.ContainsKey("nexus");
                if (bVar3)
                {
                    pDVar6 = pDVar5["nexus"] as Dictionary<string, object>;
                    var auStack_170 = ServerObjectParser.ParseNexusObj(pDVar6);
                    iStack_400 = auStack_170;
                }
                bVar3 = pDVar5.ContainsKey("deck_location");
                if (bVar3)
                {
                    pDVar6 = pDVar5["deck_location"] as Dictionary<string, object>;
                    var auStack_170 = ServerObjectParser.ParseBattleDeckObj(pDVar6);
                    iStack_3d0 = auStack_170;
                }
                auStack_2a8 = new()
                {
                    mNexus = iStack_400,
                    mDeckLocation = iStack_3d0
                };
            }
        }
        bVar3 = GDCDAPAAKAG.ContainsKey("user_info");
        UserInfoObj auStack_260 = new();
        if (bVar3)
        {
            pDVar6 = GDCDAPAAKAG["user_info"] as Dictionary<string, object>;
            var auStack_170 = ServerObjectParser.ParseUserInfoObj(pDVar6);
            auStack_260 = auStack_170;
        }

        BattleListData __return_storage_ptr__ = new()
        {
            mLevel = ABHFMFJJJKM,
            mGameNickName = BDOOGMIMDAM,
            mCharacterInfos = this_01,
            mRank = 0,
            mScore = 0,
            mUser_id = 0,
            mBattleState = 0,
            mGuild_name = null,
            mNexusInfo = auStack_2a8,
            mUserInfoObj = auStack_260,
            mIndex = 0
        };
        return __return_storage_ptr__;
    }
}