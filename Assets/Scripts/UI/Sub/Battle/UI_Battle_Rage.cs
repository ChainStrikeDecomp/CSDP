using UnityEngine;
using static GameDefine;

public class UI_Battle_Rage : BaseSubUI
{
    private UIPlayTween FFONEEEFPJM;
    private UIPlayTween BFEDHGCFPBE;
    private UILabel DGDFOMDANNG;
    private UILabel ONPJBMLJKKC;

    public void Init()
    {
        Transform pTVar1;
        UIPlayTween pUVar2;
        UILabel pUVar3;
        TableManager pTVar4;
        string pSVar5;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Player/Chain_Bonus/Bonus Turn");
        UIUtilityClass.SetTextImageSprite(pTVar1);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Enemy/Chain_Bonus/Bonus Turn");
        UIUtilityClass.SetTextImageSprite(pTVar1);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Player/Chain_Bonus/Bonus Turn/Bonus Turn (2)");
        UIUtilityClass.SetTextImageSprite(pTVar1);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Player/Chain_Bonus/Bonus Turn (1)");
        UIUtilityClass.SetTextImageSprite(pTVar1);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Player/Chain_Bonus/Bonus Turn (2)");
        UIUtilityClass.SetTextImageSprite(pTVar1);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Player/Chain_Bonus/Light_4");
        UIUtilityClass.SetTextImageSprite(pTVar1);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Enemy/Chain_Bonus/Bonus Turn/Bonus Turn (2)");
        UIUtilityClass.SetTextImageSprite(pTVar1);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Enemy/Chain_Bonus/Bonus Turn (1)");
        UIUtilityClass.SetTextImageSprite(pTVar1);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Enemy/Chain_Bonus/Bonus Turn (2)");
        UIUtilityClass.SetTextImageSprite(pTVar1);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Enemy/Chain_Bonus/Light_4");
        UIUtilityClass.SetTextImageSprite(pTVar1);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Player");
        pUVar2 = pTVar1.GetComponent<UIPlayTween>();
        this.FFONEEEFPJM = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Player/TextBox/Label_Stage");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.DGDFOMDANNG = pUVar3;
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("battle0062");
        pUVar3.text = pSVar5;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Enemy");
        pUVar2 = pTVar1.GetComponent<UIPlayTween>();
        this.BFEDHGCFPBE = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Enemy/TextBox/Label_Stage");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.ONPJBMLJKKC = pUVar3;
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("battle0061");
        pUVar3.text = pSVar5;
        return;
    }

    public void Show(EPARTY_TYPE EODEHPPLFGM)
    {
        bool bVar3;
        GameInfo pGVar4;
        BattlePartyManager pBVar5;
        BattleParty pBVar6;
        TableManager pTVar7;
        string pSVar8;
        GameObject pGVar9;
        string ppSVar10;
        UIPlayTween this_00;
        UILabel pUVar11;
        StageStr GStack_128;

        if (EODEHPPLFGM == (GameDefine.EPARTY_TYPE.ENEMY))
        {
            pGVar4 = GameInfo.Instance;
            GStack_128 = pGVar4.CurrentStage;
            if ((GStack_128.mBattle_mode) == ESTAGE_BATTLE_TYPE.RAGE_MODE)
            {
                pBVar5 = BattlePartyManager.Instance;
                pBVar6 = pBVar5.GetEnemyParty();
                bVar3 = pBVar6.IsMultiActionMode_BattleTypeRage();
                pUVar11 = this.ONPJBMLJKKC;
                if (!(bVar3))
                {
                    pTVar7 = TableManager.Instance;
                    ppSVar10 = "battle0061";
                }
                else
                {
                    pTVar7 = TableManager.Instance;
                    ppSVar10 = "guild_battle_14";
                }
            }
            else
            {
                pUVar11 = this.ONPJBMLJKKC;
                pTVar7 = TableManager.Instance;
                ppSVar10 = "battle0061";
            }
            pSVar8 = pTVar7.GetDescription(ppSVar10);
            pUVar11.text = pSVar8;
            pGVar9 = this.BFEDHGCFPBE.gameObject;
            UtilityClass.SetActiveSafe(pGVar9, true);
            this.BFEDHGCFPBE.Play(true);
            this_00 = this.FFONEEEFPJM;
            if ((this_00) != (null))
            {
                pGVar9 = this_00.gameObject;
                UtilityClass.SetActiveSafe(pGVar9, false);
                return;
            }
            return;
        }
        if (EODEHPPLFGM != (GameDefine.EPARTY_TYPE.USER))
        {
            return;
        }
        pGVar4 = GameInfo.Instance;
        GStack_128 = pGVar4.CurrentStage;
        if ((GStack_128.mBattle_mode) == ESTAGE_BATTLE_TYPE.RAGE_MODE)
        {
            pBVar5 = BattlePartyManager.Instance;
            pBVar6 = pBVar5.GetUserParty();
            bVar3 = pBVar6.IsMultiActionMode_BattleTypeRage();
            pUVar11 = this.DGDFOMDANNG;
            if (!(bVar3))
            {
                pTVar7 = TableManager.Instance;
                ppSVar10 = "battle0062";
            } 
            else
            {
                pTVar7 = TableManager.Instance;
                ppSVar10 = "guild_battle_13";
            }
        }
        else
        {
            pUVar11 = this.DGDFOMDANNG;
            pTVar7 = TableManager.Instance;
            ppSVar10 = "battle0062";
        }
        pSVar8 = pTVar7.GetDescription(ppSVar10);
        pUVar11.text = pSVar8;
        pGVar9 = this.FFONEEEFPJM.gameObject;
        UtilityClass.SetActiveSafe(pGVar9, true);
        this.FFONEEEFPJM.Play(true);
        this_00 = this.BFEDHGCFPBE;
        if ((this_00) != (null))
        {
            pGVar9 = this_00.gameObject;
            UtilityClass.SetActiveSafe(pGVar9, false);
            return;
        }
    }
}