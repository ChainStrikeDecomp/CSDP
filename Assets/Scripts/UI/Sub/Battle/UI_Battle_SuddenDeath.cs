using System;
using UnityEngine;

public class UI_Battle_SuddenDeath : BaseSubUI
{
    private Animation MDBHEJDOKFK; 
    private UILabel CPJBNAHENGN;
    private int OPHLMJDDDIN;
    private string KDGGBKLPGHI;
    private GameObject KKOJDOGJGBK;
    private TweenAlpha CJFHKOCHLFA;

    public UI_Battle_SuddenDeath()
    {
        KDGGBKLPGHI = string.Empty;
    }

    public void Init(Transform KBIEAJADNKN)
    {
        GameInfo this_00;
        string pSVar2;
        SystemLanguage pOVar3;
        UPResourceManager this_01;
        GameObject this_02;
        Transform pTVar6;
        Transform pTVar7;
        UIManager this_03;
        Animation pUVar8;
        TweenAlpha pTVar9;
        UILabel pUVar10;
        GameObject this_04;
        string ppSVar12;
        string ppSVar13;
        Vector3 VVar14;

        this_00 = GameInfo.Instance;
        pSVar2 = this_00.CurrentLanguage;
        pOVar3 = Enum.Parse<SystemLanguage>(pSVar2);
        if ((pOVar3) != SystemLanguage.Chinese)
        {
            if ((pOVar3) == SystemLanguage.Russian)
            {
                ppSVar12 = "-rus";
                ppSVar13 = "UI/Prefab/UI_Battle_SuddenDeath-rus";
            }
            else if ((pOVar3) != SystemLanguage.ChineseSimplified)
            {
                ppSVar12 = string.Empty;
                ppSVar13 = "UI/Prefab/UI_Battle_SuddenDeath-default";
            }
            else
            {
                ppSVar12 = "-zhcn";
                ppSVar13 = "UI/Prefab/UI_Battle_SuddenDeath-zhcn";
            }
        } else
        {
            ppSVar12 = "-zhcn";
            ppSVar13 = "UI/Prefab/UI_Battle_SuddenDeath-zhcn";
        }
        pSVar2 = ppSVar13;
        this.KDGGBKLPGHI = ppSVar12;
        this_01 = UPResourceManager.Instance;
        this_02 = this_01.LoadResource<GameObject>(pSVar2, null, -(1), null, UPSoundManager.Type.None);
        this.KKOJDOGJGBK = this_02;
        pTVar6 = this_02.transform;
        pTVar7 = this.transform;
        pTVar6.parent = pTVar7;
        VVar14 = Vector3.zero;
        pTVar6.localPosition = VVar14;
        VVar14 = Vector3.one;
        pTVar6.localScale = VVar14;
        this_03 = UIManager.Instance;
        this_03.SetOtherFont(pTVar6);
        pTVar7 = pTVar6.Find("Base");
        pUVar8 = pTVar7.GetComponent<Animation>();
        this.MDBHEJDOKFK = pUVar8;
        pTVar9 = KBIEAJADNKN.GetComponent<TweenAlpha>();
        this.CJFHKOCHLFA = pTVar9;
        pTVar7 = KBIEAJADNKN.Find("Label");
        pUVar10 = pTVar7.GetComponent<UILabel>();
        this.CPJBNAHENGN = pUVar10;
        pTVar7 = pTVar6.Find("Base/Text/Text01");
        UIUtilityClass.SetTextImageSprite(pTVar7);
        pTVar6 = pTVar6.Find("Base/Text/Text02");
        UIUtilityClass.SetTextImageSprite(pTVar6);
        this.KKOJDOGJGBK.SetActive(false);
        this_04 = this.CJFHKOCHLFA.gameObject;
        this_04.SetActive(false);
        return;
    }

