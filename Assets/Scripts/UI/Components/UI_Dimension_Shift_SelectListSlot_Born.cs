using UnityEngine;
using static GameDefine;

public class UI_Dimension_Shift_SelectListSlot_Born : UI_Dimension_Shift_SelectListSlotBase
{
    private int AEFFFFDHIHL;
    private UILabel IFCBDBKLINH;
    private UILabel FGKNEHFLMKO;
    private UILabel HMPDLBJOGFA;
    private UILabel KGANBEOFAFC;
    private UILabel HEBCMCALNFI;

    public enum ePERCENT_TYPE
    {
        UP = 0,
        DEFAULT = 1,
        DOWN = 2,
        EVENT = 3
    }

    public UI_Dimension_Shift_SelectListSlot_Born()
    {
        this.AEFFFFDHIHL = -(1);
    }

    public override void Awake()
    {
        Transform pTVar1;
        Transform pTVar2;
        UILabel pUVar3;
        GameObject pGVar4;

        base.Awake();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Probability");
        pTVar2 = pTVar1.Find("Label_UP");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        this.IFCBDBKLINH = pUVar3;
        pTVar2 = pTVar1.Find("Label_Default");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        this.FGKNEHFLMKO = pUVar3;
        pTVar2 = pTVar1.Find("Label_Default_Event");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        this.HMPDLBJOGFA = pUVar3;
        pTVar2 = pTVar1.Find("Label_Down");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        this.KGANBEOFAFC = pUVar3;
        pTVar2 = pTVar1.Find("Label_Event");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        this.HEBCMCALNFI = pUVar3;
        pGVar4 = pUVar3.gameObject;
        pGVar4.SetActive(false);
        pGVar4 = pTVar1.gameObject;
        pGVar4.SetActive(false);
        return;
    }

    public override void DoClick()
    {
        TableManager this_00;
        UIManager this_01;
        UI_Collection_Info_Popup this_02;
        CharacterTableStr GStack_310;
        CharacterTableStr GStack_1a0;

        this_00 = TableManager.Instance;
        GStack_1a0 = this_00.GetCharacterTable(this.AEFFFFDHIHL);
        var auStack_e8 = GStack_1a0;
        this_01 = UIManager.Instance;
        this_02 = this_01.CreateSubUI(UIManager.eSUB_UI.UI_Collection_Info_Popup) as UI_Collection_Info_Popup;
        var auStack_258 = auStack_e8;
        GStack_310 = auStack_258;
        this_02.Set(GStack_310);
        return;
    }

}