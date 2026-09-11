using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static EventDelegate;

[CanBack]
public class UI_Collection_Effect_Popup : BaseSubUI
{
    private List<GameObject> COBPCPAPIIE;
    private UILabel GFMDDLDONNG;
    private GameObject PBBOLFDIDBN;
    private UIButton HBDIMNFMCEO;
    private UIButton INLBMJLELLD;
    private List<GroupCollect> JLGBJLJHALI;
    protected GameDefine.CharacterObj FHKHNNOKAMK;
    protected ePOPUP_TYPE DHFBPKLNJEI;

    public enum ePOPUP_TYPE
    {
        NONE = 0,
        CHAR = 1,
        COLLECTION = 2,
        FRIEND = 3,
        MAX_COUNT = 4
    }

    public override void Awake()
    {
        List<GameObject> pLVar1;
        List<GroupCollect> pLVar2;
        Transform pTVar3;
        UILabel pUVar4;
        TableManager this_00;
        string pSVar5;
        Transform pTVar7;
        GroupCollect pDVar8;
        GameObject pGVar9;
        UIButton pUVar10;
        GroupCollect this_01;
        List<EventDelegate> pLVar12;
        int iVar13;
        int iStack_68;
        int iStack_64;

        pLVar1 = new();
        this.COBPCPAPIIE = pLVar1;
        pLVar2 = new();
        this.JLGBJLJHALI = pLVar2;
        base.Awake();
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Widget/Base/Title/Label");
        pUVar4 = pTVar3.GetComponent<UILabel>();
        this_00 = TableManager.Instance;
        pSVar5 = this_00.GetDescription("collection_set_1");
        pUVar4.text = pSVar5;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Widget/Base/Group_Direction/Icon_Direction");
        iVar13 = 1;
        do
        {
            pLVar1 = this.COBPCPAPIIE;
            iStack_64 = iVar13;
            pSVar5 = UtilityClass.StrFormat_2("{0}{1}/{2}", "Icon_Img0", iStack_64, "Dim");
            pTVar7 = pTVar3.Find(pSVar5);
            pDVar8 = pTVar7.gameObject;
            pLVar1.Add(pDVar8);
            iVar13 = (iVar13) + (1);
        } while ((iVar13) != (6));
        pTVar7 = pTVar3.Find("Label_Num");
        pUVar4 = pTVar7.GetComponent<UILabel>();
        this.GFMDDLDONNG = pUVar4;
        pTVar3 = pTVar3.Find("Label_Num_All");
        pGVar9 = pTVar3.gameObject;
        this.PBBOLFDIDBN = pGVar9;
        pGVar9 = pGVar9.gameObject;
        pGVar9.SetActive(false);
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Widget/Base/Group_Info");
        pTVar7 = pTVar3.Find("UI_Collection_Effect_Popup_Btn_Help");
        pUVar10 = pTVar7.GetComponent<UIButton>();
        this.HBDIMNFMCEO = pUVar10;
        pLVar12 = pUVar10.onClick;
        EventDelegate.Set(pLVar12, this.ClickHelp);
        iVar13 = 0;
        do
        {
            pLVar2 = this.JLGBJLJHALI;
            iStack_68 = (iVar13) + (2);
            pSVar5 = UtilityClass.StrFormat("Group_Collect0{0}", iStack_68);
            pTVar7 = pTVar3.Find(pSVar5);
            pGVar9 = pTVar7.gameObject;
            pDVar8 = pGVar9.AddComponent<GroupCollect>();
            pLVar2.Add(pDVar8);
            this_01 = this.JLGBJLJHALI[iVar13];
            this_01.ChangeMainLabel((iVar13) + (2));
            iVar13 = (iVar13) + (1);
        } while ((iVar13) != (4));
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Widget/Base/Btn_x");
        pUVar10 = pTVar3.GetComponent<UIButton>();
        this.INLBMJLELLD = pUVar10;
        pLVar12 = pUVar10.onClick;
        EventDelegate.Set(pLVar12, this.ClickX);
        return;
    }

    public override void CustomBackFunction()
    {
        UIManager this_00;

        base.CustomBackFunction();
        this_00 = UIManager.Instance;
        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Settings_Help);
        return;
    }
}