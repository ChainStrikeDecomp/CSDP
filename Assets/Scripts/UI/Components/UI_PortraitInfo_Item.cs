using System.Collections.Generic;
using UnityEngine;
using static GameDefine;

public class UI_PortraitInfo_Item : MonoBehaviour
{
    private UISprite PHLKOKIHKLC;
    private UILabel GFMDDLDONNG;
    private Transform MGFFOECPGKJ;
    private UIEventTrigger FNMCEJAGEGL;
    private Transform NBNNLNDOHFD;

    public void Update()
    {
        bool bVar1;
        Transform pTVar2;
        Vector3 value;

        pTVar2 = this.NBNNLNDOHFD;
        bVar1 = pTVar2 != null;
        if (bVar1)
        {
            pTVar2 = this.MGFFOECPGKJ;
            bVar1 = pTVar2 != null;
            if (bVar1)
            {
                pTVar2 = this.NBNNLNDOHFD;
                value = this.MGFFOECPGKJ.position;
                pTVar2.position = value;
                return;
            }
        }
        return;
    }

    public void Init()
    {
        Transform pTVar1;
        UISprite pUVar2;
        UILabel pUVar3;
        UIEventTrigger pUVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Item");
        pUVar2 = pTVar1.GetComponent<UISprite>();
        this.PHLKOKIHKLC = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Label_Info");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.GFMDDLDONNG = pUVar3;
        pUVar4 = this.GetComponent<UIEventTrigger>();
        this.FNMCEJAGEGL = pUVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Tooltip_Position");
        this.MGFFOECPGKJ = pTVar1;
        return;
    }

    public void Show(bool EHBAEIFKANF)
    {
        GameObject BGPFPBHEKJL;
        BGPFPBHEKJL = this.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, EHBAEIFKANF);
        return;
    }

    public void SetData(ItemTableStr IEKHCBHNJPG, int NPKGEJBHFOE)
    {
        TableManager this_00;
        CommonRscStr GStack_80;
        CommonRscStr GStack_60;

        this.Show(true);
        this_00 = TableManager.Instance;
        GStack_60 = this_00.GetCommonRscInfo(IEKHCBHNJPG.mCommonRscTableId);
        GStack_80 = GStack_60;
        this.SetData_2(GStack_80, NPKGEJBHFOE, IEKHCBHNJPG.mNameStr, IEKHCBHNJPG.mDescriptionStr);
        return;
    }

    public void SetData_1(GoodsStr EDGEOEAJJGL, int NPKGEJBHFOE)
    {
        TableManager this_00;
        CommonRscStr GStack_80;
        CommonRscStr GStack_60;

        this.Show(true);
        this_00 = TableManager.Instance;
        GStack_60 = this_00.GetCommonRscInfo(EDGEOEAJJGL.mResourceID);
        GStack_80 = GStack_60;
        this.SetData_2(GStack_80, NPKGEJBHFOE, EDGEOEAJJGL.mNameDesStr, EDGEOEAJJGL.mDescriptionStr);
        return;
    }

    public void SetData_2(CommonRscStr DDIPELAIPNO, int NPKGEJBHFOE, string JDJNOHBEJCE, string AMCEKIFPJBF)
    {
        bool bVar1;
        UIAtlas LNENGBAHBKI;
        UILabel this_01;
        Transform x;
        UIEventTrigger x_00;
        List<EventDelegate> pLVar3;
        UISprite this_02;
        string pSVar4;
        int iStack_34;

        iStack_34 = NPKGEJBHFOE;
        var strTooltipTitle = JDJNOHBEJCE;
        var strTooltipDes = AMCEKIFPJBF;
        this_02 = this.PHLKOKIHKLC;
        pSVar4 = DDIPELAIPNO.mRsc1;
        LNENGBAHBKI = UIUtilityClass.LoadAtlas(pSVar4);
        this_02.atlas = LNENGBAHBKI;
        this.PHLKOKIHKLC.spriteName = DDIPELAIPNO.mRsc1_Sprite;
        this_01 = this.GFMDDLDONNG;
        pSVar4 = Inlined.FUN_024e6208(iStack_34, "N0");
        this_01.text = pSVar4;
        x = this.MGFFOECPGKJ;
        bVar1 = x != null;
        if (bVar1)
        {
            x_00 = this.FNMCEJAGEGL;
            bVar1 = x_00 != null;
            if (bVar1)
            {
                pLVar3 = this.FNMCEJAGEGL.onPress;
                EventDelegate.Set(pLVar3, () =>
                {
                    UIManager this_00;
                    UI_Popup_Material_Tooltip this_01;
                    UIManager this_02;
                    Transform DMPCKJLPPBC;
                    Transform pTVar2;
                    UI_PortraitInfo_Item pUVar3;

                    this_00 = UIManager.Instance;
                    this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip) as UI_Popup_Material_Tooltip;
                    pTVar2 = this.MGFFOECPGKJ;
                    this_02 = UIManager.Instance;
                    DMPCKJLPPBC = this_02.transform;
                    this_01.Set_2(pTVar2, DMPCKJLPPBC, strTooltipTitle, strTooltipDes);
                    pTVar2 = this_01.transform;
                    this.NBNNLNDOHFD = pTVar2;
                    return;
                });
                pLVar3 = this.FNMCEJAGEGL.onRelease;
                EventDelegate.Set(pLVar3, () =>
                {
                    UIManager this_00;

                    this_00 = UIManager.Instance;
                    this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip);
                    this.NBNNLNDOHFD = null;
                    return;
                });
                pLVar3 = this.FNMCEJAGEGL.onDragStart;
                EventDelegate.Set(pLVar3, () =>
                {
                    UIManager this_00;
                    this_00 = UIManager.Instance;
                    this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip);
                    this.NBNNLNDOHFD = null;
                    return;
                });
            }
        }
        return;
    }
}