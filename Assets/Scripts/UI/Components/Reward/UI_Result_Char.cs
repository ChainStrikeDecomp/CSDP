using System;
using System.Collections.Generic;
using UnityEngine;
using static GameDefine;

public class UI_Result_Char : MonoBehaviour
{
    private UIProgressBar CMAHBDOBENA; // 0x18
    private UILabel JNOCGLGJCKH; // 0x20
    private GameObject CAFIMBHJMNK; // 0x28
    private GameObject CJBOEMGFHHF; // 0x30
    private ParticleSystem[] GLODAFGNEEK; // 0x38
    private UIPlayTween KBAIKKALGIM; // 0x40
    private GameObject BOJEDACNLGE; // 0x48
    private Action AFFKGKJAOPD; // 0x50
    private GameDefine.CharacterObj HENMCELDHDI; // 0x58
    private GameDefine.CharacterObj PNCOAOKCCCL; // 0x118
    private WaitForSeconds JPIKOPIFGJG; // 0x1D8
    private bool JGGJGBODCEB; // 0x1E0

    public UI_Result_Char()
    {
        WaitForSeconds this_00;

        this_00 = new(0.1f);
        this.JPIKOPIFGJG = this_00;
        return;
    }

    public void SetData(CharacterObj PHHLDMDNDKP, CharacterObj KBHAFLOBAFI, bool FOJNENPEIOE, bool LBGDHOGHFFJ)
    {
        int piVar1;
        int OMAHPJCPLCM;
        int iVar2;
        bool bVar4;
        ECHAR_ATTACK_RANGE_TYPE OMFLOJFMKNO;
        int iVar5;
        TableManager pTVar6;
        Transform pTVar7;
        UISprite pUVar8;
        string pSVar9;
        GameObject pGVar10;
        UISprite[] plVar11;
        UILabel pUVar13;
        ParticleSystem[] pUVar16;
        long lVar17;
        CharacterObj pGVar18;
        List<EventDelegate> GKMEFHBPPKM;
        uint uVar19;
        float LNENGBAHBKI;
        CharacterObj GStack_460;
        CharacterObj GStack_3a0;
        CharacterTableStr local_208;
        CharacterTableStr GStack_128;

        GStack_128 = new();
        this.HENMCELDHDI = PHHLDMDNDKP;
        this.PNCOAOKCCCL = KBHAFLOBAFI;
        this.JGGJGBODCEB = LBGDHOGHFFJ;
        pTVar6 = TableManager.Instance;
        local_208 = pTVar6.GetCharacterTable(PHHLDMDNDKP.mID);
        GStack_128 = local_208;
        var local_230 = Inlined.FUN_01a25344(PHHLDMDNDKP);
        var uStack_140 = local_230;
        pTVar7 = this.transform;
        pTVar7 = pTVar7.Find("base/Character/Image");
        pUVar8 = pTVar7.GetComponent<UISprite>();
        var local_2e0 = uStack_140;
        CharRscTableStr auStack_2b8 = new();
        Inlined.FUN_01a25648(ref auStack_2b8, GStack_128, local_2e0);
        UIUtilityClass.SetSprite(auStack_2b8.mPortraitSprite, pUVar8);
        pTVar7 = this.transform;
        pTVar7 = pTVar7.Find("base/Character/Area");
        pUVar8 = pTVar7.GetComponent<UISprite>();
        pTVar6 = TableManager.Instance;
        OMFLOJFMKNO = pTVar6.GetAttackRangeType(GStack_128.mAttackRangeTableID);
        pSVar9 = UIUtilityClass.GetSpriteName_Pattern_2(OMFLOJFMKNO, GameDefine.EPARTY_TYPE.USER, false);
        pUVar8.spriteName = pSVar9;
        pTVar7 = this.transform;
        pTVar7 = pTVar7.Find("base/Character/Die");
        bVar4 = pTVar7 != null;
        if (bVar4)
        {
            pGVar10 = pTVar7.gameObject;
            UtilityClass.SetActiveSafe(pGVar10, FOJNENPEIOE);
        }
        plVar11 = new UISprite[6];
        uVar19 = 0;
        while (true)
        {
            lVar17 = 3; // ??? so this only goes for grades 4 -> 6?
            if ((lVar17) <= (uVar19))
            {
                break;
            }
            pTVar7 = this.transform;
            pSVar9 = UtilityClass.StrFormat("base/GradeGroup/Grade{0}", uVar19);
            pTVar7 = pTVar7.Find(pSVar9);
            var pUVar15 = pTVar7.GetComponent<UISprite>();
            plVar11[(uVar19) + (4)] = pUVar15;
            pGVar10 = pUVar15.gameObject;
            UtilityClass.SetActiveSafe(pGVar10, false);
            uVar19 = (uVar19) + (1);
        }
        if ((GStack_128.mGrade) != (0))
        {
            uVar19 = 0;
            while (true)
            {
                pUVar8 = plVar11[(uVar19) + (4)];
                pGVar10 = pUVar8.gameObject;
                UtilityClass.SetActiveSafe(pGVar10, true);
                bVar4 = GStack_128.mIsAwaken;
                pUVar8 = plVar11[(uVar19) + (4)];
                if (((GStack_128.mLegendType) == (0)) || ((GStack_128.mIsAwaken) == (false)))
                {
                    pSVar9 = UIUtilityClass.GetSpriteName_Grade((bVar4) != (false));
                }
                else
                {
                    pSVar9 = UIUtilityClass.GetSpriteName_GradeLegend(true);
                }
                pUVar8.spriteName = pSVar9;
                uVar19 = (uVar19) + (1);
                if ((GStack_128.mGrade) <= (uVar19))
                {
                    break;
                }
                //lVar17 = plVar11[3];
            }
        }
        pTVar7 = this.transform;
        pTVar7 = pTVar7.Find("Frame_Legend");
        pGVar10 = pTVar7.gameObject;
        this.BOJEDACNLGE = pGVar10;
        UtilityClass.SetActiveSafe(pGVar10, false);
        if ((GStack_128.mLegendType) != (0))
        {
            this.AFFKGKJAOPD = UI_Result_Char__SetData_b__12_0;
        }
        pTVar7 = this.transform;
        pTVar7 = pTVar7.Find("base/Label_Lv");
        pUVar13 = pTVar7.GetComponent<UILabel>();
        this.JNOCGLGJCKH = pUVar13;
        pGVar18 = PHHLDMDNDKP;
        if ((this.JGGJGBODCEB) != (false))
        {
            pGVar18 = KBHAFLOBAFI;
        }
        pSVar9 = Inlined.FUN_024e61d4(pGVar18.mLevel);
        if ((pUVar13) != (null))
        {
            pUVar13.text = pSVar9;
            pTVar7 = this.transform;
            pTVar7 = pTVar7.Find("base/Label_Exp");
            bVar4 = pTVar7 != null;
            if (bVar4)
            {
                pTVar7 = this.transform;
                pTVar7 = pTVar7.Find("base/Label_Exp");
                pUVar13 = pTVar7.GetComponent<UILabel>();
                iVar2 = PHHLDMDNDKP.mLevel;
                pTVar6 = TableManager.Instance;
                iVar5 = pTVar6.GetCharacterMaxLevel(this.PNCOAOKCCCL.mID, this.PNCOAOKCCCL.mUltimate_transcendence_level);
                if ((iVar2) == (iVar5))
                {
                    pTVar6 = TableManager.Instance;
                    pSVar9 = pTVar6.GetDescription("common0024");
                }
                else
                {
                    pTVar6 = TableManager.Instance;
                    pSVar9 = pTVar6.GetDescription("battleresult_0036");
                    GStack_3a0 = PHHLDMDNDKP;
                    GStack_460 = KBHAFLOBAFI;
                    pSVar9 = UtilityClass.StrFormat(pSVar9, this.GetGainedExp(GStack_3a0, GStack_460));
                }
                pUVar13.text = pSVar9;
            }
            pTVar7 = this.transform;
            pTVar7 = pTVar7.Find("base/Progress Bar");
            bVar4 = pTVar7 != null;
            if (bVar4)
            {
                pTVar7 = this.transform;
                pTVar7 = pTVar7.Find("base/Progress Bar");
                var pUVar15 = pTVar7.GetComponent<UIProgressBar>();
                this.CMAHBDOBENA = pUVar15;
                bVar4 = (this.JGGJGBODCEB) != (false);
                piVar1 = PHHLDMDNDKP.mID;
                if (bVar4)
                {
                    piVar1 = KBHAFLOBAFI.mID;
                }
                iVar5 = piVar1;
                if (bVar4)
                {
                    PHHLDMDNDKP = KBHAFLOBAFI;
                }
                OMAHPJCPLCM = PHHLDMDNDKP.mLevel;
                iVar2 = PHHLDMDNDKP.mExp;
                pTVar6 = TableManager.Instance;
                iVar5 = pTVar6.GetNeedExp(iVar5, OMAHPJCPLCM);
                LNENGBAHBKI = UIUtilityClass.CalcUserLevelPercent(iVar2, iVar5, false);
                pUVar15.value = LNENGBAHBKI;
            }
            pTVar7 = this.transform;
            pTVar7 = pTVar7.Find("base");
            var pUVar15_1 = pTVar7.GetComponent<TweenPosition>();
            bVar4 = pUVar15_1 != null;
            if (bVar4)
            {
                if ((this.JGGJGBODCEB) == (false))
                {
                    GKMEFHBPPKM = pUVar15_1.onFinished;
                    EventDelegate.Set(GKMEFHBPPKM, this.DoEffect);
                }
            }
            else if (this.AFFKGKJAOPD != null)
            {
                this.AFFKGKJAOPD.Invoke();
            }
            pTVar7 = this.transform;
            pTVar7 = pTVar7.Find("Group_Portrait Fx/Result/Label_Level Up");
            bVar4 = pTVar7 != null;
            if (bVar4)
            {
                pTVar7 = this.transform;
                pTVar7 = pTVar7.Find("Group_Portrait Fx/Result/Label_Level Up");
                pGVar10 = pTVar7.gameObject;
                this.CAFIMBHJMNK = pGVar10;
                UtilityClass.SetActiveSafe(pGVar10, false);
            }
            pTVar7 = this.transform;
            pTVar7 = pTVar7.Find("Group_Portrait Fx/Result/Label_Max Level");
            bVar4 = pTVar7 != null;
            if (bVar4)
            {
                pTVar7 = this.transform;
                pTVar7 = pTVar7.Find("Group_Portrait Fx/Result/Label_Max Level");
                pGVar10 = pTVar7.gameObject;
                this.CJBOEMGFHHF = pGVar10;
                UtilityClass.SetActiveSafe(pGVar10, false);
            }
            pTVar7 = this.transform;
            pTVar7 = pTVar7.Find("Group_Portrait Fx");
            bVar4 = pTVar7 != null;
            if (bVar4)
            {
                pTVar7 = this.transform;
                pTVar7 = pTVar7.Find("Group_Portrait Fx");
                pUVar16 = pTVar7.GetComponentsInChildren<ParticleSystem>();
                this.GLODAFGNEEK = pUVar16;
                pTVar7 = this.transform;
                pTVar7 = pTVar7.Find("Group_Portrait Fx");
                var pUVar15 = pTVar7.GetComponent<UIPlayTween>();
                this.KBAIKKALGIM = pUVar15;
                pGVar10 = pUVar15.gameObject;
                UtilityClass.SetActiveSafe(pGVar10, false);
            }
            return;
        }
    }
}