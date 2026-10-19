using System;
using System.Collections.Generic;
using UnityEngine;
using static GameDefine;

[CanBack]
public class UI_Ready_WorldBoss : Base_UI_Ready
{
    private GameObject[,] GJGLNHFEMCC;
    private GameObject[,] JGDKIPGJKKE;
    private UI_Ready_Arrangement_Slot_MyCharacter[,] MHDLOBAJGLM;
    private UI_Ready_Arrangement_Slot_Enemy[,] JMNKMOMEJIJ;
    private UILabel AMMEJJHOBBK;
    private UILabel EGIGBKBLNJF;
    private GameObject PDLFFHLFJDH;
    private UILabel NADEEDOBENL;
    private Coroutine CELHOLKNMOJ;
    private int PNEMAOGMCHC;
    private WaitForSeconds PIKLMHLNAIN;
    private eTYPE IJJNPDEFMJL;

    public enum eTYPE
    {
        WORLD_BOSS = 0,
        WORLD_BOSS_ATTACK = 1
    }

    public void Init(UI_Ready_WorldBoss.eTYPE BPNAGFPLDCE)
    {
        bool bVar2;
        GameDefine.ESTAGE_TYPE GVar3;
        Transform pTVar4;
        GameInfo pGVar5;
        WaveManager this_00;
        UIManager pUVar6;
        UI_Ready_Mouse this_01;
        UIButton pUVar8;
        UILabel pUVar10;
        TableManager pTVar11;
        string pSVar12;
        UIEventTrigger AEGAPEGBCOF;
        Transform pTVar13;
        GameObject pGVar14;
        WorldBossAttackManager this_02;
        UI_CommonSort_Character this_03;
        UISprite pUVar15;
        UIButton FAMJCIPKINI;
        List<EventDelegate> pLVar18;
        StageStr GStack_158;

        this.IJJNPDEFMJL = BPNAGFPLDCE;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Btn_ReleaseAll/Icon");
        UIUtilityClass.SetTextImageSprite_1(pTVar4);
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Background/Info_Arrange/Enemy_Original/Boss");
        UIUtilityClass.SetTextImageSprite_1(pTVar4);
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("List/Info_UserCharList/Scroll View/Slot/New");
        UIUtilityClass.SetTextImageSprite_1(pTVar4);
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("List/Info_FriendCharList/Scroll View/Slot/New");
        UIUtilityClass.SetTextImageSprite_1(pTVar4);
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Background/Info_Arrange/MyCharacter_Original/Leader");
        UIUtilityClass.SetTextImageSprite_1(pTVar4);
        pGVar5 = GameInfo.Instance;
        GStack_158 = pGVar5.CurrentStage;
        if ((GStack_158.mBattle_mode) == ESTAGE_BATTLE_TYPE.WAVE)
        {
            this_00 = WaveManager.Instance;
            this_00.Init();
        }
        pUVar6 = UIManager.Instance;
        pUVar6.DeleteSubUI(UIManager.eSUB_UI.UI_TopInfo);
        pUVar6 = UIManager.Instance;
        this_01 = pUVar6.CreateSubUI(UIManager.eSUB_UI.UI_Ready_Mouse) as UI_Ready_Mouse;
        this_01.Init(this, false);
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Button_Back");
        pUVar8 = pTVar4.GetComponent<UIButton>();
        pLVar18 = pUVar8.onClick;
        EventDelegate.Set(pLVar18, this.ClickBack);
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Dimmed");
        pUVar8 = pTVar4.GetComponent<UIButton>();
        pLVar18 = pUVar8.onClick;
        EventDelegate.Set(pLVar18, this.ClickThis);
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Btn_ReleaseAll");
        pUVar8 = pTVar4.GetComponent<UIButton>();
        pLVar18 = pUVar8.onClick;
        EventDelegate.Set(pLVar18, this.DoReleaseAll);
        pTVar4 = pUVar8.transform;
        pTVar4 = pTVar4.Find("Label");
        pUVar10 = pTVar4.GetComponent<UILabel>();
        pTVar11 = TableManager.Instance;
        pSVar12 = pTVar11.GetDescription("common0020");
        pUVar10.text = pSVar12;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Btn_Auto");
        AEGAPEGBCOF = pTVar4.GetComponent<UIEventTrigger>();
        pLVar18 = AEGAPEGBCOF.onClick;
        EventDelegate.Set(pLVar18, this.DoAutoArrange);
        pTVar4 = AEGAPEGBCOF.transform;
        pTVar4 = pTVar4.Find("Label");
        pUVar10 = pTVar4.GetComponent<UILabel>();
        pTVar11 = TableManager.Instance;
        pSVar12 = pTVar11.GetDescription("lobby_0016");
        if ((pUVar10) != (null))
        {
            pUVar10.text = pSVar12;
            pTVar4 = this.transform;
            pTVar4 = pTVar4.Find("Btn_Reset");
            bVar2 = pTVar4 != null;
            if (bVar2)
            {
                var pUVar8_00 = pTVar4.GetComponent<UIEventTrigger>();
                pLVar18 = pUVar8_00.onClick;
                EventDelegate.Set(pLVar18, this.DoRearrange);
                pTVar13 = pUVar8_00.transform;
                pTVar13 = pTVar13.Find("Label");
                pUVar10 = pTVar13.GetComponent<UILabel>();
                pTVar11 = TableManager.Instance;
                pSVar12 = pTVar11.GetDescription("battleready0053");
                pUVar10.text = pSVar12;
                pGVar14 = pTVar4.gameObject;
                pGVar14.SetActive(false);
            }
            pTVar4 = this.transform;
            pTVar4 = pTVar4.Find("UI_Ready_WorldBoss_Btn_Arrange");
            pUVar8 = pTVar4.GetComponent<UIButton>();
            pGVar14 = pUVar8.gameObject;
            pTVar4 = pGVar14.transform;
            pTVar4 = pTVar4.Find("Label");
            pUVar10 = pTVar4.GetComponent<UILabel>();
            pTVar11 = TableManager.Instance;
            pSVar12 = pTVar11.GetDescription("battleready0060");
            pUVar10.text = pSVar12;
            pLVar18 = pUVar8.onClick;
            EventDelegate.Set(pLVar18, this.DoArrange);
            pTVar4 = this.transform;
            pTVar4 = pTVar4.Find("Btn_Tooltip");
            pGVar14 = pTVar4.gameObject;
            pTVar4 = pGVar14.transform;
            pTVar4 = pTVar4.Find("Label_description");
            pUVar10 = pTVar4.GetComponent<UILabel>();
            this.SetTooltip(AEGAPEGBCOF, null, pGVar14, pUVar10);
            pTVar4 = this.transform;
            pTVar4 = pTVar4.Find("StageFrame/Stage");
            if ((pTVar4) != (null))
            {
                pUVar10 = pTVar4.GetComponent<UILabel>();
                pGVar5 = GameInfo.Instance;
                GVar3 = pGVar5.GetStageType();
                if (GVar3 == ESTAGE_TYPE.WORLD_BOSS_ATTACK)
                {
                    this_02 = WorldBossAttackManager.Instance;
                    GStack_158.mStage_NameStr = this_02.GetBossName();
                }
                else
                {
                    pGVar5 = GameInfo.Instance;
                    GStack_158 = pGVar5.CurrentStage;
                }
                pUVar10.text = GStack_158.mStage_NameStr;
                pTVar4 = this.transform;
                pTVar4 = pTVar4.Find("EnemyArea/Label_Main");
                pUVar10 = pTVar4.GetComponent<UILabel>();
                this.NADEEDOBENL = pUVar10;
                this.InitStartButton();
                this.InitCharTabs();
                this.InitLeader();
                this.InitCharList("List/Info_UserCharList/Scroll View/Grid");
                pTVar4 = this.transform;
                pTVar4 = pTVar4.Find("List/Info_UserCharList/Button_Sort");
                pGVar14 = pTVar4.gameObject;
                this_03 = pGVar14.AddComponent<UI_CommonSort_Character>();
                this_03.Init(this.SetCharList, ECHARACTER_MATERIAL_TYPE.NONE, string.Empty);
                this.InitRank();
                this.InitGoalButton();
                this.InitFirstTurn();
                this.InitRange();
                this.InitArrangedSlots();
                this.InitLeftInfo();
                this.InitRageButton();
                this.InitEnemies();
                pTVar4 = this.transform;
                pTVar4 = pTVar4.Find("Good_Info/Label-cost");
                pUVar10 = pTVar4.GetComponent<UILabel>();
                this.KCEEOHCFJBA = pUVar10;
                pTVar4 = this.transform;
                pTVar4 = pTVar4.Find("Good_Info/Icon");
                pUVar15 = pTVar4.GetComponent<UISprite>();
                this.GEEGEJJPFEB = pUVar15;
                this.SetCurTicket();
                pTVar4 = this.transform;
                pTVar4 = pTVar4.Find("Black/Sprite");
                pUVar15 = pTVar4.GetComponent<UISprite>();
                this.ELOEDJOJBCH = pUVar15;
                this.DisableBlock();
                this.InitLimitButton();
                if ((this.LOOBBJGDEEF) != (null))
                {
                    pTVar4 = this.LOOBBJGDEEF.Find("UI_Ready_WorldBoss_Btn_Auto_Battle");
                    FAMJCIPKINI = pTVar4.GetComponent<UIButton>();
                    this.InitAutoBattle(FAMJCIPKINI);
                    return;
                }
            }
        }
    }

