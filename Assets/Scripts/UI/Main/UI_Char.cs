using Goto;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static EventDelegate;
using static GameDefine;
using static Goto.ToMove;
using static UI_TopInfo;

public class UI_Char : BaseMainUI
{
    private UI_UPGridReuse OKANNJAGFLH;
    private GameDefine.CharacterObj[] FKMGCHPHCGI;
    private GameDefine.CharacterObj[] NFKHINPLFNP;
    private List<int> EJEFAFPMMDD;
    public GameDefine.CharacterObj FNFGNLGLPEC;
    private Dictionary<eTAB, UIToggle> IAEDJENNPEH;
    private UILabel HMGMLAPEKHK;
    private UILabel NINOHNADIDD;
    private UI_Char_3DChar LDJEMDGLINO;
    private GameObject DGFMBNNKEKE;
    private List<GameObject> ANDCCKCDALB;
    private List<GameDefine.CharacterObj> OKOBNJGPJHM;
    private eTAB NIICBCJDHLG;
    private GameDefine.eBEAWAKEN_OPTION GGGJBGHGDBM;
    private UI_CommonSort_Character HMPICALPJKD;
    private GameObject FEPCNIFKADI;
    private UIButton NHFHOFODOOA;
    private GameObject HOAKIPMJDIH;
    private UIButton DCONILLPAKC;
    private UI_ChatBar ILMJFPBPIMB;
    private GameObject NELPNOHAGDB;

    public enum eTAB
    {
        INFO = 0,
        GROW = 1,
        EQUIP = 2,
        MAX = 3
    }

    public UI_Char() : base()
    {
        List<GameObject> this_00;
        List<CharacterObj> this_01;

        this_00 = new();
        this.ANDCCKCDALB = this_00;
        this_01 = new();
        this.OKOBNJGPJHM = this_01;
        return;
    }

    public override void CustomBackFunction()
    {
        ClickBack();
    }

    public void ClickBack()
    {
        bool bVar1;
        UserInfo pUVar2;
        UIManager this_00;

        pUVar2 = UserInfo.Instance;
        pUVar2.ClearAllNewChar();
        pUVar2 = UserInfo.Instance;
        pUVar2.ClearAllNewEquip();
        pUVar2 = UserInfo.Instance;
        pUVar2.ClearAllNewCostume();
        bVar1 = ToReverse.ReverseToBeginnig();
        if (bVar1)
        {
            return;
        }
        this.mIWhisper.Unsubscribe();
        this_00 = UIManager.Instance;
        this_00.GoPrevMainUI();
        return;
    }

