using UnityEngine;
using static GameDefine;

public class UI_Battle_Mission : MonoBehaviour
{
    private GameObject FONCBAECJDO;
    private UILabel ANCIJMJIEEH;
    private UILabel AGCNCILIMBA;
    private GameObject IIMKDCEPBJA;
    private UILabel GHPMMINDHGN;
    private GameObject GBEPJBFKJNF;
    private UILabel DKLHOOMKMHO;
    private GameObject ONCHCNDOOPN;
    private UIPlayTween FFONEEEFPJM;
    private UIPlayTween BFEDHGCFPBE;
    private UILabel OGKHPNMJJAD;
    private UILabel DIINCFKAODF;
    private TweenScale AALDCDDFMKD;

    public void Init()
    {
        Transform pTVar2;
        GameObject pGVar3;
        UILabel pUVar4;
        UIPlayTween pUVar5;
        GameInfo this_00;
        TableManager pTVar6;
        string pSVar7;
        TweenScale this_01;
        string ppSVar8;
        StageStr GStack_138;

        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Turn-mission");
        pGVar3 = pTVar2.gameObject;
        this.FONCBAECJDO = pGVar3;
        pTVar2 = pGVar3.transform;
        pTVar2 = pTVar2.Find("Base/Label_Data");
        pUVar4 = pTVar2.GetComponent<UILabel>();
        this.ANCIJMJIEEH = pUVar4;
        pTVar2 = this.FONCBAECJDO.transform;
        pTVar2 = pTVar2.Find("Base/Label_Max");
        pUVar4 = pTVar2.GetComponent<UILabel>();
        this.AGCNCILIMBA = pUVar4;
        pTVar2 = this.FONCBAECJDO.transform;
        pTVar2 = pTVar2.Find("Base/Remain Turn FX/3~1");
        pGVar3 = pTVar2.gameObject;
        this.IIMKDCEPBJA = pGVar3;
        UtilityClass.SetActiveSafe(pGVar3, false);
        pTVar2 = this.FONCBAECJDO.transform;
        pTVar2 = pTVar2.Find("Base/Remain Turn FX/3~1/Label_Data");
        pUVar4 = pTVar2.GetComponent<UILabel>();
        this.GHPMMINDHGN = pUVar4;
        pTVar2 = this.FONCBAECJDO.transform;
        pTVar2 = pTVar2.Find("Base/Remain Turn FX/0");
        pGVar3 = pTVar2.gameObject;
        this.GBEPJBFKJNF = pGVar3;
        UtilityClass.SetActiveSafe(pGVar3, false);
        pTVar2 = this.FONCBAECJDO.transform;
        pTVar2 = pTVar2.Find("Base/Remain Turn FX/0/Label_Data");
        pUVar4 = pTVar2.GetComponent<UILabel>();
        this.DKLHOOMKMHO = pUVar4;
        pTVar2 = this.FONCBAECJDO.transform;
        pTVar2 = pTVar2.Find("Base/Sprite_Data_Infinite");
        pGVar3 = pTVar2.gameObject;
        this.ONCHCNDOOPN = pGVar3;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Change_Fx_P");
        pUVar5 = pTVar2.GetComponent<UIPlayTween>();
        this.FFONEEEFPJM = pUVar5;
        pGVar3 = pUVar5.gameObject;
        UtilityClass.SetActiveSafe(pGVar3, false);
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Change_Fx_E");
        pUVar5 = pTVar2.GetComponent<UIPlayTween>();
        this.BFEDHGCFPBE = pUVar5;
        pGVar3 = pUVar5.gameObject;
        UtilityClass.SetActiveSafe(pGVar3, false);
        pTVar2 = this.FONCBAECJDO.transform;
        pTVar2 = pTVar2.Find("Base/Label_Turn_Player");
        pUVar4 = pTVar2.GetComponent<UILabel>();
        this.OGKHPNMJJAD = pUVar4;
        pTVar2 = this.FONCBAECJDO.transform;
        pTVar2 = pTVar2.Find("Base/Label_Turn_Enemy");
        pUVar4 = pTVar2.GetComponent<UILabel>();
        this.DIINCFKAODF = pUVar4;
        this_00 = GameInfo.Instance;
        GStack_138 = this_00.CurrentStage;
        pUVar4 = this.OGKHPNMJJAD;
        if ((GStack_138.mBattle_mode) == ESTAGE_BATTLE_TYPE.RAGE_MODE)
        {
            pTVar6 = TableManager.Instance;
            pSVar7 = pTVar6.GetDescription("guild_battle_11");
            pUVar4.text = pSVar7;
            pUVar4 = this.DIINCFKAODF;
            pTVar6 = TableManager.Instance;
            ppSVar8 = "guild_battle_12";
        }
        else
        {
            pTVar6 = TableManager.Instance;
            pSVar7 = pTVar6.GetDescription("battle0042");
            pUVar4.text = pSVar7;
            pUVar4 = this.DIINCFKAODF;
            pTVar6 = TableManager.Instance;
            ppSVar8 = "battle0043";
        }
        pSVar7 = pTVar6.GetDescription(ppSVar8);
        pUVar4.text = pSVar7;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Turn-mission/Base");
        this_01 = pTVar2.GetComponent<TweenScale>();
        this.AALDCDDFMKD = this_01;
        this_01.enabled = false;
        pGVar3 = this.FONCBAECJDO;
        UtilityClass.SetActiveSafe(pGVar3, false);
        return;
    }