    private void InitLimitButton()
    {
        throw new NotImplementedException();
    }

    private void InitEnemies()
    {
        throw new NotImplementedException();
    }

    private void InitLeftInfo()
    {
        throw new NotImplementedException();
    }

    private void InitArrangedSlots()
    {
        throw new NotImplementedException();
    }

    private void InitRange()
    {
        throw new NotImplementedException();
    }

    private void InitFirstTurn()
    {
        throw new NotImplementedException();
    }

    private void InitGoalButton()
    {
        throw new NotImplementedException();
    }

    private void InitRank()
    {
        throw new NotImplementedException();
    }

    private void InitLeader()
    {
        throw new NotImplementedException();
    }

    private void InitCharTabs()
    {
        throw new NotImplementedException();
    }

    private void InitStartButton()
    {
        throw new NotImplementedException();
    }

    private void DoArrange()
    {
        throw new NotImplementedException();
    }

    private void DoRearrange()
    {
        throw new NotImplementedException();
    }

    private void DoAutoArrange()
    {
        throw new NotImplementedException();
    }

    private void DoReleaseAll()
    {
        throw new NotImplementedException();
    }

    private void ClickThis()
    {
        throw new NotImplementedException();
    }

    private void ClickBack()
    {
        throw new NotImplementedException();
    }

    public override void CustomBackFunction()
    {
        this.CustomBackFunction();
        this.ClickBack();
        return;
    }

    internal void LoadDeckSetting(List<BattleDeckObj> method_00)
    {
        throw new NotImplementedException();
    }

    public UI_Ready_WorldBoss()
    {
        GameObject[,] pGVar1;
        UI_Ready_Arrangement_Slot_MyCharacter[,] pUVar2;
        UI_Ready_Arrangement_Slot_Enemy[,] pUVar3;
        WaitForSeconds this_00;

        pGVar1 = new GameObject[5, 7];
        this.GJGLNHFEMCC = pGVar1;
        pGVar1 = new GameObject[5, 7];
        this.JGDKIPGJKKE = pGVar1;
        pUVar2 = new UI_Ready_Arrangement_Slot_MyCharacter[5, 7];
        this.MHDLOBAJGLM = pUVar2;
        pUVar3 = new UI_Ready_Arrangement_Slot_Enemy[5, 7];
        this.JMNKMOMEJIJ = pUVar3;
        this_00 = new(1.0f);
        this.PIKLMHLNAIN = this_00;
        return;
    }
}