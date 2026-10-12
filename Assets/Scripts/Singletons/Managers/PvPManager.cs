using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;
using static GameDefine;
using static UIManager;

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
        this_00.SendPacket<HttpData_GetBattleRankInfo>(BMNGCPCMGPJ, PvPManager__ShowPvpUI_b__37_0, true);
        return;
    }

    private void PvPManager__ShowPvpUI_b__37_0(Dictionary<string, object> dictionary)
    {
        throw new NotImplementedException();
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

    internal void CheckRefreshList(EBATTLE_RESULT_TYPE aBGAJNCDLLL)
    {
        throw new NotImplementedException();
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
        throw new NotImplementedException();
    }
}