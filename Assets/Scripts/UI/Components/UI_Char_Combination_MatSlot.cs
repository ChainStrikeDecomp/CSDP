using System;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

public class UI_Char_Combination_MatSlot : MonoBehaviour
{
    private GameDefine.CharacterObj _HJFDJPOFPHH_k__BackingField;
    private UISprite CFKLGCLNNGO;
    private UISprite JBEBMNLOEAA;
    private UILabel JNOCGLGJCKH;
    private UILabel FKDEIMEOOBL;
    private UISprite[] MCAHEPGLOOO;
    private Action<int> PACMHOMAIBI;
    private GameObject KPFHEEEBINB;
    private GameObject LPMAADBCPKP;
    private GameObject LKPEBGKLGMD;
    private GameObject MGBIEJMJIBM;
    private int LCANCCCLPOD;
    private TweenAlpha[] LGHEBKPBEIJ;
    private TweenScale[] ACDCCBLHCLK;
    private TweenAlpha FNFPDKFLCDC;
    private TweenScale KKFHNFLEJAL;

    public CharacterObj mCharObj { get => _HJFDJPOFPHH_k__BackingField; }

    public void Init(Action<int> PFCKOPNIJJE, int ADFDCHGEONG)
    {
        Transform pTVar1;
        UISprite pUVar2;
        UILabel pUVar3;
        UISprite[] pUVar4;
        string n;
        GameObject pGVar7;
        UIButton pUVar8;
        TweenAlpha[] pTVar10;
        TweenScale[] pTVar11;
        TweenAlpha pTVar12;
        TweenScale pTVar13;
        List<EventDelegate> pLVar14;
        int uVar15;
        int uStack_54;

        this.PACMHOMAIBI = PFCKOPNIJJE;
        this.LCANCCCLPOD = ADFDCHGEONG;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Slot/UI_PortraitInfo/Portrait");
        pUVar2 = pTVar1.GetComponent<UISprite>();
        this.CFKLGCLNNGO = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Slot/UI_PortraitInfo/Moverange");
        pUVar2 = pTVar1.GetComponent<UISprite>();
        this.JBEBMNLOEAA = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Slot/UI_PortraitInfo/Level");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.JNOCGLGJCKH = pUVar3;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Slot/UI_PortraitInfo/Inchant");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.FKDEIMEOOBL = pUVar3;
        pUVar4 = new UISprite[6];
        this.MCAHEPGLOOO = pUVar4;
        uVar15 = 0;
        while (true)
        {
            if ((pUVar4.Length) <= (uVar15))
            {
                break;
            }
            pUVar4 = this.MCAHEPGLOOO;
            pTVar1 = this.transform;
            uStack_54 = uVar15;
            n = UtilityClass.StrFormat("Slot/UI_PortraitInfo/GradeGroup/Grade{0}", uStack_54);
            pTVar1 = pTVar1.Find(n);
            pUVar2 = pTVar1.GetComponent<UISprite>();
            pUVar4[uVar15] = pUVar2;
            pUVar4 = this.MCAHEPGLOOO;
            uVar15 = (uVar15) + (1);
        }
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Slot");
        pGVar7 = pTVar1.gameObject;
        this.LKPEBGKLGMD = pGVar7;
        pUVar8 = this.GetComponent<UIButton>();
        pLVar14 = pUVar8.onClick;
        EventDelegate.Set(pLVar14, this.ClickThis);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Select");
        pGVar7 = pTVar1.gameObject;
        this.KPFHEEEBINB = pGVar7;
        pGVar7.SetActive(false);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Dimmed");
        pGVar7 = pTVar1.gameObject;
        this.LPMAADBCPKP = pGVar7;
        pGVar7.SetActive(false);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Fx");
        pGVar7 = pTVar1.gameObject;
        this.MGBIEJMJIBM = pGVar7;
        pTVar1 = pGVar7.transform;
        pTVar10 = pTVar1.GetComponentsInChildren<TweenAlpha>();
        this.LGHEBKPBEIJ = pTVar10;
        pTVar1 = this.MGBIEJMJIBM.transform;
        pTVar11 = pTVar1.GetComponentsInChildren<TweenScale>();
        this.ACDCCBLHCLK = pTVar11;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Select");
        pTVar12 = pTVar1.GetComponent<TweenAlpha>();
        this.FNFPDKFLCDC = pTVar12;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Select");
        pTVar13 = pTVar1.GetComponent<TweenScale>();
        this.KKFHNFLEJAL = pTVar13;
        if ((this.MGBIEJMJIBM) != (null))
        {
            this.MGBIEJMJIBM.SetActive(false);
            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("Slot");
            if ((pTVar1) != (null))
            {
                var pUVar8_1 = pTVar1.GetComponent<UIEventTrigger>();
                if ((pUVar8_1) != (null))
                {
                    pLVar14 = pUVar8_1.onClick;
                    EventDelegate.Set(pLVar14, this.ClickThis);
                    this.Clear();
                    return;
                }
            }
        }
    }

    public void Clear()
    {
        this._HJFDJPOFPHH_k__BackingField = new();
        this.LKPEBGKLGMD.SetActive(false);
        this.LPMAADBCPKP.SetActive(false);
        this.KPFHEEEBINB.SetActive(false);
        return;
    }

    public void ClickThis()
    {
        this.PACMHOMAIBI.Invoke(this.LCANCCCLPOD);
        return;
    }

    public void SetData(CharacterObj EANLOPNHBIE)
    {
        bool bVar1;
        byte bVar2;
        ECHAR_ATTACK_RANGE_TYPE OMFLOJFMKNO;
        TableManager pTVar3;
        string pSVar4;
        GameObject pGVar5;
        UISprite[] pUVar7;
        UILabel pUVar8;
        UISprite pUVar9;
        int uVar10;

        this._HJFDJPOFPHH_k__BackingField = EANLOPNHBIE;
        this.LPMAADBCPKP.SetActive(false);
        pTVar3 = TableManager.Instance;
        var GStack_1c0 = pTVar3.GetCharacterTable(EANLOPNHBIE.mID);
        var GStack_108 = GStack_1c0;
        pUVar8 = this.JNOCGLGJCKH;
        pSVar4 = Inlined.FUN_024e61d4(EANLOPNHBIE.mLevel);
        pUVar8.text = pSVar4;
        pUVar8 = this.FKDEIMEOOBL;
        var iStack_1c4 = EANLOPNHBIE.mEnchant_level;
        pSVar4 = UtilityClass.StrFormat("+{0}", iStack_1c4);
        pUVar8.text = pSVar4;
        pGVar5 = this.FKDEIMEOOBL.gameObject;
        UtilityClass.SetActiveSafe(pGVar5, (EANLOPNHBIE.mEnchant_level) != (0));
        var auStack_1f0 = Inlined.FUN_01a25344(EANLOPNHBIE);
        var auStack_2a0 = auStack_1f0;
        var auStack_278 = new CharRscTableStr();
        Inlined.FUN_01a25648(ref auStack_278, GStack_108, auStack_2a0);
        pUVar9 = this.CFKLGCLNNGO;
        UIUtilityClass.SetSprite(auStack_278.mPortraitSprite, pUVar9);
        pTVar3 = TableManager.Instance;
        OMFLOJFMKNO = pTVar3.GetAttackRangeType(GStack_108.mAttackRangeTableID);
        pUVar9 = this.JBEBMNLOEAA;
        pSVar4 = UIUtilityClass.GetSpriteName_Pattern_2(OMFLOJFMKNO, GameDefine.EPARTY_TYPE.USER, false);
        pUVar9.spriteName = pSVar4;
        uVar10 = 0;
        while (true)
        {
            bVar1 = GStack_108.mIsAwaken;
            if ((this.MCAHEPGLOOO.Length) <= (uVar10))
            {
                this.LKPEBGKLGMD.SetActive(true);
                if ((this._HJFDJPOFPHH_k__BackingField.mUID) == (0))
                {
                    this.LPMAADBCPKP.SetActive(true);
                }
                return;
            }
            pUVar7 = this.MCAHEPGLOOO;
            if ((pUVar7.Length) <= (uVar10))
            {
                break;
            }
            pUVar9 = pUVar7[uVar10];
            pSVar4 = UIUtilityClass.GetSpriteName_Grade((bVar1) != (false));
            pUVar9.spriteName = pSVar4;
            pUVar7 = this.MCAHEPGLOOO;
            pGVar5 = pUVar7[uVar10].gameObject;
            bVar2 = GStack_108.mGrade;
            UtilityClass.SetActiveSafe(pGVar5, (uVar10) < (bVar2));
            uVar10 = (uVar10) + (1);
        }
    }

    public void ShowSelect(bool POCNBNHDDBG)
    {
        this.KPFHEEEBINB.SetActive(POCNBNHDDBG);
        if (!(POCNBNHDDBG))
        {
            return;
        }
        this.FNFPDKFLCDC.ResetToBeginning();
        this.KKFHNFLEJAL.ResetToBeginning();
        this.FNFPDKFLCDC.PlayForward();
        this.KKFHNFLEJAL.PlayForward();
        return;
    }

    public void FxTweenPlayForward()
    {
        TweenAlpha[] pTVar2;
        TweenScale[] pTVar3;
        int uVar4;

        this.MGBIEJMJIBM.SetActive(true);
        uVar4 = 0;
        while (true)
        {
            if ((this.LGHEBKPBEIJ.Length) <= (uVar4))
            {
                break;
            }
            pTVar2 = this.LGHEBKPBEIJ;
            pTVar2[uVar4].PlayForward();
            uVar4 = (uVar4) + (1);
        }
        uVar4 = 0;
        while (true)
        {
            if ((this.ACDCCBLHCLK.Length) <= (uVar4))
            {
                return;
            }
            pTVar3 = this.ACDCCBLHCLK;
            if ((pTVar3.Length) <= (uVar4))
            {
                break;
            }
            pTVar3[uVar4].PlayForward();
            uVar4 = (uVar4) + (1);
        }
    }

    public void FxTweenInit()
    {
        TweenAlpha[] pTVar2;
        TweenScale[] pTVar3;
        int uVar4;

        this.MGBIEJMJIBM.SetActive(false);
        uVar4 = 0;
        while (true)
        {
            if ((this.LGHEBKPBEIJ.Length) <= (uVar4))
            {
                break;
            }
            pTVar2 = this.LGHEBKPBEIJ;
            pTVar2[uVar4].ResetToBeginning();
            uVar4 = (uVar4) + (1);
        }
        uVar4 = 0;
        while (true)
        {
            if ((this.ACDCCBLHCLK.Length) <= (uVar4))
            {
                return;
            }
            pTVar3 = this.ACDCCBLHCLK;
            if ((pTVar3.Length) <= (uVar4))
            {
                break;
            }
            pTVar3[uVar4].ResetToBeginning();
            uVar4 = (uVar4) + (1);
        }
    }
}