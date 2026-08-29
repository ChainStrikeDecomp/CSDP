using System;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;

public class UI_Dimension_Shift_Char_MatSlot : MonoBehaviour
{
    private GameDefine.CharacterObj _HJFDJPOFPHH_k__BackingField;
    private UISprite CFKLGCLNNGO;
    private UISprite JBEBMNLOEAA;
    private UILabel JNOCGLGJCKH;
    private UILabel FKDEIMEOOBL;
    private UISprite[] MCAHEPGLOOO;
    public Action<int> PACMHOMAIBI;
    private GameObject KPFHEEEBINB;
    private GameObject LKPEBGKLGMD;
    public int NGCIOJIIDHO;
    private TweenAlpha FNFPDKFLCDC;
    private TweenScale KKFHNFLEJAL;
    private GameObject PLCNAONNIBB;
    private GameObject ENCJHDBHJJF;
    private GameObject CFFLBPDLIMN;
    private UISprite[] CCOEDDJEEHP;
    private UISprite GHDDHPHHEDN;
    private UISprite[] DCPOFEHCKGN;
    private UILabel KMCJJBJBMKH;
    private UI_Dimension_Shift.eTAB GNMPAPDPLCM;
    private int BNGBMHIJGOH;

    public void Init(Action<int> PFCKOPNIJJE, int GHJGDCNMEFO)
    {
        this.PACMHOMAIBI = PFCKOPNIJJE;
        this.NGCIOJIIDHO = GHJGDCNMEFO;
        return;
    }

    private void ClickThis()
    {
        throw new NotImplementedException();
    }

