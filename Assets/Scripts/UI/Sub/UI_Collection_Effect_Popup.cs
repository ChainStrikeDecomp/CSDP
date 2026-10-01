using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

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
            var pDVar8_1 = pTVar7.gameObject;
            pLVar1.Add(pDVar8_1);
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

    public void ClickHelp()
    {
        Vector3 value;
        UIManager this_00;
        UI_Settings_Help this_01;
        Transform this_02;
        GameObject value_00;
        Vector3 VStack_40;

        this_00 = UIManager.Instance;
        this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Settings_Help) as UI_Settings_Help;
        if ((this.DHFBPKLNJEI) == ePOPUP_TYPE.COLLECTION)
        {
            this_02 = this_01.transform;
            VStack_40 = new(-1500, 0, 0);
            value.z = VStack_40.z;
            value.x = VStack_40.x;
            value.y = VStack_40.y;
            this_02.localPosition = value;
            value_00 = this_01.gameObject;
            this.StartCoroutine("DimmedPositionSetting", value_00);
        }
        if ((this_01) != (null))
        {
            this_01.Init(0x27164, false, null);
            return;
        }
    }

    public virtual void ClickX()
    {
        UIManager this_00;

        this_00 = UIManager.Instance;
        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Collection_Effect_Popup);
        return;
    }

    public IEnumerator DimmedPositionSetting(GameObject gobjPopup)
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        Vector3 value;
        bool bVar1;
        WaitForSeconds this_00;
        Transform pTVar2;
        Object x;
        Vector3 VStack_30;

        while (true)
        {
            if ((DKPPOLODFOJ) == (1))
            {
                DKPPOLODFOJ = -(1);
                x = gobjPopup;
                bVar1 = x != null;
                if (bVar1)
                {
                    gobjPopup.SetActive(true);
                    pTVar2 = gobjPopup.transform;
                    pTVar2 = pTVar2.Find("Background/Dimmed");
                    VStack_30 = new(0, -20, 0);
                    value.z = VStack_30.z;
                    value.x = VStack_30.x;
                    value.y = VStack_30.y;
                    pTVar2.localPosition = value;
                }
            }
            else if (DKPPOLODFOJ == 0)
            {
                DKPPOLODFOJ = -(1);
                this_00 = new(0.001f);
                HNDLHAEMIJF = this_00;
                DKPPOLODFOJ = 1;
                yield return HNDLHAEMIJF; continue;
            }
            yield break;
        }
    }

    public virtual void CollectionEffectSetting(CharacterObj EANLOPNHBIE)
    {
        bool bVar1;
        ECHARACTER_STAT_TYPE HFGKJGGEGHD;
        int iVar2;
        TableManager this_00;
        GroupCollect pGVar3;
        UserInfo this_01;
        GameObject this_02;
        GameObject pGVar4;
        string LNENGBAHBKI;
        List<int> this_03;
        UILabel this_04;
        int iVar5;
        CharacterObj GStack_1e0;
        CharacterTableStr GStack_120;

        if ((this.DHFBPKLNJEI) == (0))
        {
            this.DHFBPKLNJEI = ePOPUP_TYPE.FRIEND;
        }
        this.FHKHNNOKAMK = EANLOPNHBIE;
        this_03 = EANLOPNHBIE.mDirectionList;
        this_00 = TableManager.Instance;
        GStack_120 = this_00.GetCharacterTable(EANLOPNHBIE.mID);
        iVar5 = 0;
        while (true)
        {
            iVar2 = this.JLGBJLJHALI.Count;
            if ((iVar2) <= (iVar5))
            {
                iVar5 = 0;
                while (true)
                {
                    iVar2 = this.COBPCPAPIIE.Count;
                    if ((iVar2) <= (iVar5))
                    {
                        break;
                    }
                    bVar1 = this_03.Contains((iVar5) + (0x65));
                    this_02 = this.COBPCPAPIIE[iVar5];
                    this_02.SetActive(!(bVar1));
                    iVar5 = (iVar5) + (1);
                }
                iVar2 = this_03.Count;
                this_04 = this.GFMDDLDONNG;
                if ((iVar2) == (5))
                {
                    pGVar4 = this_04.gameObject;
                    pGVar4.SetActive(false);
                    pGVar4 = this.PBBOLFDIDBN.gameObject;
                    bVar1 = true;
                }
                else
                {
                    LNENGBAHBKI = UtilityClass.StrFormat_1("{0}/{1}", this_03.Count, 5);
                    this_04.text = LNENGBAHBKI;
                    pGVar4 = this.GFMDDLDONNG.gameObject;
                    pGVar4.SetActive(true);
                    pGVar4 = this.PBBOLFDIDBN.gameObject;
                    bVar1 = false;
                }
                pGVar4.SetActive(bVar1);
                return;
            }
            pGVar3 = this.JLGBJLJHALI[iVar5];
            this_01 = UserInfo.Instance;
            GStack_1e0 = EANLOPNHBIE;
            HFGKJGGEGHD = this_01.GetCollectionEffectStat(GStack_1e0);
            pGVar3.ChangeSubLabel(GStack_120.mCharacterStatType, HFGKJGGEGHD, (iVar5) + (2));
            if ((this_03) == (null))
            {
                break;
            }
            iVar2 = this_03.Count;
            pGVar3 = this.JLGBJLJHALI[iVar5];
            pGVar3.ChangeActive((iVar5) == ((iVar2) + (-(2))));
            iVar5 = (iVar5) + (1);
        }
    }

    public void PositionSetting(Transform PNCGDCPMCDN)
    {
        Transform pTVar1;
        UIRect pUVar2;
        UIManager this_00;
        UICamera this_01;
        Camera pCVar3;
        UIRect.AnchorPoint lVar4;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Widget");
        pUVar2 = pTVar1.GetComponent<UIRect>();
        lVar4 = pUVar2.topAnchor;
        lVar4.target = PNCGDCPMCDN;
        lVar4 = pUVar2.bottomAnchor;
        lVar4.target = PNCGDCPMCDN;
        pUVar2.leftAnchor.target = PNCGDCPMCDN;
        lVar4 = pUVar2.rightAnchor;
        lVar4.target = PNCGDCPMCDN;
        lVar4 = pUVar2.bottomAnchor;
        this_00 = UIManager.Instance;
        this_01 = this_00.mUiCamera;
        pCVar3 = this_01.cachedCamera;
        lVar4.targetCam = pCVar3;
        return;
    }

    public void CollectionFromCollectionEffectSetting(CharacterObj EANLOPNHBIE)
    {
        bool bVar1;
        int iVar2;
        TableManager pTVar3;
        GroupCollect pGVar4;
        GameObject this_00;
        GameObject pGVar5;
        string LNENGBAHBKI;
        List<int> this_01;
        UILabel this_02;
        int iVar6;

        this.DHFBPKLNJEI = ePOPUP_TYPE.COLLECTION;
        this.FHKHNNOKAMK = EANLOPNHBIE;
        this_01 = EANLOPNHBIE.mDirectionList;
        pTVar3 = TableManager.Instance;
        var auStack_118 = pTVar3.GetCharacterTable(EANLOPNHBIE.mID);
        iVar6 = 0;
        while (true)
        {
            iVar2 = this.JLGBJLJHALI.Count;
            if ((iVar2) <= (iVar6))
            {
                iVar6 = 0;
                while (true)
                {
                    iVar2 = this.COBPCPAPIIE.Count;
                    if ((iVar2) <= (iVar6))
                    {
                        break;
                    }
                    bVar1 = this_01.Contains((iVar6) + (0x65));
                    this_00 = this.COBPCPAPIIE[iVar6];
                    this_00.SetActive(!(bVar1));
                    iVar6 = (iVar6) + (1);
                }
                iVar2 = this_01.Count;
                this_02 = this.GFMDDLDONNG;
                if ((iVar2) == (5))
                {
                    pGVar5 = this_02.gameObject;
                    pGVar5.SetActive(false);
                    pGVar5 = this.PBBOLFDIDBN.gameObject;
                    bVar1 = true;
                }
                else
                {
                    LNENGBAHBKI = UtilityClass.StrFormat_1("{0}/{1}", this_01.Count, 5);
                    this_02.text = LNENGBAHBKI;
                    pGVar5 = this.GFMDDLDONNG.gameObject;
                    pGVar5.SetActive(true);
                    pGVar5 = this.PBBOLFDIDBN.gameObject;
                    bVar1 = false;
                }
                pGVar5.SetActive(bVar1);
                return;
            }
            pGVar4 = this.JLGBJLJHALI[iVar6];
            pTVar3 = TableManager.Instance;
            var auStack_118_00 = pTVar3.GetCollectionEffectTableInfo_1(auStack_118.mCharacterStatType, auStack_118.mCharacterStatType);
            iVar2 = auStack_118_00.mValueList[(iVar6) + (1)];
            if ((pGVar4) == (null))
            {
                break;
            }
            pGVar4.DefaultSubLabel("collection_set_10", iVar2);
            iVar2 = this_01.Count;
            pGVar4 = this.JLGBJLJHALI[iVar6];
            pGVar4.ChangeActive((iVar6) == ((iVar2) + (-(2))));
            iVar6 = (iVar6) + (1);
        }
    }
}