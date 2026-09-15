using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

[CanBack]
public class UI_Collection_Effect_Popup_Cha : UI_Collection_Effect_Popup
{
    private GameObject BHNLHOFPMDF;

    public override void Awake()
    {
        Transform pTVar1;
        UIButton this_00;
        GameObject this_02;
        UILabel this_03;
        TableManager this_04;
        string LNENGBAHBKI;
        List<EventDelegate> GKMEFHBPPKM;

        base.Awake();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Widget/Base/UI_Collection_Effect_Popup_Cha_Btn/Background");
        this_00 = pTVar1.GetComponent<UIButton>();
        GKMEFHBPPKM = this_00.onClick;
        EventDelegate.Set(GKMEFHBPPKM, this.StatChangeClick);
        this.DHFBPKLNJEI = ePOPUP_TYPE.CHAR;
        pTVar1 = this_00.transform;
        pTVar1 = pTVar1.parent;
        pTVar1 = pTVar1.Find("Dimmed");
        this_02 = pTVar1.gameObject;
        this.BHNLHOFPMDF = this_02;
        this_02.SetActive(false);
        pTVar1 = this_00.transform;
        pTVar1 = pTVar1.parent;
        pTVar1 = pTVar1.Find("Label_StateInfo");
        this_03 = pTVar1.GetComponent<UILabel>();
        this_04 = TableManager.Instance;
        LNENGBAHBKI = this_04.GetDescription("collection_set_13_enter");
        this_03.text = LNENGBAHBKI;
        return;
    }

    public override void CollectionEffectSetting(CharacterObj EANLOPNHBIE)
    {
        int iVar1;
        GameObject this_00;
        CharacterObj GStack_f0;

        GStack_f0 = EANLOPNHBIE;
        base.CollectionEffectSetting(GStack_f0);
        this_00 = this.BHNLHOFPMDF;
        iVar1 = EANLOPNHBIE.mDirectionList.Count;
        this_00.SetActive((iVar1) < (2));
        return;
    }

    public override void ClickX()
    {
        UIManager this_00;

        this_00 = UIManager.Instance;
        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Collection_Effect_Popup_Cha);
        return;
    }

    public void StatChangeClick()
    {
        UIManager this_00;
        UI_Collection_Effect_State_Popup this_01;
        CharacterObj GStack_1b0;

        this_00 = UIManager.Instance;
        this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Collection_Effect_State_Popup) as UI_Collection_Effect_State_Popup;
        var auStack_f0 = this.FHKHNNOKAMK;
        GStack_1b0 = auStack_f0;
        this_01.SetCharObj(GStack_1b0);
        return;
    }
}