    public void Awake()
    {
        bool bVar1;
        Transform pTVar2;
        UISprite pUVar3;
        UILabel pUVar4;
        UISprite[] pUVar5;
        GameObject pGVar6;
        UIButton pUVar7;
        TweenAlpha pTVar9;
        TweenScale pTVar10;
        string pSVar12;
        List<EventDelegate> pLVar15;
        uint uVar16;
        uint uStack_6c;
        uint uStack_68;
        uint uStack_64;

        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Slot/UI_PortraitInfo/Portrait");
        pUVar3 = pTVar2.GetComponent<UISprite>();
        this.CFKLGCLNNGO = pUVar3;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Slot/UI_PortraitInfo/Moverange");
        pUVar3 = pTVar2.GetComponent<UISprite>();
        this.JBEBMNLOEAA = pUVar3;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Slot/UI_PortraitInfo/Level");
        pUVar4 = pTVar2.GetComponent<UILabel>();
        this.JNOCGLGJCKH = pUVar4;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Slot/UI_PortraitInfo/Inchant");
        pUVar4 = pTVar2.GetComponent<UILabel>();
        this.FKDEIMEOOBL = pUVar4;
        pUVar5 = new UISprite[6];
        this.MCAHEPGLOOO = pUVar5;
        uVar16 = 0;
        while (true)
        {
            if ((pUVar5.Length) <= (uVar16))
            {
                break;
            }
            pUVar5 = this.MCAHEPGLOOO;
            pTVar2 = this.transform;
            uStack_64 = uVar16;
            pSVar12 = UtilityClass.StrFormat("Slot/UI_PortraitInfo/GradeGroup/Grade{0}", uStack_64);
            pTVar2 = pTVar2.Find(pSVar12);
            pUVar3 = pTVar2.GetComponent<UISprite>();
            pUVar5[uVar16] = pUVar3;
            pUVar5 = this.MCAHEPGLOOO;
            uVar16 = (uVar16) + (1);
        }
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Slot");
        pGVar6 = pTVar2.gameObject;
        this.LKPEBGKLGMD = pGVar6;
        pUVar7 = this.GetComponent<UIButton>();
        pLVar15 = pUVar7.onClick;
        EventDelegate.Set(pLVar15, this.ClickThis);
        pTVar2 = this.transform;
        if ((pTVar2) != (null))
        {
            pTVar2 = pTVar2.Find("Select");
            pGVar6 = pTVar2.gameObject;
            this.KPFHEEEBINB = pGVar6;
            pGVar6.SetActive(false);
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Select");
            pTVar9 = pTVar2.GetComponent<TweenAlpha>();
            this.FNFPDKFLCDC = pTVar9;
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Select");
            pTVar10 = pTVar2.GetComponent<TweenScale>();
            this.KKFHNFLEJAL = pTVar10;
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Slot");
            if ((pTVar2) != (null))
            {
                var pUVar7_1 = pTVar2.GetComponent<UIEventTrigger>();
                pLVar15 = pUVar7_1.onClick;
                EventDelegate.Set(pLVar15, this.ClickThis);
                pTVar2 = this.transform;
                pTVar2 = pTVar2.Find("Background/Group_Random");
                pGVar6 = pTVar2.gameObject;
                this.PLCNAONNIBB = pGVar6;
                pTVar2 = this.transform;
                if ((pTVar2) != (null))
                {
                    pTVar2 = pTVar2.Find("Background/Group_Portrait");
                    pGVar6 = pTVar2.gameObject;
                    this.ENCJHDBHJJF = pGVar6;
                    pTVar2 = this.transform;
                    pTVar2 = pTVar2.Find("Frame_Legends");
                    pGVar6 = pTVar2.gameObject;
                    this.CFFLBPDLIMN = pGVar6;
                    pUVar5 = new UISprite[6];
                    this.CCOEDDJEEHP = pUVar5;
                    uVar16 = 0;
                    while (true)
                    {
                        if ((pUVar5.Length) <= (uVar16))
                        {
                            pTVar2 = this.ENCJHDBHJJF.transform;
                            pTVar2 = pTVar2.Find("Portrait");
                            pUVar3 = pTVar2.GetComponent<UISprite>();
                            this.GHDDHPHHEDN = pUVar3;
                            pUVar5 = new UISprite[6];
                            uVar16 = 0;
                            this.DCPOFEHCKGN = pUVar5;
                            while (true)
                            {
                                if ((pUVar5.Length) <= (uVar16))
                                {
                                    pTVar2 = this.transform;
                                    pTVar2 = pTVar2.Find("Background/Level");
                                    bVar1 = pTVar2 != null;
                                    if (bVar1)
                                    {
                                        pUVar4 = pTVar2.GetComponent<UILabel>();
                                        this.KMCJJBJBMKH = pUVar4;
                                    }
                                    return;
                                }
                                pUVar5 = this.DCPOFEHCKGN;
                                pTVar2 = this.ENCJHDBHJJF.transform;
                                uStack_6c = uVar16;
                                pSVar12 = UtilityClass.StrFormat("GradeGroup/Grade{0}", uStack_6c);
                                if ((pTVar2) == (null))
                                {
                                    break;
                                }
                                pTVar2 = pTVar2.Find(pSVar12);
                                pUVar3 = pTVar2.GetComponent<UISprite>();
                                pUVar5[uVar16] = pUVar3;
                                pUVar5 = this.DCPOFEHCKGN;
                                uVar16 = (uVar16) + (1);
                            }
                        }
                        pUVar5 = this.CCOEDDJEEHP;
                        pTVar2 = this.PLCNAONNIBB.transform;
                        uStack_68 = uVar16;
                        pSVar12 = UtilityClass.StrFormat("GradeGroup/Grade{0}", uStack_68);
                        if ((pTVar2) == (null))
                        {
                            break;
                        }
                        pTVar2 = pTVar2.Find(pSVar12);
                        pUVar3 = pTVar2.GetComponent<UISprite>();
                        pUVar5[uVar16] = pUVar3;
                        pUVar5 = this.CCOEDDJEEHP;
                        uVar16 = (uVar16) + (1);
                    }
                }
            }
        }
    }

    internal void Clear()
    {
        throw new NotImplementedException();
    }

    internal void ShowSelect(bool v)
    {
        throw new NotImplementedException();
    }
}