using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

[CanBack]
public class UI_Limitedgoods_Direction_Popup : BaseSubUI
{
    private UIToggle[] GGLGKCCLCPF;
    private UILabel INLJKIKPIAH;
    private Transform JMEODLGHBMN;

    public UI_Limitedgoods_Direction_Popup()
    {
        UIToggle[] pUVar1;

        pUVar1 = new UIToggle[5];
        this.GGLGKCCLCPF = pUVar1;
        return;
    }

    public void Set(Transform DMPCKJLPPBC, ECHAR_ATTACK_RANGE_TYPE OGDMNBKFDAK)
    {
        Transform pTVar1;
        Transform pTVar2;
        UILabel pUVar3;
        UIToggle pUVar4;
        UIButton pUVar6;
        TableManager pTVar8;
        string pSVar9;
        UIToggle[] pUVar11;
        List<EventDelegate> pLVar12;
        int uVar13;
        int iStack_64;

        this.JMEODLGHBMN = DMPCKJLPPBC;
        pTVar1 = this.transform;
        pTVar2 = pTVar1.Find("Group_Info/Label_SetName");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        this.INLJKIKPIAH = pUVar3;
        uVar13 = 0;
        while (true)
        {
            if ((this.GGLGKCCLCPF.Length) <= (uVar13))
            {
                break;
            }
            var selectedIndex = uVar13;
            pUVar11 = this.GGLGKCCLCPF;
            iStack_64 = (uVar13) + (1);
            pSVar9 = UtilityClass.StrFormat("Group_Slot/Slot{0:D2}", iStack_64);
            pTVar2 = pTVar1.Find(pSVar9);
            pUVar4 = pTVar2.GetComponent<UIToggle>();
            pUVar11[uVar13] = pUVar4;
            pUVar11 = this.GGLGKCCLCPF;
            pLVar12 = pUVar11[uVar13].onChange;
            EventDelegate.Set(pLVar12, () =>
            {
                this.SetDirection(selectedIndex);
                return;
            });
            uVar13 = (uVar13) + (1);
        }
        pTVar2 = pTVar1.Find("UI_Limitedgoods_Direction_Popup_Btn_Exit");
        pUVar6 = pTVar2.GetComponent<UIButton>();
        pLVar12 = pUVar6.onClick;
        EventDelegate.Set(pLVar12, this.ClickBack);
        pTVar2 = pTVar1.Find("UI_Limitedgoods_Direction_Popup_Btn_Select");
        pUVar6 = pTVar2.GetComponent<UIButton>();
        pLVar12 = pUVar6.onClick;
        EventDelegate.Set(pLVar12, this.ClickSelect);
        pTVar2 = pTVar1.Find("UI_Limitedgoods_Direction_Popup_Btn_Select/Label_Select");
        if ((pTVar2) != (null))
        {
            pUVar3 = pTVar2.GetComponent<UILabel>();
            pTVar8 = TableManager.Instance;
            pSVar9 = pTVar8.GetDescription("guardianmanage_0057");
            pUVar3.text = pSVar9;
            pTVar1 = pTVar1.Find("Back/Line_Top/Label_Title");
            pUVar3 = pTVar1.GetComponent<UILabel>();
            pTVar8 = TableManager.Instance;
            pSVar9 = pTVar8.GetDescription("shop0059");
            pUVar3.text = pSVar9;
            pUVar3 = this.INLJKIKPIAH;
            pTVar8 = TableManager.Instance;
            if ((pTVar8) != (null))
            {
                pSVar9 = pTVar8.GetDescription("shop0060");
                pUVar3.text = pSVar9;
                if (OGDMNBKFDAK == (0))
                {
                    pUVar3 = this.INLJKIKPIAH;
                    pTVar8 = TableManager.Instance;
                    pSVar9 = pTVar8.GetDescription("goods_22");
                    pUVar3.text = pSVar9;
                    pUVar11 = this.GGLGKCCLCPF;
                    pUVar11[0].Set(true, true);
                }
                else
                {
                    pUVar11 = this.GGLGKCCLCPF;
                    uVar13 = (int)OGDMNBKFDAK - 1;
                    pUVar11[uVar13].Set(true, false);
                    this.SetDirection(uVar13);
                }
                return;
            }
        }
    }

