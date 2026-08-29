using System;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;

[CanBack]
public class UI_Dimension_Shift_List : BaseSubUI
{
    private UI_UPGridReuse OKANNJAGFLH;
    private GameDefine.CharacterObj[] LENJKMBMMPE;
    private UI_Dimension_Shift_Char_MatSlot[] BKMNMLCLMEJ;
    private Action LDNHBHEAMBK;
    private List<int> PPBEMNBMOFL;
    private List<int> ABLHAMMLLEK;
    private List<int> BFCFBIAOKGD;
    private int NPJEKHLONFO;
    private List<int> HNODMPODDGF;
    private List<int> OBKDEKOPIKK;
    private List<int> OJFBEEJLKKL;
    public UILabel mLbEmptyMessage;
    private int MCBKHCHMEHF;

    public bool Show()
    {
        bool bVar1;
        GameObject pGVar2;
        pGVar2 = this.gameObject;
        bVar1 = pGVar2.activeSelf;
        if (bVar1)
        {
            bVar1 = true;
        }
        else
        {
            pGVar2 = this.gameObject;
            UtilityClass.SetActiveSafe(pGVar2, true);
            bVar1 = false;
        }
        return bVar1;
    }


    public void Init(UI_Dimension_Shift_Char_MatSlot[] DMIDJLJMOJJ, Action JGJDDGFFKHN)
    {
        Transform pTVar1;
        UILabel pUVar2;
        TableManager this_00;
        string LNENGBAHBKI;
        UI_UPGridReuse pUVar3;
        GameObject pGVar4;
        UI_CommonSort_Character this_02;
        List<EventDelegate> GKMEFHBPPKM;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("List/Info_UserCharList/Scroll View/Grid/Slot/Skill");
        UIUtilityClass.SetTextImageSprite_1(pTVar1);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("List/Info_UserCharList/Scroll View/Grid/Slot/New");
        UIUtilityClass.SetTextImageSprite_1(pTVar1);
        this.BKMNMLCLMEJ = DMIDJLJMOJJ;
        this.LDNHBHEAMBK = JGJDDGFFKHN;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("List/Info_UserCharList/Label_title");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this_00 = TableManager.Instance;
        LNENGBAHBKI = this_00.GetDescription("guardianmanage_0090");
        pUVar2.text = LNENGBAHBKI;
        pTVar1 = this.LOOBBJGDEEF.Find("List/Info_UserCharList/Scroll View/Grid");
        pUVar3 = pTVar1.GetComponent<UI_UPGridReuse>();
        this.OKANNJAGFLH = pUVar3;
        pUVar3.InitSlots<UI_CharSlot>(this.InitSlot);
        pTVar1 = this.LOOBBJGDEEF.Find("List/Info_UserCharList/Button_Sort");
        pGVar4 = pTVar1.gameObject;
        pGVar4.SetActive(false);
        pTVar1 = this.LOOBBJGDEEF.Find("List/Info_UserCharList/Button_Sort");
        pGVar4 = pTVar1.gameObject;
        this_02 = pGVar4.AddComponent<UI_CommonSort_Character>();
        this_02.Init(this.RefreshChars, GameDefine.ECHARACTER_MATERIAL_TYPE.MATERIAL, string.Empty);
        pGVar4 = this_02.gameObject;
        pGVar4.SetActive(true);
        pTVar1 = this.LOOBBJGDEEF.Find("List/Btn_x");
        var pUVar3_1 = pTVar1.GetComponent<UIButton>();
        GKMEFHBPPKM = pUVar3_1.onClick;
        EventDelegate.Set(GKMEFHBPPKM, this.Close);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("List/Info_UserCharList/Label_EmptyMessage");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.mLbEmptyMessage = pUVar2;
        pGVar4 = pUVar2.gameObject;
        pGVar4.SetActive(false);
        return;
    }


    public override void CustomBackFunction()
    {
        bool bVar1;
        UIManager this_00;
        BaseSubUI x;

        this_00 = UIManager.Instance;
        x = this_00.GetSubUI(UIManager.eSUB_UI.UI_Block);
        bVar1 = x == null;
        if (bVar1)
        {
            this.Hide();
            return;
        }
        return;
    }

    private void Hide()
    {
        throw new NotImplementedException();
    }

    private void Close()
    {
        throw new NotImplementedException();
    }

    private void RefreshChars(GameDefine.ESORT_ORDER LGEMNOIOBAB, GameDefine.ESORT_DIRECTION NJCBOPDJKFA)
    {
        throw new NotImplementedException();
    }

    private void InitSlot(GameObject KPABBBGBLAP, int FGNBLEPEEJI)
    {
        throw new NotImplementedException();
    }
}