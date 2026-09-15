using UnityEngine;
using static GameDefine;

[CanBack]
public class UI_Char_SlotExpand : BaseSubUI
{
    private UI_Char_SlotExpand_Type1 EDKIFANLKIB;
    private UI_Char_SlotExpand_Type2 BLDBLEMKGCD;
    private eSTATE LLADDCOAGMM;

    public enum eSTATE
    {
        CHAR = 0,
        EQUIP = 1,
        RELIC = 2,
        COSTUME = 3
    }

    public void Init(UI_Char_SlotExpand.eSTATE DJGCFHHJPLL)
    {
        UIManager this_00;
        Transform pTVar1;
        GameObject pGVar2;
        UI_Char_SlotExpand_Type1 pHVar3;
        UI_Char_SlotExpand_Type2 pUVar4;

        this_00 = UIManager.Instance;
        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Skill);
        this.LLADDCOAGMM = DJGCFHHJPLL;
        pTVar1 = this.LOOBBJGDEEF.Find("Base_Choice");
        pGVar2 = pTVar1.gameObject;
        pHVar3 = pGVar2.AddComponent<UI_Char_SlotExpand_Type1>();
        this.EDKIFANLKIB = pHVar3;
        pTVar1 = this.LOOBBJGDEEF.Find("Base_Expand");
        pGVar2 = pTVar1.gameObject;
        pUVar4 = pGVar2.AddComponent<UI_Char_SlotExpand_Type2>();
        this.BLDBLEMKGCD = pUVar4;
        this.SetActive_Type1();
        return;
    }

    public void SetActive_Type1()
    {
        GameObject pGVar1;

        pGVar1 = this.EDKIFANLKIB.gameObject;
        pGVar1.SetActive(true);
        pGVar1 = this.BLDBLEMKGCD.gameObject;
        pGVar1.SetActive(false);
        this.EDKIFANLKIB.Init(this, this.LLADDCOAGMM);
        return;
    }

    public void SetActive_Type2(EGAME_GOODS_TYPE MKIHBKGJBNC)
    {
        GameObject pGVar1;

        pGVar1 = this.EDKIFANLKIB.gameObject;
        pGVar1.SetActive(false);
        pGVar1 = this.BLDBLEMKGCD.gameObject;
        pGVar1.SetActive(true);
        this.BLDBLEMKGCD.Init(this, this.LLADDCOAGMM, MKIHBKGJBNC);
        return;
    }

}