    public void Show()
    {
        bool bVar1;
        GameDefine.ESTAGE_TYPE GVar2;
        int iVar3;
        TableManager pTVar4;
        GameInfo pGVar5;
        BattleRule pBVar6;
        string FJIFEIABLFE;
        int piVar7;
        string ppSVar8;
        GameObject pGVar9;
        Animation pAVar10;
        UILabel this_00;
        string pSVar11;
        int iStack_48;
        int iStack_44;

        pGVar9 = this.KKOJDOGJGBK;
        UtilityClass.SetActiveSafe(pGVar9, true);
        pGVar9 = this.CJFHKOCHLFA.gameObject;
        pGVar9.SetActive(true);
        this.CJFHKOCHLFA.ResetToBeginning();
        this.CJFHKOCHLFA.PlayForward();
        pTVar4 = TableManager.Instance;
        bVar1 = pTVar4.IsBlockedFunctionControl("201_7_4");
        if (!(bVar1))
        {
            if ((this.OPHLMJDDDIN) == (0))
            {
                pGVar5 = GameInfo.Instance;
                GVar2 = pGVar5.GetStageType();
                if (GVar2 == GameDefine.ESTAGE_TYPE.REALTIME_PVP_STAGE)
                {
                    pAVar10 = this.MDBHEJDOKFK;
                    pSVar11 = this.KDGGBKLPGHI;
                    ppSVar8 = "Ani_Battle_SuddenDeath_02{0}";
                }
                else
                {
                    pGVar5 = GameInfo.Instance;
                    GVar2 = pGVar5.GetStageType();
                    if (GVar2 == GameDefine.ESTAGE_TYPE.RIVAL)
                    {
                        pAVar10 = this.MDBHEJDOKFK;
                        pSVar11 = this.KDGGBKLPGHI;
                        ppSVar8 = "Ani_Battle_SuddenDeath_02{0}";
                    }
                    else
                    {
                        pAVar10 = this.MDBHEJDOKFK;
                        pSVar11 = this.KDGGBKLPGHI;
                        ppSVar8 = "Ani_Battle_SuddenDeath_01{0}";
                    }
                }
                pSVar11 = UtilityClass.StrFormat(ppSVar8, pSVar11);
                pAVar10.Play(pSVar11);
            }
            pBVar6 = BattleRule.Instance;
            iVar3 = pBVar6.GetSuddenDeathValue();
            this_00 = this.CPJBNAHENGN;
            pTVar4 = TableManager.Instance;
            pSVar11 = pTVar4.GetDescription("sudden_death_01");
            iStack_44 = iVar3;
            pTVar4 = TableManager.Instance;
            FJIFEIABLFE = pTVar4.GetDescription("battle0054");
            pSVar11 = UtilityClass.StrFormat("{0} {1}% {2}", pSVar11, iStack_44, FJIFEIABLFE);
            this_00.text = pSVar11;
            this.OPHLMJDDDIN = (this.OPHLMJDDDIN) + (1);
            return;
        }
        if ((this.OPHLMJDDDIN) == (0))
        {
            pGVar5 = GameInfo.Instance;
            GVar2 = pGVar5.GetStageType();
            if (GVar2 == GameDefine.ESTAGE_TYPE.REALTIME_PVP_STAGE)
            {
                pAVar10 = this.MDBHEJDOKFK;
                pSVar11 = this.KDGGBKLPGHI;
                ppSVar8 = "Ani_Battle_SuddenDeath_02{0}";
            }
            else
            {
                pGVar5 = GameInfo.Instance;
                GVar2 = pGVar5.GetStageType();
                if (GVar2 == GameDefine.ESTAGE_TYPE.RIVAL)
                {
                    pAVar10 = this.MDBHEJDOKFK;
                    pSVar11 = this.KDGGBKLPGHI;
                    ppSVar8 = "Ani_Battle_SuddenDeath_02{0}";
                }
                else
                {
                    pAVar10 = this.MDBHEJDOKFK;
                    pSVar11 = this.KDGGBKLPGHI;
                    ppSVar8 = "Ani_Battle_SuddenDeath_01{0}";
                }
            }
            pSVar11 = UtilityClass.StrFormat(ppSVar8, pSVar11);
            pAVar10.Play(pSVar11);
        }
        pBVar6 = BattleRule.Instance;
        iVar3 = pBVar6.GetSuddenDeathValue();
        this_00 = this.CPJBNAHENGN;
        pTVar4 = TableManager.Instance;
        pSVar11 = pTVar4.GetDescription("common1001");
        iStack_48 = iVar3;
        pTVar4 = TableManager.Instance;
        FJIFEIABLFE = pTVar4.GetDescription("battle0054");
        pSVar11 = UtilityClass.StrFormat("{0} {1}% {2}", pSVar11, iStack_48, FJIFEIABLFE);
        this_00.text = pSVar11;
        this.OPHLMJDDDIN = (this.OPHLMJDDDIN) + (1);
        return;
    }

}