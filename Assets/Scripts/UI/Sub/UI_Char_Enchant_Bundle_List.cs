using System;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

[CanBack]
public class UI_Char_Enchant_Bundle_List : BaseSubUI
{
    private List<GameDefine.CharacterObj> FKMGCHPHCGI;
    private UI_UPGridReuse CJGNJMPKGDJ;
    private Action HGIINHOMBEM;
    private GameDefine.CharacterObj MLODHGNHGDE;

    public void Init(List<CharacterObj> IAJBENMNGCK, Action OBPFLOAHBBA, Action CPPLOAFBNCM)
    {
        Transform pTVar1;
        UI_UPGridReuse pUVar2;
        UILabel pUVar3;
        TableManager pTVar4;
        string pSVar5;

        this.FKMGCHPHCGI = IAJBENMNGCK;
        IAJBENMNGCK.Sort((CharacterObj LGMPNDOONNL, CharacterObj OAFDACCHLCL) =>
        {
            int iVar1;
            TableManager pTVar2;
            bool uVar3;
            CharacterTableStr GStack_320;
            CharacterTableStr GStack_268;

            pTVar2 = TableManager.Instance;
            GStack_268 = pTVar2.GetCharacterTable(LGMPNDOONNL.mID);
            var auStack_f8 = GStack_268;
            pTVar2 = TableManager.Instance;
            GStack_320 = pTVar2.GetCharacterTable(OAFDACCHLCL.mID);
            var auStack_1b0 = GStack_320;
            uVar3 = Inlined.FUN_01241938(auStack_f8.mGrade, auStack_1b0.mGrade);
            if (!uVar3)
            {
                iVar1 = Inlined.FUN_012418a4(auStack_f8.mGrade, auStack_1b0.mGrade);
            }
            else
            {
                iVar1 = 0;
            }
            return iVar1;
        });
        this.HGIINHOMBEM = CPPLOAFBNCM;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Tween/UI_Char_Enchant_Bundle_List_Scroll View/UI_Char_Enchant_Bundle_List_Scroll View_Grid");
        pUVar2 = pTVar1.GetComponent<UI_UPGridReuse>();
        this.CJGNJMPKGDJ = pUVar2;
        this.InitButtons(OBPFLOAHBBA);
        this.InitScrollView();
        pTVar1 = this.LOOBBJGDEEF.Find("Group_Tween/Base/Title/Label");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("guardianmanage_0273");
        pUVar3.text = pSVar5;
        pTVar1 = this.LOOBBJGDEEF.Find("Group_Tween/Group_Text/Label_Confirm");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("guardianmanage_0040");
        pUVar3.text = pSVar5;
        pTVar1 = this.LOOBBJGDEEF.Find("Group_Tween/Group_Text/Label_Confirm/Label_Num");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("guardianmanage_0042");
        pUVar3.text = pSVar5;
        return;
    }