    public override void Awake()
    {
        bool bVar2;
        UIManager pUVar3;
        Transform pTVar4;
        UILabel pUVar5;
        TableManager pTVar6;
        UIButton pUVar7;
        UserInfo pUVar9;
        CharacterObj[] pGVar10;
        List<int> pLVar11;
        GameObject pGVar12;
        UI_CommonSort_Character this_01;
        Dictionary<eTAB, UIToggle> pDVar13;
        GameObject pDVar14;
        UILabel CAEALONCJBN;
        UPResourceManager pUVar15;
        GameInfo this_03;
        string a;
        string b;
        UIButton pUVar18;
        UI_ChatBar this_04;
        UI_Char_3DChar this_05;
        SubscribeWhisperBadge this_06;
        List<GameObject> pLVar22;

        pUVar3 = UIManager.Instance;
        bVar2 = pUVar3.IsMoreThanDefaultRatio();
        if (bVar2)
        {
            this.SetDownAnchor();
        }
        base.Awake();
        this.ANDCCKCDALB.Clear();
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("List/Info_UserCharList/Scroll View/Grid/Slot/New");
        UIUtilityClass.SetTextImageSprite(pTVar4);
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Group_Top/Label_Title");
        pUVar5 = pTVar4.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        var pMVar19 = pTVar6.GetDescription("common0018");
        pUVar5.text = pMVar19;
        SetTopInfo();
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Group_Top/Btn_Back");
        pUVar7 = pTVar4.GetComponent<UIButton>();
        EventDelegate.Set(pUVar7.onClick, ClickBack);
        pUVar9 = UserInfo.Instance;
        pMVar19 = null;
        pGVar10 = pUVar9.GetCharObjs();
        this.FKMGCHPHCGI = pGVar10;
        pGVar10 = GetNotAwakenFloras();
        this.NFKHINPLFNP = pGVar10;
        pUVar9 = UserInfo.Instance;
        pLVar11 = pUVar9.GetNewChars();
        this.EJEFAFPMMDD = pLVar11;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("List/Info_UserCharList/Scroll View/Grid");
        var pUVar7_gr = pTVar4.GetComponent<UI_UPGridReuse>();
        this.OKANNJAGFLH = pUVar7_gr;
        pUVar7_gr.InitSlots<UI_CharSlot>(InitSlot);
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("List/Info_UserCharList/Button_Sort@Old01");
        pGVar12 = pTVar4.gameObject;
        pGVar12.SetActive(false);
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("List/Info_UserCharList/Button_Sort");
        pGVar12 = pTVar4.gameObject;
        this_01 = pGVar12.AddComponent<UI_CommonSort_Character>();
        this.HMPICALPJKD = this_01;
        this_01.Init(RefreshChars, GameDefine.ECHARACTER_MATERIAL_TYPE.NONE, string.Empty);
        pGVar12 = this.HMPICALPJKD.gameObject;
        pGVar12.SetActive(true);
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("List/Info_UserCharList/Label_title/Count/Label_Count");
        pUVar5 = pTVar4.GetComponent<UILabel>();
        this.NINOHNADIDD = pUVar5;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("List/Info_UserCharList/Label_title");
        pUVar5 = pTVar4.GetComponent<UILabel>();
        this.HMGMLAPEKHK = pUVar5;
        pTVar6 = TableManager.Instance;
        pMVar19 = pTVar6.GetDescription("common0018");
        pUVar5.text = pMVar19;
        this.SetCharNum();
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("UI_Tab");
        pMVar19 = null;
        pGVar12 = pTVar4.gameObject;
        this.DGFMBNNKEKE = pGVar12;
        pDVar13 = this.InitTabs();
        this.IAEDJENNPEH = pDVar13;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("List/Info_UserCharList/Label_title/Count/Button_plus");
        pUVar7 = pTVar4.GetComponent<UIButton>();
        pLVar22 = this.ANDCCKCDALB;
        pDVar14 = pUVar7.gameObject;
        pLVar22.Add(pDVar14);
        pLVar22 = this.ANDCCKCDALB;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("List/Info_UserCharList/Button_Sort/Icon");
        pDVar14 = pTVar4.gameObject;
        pLVar22.Add(pDVar14);
        pLVar22 = this.ANDCCKCDALB;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("List/Info_UserCharList/Button_Sort/Background");
        pDVar14 = pTVar4.gameObject;
        pLVar22.Add(pDVar14);
        pLVar22 = this.ANDCCKCDALB;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("List/Info_UserCharList/Button_Sort/Btn_Text_Bg");
        pDVar14 = pTVar4.gameObject;
        pLVar22.Add(pDVar14);
        pLVar22 = this.ANDCCKCDALB;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("List/Info_UserCharList/Button_Sort/Label");
        pDVar14 = pTVar4.gameObject;
        pLVar22.Add(pDVar14);
        EventDelegate.Set(pUVar7.onClick, () =>
        {
            bool bVar1;
            TableManager pTVar2;
            CommonMessageBox this_00;
            string NIALLLEJJJA;

            pTVar2 = TableManager.Instance;
            bVar1 = pTVar2.IsBlockedFunctionControl("CharSlotExpand");
            if (!(bVar1))
            {
                ClickSlotExpand(new());
                return;
            }
            this_00 = CommonMessageBox.Instance;
            pTVar2 = TableManager.Instance;
            NIALLLEJJJA = pTVar2.GetDescription("common_msg0052");
            this_00.ShowOk(NIALLLEJJJA, string.Empty, string.Empty, null);
            return;
        });
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Group_Font_Test/Label_Bold");
        pGVar12 = pTVar4.gameObject;
        pUVar5 = pGVar12.GetComponent<UILabel>();
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Group_Font_Test/Label_Medium");
        pGVar12 = pTVar4.gameObject;
        CAEALONCJBN = pGVar12.GetComponent<UILabel>();
        pUVar15 = UPResourceManager.Instance;
        pUVar15.AddRebuildFont(pUVar5);
        pUVar15 = UPResourceManager.Instance;
        pUVar15.ResetRebuildFont(pUVar5);
        this_03 = GameInfo.Instance;
        a = this_03.CurrentLanguage;
        b = GameDefine.ELANGUAGE_TYPE.Japanese.ToString();
        bVar2 = a != b;
        if (bVar2)
        {
            pUVar15 = UPResourceManager.Instance;
            pUVar15.ResetRebuildFont(CAEALONCJBN);
            pUVar15 = UPResourceManager.Instance;
            pUVar15.AddRebuildFont(CAEALONCJBN);
        }
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Btn_chat");
        pUVar18 = pTVar4.GetComponent<UIButton>();
        this.NHFHOFODOOA = pUVar18;
        EventDelegate.Set(pUVar18.onClick, () => {
            ChatManager this_00;
            this_00 = ChatManager.Instance;
            this_00.OpenMainUI();
            return;
        });
        pTVar4 = this.NHFHOFODOOA.transform;
        pTVar4 = pTVar4.Find("Background/Badge");
        pGVar12 = pTVar4.gameObject;
        this.NELPNOHAGDB = pGVar12;
        pUVar3 = UIManager.Instance;
        this_04 = pUVar3.CreateSubUI(UIManager.eSUB_UI.UI_ChatBar) as UI_ChatBar;
        this.ILMJFPBPIMB = this_04;
        pTVar4 = this.NHFHOFODOOA.transform;
        this_04.Init(pTVar4);
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Group_Chat_Front");
        pGVar12 = pTVar4.gameObject;
        this.HOAKIPMJDIH = pGVar12;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Group_Chat_Front/Btn_chat");
        pUVar18 = pTVar4.GetComponent<UIButton>();
        this.DCONILLPAKC = pUVar18;
        EventDelegate.Set(pUVar18.onClick, () => {
            ChatManager this_00;

            this_00 = ChatManager.Instance;
            this_00.OpenMainUI();
            return;
        });
        pTVar4 = this.transform;
        if ((pTVar4) != (null))
        {
            pTVar4 = pTVar4.Find("3DChar");
            pGVar12 = pTVar4.gameObject;
            this_05 = pGVar12.AddComponent<UI_Char_3DChar>();
            this.LDJEMDGLINO = this_05;
            this_05.Init();
            this.SetPreload();
            pGVar12 = this.NELPNOHAGDB;
            this_06 = new(pGVar12);
            this.mIWhisper = this_06;
            pTVar4 = this.transform;
            if ((pTVar4) != (null))
            {
                pTVar4 = pTVar4.Find("3DChar/Position");
                if ((pTVar4) != (null))
                {
                    pGVar12 = pTVar4.gameObject;
                    this.FEPCNIFKADI = pGVar12;
                    return;
                }
            }
        }
    }

