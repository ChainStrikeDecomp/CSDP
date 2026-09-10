using System;
using static EventDelegate;
using static GameDefine;
using System.Collections.Generic;
using UnityEngine;
using static UI_Battle_RoundAni;

[CanBack]
public class UI_Mailbox_SettingPopup : BaseSubUI
{
    private UIToggle BPCEEGAEHDD;
    private UIToggle CDAILNOOCKD;
    public Action<bool, bool> ALENGOLELHN;

    public override void Awake()
    {
        SaveData_MailOption GVar1;
        Transform this_00;
        Transform pTVar2;
        UIToggle pUVar3;
        UIButton pUVar5;
        UILabel pUVar6;
        TableManager pTVar7;
        string pSVar8;

        base.Awake();
        this_00 = this.transform;
        GVar1 = Load();
        pTVar2 = this_00.Find("Box/Label_Shoes/Togle_Check");
        pUVar3 = pTVar2.GetComponent<UIToggle>();
        this.BPCEEGAEHDD = pUVar3;
        pUVar3.Set(GVar1.mPve != false, true);
        EventDelegate.Set(this.BPCEEGAEHDD.onChange, Save);
        pTVar2 = this_00.Find("Box/Label_Cha/Togle_Check");
        pUVar3 = pTVar2.GetComponent<UIToggle>();
        this.CDAILNOOCKD = pUVar3;
        pUVar3.Set(GVar1.mChar != false, true);
        EventDelegate.Set(this.CDAILNOOCKD.onChange, Save);
        pTVar2 = this_00.Find("UI_Mailbox_SettingPopup_Btn_All_Get");
        pUVar5 = pTVar2.GetComponent<UIButton>();
        EventDelegate.Set(pUVar5.onClick, ClickGet);
        pTVar2 = this_00.Find("UI_Mailbox_SettingPopup_Btn_Exit");
        pUVar5 = pTVar2.GetComponent<UIButton>();
        EventDelegate.Set(pUVar5.onClick, ClickBack);
        pTVar2 = this_00.Find("Base/Title/Label");
        pUVar6 = pTVar2.GetComponent<UILabel>();
        pTVar7 = TableManager.Instance;
        pSVar8 = pTVar7.GetDescription("letter_sys_015");
        pUVar6.text = pSVar8;
        pTVar2 = this_00.Find("Label_Info");
        pUVar6 = pTVar2.GetComponent<UILabel>();
        pTVar7 = TableManager.Instance;
        pSVar8 = pTVar7.GetDescription("letter_sys_013");
        pUVar6.text = pSVar8;
        pTVar2 = this_00.Find("Box/Label_Shoes");
        pUVar6 = pTVar2.GetComponent<UILabel>();
        pTVar7 = TableManager.Instance;
        pSVar8 = pTVar7.GetDescription("letter_sys_014");
        pUVar6.text = pSVar8;
        pTVar2 = this_00.Find("Box/Label_Cha");
        pUVar6 = pTVar2.GetComponent<UILabel>();
        pTVar7 = TableManager.Instance;
        pSVar8 = pTVar7.GetDescription("letter_sys_021");
        pUVar6.text = pSVar8;
        pTVar2 = this_00.Find("UI_Mailbox_SettingPopup_Btn_All_Get/Label");
        pUVar6 = pTVar2.GetComponent<UILabel>();
        pTVar7 = TableManager.Instance;
        pSVar8 = pTVar7.GetDescription("letter_sys_010");
        pUVar6.text = pSVar8;
        return;
    }

    public SaveData_MailOption Load()
    {
        bool bVar1;
        SaveData_MailOption GVar2;
        string value;

        value = LocalPlayerData.GetString(LocalPlayerData.Type.MAIL_OPTION);
        bVar1 = string.IsNullOrEmpty(value);
        GVar2.mPve = false;
        GVar2.mChar = false;
        if (!(bVar1))
        {
            GVar2 = JsonUtility.FromJson<SaveData_MailOption>(value);
        }
        return GVar2;
    }

    public void Save()
    {
        bool bVar1;
        bool bVar2;
        string HHHAAPFAKPI;

        this.Load();
        bVar1 = this.BPCEEGAEHDD.value;
        bVar2 = this.CDAILNOOCKD.value;
        var auStack_24 = new SaveData_MailOption() { mPve = bVar2, mChar = bVar1 };
        HHHAAPFAKPI = JsonUtility.ToJson(auStack_24);
        LocalPlayerData.SetData_2(LocalPlayerData.Type.MAIL_OPTION, HHHAAPFAKPI);
        return;
    }


    public void ClickBack()
    {
        UIManager this_00;

        this_00 = UIManager.Instance;
        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Mailbox_SettingPopup);
        return;
    }

    public void ClickGet()
    {
        bool bVar1;
        bool bVar2;

        bVar1 = this.BPCEEGAEHDD.value;
        bVar2 = this.CDAILNOOCKD.value;
        this.ALENGOLELHN.Invoke(!(bVar1), !(bVar2));
        return;
    }
}