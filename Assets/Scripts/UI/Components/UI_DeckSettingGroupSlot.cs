using System;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

public class UI_DeckSettingGroupSlot : MonoBehaviour
{
    private List<GameObject> LIGOCBLIGIE;
    private readonly int FOILPNAKBKJ;
    private readonly int BMMIBMLHCDP;
    private List<UI_DeckSettingCharSlot> IKEDDEMKEPJ;
    private int LAKCHBIFDOA;
    private Action<int> NJIBPCKHADC;
    private Action<int> AEJBNFNJFJA;
    private Action<int> KJGCOAMLHKG;
    private Action<int> AECGHNODHCA;

    public enum TYPE
    {
        ADD = 0,
        DECK = 1
    }

    public UI_DeckSettingGroupSlot()
    {
        UI_Ready_Deck_List.eLINE UVar2;
        UIManager this_00;
        UI_Ready_Deck_List this_01;

        this.FOILPNAKBKJ = 5;
        this_00 = UIManager.Instance;
        this_01 = this_00.GetSubUI(UIManager.eSUB_UI.UI_Ready_Deck_List) as UI_Ready_Deck_List;
        UVar2 = this_01.mLine;
        this.BMMIBMLHCDP = (int)UVar2;
        return;
    }

    public void Awake()
    {
        int iVar1;
        int iVar2;
        Transform pTVar3;
        UIButton pUVar4;
        Transform pTVar6;
        UILabel this_00;
        TableManager this_01;
        string pSVar7;
        List<GameObject> pLVar8;
        GameObject pDVar9;
        GameObject pGVar10;
        GameObject original;
        List<UI_DeckSettingCharSlot> pLVar11;
        GameObject this_02;
        Transform this_03;
        List<EventDelegate> pLVar12;
        int iVar13;
        int iVar14;
        Vector3 VVar15;
        int iStack_78;
        int iStack_74;

        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Group_Add");
        pUVar4 = pTVar3.GetComponent<UIButton>();
        pLVar12 = pUVar4.onClick;
        EventDelegate.Set(pLVar12, this.GroupAddClick);
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Group_Deck01");
        pTVar6 = pTVar3.Find("UI_Guild_Battle_God_Deck_Setting_Popup_Btn_Load");
        pUVar4 = pTVar6.GetComponent<UIButton>();
        pLVar12 = pUVar4.onClick;
        EventDelegate.Set(pLVar12, this.GroupLoadClick);
        pTVar6 = pUVar4.transform;
        pTVar6 = pTVar6.Find("Background/Label");
        this_00 = pTVar6.GetComponent<UILabel>();
        this_01 = TableManager.Instance;
        pSVar7 = this_01.GetDescription("battleready0061");
        this_00.text = pSVar7;
        pTVar6 = pTVar3.Find("UI_Guild_Battle_God_Deck_Setting_Popup_Btn_Setting");
        pUVar4 = pTVar6.GetComponent<UIButton>();
        pLVar12 = pUVar4.onClick;
        EventDelegate.Set(pLVar12, this.GroupSettingClick);
        pTVar6 = pTVar3.Find("UI_Guild_Battle_God_Deck_Setting_Popup_Btn_Delete");
        pUVar4 = pTVar6.GetComponent<UIButton>();
        pLVar12 = pUVar4.onClick;
        EventDelegate.Set(pLVar12, this.GroupDeleteClick);
        pLVar8 = new();
        this.LIGOCBLIGIE = pLVar8;
        pTVar6 = this.transform;
        pTVar6 = pTVar6.Find("Group_Add");
        pDVar9 = pTVar6.gameObject;
        pLVar8.Add(pDVar9);
        pLVar8 = this.LIGOCBLIGIE;
        pTVar6 = this.transform;
        pTVar6 = pTVar6.Find("Group_Deck01");
        pDVar9 = pTVar6.gameObject;
        pLVar8.Add(pDVar9);
        pDVar9 = this.LIGOCBLIGIE[0];
        pGVar10 = pDVar9.gameObject;
        pGVar10.SetActive(false);
        pTVar3 = pTVar3.Find("Slot");
        original = pTVar3.gameObject;
        pLVar11 = new();
        this.IKEDDEMKEPJ = pLVar11;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Group_Deck01/Grid");
        iVar14 = this.BMMIBMLHCDP;
        if ((0) < (iVar14))
        {
            iVar1 = this.FOILPNAKBKJ;
            iVar13 = 0;
            do
            {
                if ((0) < (iVar1))
                {
                    iVar14 = 0;
                    do
                    {
                        this_02 = GameObject.Instantiate<GameObject>(original);
                        pTVar6 = this_02.transform;
                        pTVar6.parent = pTVar3;
                        iVar1 = this_02.layer;
                        pGVar10 = this.gameObject;
                        iVar2 = pGVar10.layer;
                        if ((iVar1) != (iVar2))
                        {
                            pGVar10 = this.gameObject;
                            iVar1 = pGVar10.layer;
                            this_02.layer = iVar1;
                            pTVar6 = this_02.transform;
                            pGVar10 = this.gameObject;
                            iVar1 = pGVar10.layer;
                            NGUITools.SetChildLayer(pTVar6, iVar1);
                        }
                        pTVar6 = this_02.transform;
                        this_03 = original.transform;
                        VVar15 = this_03.localScale;
                        pTVar6.localScale = VVar15;
                        pTVar6 = this_02.transform;
                        VVar15 = Vector3.zero;
                        pTVar6.localPosition = VVar15;
                        pSVar7 = this_02.name;
                        iStack_74 = iVar13;
                        iStack_78 = iVar14;
                        pSVar7 = string.Format("{0}: {1}x{2}", pSVar7, iStack_74, iStack_78);
                        this_02.name = pSVar7;
                        pLVar11 = this.IKEDDEMKEPJ;
                        var pDVar9_00 = this_02.AddComponent<UI_DeckSettingCharSlot>();
                        pLVar11.Add(pDVar9_00);
                        iVar1 = this.FOILPNAKBKJ;
                        iVar14 = (iVar14) + (1);
                    } while ((iVar14) < (iVar1));
                    iVar14 = this.BMMIBMLHCDP;
                }
                iVar13 = (iVar13) + (1);
            } while ((iVar13) < (iVar14));
        }
        original.SetActive(false);
        return;
    }

