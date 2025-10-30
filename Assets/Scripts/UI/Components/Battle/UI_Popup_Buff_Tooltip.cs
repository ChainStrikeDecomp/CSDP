using UnityEngine;

public class UI_Popup_Buff_Tooltip : BaseSubUI
{
    private TweenAlpha CJFHKOCHLFA;
    private UILabel COFOPIBLIOD;
    private Item[] MNFAKHIGPFJ;
    private UIGrid KNLGJKILICE;
    private float BDCHCIKGMOE;
    private UISprite MHGONPEKLOG;
    private float FDGFLPMANJI;
    private UILabel HMGMLAPEKHK;
    private Vector3 GJECCIAPDCN;

    public class Item : MonoBehaviour
    {
        public UILabel mLbTitle;
        public UILabel mLbDesc;
    }

    public struct Data
    {
        public string mTitle;
        public string mDesc;
    }

    public void Init()
    {
        int iVar1;
        TweenAlpha this_00;
        Transform pTVar2;
        UISprite this_01;
        UIGrid pUVar3;
        UILabel pUVar4;
        TableManager pTVar5;
        string pSVar6;
        GameObject BGPFPBHEKJL;
        Vector3 VVar7;

        this_00 = this.GetComponent<TweenAlpha>();
        this.CJFHKOCHLFA = this_00;
        this_00.enabled = false;
        this.InitItems();
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Base");
        this_01 = pTVar2.GetComponent<UISprite>();
        this.MHGONPEKLOG = this_01;
        iVar1 = this_01.height;
        this.FDGFLPMANJI = iVar1;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Grid");
        pUVar3 = pTVar2.GetComponent<UIGrid>();
        this.KNLGJKILICE = pUVar3;
        this.BDCHCIKGMOE = pUVar3.cellHeight;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Grid/Item_X");
        pUVar4 = pTVar2.GetComponent<UILabel>();
        this.COFOPIBLIOD = pUVar4;
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("battle0064");
        pUVar4.text = pSVar6;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Label_Goal");
        pUVar4 = pTVar2.GetComponent<UILabel>();
        this.HMGMLAPEKHK = pUVar4;
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("battle0049");
        pUVar4.text = pSVar6;
        pTVar2 = this.HMGMLAPEKHK.transform;
        VVar7 = pTVar2.localPosition;
        this.GJECCIAPDCN.x = VVar7.x;
        this.GJECCIAPDCN.y = VVar7.y;
        this.GJECCIAPDCN.z = VVar7.z;
        BGPFPBHEKJL = this.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
        return;
    }

    public void InitItems()
    {
        Transform pTVar1;
        GameObject this_00;
        Item original;
        UILabel pUVar2;
        UILabel pUVar3;
        long lVar4;
        Item this_01;
        Transform pTVar6;
        Item[] pUVar7;
        uint uVar8;
        Vector3 value;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Grid/Item");
        this_00 = pTVar1.gameObject;
        original = this_00.AddComponent<Item>();
        pTVar1 = original.transform;
        pTVar1 = pTVar1.Find("Label_Title");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        original.mLbTitle = pUVar2;
        pTVar1 = original.transform;
        pTVar1 = pTVar1.Find("Label_Description");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        original.mLbDesc = pUVar3;
        pUVar7 = this.MNFAKHIGPFJ;
        if ((pUVar7) != (null))
        {
            pUVar7[0] = original;
            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("Grid");
            uVar8 = 1;
            while (true)
            {
                if ((this.MNFAKHIGPFJ.Length) <= (uVar8))
                {
                    return;
                }
                this_01 = Instantiate<Item>(original);
                pTVar6 = this_01.transform;
                pTVar6.parent = pTVar1;
                if ((this_01) == (null))
                {
                    break;
                }
                pTVar6 = this_01.transform;
                value = Vector3.one;
                pTVar6.localScale = value;
                pUVar7 = this.MNFAKHIGPFJ;
                lVar4 = uVar8;
                uVar8 = (uVar8) + (1);
                pUVar7[lVar4] = this_01;
            }
        }
    }

    public override void UpdateTarget()
    {
        GameObject this_00;
        this_00 = this.gameObject;
        this_00.SetActive(false);
        return;
    }

}