    public override void CustomBackFunction()
    {
        UIManager this_00;

        this_00 = UIManager.Instance;
        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Enchant_Bundle_List);
        if ((this.HGIINHOMBEM) != (null))
        {
            this.HGIINHOMBEM.Invoke();
            return;
        }
        return;
    }

    public void InitButtons(Action OBPFLOAHBBA)
    {
        Transform pTVar1;
        UIButton pUVar2;
        UILabel pUVar3;
        TableManager pTVar4;
        string pSVar5;
        Callback pEVar6;
        List<EventDelegate> pLVar7;

        var onEnchant = OBPFLOAHBBA;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Tween/UI_Char_Enchant_Bundle_Button_Enchant");
        pUVar2 = pTVar1.GetComponent<UIButton>();
        pTVar1 = pUVar2.transform;
        pTVar1 = pTVar1.Find("Label_Enchant");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("common0001");
        pUVar3.text = pSVar5;
        pLVar7 = pUVar2.onClick;
        EventDelegate.Set(pLVar7, () =>
        {
            if ((onEnchant) != (null))
            {
                onEnchant.Invoke();
                return;
            }
            return;
        });
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Tween/UI_Char_Enchant_Bundle_Button_Cancel");
        pUVar2 = pTVar1.GetComponent<UIButton>();
        pTVar1 = pUVar2.transform;
        pTVar1 = pTVar1.Find("Label_Sell");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("common0008");
        pUVar3.text = pSVar5;
        pLVar7 = pUVar2.onClick;
        EventDelegate.Set(pLVar7, this.CustomBackFunction);
        return;
    }

    public void InitScrollView()
    {
        int NFCBLLCLGHM;
        UI_UPGridReuse pUVar1;

        pUVar1 = this.CJGNJMPKGDJ;
        pUVar1.InitSlots<UI_CharSlot>(this.InitSlot);
        pUVar1 = this.CJGNJMPKGDJ;
        NFCBLLCLGHM = this.FKMGCHPHCGI.Count;
        pUVar1.UpdateSlotDatas(NFCBLLCLGHM);
        return;
    }

    public void InitSlot(GameObject KPABBBGBLAP, int FGNBLEPEEJI)
    {
        CharacterObj pGVar1;
        bool bVar2;
        UI_CharSlot this_01;
        bool uVar5;
        CharacterObj GStack_2a0;
        CharacterObj GStack_120;
        
        var nIndex = FGNBLEPEEJI;
        this_01 = KPABBBGBLAP.GetComponent<UI_CharSlot>();
        pGVar1 = this.MLODHGNHGDE;
        bVar2 = false;
        uVar5 = pGVar1.Equals(new CharacterObj());
        if (!uVar5)
        {
            GStack_120 = this_01.mCharObj;
            var auStack_1e0 = GStack_120;
            uVar5 = pGVar1.Equals(auStack_1e0);
            if (uVar5)
            {
                bVar2 = this_01.GetSelected();
                bVar2 = !bVar2;
            }
        }
        this_01.SetRemoveBtnSelecting(bVar2);
        GStack_120 = this.FKMGCHPHCGI[nIndex];
        GStack_2a0 = GStack_120;
        this_01.SetData_1(GStack_2a0, this.ClickChar, this.ShowPlayerInfo, () =>
        {
            int iVar1;
            List<CharacterObj> pLVar3;
            UI_UPGridReuse this_00;
            CharacterObj GStack_1c0;
            CharacterObj GStack_100;

            pLVar3 = this.FKMGCHPHCGI;
            GStack_1c0 = this.FKMGCHPHCGI[nIndex];
            GStack_100 = GStack_1c0;
            pLVar3.Remove(GStack_100);
            this_00 = this.CJGNJMPKGDJ;
            iVar1 = this.FKMGCHPHCGI.Count;
            this_00.UpdateSlotDatas(iVar1);
            pLVar3 = this.FKMGCHPHCGI;
            iVar1 = pLVar3.Count;
            if ((iVar1) == (0))
            {
                this.CustomBackFunction();
            }
            return;
        });
        return;
    }

    public void ClickChar(CharacterObj EANLOPNHBIE)
    {
        int NFCBLLCLGHM;
        bool uVar3;
        UI_UPGridReuse this_00;

        uVar3 = EANLOPNHBIE.Equals(new CharacterObj());
        if (!uVar3)
        {
            this.MLODHGNHGDE = EANLOPNHBIE;
        }
        else
        {
            this.MLODHGNHGDE = new();
        }
        this_00 = this.CJGNJMPKGDJ;
        NFCBLLCLGHM = this.FKMGCHPHCGI.Count;
        this_00.UpdateSlotDatas(NFCBLLCLGHM);
        return;
    }

    public void ShowPlayerInfo(CharacterObj EANLOPNHBIE)
    {
        bool bVar2;
        UIManager this_00;
        UI_Popup_PlayerInfo_Detail this_01;
        UserInfo pUVar3;
        List<EquipmentObj> JKPIFMEIOFG;
        CharEquipmentObj GStack_220;
        CharacterObj GStack_1f8;
        CharEquipmentObj GStack_138;

        bVar2 = this.CJGNJMPKGDJ.IsDragging();
        if (!(bVar2))
        {
            this_00 = UIManager.Instance;
            this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Popup_PlayerInfo_Detail) as UI_Popup_PlayerInfo_Detail;
            var auStack_110 = EANLOPNHBIE;
            pUVar3 = UserInfo.Instance;
            JKPIFMEIOFG = pUVar3.GetInstalledEquips(EANLOPNHBIE.mUID);
            pUVar3 = UserInfo.Instance;
            GStack_138 = pUVar3.GetCharEquipObj(EANLOPNHBIE.mUID);
            GStack_1f8 = auStack_110;
            GStack_220 = GStack_138;
            this_01.Init(GStack_1f8, JKPIFMEIOFG, GStack_220);
            this.CJGNJMPKGDJ.StopDrag();
        }
        return;
    }
}