    public void SetDirection(int IDMNGAEOCBB)
    {
        bool bVar1;
        TableManager this_00;
        string pSVar3;
        UILabel this_01;
        UIToggle[] pUVar4;
        int iStack_34;

        if ((-(1)) < (IDMNGAEOCBB))
        {
            pUVar4 = this.GGLGKCCLCPF;
            bVar1 = pUVar4[IDMNGAEOCBB].value;
            if (bVar1)
            {
                this_01 = this.INLJKIKPIAH;
                this_00 = TableManager.Instance;
                iStack_34 = (IDMNGAEOCBB) + (0x16);
                pSVar3 = UtilityClass.StrFormat("goods_{0:D2}", iStack_34);
                pSVar3 = this_00.GetDescription(pSVar3);
                this_01.text = pSVar3;
            }
        }
        return;
    }

    public void ClickBack()
    {
        UIManager this_00;

        this_00 = UIManager.Instance;
        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Limitedgoods_Direction_Popup);
        return;
    }

    public void ClickSelect()
    {
        int uVar1;
        int uVar3;
        bool bVar4;
        string pSVar7;
        GameObject pGVar8;
        UIToggle[] pUVar10;
        Transform pTVar11;
        int uVar12;
        int uVar13;
        int iStack_68;
        int uStack_64;

        bool auVar14_0 = false;
        int auVar14_8 = 0;
        int auVar2_8 = 0;
        bool auVar2_0 = false;

        uVar1 = 0;
        uVar3 = -1;
        while (true)
        {
            uVar12 = uVar3;
            uVar13 = uVar1;
            if ((this.GGLGKCCLCPF.Length) <= (uVar13))
            {
                break;
            }
            pTVar11 = this.JMEODLGHBMN;
            uVar1 = (uVar13) + (1);
            uStack_64 = uVar1;
            pSVar7 = UtilityClass.StrFormat("Group_Book_Img/Icon_{0:D2}", uStack_64);
            pTVar11 = pTVar11.Find(pSVar7);
            pGVar8 = pTVar11.gameObject;
            pGVar8.SetActive(false);
            pUVar10 = this.GGLGKCCLCPF;
            var uVar5 = 0;
            bVar4 = pUVar10[uVar13].value;
            auVar14_0 = bVar4;
            auVar14_8 = uVar5;
            uVar3 = uVar12;
            if (bVar4)
            {
                pTVar11 = this.JMEODLGHBMN;
                uVar5 = 0;
                bVar4 = pTVar11 != null;
                auVar2_8 = uVar5;
                auVar2_0 = bVar4;
                auVar14_8 = uVar5;
                auVar14_0 = bVar4;
                uVar3 = uVar13;
                if (!(bVar4))
                {
                    uVar3 = uVar12;
                    auVar14_8 = auVar2_8;
                    auVar14_0 = auVar2_0;
                }
            }
        }
        if ((-(1)) < (uVar12))
        {
            pTVar11 = this.JMEODLGHBMN;
            iStack_68 = (uVar12) + (1);
            pSVar7 = UtilityClass.StrFormat("Group_Book_Img/Icon_{0:D2}", iStack_68);
            pTVar11 = pTVar11.Find(pSVar7);
            pGVar8 = pTVar11.gameObject;
            pGVar8.SetActive(true);
            pTVar11 = this.JMEODLGHBMN.Find("Group_Book_Img");
            pGVar8 = pTVar11.gameObject;
            pGVar8.SetActive(true);
        }
        this.ClickBack();
        return;
    }
}