    public void GroupAddClick()
    {
        if ((this.KJGCOAMLHKG) != (null))
        {
            this.KJGCOAMLHKG.Invoke(this.LAKCHBIFDOA);
            return;
        }
        return;
    }

    public void GroupDeleteClick()
    {
        if ((this.AECGHNODHCA) != (null))
        {
            this.AECGHNODHCA.Invoke(this.LAKCHBIFDOA);
            return;
        }
        return;
    }

    public void SetDeck(bool KNHNIAOPELG, int FGNBLEPEEJI, List<BattleDeckObj> HFINEAOMDHN, UI_Ready_Deck_List.eDECK_TYPE KGHHIFABKDJ, Action<int> BGKICAKAHEA, Action<int> LKEBGICNPOI, Action<int> FDHGHBMJKPJ, Action<int> NEDAPEBBOMO)
    {
        int iVar1;
        float fVar2;
        int iVar3;
        UI_DeckSettingCharSlot pUVar4;
        GameObject pDVar5;
        int index;
        int index_00;
        BattleDeckObj GStack_c0;
        BattleDeckObj GStack_a0;
        BattleDeckObj GStack_88;

        this.LAKCHBIFDOA = FGNBLEPEEJI;
        if (!(KNHNIAOPELG))
        {
            index = 0;
            while (true)
            {
                iVar3 = this.IKEDDEMKEPJ.Count;
                if ((iVar3) <= (index))
                {
                    break;
                }
                pUVar4 = this.IKEDDEMKEPJ[index];
                pUVar4.Empty();
                index = (index) + (1);
            }
            index_00 = 0;
            while (true)
            {
                iVar3 = HFINEAOMDHN.Count;
                if ((iVar3) <= (index_00))
                {
                    break;
                }
                GStack_88 = HFINEAOMDHN[index_00];
                fVar2 = GStack_88.mLocation.y;
                iVar1 = this.FOILPNAKBKJ;
                GStack_a0 = HFINEAOMDHN[index_00];
                iVar1 = (int)((GStack_a0.mLocation.x) + ((iVar1) * (fVar2)));
                iVar3 = this.IKEDDEMKEPJ.Count;
                if ((iVar1) < (iVar3))
                {
                    pUVar4 = this.IKEDDEMKEPJ[iVar1];
                    GStack_88 = HFINEAOMDHN[index_00];
                    GStack_c0 = GStack_88;
                    pUVar4.SetDate(GStack_c0, KGHHIFABKDJ);
                }
                index_00 = (index_00) + (1);
            }
        }
        this.NJIBPCKHADC = LKEBGICNPOI;
        this.AEJBNFNJFJA = FDHGHBMJKPJ;
        this.KJGCOAMLHKG = BGKICAKAHEA;
        this.AECGHNODHCA = NEDAPEBBOMO;
        pDVar5 = this.LIGOCBLIGIE[0];
        pDVar5.SetActive(KNHNIAOPELG);
        pDVar5 = this.LIGOCBLIGIE[1];
        pDVar5.SetActive(!KNHNIAOPELG);
        return;
    }

    public void GroupSettingClick()
    {
        if ((this.AEJBNFNJFJA) != (null))
        {
            this.AEJBNFNJFJA.Invoke(this.LAKCHBIFDOA);
            return;
        }
        return;
    }

    public void GroupLoadClick()
    {
        if ((this.NJIBPCKHADC) != (null))
        {
            this.NJIBPCKHADC.Invoke(this.LAKCHBIFDOA);
            return;
        }
        return;
    }
}