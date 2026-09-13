using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

public class UI_Char_Levelup_Slot : MonoBehaviour
{
    public GameDefine.ItemTableStr MPKOBKDEJJH;
    private UILabel LJGPIBIDCMC;
    private UISprite PHLKOKIHKLC;
    private UILabel GFMDDLDONNG;
    private UILabel OEBIGLHNOPB;
    public int LKEGIGEKDKI;
    private GameObject GHODBLCDBEM;
    private GameObject PAIBCBKHKGB;
    private int FMOBNIDNENI;
    private Action MPKNOJNIPEI;
    private UI_Char_Levelup FHDCKDONHLE;
    private readonly int[] GLKIGODHIBP;
    private WaitForSeconds DPLMJBPLINL;
    private WaitForSeconds JKDBEEECGMJ;

    public enum eBUTTON
    {
        LEFT = 0,
        RIGHT = 1
    }

    public void Init(UI_Char_Levelup IDPKIDGHKBG, ItemTableStr IEKHCBHNJPG, Action PLLDBOOBLGI)
    {
        TableManager this_00;
        UserInfo this_01;
        ItemObj GVar1;
        string LNENGBAHBKI;
        UILabel pUVar2;
        UISprite this_02;
        Color LNENGBAHBKI_00;
        CommonRscStr GStack_80;

        this.FHDCKDONHLE = IDPKIDGHKBG;
        this.MPKOBKDEJJH = IEKHCBHNJPG;
        this.MPKNOJNIPEI = PLLDBOOBLGI;
        this.LJGPIBIDCMC.text = IEKHCBHNJPG.mNameStr;
        this_02 = this.PHLKOKIHKLC;
        this_00 = TableManager.Instance;
        GStack_80 = this_00.GetCommonRscInfo(IEKHCBHNJPG.mCommonRscTableId);
        this_02.spriteName = GStack_80.mRsc1_Sprite;
        this_01 = UserInfo.Instance;
        GVar1 = this_01.GetItemObj(IEKHCBHNJPG.mTableID);
        this.FMOBNIDNENI = GVar1.mCount;
        pUVar2 = this.GFMDDLDONNG;
        var method_00 = Inlined.FUN_024e6208(this.FMOBNIDNENI, "N0");
        pUVar2.text = method_00;
        this.SetBlock();
        this.LKEGIGEKDKI = 0;
        pUVar2 = this.OEBIGLHNOPB;
        LNENGBAHBKI = Inlined.FUN_024e61d4(this.LKEGIGEKDKI);
        pUVar2.text = LNENGBAHBKI;
        pUVar2 = this.OEBIGLHNOPB;
        LNENGBAHBKI_00 = Color.white;
        pUVar2.color = LNENGBAHBKI_00;
        return;
    }

