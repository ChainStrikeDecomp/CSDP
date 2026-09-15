using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

public class UI_Char_SlotExpand_Type1 : MonoBehaviour
{
    public void Init(UI_Char_SlotExpand LKBLDNIFNCF, UI_Char_SlotExpand.eSTATE DJGCFHHJPLL)
    {
        Transform pTVar1;
        UILabel pUVar2;
        UILabel this_01;
        UILabel this_02;
        CharacterObj[] pGVar3;
        EquipmentObj[] pGVar4;
        UserInfo pUVar5;
        EquipmentCostumeStr[] pGVar6;
        UIButton pUVar7;
        TableManager pTVar8;
        string pSVar9;
        int piVar11;
        List<EventDelegate> pLVar13;
        int iStack_134;
        UserInfoObj GStack_130;
        int iStack_64;
        int IPJKHGDPJFJ;

        var uiParent = LKBLDNIFNCF;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Title/Label_Title");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Label_Contents");
        this_01 = pTVar1.GetComponent<UILabel>();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("SubContents/Label_SubContents");
        this_02 = pTVar1.GetComponent<UILabel>();
        switch (DJGCFHHJPLL)
        {
            case UI_Char_SlotExpand.eSTATE.CHAR:
                pTVar8 = TableManager.Instance;
                pSVar9 = pTVar8.GetDescription("guardianmanage_0014");
                pUVar2.text = pSVar9;
                pTVar8 = TableManager.Instance;
                pSVar9 = pTVar8.GetDescription("guardianmanage_0266");
                this_01.text = pSVar9;
                pTVar8 = TableManager.Instance;
                pSVar9 = pTVar8.GetDescription("guardianmanage_0180");
                pUVar5 = UserInfo.Instance;
                pGVar3 = pUVar5.GetCharObjs();
                iStack_64 = pGVar3.Length;
                IPJKHGDPJFJ = iStack_64;
                pUVar5 = UserInfo.Instance;
                GStack_130 = pUVar5.UserInfoObj;
                iStack_134 = GStack_130.mCharSlotNum;
                piVar11 = iStack_134;
                break;
            case UI_Char_SlotExpand.eSTATE.EQUIP:
                pTVar8 = TableManager.Instance;
                pSVar9 = pTVar8.GetDescription("guardianmanage_0500");
                pUVar2.text = pSVar9;
                pTVar8 = TableManager.Instance;
                pSVar9 = pTVar8.GetDescription("guardianmanage_0502");
                this_01.text = pSVar9;
                pTVar8 = TableManager.Instance;
                pSVar9 = pTVar8.GetDescription("guardianmanage_0504");
                pUVar5 = UserInfo.Instance;
                pGVar4 = pUVar5.GetUnInstalledEquips_1(GameDefine.EQUIPMENT_TYPE.EQUIP);
                IPJKHGDPJFJ = pGVar4.Length;
                pUVar5 = UserInfo.Instance;
                iStack_64 = pUVar5.GetMaxEquipCount();
                piVar11 = iStack_64;
                break;
            case UI_Char_SlotExpand.eSTATE.RELIC:
                pTVar8 = TableManager.Instance;
                pSVar9 = pTVar8.GetDescription("guardianmanage_0501");
                pUVar2.text = pSVar9;
                pTVar8 = TableManager.Instance;
                pSVar9 = pTVar8.GetDescription("guardianmanage_0503");
                this_01.text = pSVar9;
                pTVar8 = TableManager.Instance;
                pSVar9 = pTVar8.GetDescription("guardianmanage_0505");
                pUVar5 = UserInfo.Instance;
                pGVar4 = pUVar5.GetUnInstalledEquips_1(GameDefine.EQUIPMENT_TYPE.RELIC);
                IPJKHGDPJFJ = pGVar4.Length;
                pUVar5 = UserInfo.Instance;
                iStack_64 = pUVar5.GetMaxRelicCount();
                piVar11 = iStack_64;
                break;
            case UI_Char_SlotExpand.eSTATE.COSTUME:
                pTVar8 = TableManager.Instance;
                pSVar9 = pTVar8.GetDescription("guardianmanage_0618");
                pUVar2.text = pSVar9;
                pTVar8 = TableManager.Instance;
                pSVar9 = pTVar8.GetDescription("guardianmanage_0617");
                this_01.text = pSVar9;
                pTVar8 = TableManager.Instance;
                pSVar9 = pTVar8.GetDescription("guardianmanage_0607");
                pUVar5 = UserInfo.Instance;
                pGVar6 = pUVar5.GetUnInstalledCostumes(UI_CommonSort_Costume.eMENU.ALL, new());
                iStack_64 = pGVar6.Length;
                IPJKHGDPJFJ = iStack_64;
                pUVar5 = UserInfo.Instance;
                iStack_134 = pUVar5.GetMaxCostumeCount();
                piVar11 = iStack_134;
                break;
            default:
                goto LAB_01ee5a14;
        }
        var IBCMBJBAJOD = piVar11;
        pSVar9 = UtilityClass.StrFormat_1(pSVar9, IPJKHGDPJFJ, IBCMBJBAJOD);
        this_02.text = pSVar9;
    LAB_01ee5a14:
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Btn_Gold");
        pUVar7 = pTVar1.GetComponent<UIButton>();
        pTVar1 = pUVar7.transform;
        pTVar1 = pTVar1.Find("Label_Use");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar8 = TableManager.Instance;
        pSVar9 = pTVar8.GetDescription("guardianmanage_262");
        pUVar2.text = pSVar9;
        pTVar1 = pUVar7.transform;
        pTVar1 = pTVar1.Find("Label_Cost");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar8 = TableManager.Instance;
        pSVar9 = pTVar8.GetDescription("shop_product_0011");
        pUVar2.text = pSVar9;
        pLVar13 = pUVar7.onClick;
        EventDelegate.Set(pLVar13, () => uiParent.SetActive_Type2(GameDefine.EGAME_GOODS_TYPE.GOLD));
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Btn_Moon");
        pUVar7 = pTVar1.GetComponent<UIButton>();
        pTVar1 = pUVar7.transform;
        pTVar1 = pTVar1.Find("Label_Use");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar8 = TableManager.Instance;
        pSVar9 = pTVar8.GetDescription("guardianmanage_262");
        pUVar2.text = pSVar9;
        pTVar1 = pUVar7.transform;
        pTVar1 = pTVar1.Find("Label_Cost");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar8 = TableManager.Instance;
        pSVar9 = pTVar8.GetDescription("shop_product_0010");
        pUVar2.text = pSVar9;
        pLVar13 = pUVar7.onClick;
        EventDelegate.Set(pLVar13, () => uiParent.SetActive_Type2(GameDefine.EGAME_GOODS_TYPE.ELYON));
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Btn_x");
        pUVar7 = pTVar1.GetComponent<UIButton>();
        pLVar13 = pUVar7.onClick;
        EventDelegate.Set(pLVar13, () =>
        {
            UIManager this_00;
 
            this_00 = UIManager.Instance;
            this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Char_SlotExpand);
            return;
        });
        return;
    }
}