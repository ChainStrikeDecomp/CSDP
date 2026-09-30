using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

public class UI_Refinery_Direction : BaseSubUI
{
    private readonly int[] GLKIGODHIBP;
    private WaitForSeconds DPLMJBPLINL;
    private WaitForSeconds JKDBEEECGMJ;
    private UI_UPGridReuse OKANNJAGFLH;
    private List<GameDefine.ManufacturingTable> HKEECPFHAGB;
    private Mat BCGEIILAKCJ;
    private Output KGCMELFDOHI;
    private UI_Refinery_Direction_Slot KDFFLNDCDJG;
    private UILabel PMMGHCAMOFN;
    private UILabel CHKJCHGALEM;
    public UIPlayTween KBAIKKALGIM;
    public bool _FNFKFOHBIDI_k__BackingField;

    public struct Mat
    {
        public UISprite mSpIcon;
        public UILabel mLbCur_enough;
        public UILabel mLbCur_notEnough;
        public UILabel mLbNeed;
        public UILabel mLbName;
        public Transform mTrPos;
    }

    public struct Output
    {
        public UISprite mSpIcon;
        public Transform mTrPos;
        public UILabel mLbCount;
        public int mCount;
    }

    public override void Awake()
    {
        int NFCBLLCLGHM;
        TableManager pTVar1;
        List<ManufacturingTable> pLVar2;
        Transform pTVar3;
        UIButton pUVar4;
        UILabel pUVar5;
        string pSVar7;
        UI_UPGridReuse this_01;
        List<EventDelegate> pLVar9;

        base.Awake();
        pTVar1 = TableManager.Instance;
        pLVar2 = pTVar1.GetManufacturings(EMANUFACTURING_TYPE.DIRECTION);
        this.HKEECPFHAGB = pLVar2;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("List/Scroll View/Grid");
        var pUVar4_00 = pTVar3.GetComponent<UI_UPGridReuse>();
        this.OKANNJAGFLH = pUVar4_00;
        pUVar4_00.InitSlots<UI_Refinery_Direction_Slot>(this.InitSlot);
        this_01 = this.OKANNJAGFLH;
        NFCBLLCLGHM = this.HKEECPFHAGB.Count;
        this_01.UpdateSlotDatas(NFCBLLCLGHM);
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Group_Moverange/Base/Label_Moverange");
        pUVar5 = pTVar3.GetComponent<UILabel>();
        this.CHKJCHGALEM = pUVar5;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Group_Moverange/Group_Cost/Label_Cost");
        pUVar5 = pTVar3.GetComponent<UILabel>();
        this.PMMGHCAMOFN = pUVar5;
        this.InitMats();
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Group_Moverange/Group_Cost/Btn_Make");
        pUVar4 = pTVar3.GetComponent<UIButton>();
        pLVar9 = pUVar4.onClick;
        EventDelegate.Set(pLVar9, this.ClickMake);
        pTVar3 = pUVar4.transform;
        pTVar3 = pTVar3.Find("Label_Make");
        pUVar5 = pTVar3.GetComponent<UILabel>();
        pTVar1 = TableManager.Instance;
        pSVar7 = pTVar1.GetDescription("guardianmanage_0101");
        pUVar5.text = pSVar7;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Group_Moverange/Group_Slot/Slot1/Group_Fx");
        var pUVar4_01 = pTVar3.GetComponent<UIPlayTween>();
        this.KBAIKKALGIM = pUVar4_01;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Group_Moverange/Btn_guide");
        pUVar4 = pTVar3.GetComponent<UIButton>();
        pLVar9 = pUVar4.onClick;
        EventDelegate.Add(pLVar9, () =>
        {
            UIManager this_00;
            UI_Settings_Help this_01;

            this_00 = UIManager.Instance;
            this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Settings_Help) as UI_Settings_Help;
            this_01.Init(0x27cb8, false, null);
            return;
        });
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("List/Label_title");
        pUVar5 = pTVar3.GetComponent<UILabel>();
        pTVar1 = TableManager.Instance;
        pSVar7 = pTVar1.GetDescription("refinery_0004");
        pUVar5.text = pSVar7;
        return;
    }

    public UI_Refinery_Direction()
    {
        int[] array;
        WaitForSeconds pWVar1;

        array = new int[9] { 1, 1, 1, 1, 1, 2, 3, 5, 10 };
        this.GLKIGODHIBP = array;
        pWVar1 = new(0.1f);
        this.DPLMJBPLINL = pWVar1;
        pWVar1 = new(0.5f);
        this.JKDBEEECGMJ = pWVar1;
        return;
    }

    public void ClickMake()
    {
        int OIBALPNOHPD;
        bool bVar1;
        TableManager pTVar2;
        CommonMessageBox pCVar3;
        string pSVar4;
        string ppSVar5;

        pTVar2 = TableManager.Instance;
        bVar1 = pTVar2.IsBlockedFunctionControl("RefineryDirection");
        if (bVar1)
        {
            pCVar3 = CommonMessageBox.Instance;
            pTVar2 = TableManager.Instance;
            ppSVar5 = "common_msg0052";
        }
        else
        {
            OIBALPNOHPD = (this.KGCMELFDOHI.mCount) * (this.KDFFLNDCDJG._GJNPFACKKMA_k__BackingField.mManufacturing_price);
            bVar1 = UIUtilityClass.IsEnoughGoods(EGAME_GOODS_TYPE.GOLD, OIBALPNOHPD);
            if (!(bVar1))
            {
                UIUtilityClass.ShowNotEnoughGoodsPopup(EGAME_GOODS_TYPE.GOLD, null, null);
                return;
            }
            bVar1 = this.IsEnoughMat();
            if (bVar1)
            {
                pCVar3 = CommonMessageBox.Instance;
                pTVar2 = TableManager.Instance;
                pSVar4 = pTVar2.GetDescription("refinery_0006");
                pCVar3.ShowYesNo(pSVar4, string.Empty, string.Empty, (UI_MessageBox.Action IHDIMAPMCNH) =>
                {
                    int OKPJFKLKBML;
                    int IKNPJEDDCOB;
                    NetworkManager this_00;
                    HttpData_GetItemMaking this_01;

                    if ((IHDIMAPMCNH) != (UI_MessageBox.Action.Yes))
                    {
                        return;
                    }
                    this._FNFKFOHBIDI_k__BackingField = true;
                    this_00 = NetworkManager.Instance;
                    OKPJFKLKBML = this.KDFFLNDCDJG._GJNPFACKKMA_k__BackingField.mId;
                    IKNPJEDDCOB = this.KGCMELFDOHI.mCount;
                    this_01 = new(OKPJFKLKBML, IKNPJEDDCOB);
                    this_00.SendPacket<HttpData_GetItemMaking>(this_01, this.ReceiveMake, true);
                    return;
                });
                return;
            }
            if ((0x1fa3) < (this.KDFFLNDCDJG._GJNPFACKKMA_k__BackingField.mId))
            {
                if ((this.KDFFLNDCDJG._GJNPFACKKMA_k__BackingField.mId) < (0x2135))
                {
                    pCVar3 = CommonMessageBox.Instance;
                    pTVar2 = TableManager.Instance;
                    ppSVar5 = "refinery_0007_1";
                    pSVar4 = pTVar2.GetDescription(ppSVar5);
                    pCVar3.ShowOk(pSVar4, string.Empty, string.Empty, null);
                    return;
                }
            }
            pCVar3 = CommonMessageBox.Instance;
            pTVar2 = TableManager.Instance;
            ppSVar5 = "refinery_0007";
        }
        pSVar4 = pTVar2.GetDescription(ppSVar5);
        pCVar3.ShowOk(pSVar4, string.Empty, string.Empty, null);
        return;
    }

    public void InitMats()
    {
        Transform pTVar1;
        UISprite pUVar2;
        UILabel pUVar3;
        UIEventTrigger pUVar4;
        List<EventDelegate> pLVar7;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Moverange/Group_Slot/Slot1/Item");
        pUVar2 = pTVar1.GetComponent<UISprite>();
        this.BCGEIILAKCJ.mSpIcon = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Moverange/Group_Slot/Slot1/Label_data/Label_data2");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.BCGEIILAKCJ.mLbCur_enough = pUVar3;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Moverange/Group_Slot/Slot1/Label_data/Label_data3");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.BCGEIILAKCJ.mLbCur_notEnough = pUVar3;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Moverange/Group_Slot/Slot1/Label_data");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.BCGEIILAKCJ.mLbNeed = pUVar3;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Moverange/Group_Slot/Slot1/Label_Name");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.BCGEIILAKCJ.mLbName = pUVar3;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Moverange/Group_Slot/Slot1/Tooltip_Position");
        this.BCGEIILAKCJ.mTrPos = pTVar1;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Moverange/Group_Slot/Slot1");
        pUVar4 = pTVar1.GetComponent<UIEventTrigger>();
        pLVar7 = pUVar4.onPress;
        EventDelegate.Set(pLVar7, () =>
        {
            TableManager this_00;
            Transform OHJPMCMDAFE;
            ItemTableStr GStack_d0;
            ItemTableStr GStack_80;

            this_00 = TableManager.Instance;
            GStack_80 = this_00.GetItemInfo(this.KDFFLNDCDJG._GJNPFACKKMA_k__BackingField.mBase_material_id);
            OHJPMCMDAFE = this.BCGEIILAKCJ.mTrPos;
            this.ShowTooltip(OHJPMCMDAFE, GStack_80);
            return;
        });
        pLVar7 = pUVar4.onRelease;
        EventDelegate.Set(pLVar7, () =>
        {
            UIManager this_00;

            this_00 = UIManager.Instance;
            this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip_Location);
            return;
        });
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Moverange/Group_Slot/Slot2/Item");
        pUVar2 = pTVar1.GetComponent<UISprite>();
        this.KGCMELFDOHI.mSpIcon = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Moverange/Group_Slot/Slot2/Counter/Label_Counter");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.KGCMELFDOHI.mLbCount = pUVar3;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Moverange/Group_Slot/Slot2/Tooltip_Position");
        this.KGCMELFDOHI.mTrPos = pTVar1;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Moverange/Group_Slot/Slot2");
        pUVar4 = pTVar1.GetComponent<UIEventTrigger>();
        pLVar7 = pUVar4.onPress;
        EventDelegate.Set(pLVar7, () =>
        {
            TableManager this_00;
            Transform OHJPMCMDAFE;
            ItemTableStr GStack_80;

            OHJPMCMDAFE = this.KGCMELFDOHI.mTrPos;
            this_00 = TableManager.Instance;
            GStack_80 = this_00.GetItemInfo(this.KDFFLNDCDJG._GJNPFACKKMA_k__BackingField.mId);
            this.ShowTooltip(OHJPMCMDAFE, GStack_80);
            return;
        });
        pLVar7 = pUVar4.onRelease;
        EventDelegate.Set(pLVar7, () =>
        {
            UIManager this_00;

            this_00 = UIManager.Instance;
            this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip_Location);
            return;
        });
        this.KGCMELFDOHI.mCount = 1;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Moverange/Group_Slot/Slot2/Counter/Btn_Left");
        pUVar4 = pTVar1.GetComponent<UIEventTrigger>();
        pLVar7 = pUVar4.onPress;
        EventDelegate.Set(pLVar7, () =>
        {
            IEnumerator routine;

            routine = this.StartCounting(false);
            this.StartCoroutine(routine);
            return;
        });
        pLVar7 = pUVar4.onRelease;
        EventDelegate.Set(pLVar7, this.StopAllCoroutines);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Moverange/Group_Slot/Slot2/Counter/Btn_Right");
        pUVar4 = pTVar1.GetComponent<UIEventTrigger>();
        if ((pUVar4) != (null))
        {
            pLVar7 = pUVar4.onPress;
            EventDelegate.Set(pLVar7, () =>
            {
                IEnumerator routine;

                routine = this.StartCounting(true);
                this.StartCoroutine(routine);
                return;
            });
            pLVar7 = pUVar4.onRelease;
            EventDelegate.Set(pLVar7, this.StopAllCoroutines);
            return;
        }
    }

    public void InitSlot(GameObject KPABBBGBLAP, int FGNBLEPEEJI)
    {
        UI_Refinery_Direction_Slot this_01;
        ManufacturingTable GStack_d0;
        ManufacturingTable GStack_80;

        this_01 = KPABBBGBLAP.GetComponent<UI_Refinery_Direction_Slot>();
        var slot = this_01;
        GStack_80 = this.HKEECPFHAGB[FGNBLEPEEJI];
        GStack_d0 = GStack_80;
        this_01.SetData(GStack_d0, () =>
        {
            this.SetSelect(slot);
            return;
        });
        return;
    }

    public void SetFirstSlot()
    {
        GameObject[] pGVar1;
        UI_Refinery_Direction_Slot OMAAIPIHBPC;

        pGVar1 = this.OKANNJAGFLH.Slots;
        OMAAIPIHBPC = pGVar1[0].GetComponent<UI_Refinery_Direction_Slot>();
        this.SetSelect(OMAAIPIHBPC);
        return;
    }

    public bool IsEnoughMat()
    {
        UserInfo this_00;
        ItemObj GVar1;

        this_00 = UserInfo.Instance;
        GVar1 = this_00.GetItemObj(this.KDFFLNDCDJG._GJNPFACKKMA_k__BackingField.mBase_material_id);
        return ((this.KGCMELFDOHI.mCount) * (this.KDFFLNDCDJG._GJNPFACKKMA_k__BackingField.mBase_material_count)) <= (GVar1.mCount);
    }

    public void SetSelect(UI_Refinery_Direction_Slot OMAAIPIHBPC)
    {
        UI_Refinery_Direction_Slot this_00;
        GameObject[] pGVar2;
        TableManager this_01;
        string LNENGBAHBKI;
        UserInfo this_02;
        ItemObj GVar3;
        UILabel pUVar6;
        int uVar7;
        ManufacturingTable GStack_90;

        this.KDFFLNDCDJG = OMAAIPIHBPC;
        uVar7 = 0;
        while (true)
        {
            pGVar2 = this.OKANNJAGFLH.Slots;
            if ((pGVar2.Length) <= (uVar7))
            {
                break;
            }
            pGVar2 = this.OKANNJAGFLH.Slots;
            this_00 = pGVar2[uVar7].GetComponent<UI_Refinery_Direction_Slot>();
            this_00.SetSelect(false);
            uVar7 = (uVar7) + (1);
        }
        this.KDFFLNDCDJG.SetSelect(true);
        pUVar6 = this.CHKJCHGALEM;
        this_01 = TableManager.Instance;
        LNENGBAHBKI = this_01.GetDescription(OMAAIPIHBPC._GJNPFACKKMA_k__BackingField.mManufacturing_title);
        pUVar6.text = LNENGBAHBKI;
        this_02 = UserInfo.Instance;
        GVar3 = this_02.GetItemObj(OMAAIPIHBPC._GJNPFACKKMA_k__BackingField.mBase_material_id);
        this.SetMat(OMAAIPIHBPC._GJNPFACKKMA_k__BackingField.mBase_material_id, OMAAIPIHBPC._GJNPFACKKMA_k__BackingField.mBase_material_count, GVar3.mCount);
        GStack_90 = this.KDFFLNDCDJG._GJNPFACKKMA_k__BackingField;
        this.SetOutput(GStack_90);
        this.KGCMELFDOHI.mCount = 1;
        pUVar6 = this.KGCMELFDOHI.mLbCount;
        pUVar6.text = Inlined.FUN_024e6208(this.KGCMELFDOHI.mCount, "N0");
        this.SetPrice();
        return;
    }

    public void ReceiveMake(Dictionary<string, object> GDCDAPAAKAG)
    {
        UIManager this_01;
        GameObject BGPFPBHEKJL;
        List<EventDelegate> GKMEFHBPPKM;
        
        var receiveData = GDCDAPAAKAG;
        SoundHelper.Play("se_mon_com_light01", 0.0f);
        this_01 = UIManager.Instance;
        this_01.CreateSubUI(UIManager.eSUB_UI.UI_Block);
        BGPFPBHEKJL = this.KBAIKKALGIM.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
        this.KBAIKKALGIM.Play(true);
        GKMEFHBPPKM = this.KBAIKKALGIM.onFinished;
        EventDelegate.Set(GKMEFHBPPKM, () =>
        {
            UIManager this_00;

            this.EndEffect(receiveData);
            this_00 = UIManager.Instance;
            this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Block);
            this._FNFKFOHBIDI_k__BackingField = false;
            return;
        });
        Achievement.Clear(0x17);
        return;
    }

    public void SetMat(int FHNACPOCGOJ, int GOEAKPMCFMJ, int CCCCDKEKCLO)
    {
        int iVar1;
        TableManager pTVar2;
        string pSVar3;
        GameObject pGVar4;
        UIAtlas LNENGBAHBKI;
        UISprite pUVar5;
        UILabel pUVar6;
        CommonRscStr GStack_c0;
        ItemTableStr GStack_a0;
        int iStack_48;
        int iStack_44;

        iStack_44 = CCCCDKEKCLO;
        pTVar2 = TableManager.Instance;
        GStack_a0 = pTVar2.GetItemInfo(FHNACPOCGOJ);
        pUVar6 = this.BCGEIILAKCJ.mLbName;
        pTVar2 = TableManager.Instance;
        pSVar3 = pTVar2.GetDescription(GStack_a0.mNameDescriptionIDStr);
        pUVar6.text = pSVar3;
        pUVar6 = this.BCGEIILAKCJ.mLbCur_notEnough;
        pSVar3 = Inlined.FUN_024e6208(iStack_44, "N0");
        pUVar6.text = pSVar3;
        pUVar6 = this.BCGEIILAKCJ.mLbCur_notEnough;
        pGVar4 = pUVar6.gameObject;
        iVar1 = iStack_44;
        UtilityClass.SetActiveSafe(pGVar4, (iVar1) < (GOEAKPMCFMJ));
        pUVar6 = this.BCGEIILAKCJ.mLbCur_enough;
        pSVar3 = Inlined.FUN_024e6208(iStack_44, "N0"); 
        pUVar6.text = pSVar3;
        pUVar6 = this.BCGEIILAKCJ.mLbCur_enough;
        pGVar4 = pUVar6.gameObject;
        UtilityClass.SetActiveSafe(pGVar4, (GOEAKPMCFMJ) <= (iStack_44));
        pUVar6 = this.BCGEIILAKCJ.mLbNeed;
        iStack_48 = GOEAKPMCFMJ;
        pSVar3 = UtilityClass.StrFormat("/{0}", iStack_48);
        pUVar6.text = pSVar3;
        pTVar2 = TableManager.Instance;
        GStack_c0 = pTVar2.GetCommonRscInfo(GStack_a0.mCommonRscTableId);
        pUVar5 = this.BCGEIILAKCJ.mSpIcon;
        LNENGBAHBKI = UIUtilityClass.LoadAtlas(GStack_c0.mRsc1);
        pUVar5.atlas = LNENGBAHBKI;
        pUVar5 = this.BCGEIILAKCJ.mSpIcon;
        pUVar5.spriteName = GStack_c0.mRsc1_Sprite;
        return;
    }

    public void SetOutput(ManufacturingTable AKIMDIEPAAG)
    {
        int JBNCBFNHGKH;
        UISprite AFGHGGHIJIN;
        AFGHGGHIJIN = this.KGCMELFDOHI.mSpIcon;
        JBNCBFNHGKH = AKIMDIEPAAG.mManufacturing_rsc1_common;
        UIUtilityClass.SetCommonRsc(AFGHGGHIJIN, JBNCBFNHGKH);
        return;
    }

    public void SetPrice()
    {
        string LNENGBAHBKI;
        UILabel this_00;
        int iStack_24;

        iStack_24 = 0;
        this_00 = this.PMMGHCAMOFN;
        iStack_24 = (this.KGCMELFDOHI.mCount) * (this.KDFFLNDCDJG._GJNPFACKKMA_k__BackingField.mManufacturing_price);
        LNENGBAHBKI = Inlined.FUN_024e6208(iStack_24, "N0");
        this_00.text = LNENGBAHBKI;
        return;
    }

    public void ShowTooltip(Transform OHJPMCMDAFE, ItemTableStr IEKHCBHNJPG)
    {
        UIManager this_00;
        UI_Popup_Material_Tooltip_Location this_01;

        this_00 = UIManager.Instance;
        this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip_Location) as UI_Popup_Material_Tooltip_Location;
        this_01.Set_1(OHJPMCMDAFE, IEKHCBHNJPG.mNameStr, IEKHCBHNJPG.mDrop_infoStr);
        return;
    }

    public IEnumerator StartCounting(bool add)
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        int iVar1;
        string LNENGBAHBKI;
        string IPJKHGDPJFJ;
        int iVar3;
        WaitForSeconds pWVar4;
        UI_Refinery_Direction this_00;
        int iVar6;
        int[] pIVar7;
        UILabel pUVar8;
        int iStack_44;
        WaitForSeconds ppWVar5;

        int POALOLKECDL = 0;
        int CHBJCAFAKML = 0;
        bool JCCOCDHHFMF = false;
        int CHFPLJKJKDI = 0;

        while (true)
        {
            iStack_44 = 0;
            this_00 = this;
            if (DKPPOLODFOJ == 1 || DKPPOLODFOJ == 2)
            {
                DKPPOLODFOJ = -(1);
                if ((POALOLKECDL) < ((this_00.GLKIGODHIBP.Length) + (-(1))))
                {
                    POALOLKECDL = (POALOLKECDL) + (1);
                }
            }
            else
            {
                if ((DKPPOLODFOJ) != (0))
                {
                    yield break;
                }
                DKPPOLODFOJ = -(1);
                iVar1 = -(1);
                if ((add) != (false))
                {
                    iVar1 = 1;
                }
                CHBJCAFAKML = iVar1;
                POALOLKECDL = 0;
                JCCOCDHHFMF = true;
                iVar1 = this_00.GetMaximumOutput();
                CHFPLJKJKDI = iVar1;
            }
            pIVar7 = this_00.GLKIGODHIBP;
            iVar6 = pIVar7[POALOLKECDL];
            if ((0) < (iVar6))
            {
                do
                {
                    if ((add) == (false))
                    {
                        iVar3 = this_00.KGCMELFDOHI.mCount;
                        if ((iVar3) < (2))
                        {
                            if ((add) != (false))
                            {
                                iVar3 = this_00.KGCMELFDOHI.mCount;
                                if ((iVar3) < (CHFPLJKJKDI))
                                {
                                    this_00.KGCMELFDOHI.mCount = (CHBJCAFAKML) + (iVar3);
                                    iVar6 = (iVar6) + (-(1));
                                    continue;
                                }
                                if ((JCCOCDHHFMF) != (false))
                                {
                                    if ((add) == (false))
                                    {
                                        if ((iVar3) == (1))
                                        {
                                            this_00.KGCMELFDOHI.mCount = CHFPLJKJKDI;
                                            this_00.StopAllCoroutines();
                                            iVar6 = (iVar6) + (-(1));
                                            continue;
                                        }
                                    }
                                    else if (iVar3 == CHFPLJKJKDI)
                                    {
                                        this_00.KGCMELFDOHI.mCount = 1;
                                        this_00.StopAllCoroutines();
                                    }
                                }
                                iVar6 = (iVar6) + (-(1));
                                continue;
                            }
                            if ((JCCOCDHHFMF) != (false))
                            {
                                if ((add) == (false))
                                {
                                    if ((iVar3) == (1))
                                    {
                                        this_00.KGCMELFDOHI.mCount = CHFPLJKJKDI;
                                        this_00.StopAllCoroutines();
                                        iVar6 = (iVar6) + (-(1));
                                        continue;
                                    }
                                }
                                else if (iVar3 == CHFPLJKJKDI)
                                {
                                    this_00.KGCMELFDOHI.mCount = 1;
                                    this_00.StopAllCoroutines();
                                }
                            }
                            iVar6 = (iVar6) + (-(1));
                            continue;
                        }
                        this_00.KGCMELFDOHI.mCount = (CHBJCAFAKML) + (iVar3);
                    }
                    else
                    {
                        iVar3 = this_00.KGCMELFDOHI.mCount;
                        if ((iVar3) < (CHFPLJKJKDI))
                        {
                            this_00.KGCMELFDOHI.mCount = (CHBJCAFAKML) + (iVar3);
                            iVar6 = (iVar6) + (-(1));
                            continue;
                        }
                        if ((JCCOCDHHFMF) != (false))
                        {
                            if ((add) == (false))
                            {
                                if ((iVar3) == (1))
                                {
                                    this_00.KGCMELFDOHI.mCount = CHFPLJKJKDI;
                                    this_00.StopAllCoroutines();
                                    iVar6 = (iVar6) + (-(1));
                                    continue;
                                }
                            }
                            else if (iVar3 == CHFPLJKJKDI)
                            {
                                this_00.KGCMELFDOHI.mCount = 1;
                                this_00.StopAllCoroutines();
                            }
                        }
                    }
                    iVar6 = (iVar6) + (-(1));
                } while ((iVar6) != (0));
            }
            pUVar8 = this_00.KGCMELFDOHI.mLbCount;
            LNENGBAHBKI = Inlined.FUN_024e6208(this_00.KGCMELFDOHI.mCount, "N0");
            pUVar8.text = LNENGBAHBKI;
            if ((this_00.KDFFLNDCDJG) != (null))
            {
                iStack_44 = (this_00.KGCMELFDOHI.mCount) * (this_00.KDFFLNDCDJG._GJNPFACKKMA_k__BackingField.mBase_material_count);
                pUVar8 = this_00.BCGEIILAKCJ.mLbNeed;
                IPJKHGDPJFJ = Inlined.FUN_024e6208(iStack_44, "N0");
                if ((pUVar8) != (null))
                {
                    pUVar8.text = UtilityClass.StrFormat("/{0}", IPJKHGDPJFJ);
                    this_00.SetPrice();
                    if ((JCCOCDHHFMF) == (false))
                    {
                        ppWVar5 = this_00.DPLMJBPLINL;
                        iVar1 = 2;
                    }
                    else
                    {
                        JCCOCDHHFMF = false;
                        ppWVar5 = this_00.JKDBEEECGMJ;
                        iVar1 = 1;
                    }
                    pWVar4 = ppWVar5;
                    DKPPOLODFOJ = iVar1;
                    HNDLHAEMIJF = pWVar4;
                    yield return HNDLHAEMIJF; continue;
                }
            }
        }
    }

    public int GetMaximumOutput()
    {
        int iVar1;
        int iVar2;
        UserInfo this_00;
        ItemObj GVar3;

        this_00 = UserInfo.Instance;
        GVar3 = this_00.GetItemObj(this.KDFFLNDCDJG._GJNPFACKKMA_k__BackingField.mBase_material_id);
        iVar1 = this.KDFFLNDCDJG._GJNPFACKKMA_k__BackingField.mBase_material_count;
        iVar2 = 0;
        if ((iVar1) != (0))
        {
            iVar2 = (GVar3.mCount) / (iVar1);
        }
        if ((iVar2) < (2))
        {
            iVar2 = 1;
        }
        return iVar2;
    }

    public void EndEffect(Dictionary<string, object> GDCDAPAAKAG)
    {
        bool bVar2;
        int iVar3;
        Dictionary<string, object> pDVar4;
        UserInfo pUVar5;
        List<object> this_00;
        ItemObj EFIHBIMFICB;
        UIManager this_01;
        UI_Refinery_Direction_Result this_02;
        UI_UPGridReuse this_03;
        int index;
        RewardItemObj GVar9;
        RewardItemObj.Item GStack_198;

        bVar2 = GDCDAPAAKAG.ContainsKey("reward_item_obj");
        if (!(bVar2))
        {
            return;
        }
        pDVar4 = GDCDAPAAKAG["reward_item_obj"] as Dictionary<string, object>;
        GVar9 = ServerObjectParser.ParseRewardItemObj(pDVar4, false);
        GStack_198 = GVar9.mReward_item_obj_list[0];
        pUVar5 = UserInfo.Instance;
        pUVar5.AddItemObj(GStack_198.mItemObj);
        bVar2 = GDCDAPAAKAG.ContainsKey("use_item_list");
        if (bVar2)
        {
            this_00 = GDCDAPAAKAG["use_item_list"] as List<object>;
            index = 0;
            while (true)
            {
                iVar3 = this_00.Count;
                if ((iVar3) <= (index))
                {
                    break;
                }
                pDVar4 = this_00[index] as Dictionary<string, object>;
                EFIHBIMFICB = ServerObjectParser.ParseItemObj(pDVar4);
                pUVar5 = UserInfo.Instance;
                pUVar5.UpdateItem(EFIHBIMFICB);
                index = (index) + (1);
            }
        }
        this.SetSelect(this.KDFFLNDCDJG);
        this_03 = this.OKANNJAGFLH;
        iVar3 = this.HKEECPFHAGB.Count;
        this_03.UpdateSlotDatas(iVar3);
        this_01 = UIManager.Instance;
        this_02 = this_01.CreateSubUI(UIManager.eSUB_UI.UI_Refinery_Direction_Result) as UI_Refinery_Direction_Result;
        this_02.SetData(GStack_198.mItemObj);
        return;
    }
}