    public Dictionary<eTAB, UIToggle> InitTabs()
    {
        Dictionary<eTAB, UIToggle> this_01;
        Transform pTVar1;
        UILabel pUVar4;
        TableManager pTVar5;
        string pSVar6;
        UIToggle pUVar7;

        this_01 = new();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("UI_Tab/Btn_Tab1");
        var pOVar2 = pTVar1.GetComponent<UIToggle>();
        EventDelegate.Add(pOVar2.onChange, () =>
        {
            bool bVar1;
            UIManager this_00;

            bVar1 = pOVar2.value;
            if (bVar1)
            {
                this.ShowArea(UI_Char.eTAB.INFO);
                return;
            }
            this_00 = UIManager.Instance;
            this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Info);
            return;
        });
        pTVar1 = pOVar2.transform;
        pTVar1 = pTVar1.Find("Checkmark/Label");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("guardianmanage_0005");
        pUVar4.text = pSVar6;
        pTVar1 = pOVar2.transform;
        pTVar1 = pTVar1.Find("Background/Label");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("guardianmanage_0005");
        pUVar4.text = pSVar6;
        this_01.Add(eTAB.INFO, pOVar2);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("UI_Tab/Btn_Tab2");
        var pOVar2_1 = pTVar1.GetComponent<UIToggle>();
        EventDelegate.Add(pOVar2_1.onChange, () =>
        {
            bool bVar1;
            UIManager this_00;

            bVar1 = pOVar2_1.value;
            if (bVar1)
            {
                this.ShowArea(UI_Char.eTAB.GROW);
                return;
            }
            this_00 = UIManager.Instance;
            this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Grow);
            return;
        });
        pTVar1 = pOVar2_1.transform;
        pTVar1 = pTVar1.Find("Checkmark/Label");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("guardianmanage_0128");
        pUVar4.text = pSVar6;
        pTVar1 = pOVar2_1.transform;
        pTVar1 = pTVar1.Find("Background/Label");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("guardianmanage_0128");
        pUVar4.text = pSVar6;
        this_01.Add(eTAB.GROW, pOVar2_1);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("UI_Tab/Btn_Tab3");
        pUVar7 = pTVar1.GetComponent<UIToggle>();
        EventDelegate.Add(pUVar7.onChange, () =>
        {
            bool bVar1;
            UIManager this_00;

            bVar1 = pUVar7.value;
            if (bVar1)
            {
                this.ShowArea(UI_Char.eTAB.EQUIP);
                return;
            }
            this_00 = UIManager.Instance;
            this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Equip);
            return;
        });
        pTVar1 = pUVar7.transform;
        pTVar1 = pTVar1.Find("Checkmark/Label");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("equipment00");
        pUVar4.text = pSVar6;
        pTVar1 = pUVar7.transform;
        pTVar1 = pTVar1.Find("Background/Label");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("equipment00");
        pUVar4.text = pSVar6;
        this_01.Add(eTAB.EQUIP, pUVar7);
        return this_01;
    }

    public void SelectRepresentativeChar()
    {
        UserInfo this_00;
        UserInfo this_01;
        CharacterObj EANLOPNHBIE;
        CharacterObj GStack_278;
        CharacterObj GStack_1b8;
        UserInfoObj GStack_f8;

        this_00 = UserInfo.Instance;
        this_01 = UserInfo.Instance;
        GStack_f8 = this_01.UserInfoObj;
        GStack_1b8 = this_00.GetCharObj(GStack_f8.mRepresentative);
        GStack_278 = GStack_1b8;
        EANLOPNHBIE = GStack_278;
        this.SetSelectedChar(EANLOPNHBIE, true);
        this.Refresh_1();
        return;
    }

    public void Refresh_1()
    {
        GameDefine.ESORT_ORDER LGEMNOIOBAB;
        GameDefine.ESORT_DIRECTION NJCBOPDJKFA;
        UserInfo pUVar1;

        pUVar1 = UserInfo.Instance;
        LGEMNOIOBAB = pUVar1.LoadSortOrder(GameDefine.ECHARACTER_MATERIAL_TYPE.NONE);
        pUVar1 = UserInfo.Instance;
        NJCBOPDJKFA = pUVar1.LoadSortDirection(GameDefine.ECHARACTER_MATERIAL_TYPE.NONE);
        this.RefreshChars(LGEMNOIOBAB, NJCBOPDJKFA);
        this.SetCharNum();
        this.RefreshArea();
        return;
    }

    public void RefreshArea()
    {
        bool bVar1;
        UIToggle pUVar2;
        eTAB OJONMFMKKMO;

        pUVar2 = this.IAEDJENNPEH[eTAB.INFO];
        bVar1 = pUVar2.value;
        if (bVar1)
        {
            OJONMFMKKMO = UI_Char.eTAB.INFO;
        }
        else
        {
            pUVar2 = this.IAEDJENNPEH[eTAB.GROW];
            bVar1 = pUVar2.value;
            if (bVar1)
            {
                OJONMFMKKMO = eTAB.GROW;
            }
            else
            {
                pUVar2 = this.IAEDJENNPEH[eTAB.EQUIP];
                bVar1 = pUVar2.value;
                if (!(bVar1))
                {
                    return;
                }
                OJONMFMKKMO = eTAB.EQUIP;
            }
        }
        this.ShowArea(OJONMFMKKMO);
        return;
    }

    public void RefreshChars(GameDefine.ESORT_ORDER LGEMNOIOBAB, GameDefine.ESORT_DIRECTION NJCBOPDJKFA)
    {
        bool bVar1;
        UserInfo pUVar2;
        List<int> pLVar3;
        CharacterObj[] pGVar4;
        bool uVar7;
        UIToggle pUVar10;
        UPCrashReport this_00;
        string pSVar11;
        CharacterObj EANLOPNHBIE;
        Dictionary<eTAB, UIToggle> this_01;
        ActionPack TVar14;
        CharacterObj GStack_1c8;
        CharacterObj aEStack_108;

        pUVar2 = UserInfo.Instance;
        pLVar3 = pUVar2.GetNewChars();
        this.EJEFAFPMMDD = pLVar3;
        pUVar2 = UserInfo.Instance;
        pGVar4 = pUVar2.GetSortedChars(LGEMNOIOBAB, NJCBOPDJKFA, false, false, null, GameDefine.ELEGEND_CHAR_TYPE.NORMAL);
        this.FKMGCHPHCGI = pGVar4;
        this.OKANNJAGFLH.UpdateSlotDatas((pGVar4.Length) + (1));
        aEStack_108 = new();
        uVar7 = this.FNFGNLGLPEC.Equals(aEStack_108);
        if (!uVar7 && CheckSelectedCharInList())
        {
            return;
        }
        if ((0) < (this.FKMGCHPHCGI.Length))
        {
            pGVar4 = this.FKMGCHPHCGI;
            GStack_1c8 = pGVar4[0];
            EANLOPNHBIE = GStack_1c8;
            this.SetSelectedChar(EANLOPNHBIE, true);
        }
        TVar14 = ToMove.GetData();
        var local_44 = (eTAB) TVar14.mValue1;
        bVar1 = this.IAEDJENNPEH.ContainsKey(local_44);
        this_01 = this.IAEDJENNPEH;
        if (bVar1)
        {
            pUVar10 = this_01[local_44];
            pUVar10.value = true;
        }
        else
        {
            pUVar10 = this_01[0];
            pUVar10.value = true;
            this_00 = UPCrashReport.Instance;
            pSVar11 = local_44.ToString();
            pSVar11 = string.Concat("UI_Char tab type is not in dictionary : ", pSVar11);
            this_00.RequestCrashReport(pSVar11);
        }
        return;
    }

    public void SetCharNum()
    {
        UserInfo this_00;
        string LNENGBAHBKI;
        UILabel this_01;
        UserInfoObj GStack_108;
        int local_38;

        this_01 = this.NINOHNADIDD;
        var local_34 = this.FKMGCHPHCGI.Length;
        this_00 = UserInfo.Instance;
        GStack_108 = this_00.UserInfoObj;
        local_38 = GStack_108.mCharSlotNum;
        LNENGBAHBKI = UtilityClass.StrFormat("{0}/{1}", local_34.ToString(), local_38.ToString());
        this_01.text = LNENGBAHBKI;
        return;
    }

    public void SetDownAnchor()
    {
        Transform pTVar1;
        UIWidget pUVar2;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("List/Info_UserCharList");
        pUVar2 = pTVar1.GetComponent<UIWidget>();
        if (pUVar2.topAnchor != null)
        {
            pUVar2.topAnchor.absolute -= 40;
            return;
        }
    }

    public void SetSelectedChar(CharacterObj EANLOPNHBIE, bool HPGGBLNDMAN)
    {
        bool uVar3;
        IEnumerator routine;
        CharacterObj GStack_1c0;
        CharacterObj aEStack_100;

        aEStack_100 = new();
        uVar3 = EANLOPNHBIE.Equals(aEStack_100);
        if (!uVar3)
        {
            this.FNFGNLGLPEC = EANLOPNHBIE;
            GStack_1c0 = EANLOPNHBIE;
            routine = this.Set3dChar(GStack_1c0, HPGGBLNDMAN);
            this.StartCoroutine(routine);
        }
        else
        {
            this.FNFGNLGLPEC = new();
        }
        if ((this.FKMGCHPHCGI) != (null))
        {
            if ((this.OKANNJAGFLH) != (null))
            {
                this.OKANNJAGFLH.UpdateSlotDatas((this.FKMGCHPHCGI.Length) + (1));
                return;
            }
        }
    }

    public IEnumerator Set3dChar(CharacterObj charObj, bool bRefresh3dChar)
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        bool bVar1;
        UI_Char_3DChar this_00;
        CharacterObj GStack_1b0;
        CharacterObj auStack_f0;

        while (true)
        {
            if ((DKPPOLODFOJ) == (1))
            {
                DKPPOLODFOJ = -(1);
                this_00 = this.LDJEMDGLINO;
                auStack_f0 = charObj;
                bVar1 = bRefresh3dChar;
                GStack_1b0 = auStack_f0;
                this_00.SetCharInfo(GStack_1b0, (bVar1) != (false));
            }
            else if (DKPPOLODFOJ == 0)
            {
                HNDLHAEMIJF = null;
                DKPPOLODFOJ = 1;
                yield return HNDLHAEMIJF; continue;
            }
            yield break;
        }
    }

    public void ShowArea(eTAB OJONMFMKKMO)
    {
        bool bVar2;
        UIManager pUVar3;
        UI_Char_Info this_00;
        UI_Char_Grow this_01;
        UI_Char_Equip this_02;
        GameObject this_03;
        Transform this_04;
        Transform value;
        CharacterObj GStack_340;
        CharacterObj GStack_280;
        CharacterObj GStack_1c0;
        CharacterObj local_100;

        this.SetMode(GameDefine.eBEAWAKEN_OPTION.SINGLE);
        pUVar3 = UIManager.Instance;
        pUVar3.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Awaken_Flora);
        pUVar3 = UIManager.Instance;
        pUVar3.DeleteSubUI(UIManager.eSUB_UI.UI_Collection_Effect_Popup_Cha);
        pUVar3 = UIManager.Instance;
        pUVar3.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Conversion_Popup);
        this.NIICBCJDHLG = OJONMFMKKMO;
        if ((OJONMFMKKMO) == (UI_Char.eTAB.EQUIP))
        {
            pUVar3 = UIManager.Instance;
            this_02 = pUVar3.GetSubUI(UIManager.eSUB_UI.UI_Char_Equip) as UI_Char_Equip;
            bVar2 = this_02 == null;
            if (bVar2)
            {
                pUVar3 = UIManager.Instance;
                this_02 = pUVar3.CreateSubUI(UIManager.eSUB_UI.UI_Char_Equip) as UI_Char_Equip;
                local_100 = this.FNFGNLGLPEC;
            }
            else
            {
                local_100 = this.FNFGNLGLPEC;
            }
            GStack_340 = local_100;
            this_02.SetData(GStack_340);
        }
        else if (OJONMFMKKMO == UI_Char.eTAB.GROW)
        {
            pUVar3 = UIManager.Instance;
            this_01 = pUVar3.GetSubUI(UIManager.eSUB_UI.UI_Char_Grow) as UI_Char_Grow;
            bVar2 = this_01 == null;
            if (bVar2)
            {
                pUVar3 = UIManager.Instance;
                this_01 = pUVar3.CreateSubUI(UIManager.eSUB_UI.UI_Char_Grow) as UI_Char_Grow;
                local_100 = this.FNFGNLGLPEC;
            }
            else
            {
                local_100 = this.FNFGNLGLPEC;
            }
            GStack_280 = local_100;
            this_01.SetData(GStack_280);
        }
        else if (OJONMFMKKMO == UI_Char.eTAB.INFO)
        {
            pUVar3 = UIManager.Instance;
            this_00 = pUVar3.GetSubUI(UIManager.eSUB_UI.UI_Char_Info) as UI_Char_Info;
            bVar2 = this_00 == null;
            if (bVar2)
            {
                pUVar3 = UIManager.Instance;
                this_00 = pUVar3.CreateSubUI(UIManager.eSUB_UI.UI_Char_Info) as UI_Char_Info;
            }
            this_03 = this_00.gameObject;
            this_04 = this_03.transform;
            value = this.transform;
            this_04.parent = value;
            local_100 = this.FNFGNLGLPEC;
            GStack_1c0 = local_100;
            this_00.SetData(GStack_1c0);
        }
        return;
    }

    public void SetMode(GameDefine.eBEAWAKEN_OPTION PKJFIJEKMBF)
    {
        string ppSVar1;
        GameDefine.ESORT_DIRECTION GVar2;
        GameDefine.ESORT_ORDER LGEMNOIOBAB;
        int iVar3;
        TableManager this_00;
        CharacterObj[] pGVar5;
        UserInfo pUVar7;
        GameObject BGPFPBHEKJL;
        int index;
        UILabel pUVar8;
        List<CharacterObj> this_01;
        UI_CommonSort_Character pUVar9;
        string pSVar10;

        this.GGGJBGHGDBM = PKJFIJEKMBF;
        pUVar8 = this.HMGMLAPEKHK;
        ppSVar1 = "common0018";
        if ((PKJFIJEKMBF) != (GameDefine.eBEAWAKEN_OPTION.SINGLE))
        {
            ppSVar1 = "guardianmanage_0090";
        }
        pSVar10 = ppSVar1;
        this_00 = TableManager.Instance;
        var pMVar4 = this_00.GetDescription(pSVar10);
        pUVar8.text = pMVar4;
        if ((PKJFIJEKMBF) == (GameDefine.eBEAWAKEN_OPTION.SINGLE))
        {
            this.SetCharNum();
            pUVar9 = this.HMPICALPJKD;
            pUVar9.Init(RefreshChars, GameDefine.ECHARACTER_MATERIAL_TYPE.NONE, string.Empty);
            this.OKANNJAGFLH.UpdateSlotDatas((this.FKMGCHPHCGI.Length) + (1));
            pUVar7 = UserInfo.Instance;
            LGEMNOIOBAB = pUVar7.LoadSortOrder(GameDefine.ECHARACTER_MATERIAL_TYPE.NONE);
            pUVar7 = UserInfo.Instance;
            GVar2 = pUVar7.LoadSortDirection(GameDefine.ECHARACTER_MATERIAL_TYPE.NONE);
            this.RefreshChars(LGEMNOIOBAB, GVar2);
        }
        else
        {
            this_01 = this.OKOBNJGPJHM;
            this_01.Clear();
            pGVar5 = GetNotAwakenFloras();
            pUVar8 = this.NINOHNADIDD;
            this.NFKHINPLFNP = pGVar5;
            var local_44 = pGVar5.Length;
            pSVar10 = UtilityClass.StrFormat("{0}", local_44.ToString());
            pUVar8.text = pSVar10;
            pUVar9 = this.HMPICALPJKD;
            pUVar9.Init(RefreshFloras, GameDefine.ECHARACTER_MATERIAL_TYPE.NONE, string.Empty);
            this.OKANNJAGFLH.UpdateSlotDatas(this.NFKHINPLFNP.Length);
            pUVar7 = UserInfo.Instance;
            var tGVar2 = pUVar7.LoadSortOrder(GameDefine.ECHARACTER_MATERIAL_TYPE.NONE);
            pUVar7 = UserInfo.Instance;
            GVar2 = pUVar7.LoadSortDirection(GameDefine.ECHARACTER_MATERIAL_TYPE.NONE);
            this.RefreshFloras(tGVar2, GVar2);
        }
        this.HMPICALPJKD.ColliderOnOff((PKJFIJEKMBF) == (GameDefine.eBEAWAKEN_OPTION.SINGLE));
        index = 0;
        while (true)
        {
            iVar3 = this.ANDCCKCDALB.Count;
            if ((iVar3) <= (index))
            {
                break;
            }
            BGPFPBHEKJL = this.ANDCCKCDALB[index];
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, (PKJFIJEKMBF) == (GameDefine.eBEAWAKEN_OPTION.SINGLE));
            index = (index) + (1);
        }
        return;
    }

    public void RefreshFloras(GameDefine.ESORT_ORDER LGEMNOIOBAB, GameDefine.ESORT_DIRECTION NJCBOPDJKFA)
    {
        UserInfo this_00;
        CharacterObj[] pGVar1;
        List<CharacterObj> this_01;
        TableManager this_02;
        uint uVar3;
        CharacterObj auStack_1e0;
        CharacterTableStr auStack_120;

        this_00 = UserInfo.Instance;
        pGVar1 = this_00.GetSortedChars(GameDefine.ESORT_ORDER.GRADE, NJCBOPDJKFA, true, false, null, GameDefine.ELEGEND_CHAR_TYPE.NORMAL);
        this_01 = new();
        uVar3 = 0;
        while (true)
        {
            if ((pGVar1.Length) <= (uVar3))
            {
                break;
            }
            this_02 = TableManager.Instance;
            auStack_120 = this_02.GetCharacterTable(pGVar1[uVar3].mID);
            if (auStack_120.mMaterial_type == EMATERIAL_TYPE.ENCHANT)
            {
                if ((pGVar1[uVar3].mAwaken) != (1))
                {
                    if ((pGVar1[uVar3].mIs_lock) == (false))
                    {
                        if ((pGVar1[uVar3].mExpeditionState) == (0))
                        {
                            auStack_1e0 = pGVar1[uVar3];
                            var auStack_120_o = auStack_1e0;
                            this_01.Add(auStack_120_o);
                        }
                    }
                }
            }
            uVar3 = (uVar3) + (1);
        }
        pGVar1 = this_01.ToArray();
        this.NFKHINPLFNP = pGVar1;
        if ((pGVar1) != (null))
        {
            if ((this.OKANNJAGFLH) != (null))
            {
                this.OKANNJAGFLH.UpdateSlotDatas(pGVar1.Length);
                return;
            }
        }
    }

    public bool CheckSelectedCharInList()
    {
        bool bVar1;
        UserInfo this_00;

        this_00 = UserInfo.Instance;
        bVar1 = this_00.HasChar(this.FNFGNLGLPEC.mUID);
        return bVar1;
    }

    public CharacterObj[] GetNotAwakenFloras()
    {
        List<CharacterObj> this_00;
        UserInfo this_01;
        CharacterObj[] pGVar1;
        TableManager this_02;
        uint uVar3;
        CharacterObj auStack_1e0;
        CharacterTableStr auStack_120;

        this_00 = new();
        this_01 = UserInfo.Instance;
        pGVar1 = this_01.GetCharObjs();
        uVar3 = 0;
        do
        {
            if ((pGVar1.Length) <= (uVar3))
            {
                pGVar1 = this_00.ToArray();
                return pGVar1;
            }
            this_02 = TableManager.Instance;
            auStack_120 = this_02.GetCharacterTable(pGVar1[uVar3].mID);
            if (auStack_120.mMaterial_type == EMATERIAL_TYPE.ENCHANT)
            {
                if ((pGVar1[uVar3].mAwaken) != (1))
                {
                    if ((pGVar1[uVar3].mIs_lock) == (false))
                    {
                        if ((pGVar1[uVar3].mExpeditionState) == (0))
                        {
                            auStack_1e0 = pGVar1[uVar3];
                            var auStack_120_o = auStack_1e0;
                            this_00.Add(auStack_120_o);
                        }
                    }
                }
            }
            uVar3 = (uVar3) + (1);
        } while (true);
    }

    public void SetTopInfo()
    {
        UIManager this_00;
        UI_TopInfo this_01;
        eGOODS[] MKIHBKGJBNC;

        this_00 = UIManager.Instance;
        this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_TopInfo) as UI_TopInfo;
        MKIHBKGJBNC = new eGOODS[2];
        MKIHBKGJBNC[1] = UI_TopInfo.eGOODS.CASH;
        this_01.ShowOtherType(MKIHBKGJBNC);
        return;
    }

    public void InitSlot(GameObject KPABBBGBLAP, int FGNBLEPEEJI)
    {
        CharacterObj pGVar1;
        bool bVar2;
        UI_CharSlot pUVar3;
        bool uVar9;
        List<int> this_02;
        CharacterObj[] pGVar12;
        CharacterObj GStack_420;
        CharacterObj GStack_360;
        CharacterObj GStack_2a0;
        CharacterObj GStack_1e0;
        CharacterObj aEStack_120;

        pUVar3 = KPABBBGBLAP.GetComponent<UI_CharSlot>();
        // this_00 -> pUVar3
        if ((this.GGGJBGHGDBM) != (0))
        {
            pGVar12 = this.NFKHINPLFNP;
            aEStack_120 = pGVar12[FGNBLEPEEJI];
            GStack_360 = aEStack_120;
            pUVar3.SetData(GStack_360, ClickAddToAwakenList, ShowPlayerInfo);
            pUVar3.SetNew(false);
            pUVar3.SetSelecting(false);
            pUVar3.SetDimmed(false);
            pGVar12 = this.NFKHINPLFNP;
            GStack_420 = pGVar12[FGNBLEPEEJI];
            bVar2 = this.IsExists(GStack_420);
            pUVar3.SetSelectingNumber(bVar2, 2);
            return;
        }
        pUVar3.SetSelectingNumber(false, 2);
        if ((this.FKMGCHPHCGI.Length) == (FGNBLEPEEJI))
        {
            aEStack_120 = new();
            GStack_2a0 = aEStack_120;
            pUVar3.SetData(GStack_2a0, ClickSlotExpand, null);
            pUVar3.SetNew(false);
            bVar2 = true;
        }
        else
        {
            pGVar12 = this.FKMGCHPHCGI;
            aEStack_120 = pGVar12[FGNBLEPEEJI];
            GStack_1e0 = aEStack_120;
            pUVar3.SetData(GStack_1e0, ClickChar, ShowPlayerInfo);
            this_02 = this.EJEFAFPMMDD;
            bVar2 = this_02.Exists((LGMPNDOONNL) => (pUVar3._HJFDJPOFPHH_k__BackingField.mUID) == (LGMPNDOONNL));
            pUVar3.SetNew(bVar2);
            bVar2 = false;
        }
        pUVar3.SetPlus(bVar2);
        pGVar1 = this.FNFGNLGLPEC;
        aEStack_120 = new();
        uVar9 = pGVar1.Equals(aEStack_120);
        if (!uVar9)
        {
            aEStack_120 = pUVar3._HJFDJPOFPHH_k__BackingField;
            uVar9 = pGVar1.Equals(aEStack_120);
            if (uVar9)
            {
                pUVar3.SetSelecting(true);
                return;
            }
        }
        pUVar3.SetSelecting(false);
        pUVar3.SetSelectingNumber(false, 2);
        return;
    }

    public bool IsExists(CharacterObj EANLOPNHBIE)
    {
        bool bVar1;
        List<CharacterObj> this_02;
        CharacterObj auStack_f0;

        auStack_f0 = EANLOPNHBIE;
        this_02 = this.OKOBNJGPJHM;
        // auStack_f0
        bVar1 = this_02.Exists((LGMPNDOONNL) => (LGMPNDOONNL.mUID) == (auStack_f0.mUID));
        return bVar1;
    }

    public void ClickAddToAwakenList(CharacterObj EANLOPNHBIE)
    {
        bool bVar2;
        int iVar3;
        TableManager pTVar5;
        IEnumerator routine;
        UIManager pUVar7;
        UI_Char_Awaken_Flora this_00;
        int index;
        List<CharacterObj> pLVar9;
        GameTableDataStr GVar10;
        CharacterTableStr GStack_358;
        CharacterTableStr GStack_2a0;
        CharacterObj GStack_1e0;

        GStack_1e0 = EANLOPNHBIE;
        bVar2 = this.IsExists(GStack_1e0);
        if (bVar2)
        {
            pLVar9 = this.OKOBNJGPJHM;
            var auStack_120 = EANLOPNHBIE;
            pLVar9.Remove(auStack_120);
            pTVar5 = TableManager.Instance;
            var auStack_120_1 = pTVar5.GetCharacterTable(EANLOPNHBIE.mID);
            var grade = auStack_120_1.mGrade;
            pLVar9 = this.OKOBNJGPJHM;
            bVar2 = pLVar9.Exists((LGMPNDOONNL) =>
            {
                TableManager this_00;
                CharacterTableStr GStack_e8;
                this_00 = TableManager.Instance;
                GStack_e8 = this_00.GetCharacterTable(LGMPNDOONNL.mID);
                return (grade) < (GStack_e8.mGrade);
            });
            if (!(bVar2))
            {
                var biggestGrade = 0;
                index = 0;
                EANLOPNHBIE = this.FNFGNLGLPEC;
                while (true)
                {
                    iVar3 = this.OKOBNJGPJHM.Count;
                    if ((iVar3) <= (index))
                    {
                        break;
                    }
                    pTVar5 = TableManager.Instance;
                    auStack_120 = this.OKOBNJGPJHM[index];
                    GStack_2a0 = pTVar5.GetCharacterTable(auStack_120.mID);
                    biggestGrade = GStack_2a0.mGrade;
                    pLVar9 = this.OKOBNJGPJHM;
                    bVar2 = pLVar9.Exists((LGMPNDOONNL) =>
                    {
                        TableManager this_00;
                        CharacterTableStr GStack_e8;
                        this_00 = TableManager.Instance;
                        GStack_e8 = this_00.GetCharacterTable(LGMPNDOONNL.mID);
                        return (biggestGrade) < (GStack_e8.mGrade);
                    });
                    if (!(bVar2))
                    {
                        auStack_120 = this.OKOBNJGPJHM[index];
                        EANLOPNHBIE = auStack_120;
                    }
                    index = (index) + (1);
                }
                auStack_120 = EANLOPNHBIE;
                routine = this.Set3dChar(auStack_120, true);
                this.StartCoroutine(routine);
            }
        }
        else
        {
            iVar3 = this.OKOBNJGPJHM.Count;
            pTVar5 = TableManager.Instance;
            GVar10 = pTVar5.GetGameInfo(0x495d6, 0);
            if ((GVar10.mValue01) <= (iVar3))
            {
                return;
            }
            pLVar9 = this.OKOBNJGPJHM;
            var auStack_120 = EANLOPNHBIE;
            pLVar9.Add(auStack_120);
            pTVar5 = TableManager.Instance;
            var auStack_120_1 = pTVar5.GetCharacterTable(EANLOPNHBIE.mID);
            pTVar5 = TableManager.Instance;
            GStack_358 = pTVar5.GetCharacterTable(this.FNFGNLGLPEC.mID);
            if ((auStack_120_1.mGrade) <= (GStack_358.mGrade))
            {
                iVar3 = this.OKOBNJGPJHM.Count;
                if ((iVar3) != (1))
                {
                    goto LAB_019a5970;
                }
            }
            this.FNFGNLGLPEC = EANLOPNHBIE;
            auStack_120 = EANLOPNHBIE;
            routine = this.Set3dChar(auStack_120, true);
            this.StartCoroutine(routine);
        }
    LAB_019a5970:
        pUVar7 = UIManager.Instance;
        this_00 = pUVar7.GetSubUI(UIManager.eSUB_UI.UI_Char_Awaken_Flora) as UI_Char_Awaken_Flora;
        bVar2 = this_00 == null;
        if (bVar2)
        {
            pUVar7 = UIManager.Instance;
            this_00 = pUVar7.CreateSubUI(UIManager.eSUB_UI.UI_Char_Awaken_Flora) as UI_Char_Awaken_Flora;
            pLVar9 = this.OKOBNJGPJHM;
            this_00.SetCheckedFlora(pLVar9);
            if ((this.OKANNJAGFLH) != (null))
            {
                this.OKANNJAGFLH.UpdateSlotDatas(this.NFKHINPLFNP.Length);
                return;
            }
        }
        else
        {
            pLVar9 = this.OKOBNJGPJHM;
            if ((this_00) != (null))
            {
                this_00.SetCheckedFlora(pLVar9);
                if ((this.OKANNJAGFLH) != (null))
                {
                    this.OKANNJAGFLH.UpdateSlotDatas(this.NFKHINPLFNP.Length);
                    return;
                }
            }
        }
    }

    public void ClickChar(CharacterObj EANLOPNHBIE)
    {
        bool bVar2;
        UIManager pUVar3;
        UI_Char_Conversion_Popup this_00;
        CharacterObj EANLOPNHBIE_00;
        CharacterObj GStack_280;
        CharacterObj GStack_100;

        pUVar3 = UIManager.Instance;
        pUVar3.DeleteSubUI(UIManager.eSUB_UI.UI_Collection_Effect_Popup_Cha);
        this.CheckNewChar(EANLOPNHBIE.mUID);
        GStack_100 = EANLOPNHBIE;
        EANLOPNHBIE_00 = GStack_100;
        this.SetSelectedChar(EANLOPNHBIE_00, true);
        this.RefreshArea();
        pUVar3 = UIManager.Instance;
        bVar2 = pUVar3.IsExistSubUI(UIManager.eSUB_UI.UI_Char_Conversion_Popup);
        if (bVar2)
        {
            pUVar3 = UIManager.Instance;
            this_00 = pUVar3.GetSubUI(UIManager.eSUB_UI.UI_Char_Conversion_Popup) as UI_Char_Conversion_Popup;
            var auStack_1c0 = EANLOPNHBIE;
            GStack_280 = auStack_1c0;
            this_00.ClickChar(GStack_280);
        }
        return;
    }

    public void ClickSlotExpand(CharacterObj EANLOPNHBIE)
    {
        UserInfo this_00;
        TableManager pTVar2;
        UIManager this_01;
        UI_Char_SlotExpand this_02;
        CommonMessageBox this_03;
        string NIALLLEJJJA;
        GameTableDataStr GVar5;
        UserInfoObj GStack_108;

        this_00 = UserInfo.Instance;
        GStack_108 = this_00.UserInfoObj;
        pTVar2 = TableManager.Instance;
        GVar5 = pTVar2.GetGameInfo(0x49446, 0);
        if ((GStack_108.mCharSlotNum) < (GVar5.mValue01))
        {
            this_01 = UIManager.Instance;
            this_02 = this_01.CreateSubUI(UIManager.eSUB_UI.UI_Char_SlotExpand) as UI_Char_SlotExpand;
            this_02.Init(UI_Char_SlotExpand.eSTATE.CHAR);
        }
        else
        {
            this_03 = CommonMessageBox.Instance;
            pTVar2 = TableManager.Instance;
            NIALLLEJJJA = pTVar2.GetDescription("guardianmanage_0018");
            this_03.ShowOk(NIALLLEJJJA, string.Empty, string.Empty, null);
        }
        return;
    }

    public void ShowPlayerInfo(CharacterObj EANLOPNHBIE)
    {
        bool bVar2;
        UIManager this_00;
        UI_Popup_PlayerInfo_Detail this_01;
        UserInfo pUVar3;
        List<EquipmentObj> JKPIFMEIOFG;
        CharEquipmentObj GStack_220;
        CharacterObj GStack_1f8;
        CharEquipmentObj GStack_138;

        if ((this.NIICBCJDHLG) == eTAB.GROW)
        {
            bVar2 = this.OKANNJAGFLH.IsDragging();
            if (!(bVar2))
            {
                this_00 = UIManager.Instance;
                this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Popup_PlayerInfo_Detail) as UI_Popup_PlayerInfo_Detail;
                var auStack_110 = EANLOPNHBIE;
                pUVar3 = UserInfo.Instance;
                JKPIFMEIOFG = pUVar3.GetInstalledEquips(EANLOPNHBIE.mUID);
                pUVar3 = UserInfo.Instance;
                GStack_138 = pUVar3.GetCharEquipObj(EANLOPNHBIE.mUID);
                GStack_1f8 = auStack_110;
                GStack_220 = GStack_138;
                this_01.Init(GStack_1f8, JKPIFMEIOFG, GStack_220);
                this.OKANNJAGFLH.StopDrag();
            }
        }
        return;
    }

    public void GotoContent(int GJFGDJHLAGM, int PLLDLJHECJA)
    {
        UIToggle pUVar2;
        UIManager pUVar3;
        UI_Char_Equip pUVar4;
        Dictionary<eTAB, UIToggle> this_00;
        eTAB key;

        pUVar2 = this.IAEDJENNPEH[eTAB.INFO];
        pUVar2.Set(false, true);
        pUVar2 = this.IAEDJENNPEH[eTAB.GROW];
        pUVar2.Set(false, true);
        pUVar2 = this.IAEDJENNPEH[eTAB.EQUIP];
        pUVar2.Set(false, true);
        this.ShowArea((eTAB)GJFGDJHLAGM);
        if ((GJFGDJHLAGM) == (2))
        {
            pUVar2 = this.IAEDJENNPEH[eTAB.EQUIP];
            pUVar2.value = true;
            if ((PLLDLJHECJA) == (2))
            {
                pUVar3 = UIManager.Instance;
                pUVar4 = pUVar3.GetSubUI(UIManager.eSUB_UI.UI_Char_Equip) as UI_Char_Equip;
                pUVar4.ShowCostumeList();
            }
            else if (PLLDLJHECJA == 1)
            {
                pUVar3 = UIManager.Instance;
                pUVar4 = pUVar3.GetSubUI(UIManager.eSUB_UI.UI_Char_Equip) as UI_Char_Equip;
                pUVar4.ShowRelicList(true);
            }
            else if (PLLDLJHECJA == 0)
            {
                pUVar3 = UIManager.Instance;
                pUVar4 = pUVar3.GetSubUI(UIManager.eSUB_UI.UI_Char_Equip) as UI_Char_Equip;
                pUVar4.ShowEquipList(true);
            }
            return;
        }
        if ((GJFGDJHLAGM) == (1))
        {
            this_00 = this.IAEDJENNPEH;
            key = eTAB.GROW;
        }
        else
        {
            if ((GJFGDJHLAGM) != (0))
            {
                return;
            }
            this_00 = this.IAEDJENNPEH;
            key = eTAB.INFO;
        }
        pUVar2 = this_00[key];
        if ((pUVar2) != (null))
        {
            pUVar2.value = true;
            return;
        }
    }

    public void SetPreload()
    {
        LoadingTimeProfiler pLVar1;
        object[] pGVar2;
        string pSVar3;
        UIManager pUVar4;

        pLVar1 = LoadingTimeProfiler.Instance;
        pGVar2 = Array.Empty<object>();
        pSVar3 = UtilityClass.StrFormat_6("UI_Char_Enchant Create", pGVar2);
        pLVar1.ProfilingLoad(pSVar3);
        pUVar4 = UIManager.Instance;
        pUVar4.CreateSubUI(UIManager.eSUB_UI.UI_Char_Enchant);
        pUVar4 = UIManager.Instance;
        pUVar4.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Enchant);
        pLVar1 = LoadingTimeProfiler.Instance;
        pGVar2 = Array.Empty<object>();
        pSVar3 = UtilityClass.StrFormat_6("UI_Char_Enchant Create", pGVar2);
        pLVar1.ProfilingLoad(pSVar3);
        return;
    }

    public CharacterObj GetSelectedChar()
    {
        return this.FNFGNLGLPEC;
    }

    public void Refresh(CharacterObj EANLOPNHBIE, bool HPGGBLNDMAN)
    {
        CharacterObj GStack_e0;

        GStack_e0 = EANLOPNHBIE;
        this.SetSelectedChar(GStack_e0, HPGGBLNDMAN);
        this.Refresh_1();
        return;
    }

    public void RefreshCostume(bool HPGGBLNDMAN)
    {
        UserInfo this_00;
        UIManager this_01;
        UI_Char_Costume_List_Costume this_02;
        CharacterObj GStack_1c8;
        CharacterObj GStack_108;

        this_00 = UserInfo.Instance;
        GStack_108 = this_00.GetCharObj(this.FNFGNLGLPEC.mUID);
        this.FNFGNLGLPEC = GStack_108;
        GStack_1c8 = GStack_108;
        this.SetSelectedChar(GStack_1c8, HPGGBLNDMAN);
        this_01 = UIManager.Instance;
        this_02 = this_01.GetSubUI(UIManager.eSUB_UI.UI_Char_Costume_List_Costume) as UI_Char_Costume_List_Costume;
        if (this_02 != null)
        {
            this_02.Refresh();
        }
        this.Refresh_1();
        return;
    }

    public void CheckNewChar(int AHJAPNIPEPO)
    {
        bool bVar1;
        UserInfo pUVar2;
        List<int> pLVar3;
        pUVar2 = UserInfo.Instance;
        bVar1 = pUVar2.CheckNewChar(AHJAPNIPEPO);
        if (!(bVar1))
        {
            return;
        }
        pUVar2 = UserInfo.Instance;
        pLVar3 = pUVar2.GetNewChars();
        this.EJEFAFPMMDD = pLVar3;
        if ((this.OKANNJAGFLH) != (null))
        {
            this.OKANNJAGFLH.UpdateSlotDatas((this.FKMGCHPHCGI.Length) + (1));
            return;
        }
    }

    public void StartAwakenEffect(CharacterObj GJCKIJCDNCB)
    {
        UIManager this_00;
        BaseSubUI this_01;
        GameObject pGVar1;
        UI_Char_3DChar this_03;
        CharacterObj GStack_1b0;

        this.FNFGNLGLPEC = GJCKIJCDNCB;
        pGVar1 = this.DGFMBNNKEKE;
        UtilityClass.SetActiveSafe(pGVar1, false);
        this_00 = UIManager.Instance;
        this_01 = this_00.GetSubUI(UIManager.eSUB_UI.UI_Char_Grow);
        pGVar1 = this_01.gameObject;
        UtilityClass.SetActiveSafe(pGVar1, false);
        this_03 = this.LDJEMDGLINO;
        var auStack_f0 = GJCKIJCDNCB;
        GStack_1b0 = auStack_f0;
        this_03.StartAwakenEffect(GStack_1b0, () =>
        {
            UIToggle this_00;
            GameObject BGPFPBHEKJL;

            BGPFPBHEKJL = this.DGFMBNNKEKE;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
            this_00 = this.IAEDJENNPEH[0];
            this_00.value = true;
            return;
        });
        return;
    }

    public void StartAwakenEffectFlora(CharacterObj GJCKIJCDNCB, Action OFMGMPEAJLM, Action ACNMKHLKKMF)
    {
        UIManager this_01;
        BaseSubUI this_02;
        UI_Char_3DChar this_04;
        GameObject pGVar1;
        CharacterObj GStack_1c0;

        var onFinish = ACNMKHLKKMF;
        this.FNFGNLGLPEC = GJCKIJCDNCB;
        if ((OFMGMPEAJLM) != (null))
        {
            OFMGMPEAJLM.Invoke();
        }
        pGVar1 = this.DGFMBNNKEKE;
        UtilityClass.SetActiveSafe(pGVar1, false);
        this_01 = UIManager.Instance;
        this_02 = this_01.GetSubUI(UIManager.eSUB_UI.UI_Char_Grow);
        pGVar1 = this_02.gameObject;
        UtilityClass.SetActiveSafe(pGVar1, false);
        this_04 = this.LDJEMDGLINO;
        var auStack_100 = GJCKIJCDNCB;
        GStack_1c0 = auStack_100;
        this_04.StartAwakenEffect(GStack_1c0, () =>
        {
            UIManager this_00;
            BaseSubUI this_01;
            UIToggle this_02;
            GameObject pGVar1;
            Dictionary<eTAB, UIToggle> this_03;

            pGVar1 = this.DGFMBNNKEKE;
            UtilityClass.SetActiveSafe(pGVar1, true);
            this_00 = UIManager.Instance;
            this_01 = this_00.GetSubUI(UIManager.eSUB_UI.UI_Char_Grow);
            pGVar1 = this_01.gameObject;
            UtilityClass.SetActiveSafe(pGVar1, true);
            this_03 = this.IAEDJENNPEH;
            this_02 = this_03[eTAB.GROW];
            this_02.value = true;
            if ((onFinish) != (null))
            {
                onFinish.Invoke();
                return;
            }
            return;
        });
        return;
    }

    public void ShowEquipChatUI(bool ONABENKMFJP)
    {
        Transform pTVar2;
        UIPanel this_00;
        int LNENGBAHBKI;
        GameObject pGVar3;
        UI_ChatBar pUVar4;

        pGVar3 = this.HOAKIPMJDIH;
        if (ONABENKMFJP)
        {
            UtilityClass.SetActiveSafe(pGVar3, true);
            pGVar3 = this.NHFHOFODOOA.gameObject;
            UtilityClass.SetActiveSafe(pGVar3, false);
            pUVar4 = this.ILMJFPBPIMB;
            pTVar2 = this.DCONILLPAKC.transform;
            pUVar4.Init(pTVar2);
            this_00 = this.ILMJFPBPIMB.GetComponent<UIPanel>();
            LNENGBAHBKI = 0x14;
        }
        else
        {
            UtilityClass.SetActiveSafe(pGVar3, false);
            pGVar3 = this.NHFHOFODOOA.gameObject;
            UtilityClass.SetActiveSafe(pGVar3, true);
            pUVar4 = this.ILMJFPBPIMB;
            pTVar2 = this.NHFHOFODOOA.transform;
            pUVar4.Init(pTVar2);
            this_00 = this.ILMJFPBPIMB.GetComponent<UIPanel>();
            LNENGBAHBKI = 3;
        }
        this_00.depth = LNENGBAHBKI;
        return;
    }

    public void Set3DCharPositionActive(bool POCNBNHDDBG)
    {
        this.FEPCNIFKADI.SetActive(POCNBNHDDBG);
        return;
    }
}