    public void SetTurn()
    {
        int iVar1;
        bool bVar2;
        int iVar3;
        int iVar4;
        BattleRule pBVar5;
        BattlePartyManager this_00;
        BattleParty this_01;
        GameInfo pGVar6;
        Stage this_02;
        GameObject pGVar7;
        TableManager pTVar8;
        string pSVar9;
        UILabel pUVar11;
        GameDefine.GameTableDataStr GVar12;
        StageStr local_158;

        pBVar5 = BattleRule.Instance;
        iVar3 = pBVar5.GetCurrentTurnPartyUID();
        if ((iVar3) < (1))
        {
            bVar2 = false;
        }
        else
        {
            this_00 = BattlePartyManager.Instance;
            pBVar5 = BattleRule.Instance;
            iVar3 = pBVar5.GetCurrentTurnPartyUID();
            this_01 = this_00.GetPartyByUID(iVar3);
            bVar2 = this_01.IsMultiActionMode();
        }
        pGVar6 = GameInfo.Instance;
        local_158 = pGVar6.CurrentStage;
        if ((local_158.mBattle_mode) != ESTAGE_BATTLE_TYPE.RAGE_MODE)
        {
            this_02 = Stage.Instance;
            iVar3 = this_02.GetCurrentStageLimitTurnCount();
            if ((iVar3) == (0))
            {
                pGVar7 = this.ANCIJMJIEEH.gameObject;
                UtilityClass.SetActiveSafe(pGVar7, false);
                pGVar7 = this.AGCNCILIMBA.gameObject;
                UtilityClass.SetActiveSafe(pGVar7, false);
                UtilityClass.SetActiveSafe(this.GBEPJBFKJNF, false);
                UtilityClass.SetActiveSafe(this.IIMKDCEPBJA, false);
                UtilityClass.SetActiveSafe(this.ONCHCNDOOPN, true);
                pGVar6 = GameInfo.Instance;
                local_158 = pGVar6.CurrentStage;
                if ((local_158.mBattle_mode) == ESTAGE_BATTLE_TYPE.RAGE_MODE)
                {
                    pUVar11 = this.OGKHPNMJJAD;
                    pTVar8 = TableManager.Instance;
                    pSVar9 = pTVar8.GetDescription("battle0042");
                    pUVar11.text = pSVar9;
                    pUVar11 = this.DIINCFKAODF;
                    pTVar8 = TableManager.Instance;
                    pSVar9 = pTVar8.GetDescription("battle0043");
                    pUVar11.text = pSVar9;
                }
                return;
            }
        }
        pGVar6 = GameInfo.Instance;
        local_158 = pGVar6.CurrentStage;
        if (((local_158.mBattle_mode) == ESTAGE_BATTLE_TYPE.RAGE_MODE) && ((bVar2) == (true)))
        {
            pGVar7 = this.ANCIJMJIEEH.gameObject;
            UtilityClass.SetActiveSafe(pGVar7, false);
            pGVar7 = this.AGCNCILIMBA.gameObject;
            UtilityClass.SetActiveSafe(pGVar7, false);
            UtilityClass.SetActiveSafe(this.GBEPJBFKJNF, false);
            UtilityClass.SetActiveSafe(this.IIMKDCEPBJA, false);
            UtilityClass.SetActiveSafe(this.ONCHCNDOOPN, true);
            pGVar6 = GameInfo.Instance;
            local_158 = pGVar6.CurrentStage;
            if ((local_158.mBattle_mode) == ESTAGE_BATTLE_TYPE.RAGE_MODE)
            {
                pUVar11 = this.OGKHPNMJJAD;
                pTVar8 = TableManager.Instance;
                pSVar9 = pTVar8.GetDescription("battle0042");
                pUVar11.text = pSVar9;
                pUVar11 = this.DIINCFKAODF;
                pTVar8 = TableManager.Instance;
                pSVar9 = pTVar8.GetDescription("battle0043");
                pUVar11.text = pSVar9;
            }
            return;
        }
        pGVar7 = this.ONCHCNDOOPN;
        UtilityClass.SetActiveSafe(pGVar7, false);
        pGVar7 = this.AGCNCILIMBA.gameObject;
        UtilityClass.SetActiveSafe(pGVar7, true);
        pGVar6 = GameInfo.Instance;
        local_158 = pGVar6.CurrentStage;
        if ((local_158.mBattle_mode) == ESTAGE_BATTLE_TYPE.RAGE_MODE)
        {
            pTVar8 = TableManager.Instance;
            GVar12 = pTVar8.GetGameInfo(0x61c10, 0);
            iVar3 = GVar12.mValue01;
        }
        else
        {
            pBVar5 = BattleRule.Instance;
            iVar3 = pBVar5.GetCurrentRoundLimitTurnCount();
        }
        pBVar5 = BattleRule.Instance;
        iVar4 = pBVar5.GetUserCurrentSpendTurnCount();
        pUVar11 = this.AGCNCILIMBA;
        var IPJKHGDPJFJ = iVar3;
        iVar1 = (iVar3) - (iVar4);
        pSVar9 = UtilityClass.StrFormat("/{0}", IPJKHGDPJFJ);
        pUVar11.text = pSVar9;
        if ((iVar1) < (4))
        {
            if ((iVar1) < (1))
            {
                if ((iVar1) != (0))
                {
                    return;
                }
                pGVar7 = this.ANCIJMJIEEH.gameObject;
                UtilityClass.SetActiveSafe(pGVar7, false);
                UtilityClass.SetActiveSafe(this.GBEPJBFKJNF, true);
                pUVar11 = this.DKLHOOMKMHO;
                pSVar9 = iVar3.ToString();
                pUVar11.text = pSVar9;
                pGVar7 = this.IIMKDCEPBJA;
                UtilityClass.SetActiveSafe(pGVar7, false);
                return;
            }
            pGVar7 = this.ANCIJMJIEEH.gameObject;
            UtilityClass.SetActiveSafe(pGVar7, false);
            UtilityClass.SetActiveSafe(this.IIMKDCEPBJA, true);
            pUVar11 = this.GHPMMINDHGN;
            var local_58 = ((1) - (iVar1)) + iVar3;
            pSVar9 = local_58.ToString();
            pUVar11.text = pSVar9;
        }
        else
        {
            pGVar7 = this.ANCIJMJIEEH.gameObject;
            UtilityClass.SetActiveSafe(pGVar7, true);
            pUVar11 = this.ANCIJMJIEEH;
            var local_58 = ((1) - (iVar1)) + iVar3;
            pSVar9 = local_58.ToString();
            pUVar11.text = pSVar9;
            UtilityClass.SetActiveSafe(this.IIMKDCEPBJA, false);
        }
        pGVar7 = this.GBEPJBFKJNF;
        UtilityClass.SetActiveSafe(pGVar7, false);
        return;
    }

