using UnityEngine;

public class UI_Popup_Result_Repeat_Slot : MonoBehaviour
{
    private UI_Result_Sub_Reward.Reward KHPHNMJNDJK;
    private GameObject KPFHEEEBINB;

    public void Awake()
    {
        GameObject pGVar1;
        Transform pTVar2;
        UI_PortraitInfo pUVar3;
        UIEventTrigger pUVar4;
        UI_PortraitInfo_Equip pUVar5;
        UISprite pUVar6;
        UILabel pUVar7;

        pGVar1 = this.gameObject;
        this.KHPHNMJNDJK.mGoThis = pGVar1;
        pTVar2 = pGVar1.transform;
        pTVar2 = pTVar2.Find("Char");
        pGVar1 = pTVar2.gameObject;
        pUVar3 = pGVar1.AddComponent<UI_PortraitInfo>();
        this.KHPHNMJNDJK.mChar = pUVar3;
        pUVar3.Init();
        pUVar3 = this.KHPHNMJNDJK.mChar;
        pGVar1 = pUVar3.gameObject;
        UtilityClass.SetActiveSafe(pGVar1, false);
        pUVar3 = this.KHPHNMJNDJK.mChar;
        pUVar4 = pUVar3.GetComponent<UIEventTrigger>();
        pGVar1 = this.KHPHNMJNDJK.mGoThis;
        this.KHPHNMJNDJK.mEtChar = pUVar4;
        pTVar2 = pGVar1.transform;
        pTVar2 = pTVar2.Find("Equip");
        pGVar1 = pTVar2.gameObject;
        pUVar5 = pGVar1.AddComponent<UI_PortraitInfo_Equip>();
        this.KHPHNMJNDJK.mEquip = pUVar5;
        pUVar5.Init();
        pUVar5 = this.KHPHNMJNDJK.mEquip;
        pGVar1 = pUVar5.gameObject;
        UtilityClass.SetActiveSafe(pGVar1, false);
        pUVar5 = this.KHPHNMJNDJK.mEquip;
        pUVar4 = pUVar5.GetComponent<UIEventTrigger>();
        pGVar1 = this.KHPHNMJNDJK.mGoThis;
        this.KHPHNMJNDJK.mEtEquip = pUVar4;
        pTVar2 = pGVar1.transform;
        pTVar2 = pTVar2.Find("Item/Item");
        pUVar6 = pTVar2.GetComponent<UISprite>();
        pGVar1 = this.KHPHNMJNDJK.mGoThis;
        this.KHPHNMJNDJK.mSpItem = pUVar6;
        pTVar2 = pGVar1.transform;
        pTVar2 = pTVar2.Find("Item/Label_Info");
        pGVar1 = pTVar2.gameObject;
        pUVar7 = pGVar1.GetComponent<UILabel>();
        pUVar6 = this.KHPHNMJNDJK.mSpItem;
        this.KHPHNMJNDJK.mLbNum = pUVar7;
        pTVar2 = pUVar6.transform;
        pTVar2 = pTVar2.parent;
        pGVar1 = pTVar2.gameObject;
        UtilityClass.SetActiveSafe(pGVar1, false);
        pUVar6 = this.KHPHNMJNDJK.mSpItem;
        pTVar2 = pUVar6.transform;
        pTVar2 = pTVar2.parent;
        pUVar4 = pTVar2.GetComponent<UIEventTrigger>();
        this.KHPHNMJNDJK.mEtItem = pUVar4;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Selecting");
        pGVar1 = pTVar2.gameObject;
        this.KPFHEEEBINB = pGVar1;
        return;
    }
}