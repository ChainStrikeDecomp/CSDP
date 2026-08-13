using System.Collections.Generic;
using UnityEngine;
using static GameDefine;

[CanBack]
public class UI_Refinery_Dismantle_Result : BaseSubUI
{
	public UI_UPGridReuse OKANNJAGFLH;
    public List<GameDefine.ItemObj> EFLDEKKBELL;
	private List<GameDefine.ItemObj> JFOBGJGNLGN;

    public class Slot : MonoBehaviour
    {
        public void SetData(ItemObj DNENKMGMPHI, ItemObj NPONLOJEAAG)
        {
            TableManager pTVar1;
            Transform pTVar2;
            UISprite this_00;
            UIAtlas LNENGBAHBKI;
            UILabel pUVar3;
            string LNENGBAHBKI_00;
            CommonRscStr GStack_c0;
            ItemTableStr GStack_a0;
            int iStack_44;

            pTVar1 = TableManager.Instance;
            GStack_a0 = pTVar1.GetItemInfo(NPONLOJEAAG.mId);
            pTVar1 = TableManager.Instance;
            GStack_c0 = pTVar1.GetCommonRscInfo(GStack_a0.mCommonRscTableId);
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Icon");
            this_00 = pTVar2.GetComponent<UISprite>();
            LNENGBAHBKI = UIUtilityClass.LoadAtlas(GStack_c0.mRsc1);
            this_00.atlas = LNENGBAHBKI;
            this_00.spriteName = GStack_c0.mRsc1_Sprite;
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Label_Name");
            pUVar3 = pTVar2.GetComponent<UILabel>();
            pUVar3.text = GStack_a0.mNameStr;
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Label_Name/Label_Count");
            pUVar3 = pTVar2.GetComponent<UILabel>();
            iStack_44 = (NPONLOJEAAG.mCount) - (DNENKMGMPHI.mCount);
            LNENGBAHBKI_00 = UtilityClass.StrFormat("x{0}", iStack_44);
            pUVar3.text = LNENGBAHBKI_00;
            return;
        }
    }

    public void SetData(List<ItemObj> IPGHILNGHED, List<ItemObj> LFNDFKGEOAH)
	{
		Transform pTVar1;
		UILabel this_00;
		TableManager this_01;
		string LNENGBAHBKI;
		pTVar1 = this.transform;
		pTVar1 = pTVar1.Find("Base/Title/Label");
		this_00 = pTVar1.GetComponent<UILabel>();
		this_01 = TableManager.Instance;
		LNENGBAHBKI = this_01.GetDescription("guardianmanage_260");
		this_00.text = LNENGBAHBKI;
		this.EFLDEKKBELL = LFNDFKGEOAH;
		this.JFOBGJGNLGN = IPGHILNGHED;
		pTVar1 = this.transform;
		pTVar1 = pTVar1.Find("Base/Button_Ok");
		Inlined.FUN_01c7cbe0(pTVar1, this);
		return;
	}

    public void ClickOk()
    {
        UIManager this_00;

        this_00 = UIManager.Instance;
        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Refinery_Dismantle_Result);
        return;
    }

    public void InitScrollItem(GameObject KPABBBGBLAP, int FGNBLEPEEJI)
    {
        Slot this_00;
        ItemObj DNENKMGMPHI;
        ItemObj NPONLOJEAAG;

        this_00 = KPABBBGBLAP.GetComponent<Slot>();
        DNENKMGMPHI = this.JFOBGJGNLGN[FGNBLEPEEJI];
        NPONLOJEAAG = this.EFLDEKKBELL[FGNBLEPEEJI];
        this_00.SetData(DNENKMGMPHI, NPONLOJEAAG);
        return;
    }

}