    public void SetMission()
    {
        GameObject BGPFPBHEKJL;

        BGPFPBHEKJL = this.FONCBAECJDO;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
        return;
    }

    public void SetTurnEffect(EPARTY_TYPE KEKGGPKAPND)
    {
        GameObject pGVar1;
        UILabel this_00;

        this.AALDCDDFMKD.ResetToBeginning();
        this.AALDCDDFMKD.PlayForward();
        if (KEKGGPKAPND == (GameDefine.EPARTY_TYPE.ENEMY))
        {
            pGVar1 = this.FFONEEEFPJM.gameObject;
            UtilityClass.SetActiveSafe(pGVar1, false);
            pGVar1 = this.OGKHPNMJJAD.gameObject;
            UtilityClass.SetActiveSafe(pGVar1, false);
            pGVar1 = this.BFEDHGCFPBE.gameObject;
            UtilityClass.SetActiveSafe(pGVar1, true);
            this.BFEDHGCFPBE.Play(true);
            this_00 = this.DIINCFKAODF;
        }
        else
        {
            if (KEKGGPKAPND != (GameDefine.EPARTY_TYPE.USER))
            {
                return;
            }
            pGVar1 = this.BFEDHGCFPBE.gameObject;
            UtilityClass.SetActiveSafe(pGVar1, false);
            pGVar1 = this.DIINCFKAODF.gameObject;
            UtilityClass.SetActiveSafe(pGVar1, false);
            pGVar1 = this.FFONEEEFPJM.gameObject;
            UtilityClass.SetActiveSafe(pGVar1, true);
            this.FFONEEEFPJM.Play(true);
            this_00 = this.OGKHPNMJJAD;
        }
        pGVar1 = this_00.gameObject;
        UtilityClass.SetActiveSafe(pGVar1, true);
        return;
    }
}