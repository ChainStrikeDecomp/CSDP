using System;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;

[CanBack]
public class UI_InputNickName : BaseSubUI
{
    private UIInput PFBJILMMGMC;
    private GameObject OGHGCODMBDN;
    private Action DMGELPNKLBD;
    private bool LJOJKBMLKHC;

    public void Init(Action EELLCGMECNG)
    {
        Color LNENGBAHBKI;
        Transform pTVar1;
        Transform pTVar2;
        UIInput pUVar3;
        GameObject pGVar4;
        UIButton this_00;
        UILabel pUVar5;
        TableManager pTVar6;
        string pSVar7;
        Color CStack_60;

        pTVar1 = this.transform;
        this.LJOJKBMLKHC = false;
        this.DMGELPNKLBD = EELLCGMECNG;
        pTVar2 = pTVar1.Find("Background/Input");
        pUVar3 = pTVar2.GetComponent<UIInput>();
        this.PFBJILMMGMC = pUVar3;
        pTVar2 = pTVar1.Find("Background/Normal_Group");
        pGVar4 = pTVar2.gameObject;
        UtilityClass.SetActiveSafe(pGVar4, true);
        pTVar2 = pTVar1.Find("Background/Change_Group");
        pGVar4 = pTVar2.gameObject;
        UtilityClass.SetActiveSafe(pGVar4, false);
        pTVar2 = pTVar1.Find("Background/Normal_Group/Button_Ok/Block");
        pGVar4 = pTVar2.gameObject;
        this.OGHGCODMBDN = pGVar4;
        pTVar2 = pTVar1.Find("Background/Normal_Group/Button_Ok");
        this_00 = pTVar2.GetComponent<UIButton>();
        EventDelegate.Set(this_00.onClick, () => ClickOk(true));
        pTVar2 = this_00.transform;
        pTVar2 = pTVar2.Find("Label_No");
        pUVar5 = pTVar2.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar7 = pTVar6.GetDescription("common0001");
        pUVar5.text = pSVar7;
        pUVar3 = this.PFBJILMMGMC;
        pTVar6 = TableManager.Instance;
        pSVar7 = pTVar6.GetDescription("common_msg0033");
        pUVar3.defaultText = pSVar7;
        pUVar3 = this.PFBJILMMGMC;
        CStack_60 = new(0.58f, 0.58f, 0.58f);
        LNENGBAHBKI = CStack_60;
        pUVar3.defaultColor = LNENGBAHBKI;
        pTVar2 = pTVar1.Find("Background/Label_Contents");
        pUVar5 = pTVar2.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar7 = pTVar6.GetDescription("common_msg0032");
        pUVar5.text = pSVar7;
        pTVar2 = pTVar1.Find("Background/Change_Group/Button_Change/Label_No");
        pUVar5 = pTVar2.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar7 = pTVar6.GetDescription("common0001");
        pUVar5.text = pSVar7;
        pTVar2 = pTVar1.Find("Background/Change_Group/Button_No/Label_Yes");
        pUVar5 = pTVar2.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar7 = pTVar6.GetDescription("common0008");
        pUVar5.text = pSVar7;
        pTVar1 = pTVar1.Find("Background/Label_Title");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar7 = pTVar6.GetDescription("common0064");
        pUVar5.text = pSVar7;
        return;
    }

    public void ClickOk(bool DDMNFCJNICE)
    {
        bool bVar1;
        int iVar2;
        string pSVar3;
        TableManager pTVar4;
        CommonMessageBox this_00;
        NetworkManager this_01;
        HttpData_SetUserNickName this_02;
        string ppSVar5;

        pSVar3 = this.PFBJILMMGMC.value;
        pTVar4 = TableManager.Instance;
        bVar1 = pTVar4.IsProhibitWordName(pSVar3);
        if (!(bVar1))
        {
            bVar1 = pSVar3.Contains(" ");
            if (!(bVar1))
            {
                bVar1 = UtilityClass.CheckSpecialString(pSVar3);
                if (!(bVar1))
                {
                    iVar2 = UtilityClass.getByteCount(pSVar3);
                    if ((iVar2) < (4))
                    {
                        this_00 = CommonMessageBox.Instance;
                        pTVar4 = TableManager.Instance;
                        ppSVar5 = "common_msg0030";
                    }
                    else
                    {
                        iVar2 = UtilityClass.getByteCount(pSVar3);
                        if ((iVar2) < (0xf))
                        {
                            this_01 = NetworkManager.Instance;
                            this_02 = new(pSVar3, DDMNFCJNICE);
                            this_01.SendPacket<HttpData_SetUserNickName>(this_02, (IHDIMAPMCNH) =>
                            {
                                UserInfo pUVar1;
                                UIManager this_00;

                                pUVar1 = UserInfo.Instance;
                                pUVar1.SetShopObjList(IHDIMAPMCNH);
                                pUVar1 = UserInfo.Instance;
                                pUVar1.SetUserNickName(IHDIMAPMCNH);
                                this_00 = UIManager.Instance;
                                this_00.DeleteSubUI(UIManager.eSUB_UI.UI_InputNickName);
                                if ((this.DMGELPNKLBD) != (null))
                                {
                                    this.DMGELPNKLBD.Invoke();
                                    return;
                                }
                                return;
                            }, true);
                            return;
                        }
                        this_00 = CommonMessageBox.Instance;
                        pTVar4 = TableManager.Instance;
                        ppSVar5 = "common_msg0031";
                    }
                    pSVar3 = pTVar4.GetDescription(ppSVar5);
                    this_00.ShowOk(pSVar3, string.Empty, string.Empty, null);
                    return;
                }
            }
        }
        this_00 = CommonMessageBox.Instance;
        pTVar4 = TableManager.Instance;
        ppSVar5 = "guild_create_14";
        pSVar3 = pTVar4.GetDescription(ppSVar5);
        this_00.ShowOk(pSVar3, string.Empty, string.Empty, null);
        return;
    }

    public override void CustomBackFunction()
    {
        UIManager this_00;

        if ((this.LJOJKBMLKHC) == (false))
        {
            return;
        }
        this_00 = UIManager.Instance;
        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_InputNickName);
        return;
    }

    public void Update()
    {
        bool bVar1;
        string this_00;
        GameObject BGPFPBHEKJL;
        UILabel this_01;

        this_01 = this.PFBJILMMGMC.label;
        this_00 = this_01.text;
        BGPFPBHEKJL = this.OGHGCODMBDN;
        bVar1 = IsCorrect(this_00);
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, !bVar1);
        return;
    }

    public bool IsCorrect(string BGJPPJGAGKJ)
    {
        char uVar1;
        int iVar2;
        int index;

        iVar2 = BGJPPJGAGKJ.Length;
        if ((iVar2) != (0))
        {
            index = 0;
            do
            {
                iVar2 = BGJPPJGAGKJ.Length;
                if ((iVar2) <= (index))
                {
                    return true;
                }
                uVar1 = BGJPPJGAGKJ[index];
                index = (index) + (1);
            } while ((uVar1) != (0x20));
            return false;
        }
        return BGJPPJGAGKJ.Length > 0;
    }

}