    public void Awake()
    {
        Transform pTVar1;
        UILabel pUVar2;
        UISprite pUVar3;
        TableManager this_00;
        string LNENGBAHBKI;
        UIEventTrigger pUVar4;
        GameObject pGVar6;
        List<EventDelegate> pLVar7;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Label_Name");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.LJGPIBIDCMC = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Slot/Icon");
        pUVar3 = pTVar1.GetComponent<UISprite>();
        this.PHLKOKIHKLC = pUVar3;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Label_Amount");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this_00 = TableManager.Instance;
        LNENGBAHBKI = this_00.GetDescription("guardianmanage_0188");
        pUVar2.text = LNENGBAHBKI;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Label_Amount/Label_Amount 2");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.GFMDDLDONNG = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Counter/Label_Counter");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.OEBIGLHNOPB = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Counter/Btn_Left");
        pUVar4 = pTVar1.GetComponent<UIEventTrigger>();
        pLVar7 = pUVar4.onPress;
        EventDelegate.Set(pLVar7, this.PressLeft);
        pLVar7 = pUVar4.onRelease;
        EventDelegate.Set(pLVar7, this.StopAllCoroutines);
        pTVar1 = pUVar4.transform;
        pTVar1 = pTVar1.Find("Dimd");
        pGVar6 = pTVar1.gameObject;
        this.GHODBLCDBEM = pGVar6;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Counter/Btn_Right");
        pUVar4 = pTVar1.GetComponent<UIEventTrigger>();
        pLVar7 = pUVar4.onPress;
        EventDelegate.Set(pLVar7, this.PressRight);
        pLVar7 = pUVar4.onRelease;
        EventDelegate.Set(pLVar7, this.StopAllCoroutines);
        pTVar1 = pUVar4.transform;
        pTVar1 = pTVar1.Find("Dimd");
        pGVar6 = pTVar1.gameObject;
        this.PAIBCBKHKGB = pGVar6;
        return;
    }


    public UI_Char_Levelup_Slot()
    {
        int[] array;
        WaitForSeconds pWVar1;

        array = new int[9] { 1, 1, 1, 1, 1, 2, 3, 5, 10 };
        this.GLKIGODHIBP = array;
        pWVar1 = new(0.2f);
        this.DPLMJBPLINL = pWVar1;
        pWVar1 = new(1.0f);
        this.JKDBEEECGMJ = pWVar1;
        return;
    }

    public void PressLeft()
    {
        IEnumerator routine;

        routine = this.StartCounting(UI_Char_Levelup_Slot.eBUTTON.LEFT);
        this.StartCoroutine(routine);
        return;
    }

    public void PressRight()
    {
        IEnumerator routine;
        routine = this.StartCounting(UI_Char_Levelup_Slot.eBUTTON.RIGHT);
        this.StartCoroutine(routine);
        return;
    }

    public void SetBlock()
    {
        int iVar1;
        GameObject BGPFPBHEKJL;

        BGPFPBHEKJL = this.GHODBLCDBEM;
        iVar1 = this.FMOBNIDNENI;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, (iVar1) == (0));
        UtilityClass.SetActiveSafe(this.PAIBCBKHKGB, (this.FMOBNIDNENI) == (0));
        return;
    }

    public int GetAddedExp()
    {
        TableManager this_00;
        ItemLvUpMaterialTable GVar1;

        this_00 = TableManager.Instance;
        GVar1 = this_00.GetItemLvUpMaterialTable(this.MPKOBKDEJJH.mTableID);
        return (this.LKEGIGEKDKI) * (GVar1.mExp);
    }

    public int GetPrice()
    {
        TableManager this_00;
        ItemLvUpMaterialTable GVar1;

        this_00 = TableManager.Instance;
        GVar1 = this_00.GetItemLvUpMaterialTable(this.MPKOBKDEJJH.mTableID);
        return (this.LKEGIGEKDKI) * (GVar1.mPrice);
    }

    public IEnumerator StartCounting(eBUTTON eButton)
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        int iVar1;
        bool bVar2;
        int iVar3;
        TableManager this_00;
        string LNENGBAHBKI;
        eBUTTON iVar6;
        WaitForSeconds pWVar8;
        UI_Char_Levelup_Slot this_01;
        int[] pIVar10;
        Action this_02;
        UILabel this_03;
        UILabel this_04;
        int iVar11;
        float fVar12;
        Color CVar13;
        ItemLvUpMaterialTable GVar14;
        WaitForSeconds ppWVar9;

        int POALOLKECDL = 0;
        int CHBJCAFAKML = 0;
        bool JCCOCDHHFMF = false;

        while (true)
        {
            this_01 = this;
            if (DKPPOLODFOJ == 1 || DKPPOLODFOJ == 2)
            {
                DKPPOLODFOJ = -(1);
                if ((POALOLKECDL) < ((this_01.GLKIGODHIBP.Length) + (-(1))))
                {
                    POALOLKECDL = (POALOLKECDL) + (1);
                }
            }
            else
            {
                if ((DKPPOLODFOJ) != (0))
                {
                    yield break;
                }
                iVar3 = 1;
                if ((eButton) == (0))
                {
                    iVar3 = -(1);
                }
                DKPPOLODFOJ = -(1);
                CHBJCAFAKML = iVar3;
                POALOLKECDL = 0;
                JCCOCDHHFMF = true;
            }
            pIVar10 = this_01.GLKIGODHIBP;
            iVar11 = pIVar10[POALOLKECDL];
            if ((0) < (iVar11))
            {
                do
                {
                    iVar6 = eButton;
                    if ((iVar6) == eBUTTON.LEFT && this_01.LKEGIGEKDKI >= 1)
                    {
                        this_02 = this_01.MPKNOJNIPEI;
                        this_01.LKEGIGEKDKI = (CHBJCAFAKML) + (this_01.LKEGIGEKDKI);
                        this_02.Invoke();
                    }
                    else
                    {
                        if (((iVar6) == eBUTTON.RIGHT) && ((this_01.LKEGIGEKDKI) < (this_01.FMOBNIDNENI)))
                        {
                            bVar2 = this_01.FHDCKDONHLE.IsMaxLv();
                            if (!(bVar2))
                            {
                                iVar3 = this_01.LKEGIGEKDKI;
                                this_02 = this_01.MPKNOJNIPEI;
                                this_01.LKEGIGEKDKI = (CHBJCAFAKML) + (iVar3);
                                this_02.Invoke();
                                iVar11 = (iVar11) + (-(1));
                                continue;
                            }
                        }
                        if ((JCCOCDHHFMF) != (false))
                        {
                            iVar6 = eButton;
                            if ((iVar6) == eBUTTON.LEFT)
                            {
                                if ((this_01.LKEGIGEKDKI) != (0))
                                {
                                    if ((JCCOCDHHFMF) == (false))
                                    {
                                        iVar11 = (iVar11) + (-(1));
                                        continue;
                                    }
                                    iVar6 = eButton;
                                    if ((iVar6) == eBUTTON.RIGHT)
                                    {
                                        bVar2 = this_01.FHDCKDONHLE.IsMaxLv();
                                        if ((bVar2) || ((this_01.LKEGIGEKDKI) == (this_01.FMOBNIDNENI)))
                                        {
                                            this_01.LKEGIGEKDKI = 0;
                                            this_01.StopAllCoroutines();
                                            this_02 = this_01.MPKNOJNIPEI;
                                            this_02.Invoke();
                                            iVar11 = (iVar11) + (-(1));
                                            continue;
                                        }
                                    }
                                }
                                else
                                {
                                    this_00 = TableManager.Instance;
                                    GVar14 = this_00.GetItemLvUpMaterialTable(this_01.MPKOBKDEJJH.mTableID);
                                    var iVar6_1 = GVar14.mExp;
                                    var iVar5 = this_01.FHDCKDONHLE.GetNeedExp();
                                    fVar12 = Mathf.Max(iVar5, 0.0f);
                                    iVar1 = 0;
                                    if ((iVar6_1) != (0))
                                    {
                                        iVar1 = Mathf.FloorToInt((fVar12) / (iVar6_1));
                                    }
                                    fVar12 = Inlined.FUN_00c00e50(fVar12, iVar6_1);
                                    iVar3 = this_01.FMOBNIDNENI;
                                    iVar3 = Mathf.Min(iVar3, ((0.0f) < (fVar12) ? 1 : 0) + (iVar1));
                                    this_01.LKEGIGEKDKI = iVar3;
                                    this_01.StopAllCoroutines();
                                    this_02 = this_01.MPKNOJNIPEI;
                                    this_02.Invoke();
                                }
                            }
                            else
                            {
                                if ((iVar6) == eBUTTON.RIGHT)
                                {
                                    bVar2 = this_01.FHDCKDONHLE.IsMaxLv();
                                    if ((bVar2) || ((this_01.LKEGIGEKDKI) == (this_01.FMOBNIDNENI)))
                                    {
                                        this_01.LKEGIGEKDKI = 0;
                                        this_01.StopAllCoroutines();
                                        this_02 = this_01.MPKNOJNIPEI;
                                        this_02.Invoke();
                                    }
                                }
                            }
                        }
                    }
                    iVar11 = (iVar11) + (-(1));
                } while ((iVar11) != (0));
            }
            this_03 = this_01.OEBIGLHNOPB;
            LNENGBAHBKI = Inlined.FUN_024e6208(this_01.LKEGIGEKDKI, "N0");
            this_03.text = LNENGBAHBKI;
            this_04 = this_01.OEBIGLHNOPB;
            if ((this_01.FHDCKDONHLE) != (null))
            {
                CVar13 = this_01.FHDCKDONHLE.GetColor((this_01.LKEGIGEKDKI) != (0));
                if ((this_04) != (null))
                {
                    this_04.color = CVar13;
                    if ((JCCOCDHHFMF) == (false))
                    {
                        ppWVar9 = this_01.DPLMJBPLINL;
                        iVar3 = 2;
                    }
                    else
                    {
                        JCCOCDHHFMF = false;
                        ppWVar9 = this_01.JKDBEEECGMJ;
                        iVar3 = 1;
                    }
                    pWVar8 = ppWVar9;
                    DKPPOLODFOJ = iVar3;
                    HNDLHAEMIJF = pWVar8;
                    yield return HNDLHAEMIJF; continue;
                }
            }
        }
    }
}