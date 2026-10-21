using Goto;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using static GameDefine;

public class UI_Combination : BaseMainUI
{
    private UIButton IPMDKPBCBPI;
    private UIButton GONOJLBPFPL;
    private UIButton EIKBHEJDOHB;
    private UIButton GHMFCLILDBH;
    private UIButton NHFHOFODOOA;
    private UI_TopInfo HEFEKHLDEBK;
    private UI_Char_Combination_MatSlot[] BKMNMLCLMEJ;
    private UILabel GEGFHGMODLK;
    private UILabel MFLCAHFANCH;
    private UILabel NPHIFJOFMLP;
    private UILabel OFLHJMIMBHJ;
    private UILabel BKALILNOGOE;
    private UILabel KLPKBJAFNKE;
    private UI_CombinationList NOLLALHNDNG;
    private UI_Combination_List2 NOGKKOEONBF;
    private List<GameDefine.CombinationCharacterStr> GDOCPKLJIOI;
    private UI_Char_Combination_SelectListSlot[] BKEFBFCFIDH;
    private List<GameObject> OCMCCGCFBGL;
    private readonly int AGCKAJCCLBB;
    private GameDefine.CharacterObj _JPPNLNBIKBJ_k__BackingField;
    private UI_Combination_Effect LJAEEIDLNFC;
    private UI_Combination_Result AEKOOCEJOGI;
    private bool GOPMAAKIHKP;
    private GameObject CFPKGFEAFNK;
    private GameObject MONIHIHGKFG;
    private readonly int MGCPFNJFEKK;
    private List<GameObject> JHIOKKJNALF;
    private UILabel AFKFMCNCGMB;
    private GameObject PELKPBAOBHH;
    private WaitForSeconds MHGPNDECLLJ;
    private WaitForSeconds HKMIOOPEBOH;
    private GameObject IHOKKNJMEPH;
    private UISprite JBJPPBKHBLI;
    private GameObject EGIADEKGHIB;
    public GameObject GDOECNAGGFK;
    private GameDefine.DamageScreenFlashStr BJAIMBPKNJP;
    private UI_Screen_Flash CKNDHLGGLNC;
    private readonly int HFELBABFDEE;
    private GameObject NELPNOHAGDB;

    public static UI_Combination Instance
    {
        get
        {
            var pUVar2 = UIManager.Instance.GetCurrentMainUI() as UI_Combination;
            return pUVar2;
        }
    }

    public override void Awake()
    {
        bool bVar2;
        int iVar3;
        int iVar4;
        int index;
        int iVar5;
        List<CombinationCharacterStr> this_00;
        List<GameObject> pLVar6;
        UIManager pUVar7;
        UI_TopInfo this_01;
        UI_TopInfo.eGOODS[] MKIHBKGJBNC;
        Transform pTVar9;
        GameObject pGVar10;
        UILabel pUVar11;
        TableManager pTVar12;
        string pSVar13;
        GameObject pDVar14;
        Transform pTVar16;
        UIButton pUVar17;
        UI_Char_Combination_MatSlot[] pUVar20;
        UI_Combination_Result pUVar21;
        UI_Combination_Effect pUVar22;
        List<int> this_02;
        UserInfo pPVar23;
        Dictionary<int, List<CombinationTableDataStr>> this_03;
        bool uVar24;
        List<CombinationTableDataStr> pLVar25;
        List<int> this_04;
        List<int> this_05;
        List<int> this_06;
        List<int> this_07;
        List<int> this_08;
        UPTutorialManager pUVar26;
        UserInfo this_09;
        GameInfo this_10;
        UISprite this_11;
        UI_Screen_Flash this_12;
        UI_ChatBar this_13;
        List<EventDelegate> pLVar30;
        int iVar31;
        int iVar32;

        this_00 = new();
        this.GDOCPKLJIOI = this_00;
        pLVar6 = new();
        this.OCMCCGCFBGL = pLVar6;
        base.Awake();
        pUVar7 = UIManager.Instance;
        this_01 = pUVar7.CreateSubUI(UIManager.eSUB_UI.UI_TopInfo) as UI_TopInfo;
        this.HEFEKHLDEBK = this_01;
        MKIHBKGJBNC = new UI_TopInfo.eGOODS[2];
        MKIHBKGJBNC[1] = UI_TopInfo.eGOODS.CASH;
        this_01.ShowOtherType(MKIHBKGJBNC);
        pTVar9 = this.transform;
        pTVar9 = pTVar9.Find("Group_Base");
        pGVar10 = pTVar9.gameObject;
        this.IHOKKNJMEPH = pGVar10;
        pTVar9 = pGVar10.transform;
        pTVar9 = pTVar9.Find("Group_Bottom/Label_ChooseCharacter");
        pUVar11 = pTVar9.GetComponent<UILabel>();
        this.OFLHJMIMBHJ = pUVar11;
        pTVar12 = TableManager.Instance;
        pSVar13 = pTVar12.GetDescription("combination_009");
        pUVar11.text = pSVar13;
        pTVar9 = this.IHOKKNJMEPH.transform;
        pTVar9 = pTVar9.Find("Group_CharacterInfo");
        pGVar10 = pTVar9.gameObject;
        this.PELKPBAOBHH = pGVar10;
        pLVar6 = new();
        this.JHIOKKJNALF = pLVar6;
        pTVar9 = this.IHOKKNJMEPH.transform;
        pTVar9 = pTVar9.Find("Group_CharacterInfo/Icon");
        pDVar14 = pTVar9.gameObject;
        pLVar6.Add(pDVar14);
        if ((1) < (this.MGCPFNJFEKK))
        {
            iVar31 = 1;
            do
            {
                pLVar6 = this.JHIOKKJNALF;
                pDVar14 = pLVar6[0];
                pTVar9 = pDVar14.transform;
                pSVar13 = UtilityClass.StrFormat("Icon{0}", iVar31);
                pTVar9 = pTVar9.Find(pSVar13);
                pDVar14 = pTVar9.gameObject;
                pLVar6.Add(pDVar14);
                iVar31 = (iVar31) + (1);
            } while ((iVar31) < (this.MGCPFNJFEKK));
        }
        pTVar9 = this.IHOKKNJMEPH.transform;
        pTVar9 = pTVar9.Find("Group_CharacterInfo/Group_Direction");
        if ((0) < (this.AGCKAJCCLBB))
        {
            iVar31 = 0;
            do
            {
                pLVar6 = this.OCMCCGCFBGL;
                pSVar13 = UtilityClass.StrFormat("Icon{0}/Dimd", iVar31);
                pTVar16 = pTVar9.Find(pSVar13);
                pDVar14 = pTVar16.gameObject;
                pLVar6.Add(pDVar14);
                iVar31 = (iVar31) + (1);
            } while ((iVar31) < (this.AGCKAJCCLBB));
        }
        pTVar9 = this.IHOKKNJMEPH.transform;
        pTVar9 = pTVar9.Find("Group_CharacterInfo/Label_Name");
        pUVar11 = pTVar9.GetComponent<UILabel>();
        this.AFKFMCNCGMB = pUVar11;
        pTVar9 = this.IHOKKNJMEPH.transform;
        pTVar9 = pTVar9.Find("Group_CharacterInfo/Label_Completion");
        pUVar11 = pTVar9.GetComponent<UILabel>();
        this.BKALILNOGOE = pUVar11;
        pTVar12 = TableManager.Instance;
        pSVar13 = pTVar12.GetDescription("combination_008");
        pUVar11.text = pSVar13;
        pGVar10 = this.PELKPBAOBHH.gameObject;
        pGVar10.SetActive(false);
        pTVar9 = this.IHOKKNJMEPH.transform;
        pTVar9 = pTVar9.Find("Group_Bottom/Base/Btn_Help");
        pUVar17 = pTVar9.GetComponent<UIButton>();
        this.EIKBHEJDOHB = pUVar17;
        pLVar30 = pUVar17.onClick;
        EventDelegate.Set(pLVar30, this.ClickHelp);
        pTVar9 = this.IHOKKNJMEPH.transform;
        pTVar9 = pTVar9.Find("Btn_Detail");
        pUVar17 = pTVar9.GetComponent<UIButton>();
        this.GONOJLBPFPL = pUVar17;
        pLVar30 = pUVar17.onClick;
        EventDelegate.Set(pLVar30, this.ClickCharacterDetail);
        pTVar9 = this.GONOJLBPFPL.transform;
        pTVar9 = pTVar9.Find("Label_Detail");
        pUVar11 = pTVar9.GetComponent<UILabel>();
        pTVar12 = TableManager.Instance;
        pSVar13 = pTVar12.GetDescription("battleready0011");
        pUVar11.text = pSVar13;
        pTVar9 = this.IHOKKNJMEPH.transform;
        pTVar9 = pTVar9.Find("Group_Bottom/Btn_Combination");
        pUVar17 = pTVar9.GetComponent<UIButton>();
        this.GHMFCLILDBH = pUVar17;
        pLVar30 = pUVar17.onClick;
        EventDelegate.Set(pLVar30, this.ClickCombination);
        pTVar9 = this.GHMFCLILDBH.transform;
        pTVar9 = pTVar9.Find("Label_Use");
        pUVar11 = pTVar9.GetComponent<UILabel>();
        this.KLPKBJAFNKE = pUVar11;
        pTVar12 = TableManager.Instance;
        pSVar13 = pTVar12.GetDescription("combination_002");
        pUVar11.text = pSVar13;
        pTVar9 = this.GHMFCLILDBH.transform;
        pTVar9 = pTVar9.Find("Label_Cost");
        pUVar11 = pTVar9.GetComponent<UILabel>();
        this.NPHIFJOFMLP = pUVar11;
        pUVar11.text = "0";
        pTVar9 = this.GHMFCLILDBH.transform;
        pTVar9 = pTVar9.Find("Dimmed");
        pGVar10 = pTVar9.gameObject;
        this.EGIADEKGHIB = pGVar10;
        pTVar9 = this.IHOKKNJMEPH.transform;
        pTVar9 = pTVar9.Find("Group_Bottom/Group_Info/Group_Condition1/Label_Condition");
        pUVar11 = pTVar9.GetComponent<UILabel>();
        pTVar12 = TableManager.Instance;
        pSVar13 = pTVar12.GetDescription("collection_btn_0003");
        pUVar11.text = pSVar13;
        if ((this.IHOKKNJMEPH) != (null))
        {
            pTVar9 = this.IHOKKNJMEPH.transform;
            pTVar9 = pTVar9.Find("Group_Bottom/Group_Info/Group_Condition1/Condition1/Label_Condition");
            pUVar11 = pTVar9.GetComponent<UILabel>();
            this.GEGFHGMODLK = pUVar11;
            pUVar11.text = "0/0";
            pTVar9 = this.IHOKKNJMEPH.transform;
            pTVar9 = pTVar9.Find("Group_Bottom/Group_Info/Group_Condition1/Condition2/Label_Condition");
            pUVar11 = pTVar9.GetComponent<UILabel>();
            this.MFLCAHFANCH = pUVar11;
            pUVar11.text = "0/0";
            pTVar9 = this.IHOKKNJMEPH.transform;
            pTVar9 = pTVar9.Find("Group_Top/Btn_Back");
            pUVar17 = pTVar9.GetComponent<UIButton>();
            this.IPMDKPBCBPI = pUVar17;
            pLVar30 = pUVar17.onClick;
            EventDelegate.Set(pLVar30, this.ClickBack);
            pTVar9 = this.IHOKKNJMEPH.transform;
            pTVar9 = pTVar9.Find("Group_Top/Label_Title");
            pUVar11 = pTVar9.GetComponent<UILabel>();
            pTVar12 = TableManager.Instance;
            pUVar11.text = pTVar12.GetDescription("combination_002");
            pUVar20 = this.InitSelectedMatSlots();
            this.BKMNMLCLMEJ = pUVar20;
            pTVar9 = this.transform;
            pTVar9 = pTVar9.Find("Group_Result");
            pGVar10 = pTVar9.gameObject;
            this.MONIHIHGKFG = pGVar10;
            pTVar9 = pGVar10.transform;
            pTVar9 = pTVar9.Find("UI_Combination_Result");
            pGVar10 = pTVar9.gameObject;
            pUVar21 = pGVar10.AddComponent<UI_Combination_Result>();
            this.AEKOOCEJOGI = pUVar21;
            pUVar21.AIAFDKEOLHE = this;
            this.MONIHIHGKFG.SetActive(false);
            pTVar9 = this.transform;
            pTVar9 = pTVar9.Find("UI_Combination_3D_Model");
            pGVar10 = pTVar9.gameObject;
            this.CFPKGFEAFNK = pGVar10;
            pTVar9 = pGVar10.transform;
            pTVar9 = pTVar9.Find("UI_Combination_Effect");
            pGVar10 = pTVar9.gameObject;
            pUVar22 = pGVar10.GetComponent<UI_Combination_Effect>();
            this.LJAEEIDLNFC = pUVar22;
            pUVar22.AIAFDKEOLHE = this;
            this_02 = new();
            iVar31 = 0;
            while (true)
            {
                pPVar23 = UserInfo.Instance;
                iVar3 = pPVar23.mCombinationRewardList.Count;
                if ((iVar3) <= (iVar31))
                {
                    break;
                }
                pPVar23 = UserInfo.Instance;
                iVar3 = pPVar23.mCombinationRewardList[iVar31];
                this_02.Add(iVar3);
                iVar31 = (iVar31) + (1);
            }
            pTVar12 = TableManager.Instance;
            this_03 = pTVar12.GetCombinationTableInfo();
            var auStack_198 = this_03.GetEnumerator();
            var uStack_90 = auStack_198;
            uVar24 = uStack_90.MoveNext();
            while (uVar24)
            {
                var auStack_a0 = uStack_90.Current;
                pLVar25 = auStack_a0.Value;
                var auStack_198_1 = pLVar25[0];
                iVar31 = auStack_198_1.mID;
                auStack_a0 = uStack_90.Current;
                pLVar25 = auStack_a0.Value;
                var auStack_1d0 = pLVar25[0];
                iVar3 = auStack_1d0.mPrice;
                this_04 = new();
                this_05 = new();
                this_06 = new();
                this_07 = new();
                iVar32 = 0;
                while (true)
                {
                    auStack_a0 = uStack_90.Current;
                    pLVar25 = auStack_a0.Value;
                    iVar4 = pLVar25.Count;
                    if ((iVar4) <= (iVar32))
                    {
                        break;
                    }
                    auStack_a0 = uStack_90.Current;
                    pLVar25 = auStack_a0.Value;
                    auStack_198_1 = pLVar25[iVar32];
                    this_04.Add(auStack_198_1.mCharID);
                    auStack_a0 = uStack_90.Current;
                    pLVar25 = auStack_a0.Value;
                    auStack_1d0 = pLVar25[iVar32];
                    this_05.Add(auStack_1d0.mRequiredGrade);
                    auStack_a0 = uStack_90.Current;
                    pLVar25 = auStack_a0.Value;
                    var GStack_c0 = pLVar25[iVar32];
                    this_06.Add(GStack_c0.mRequiredLevel);
                    auStack_a0 = uStack_90.Current;
                    pLVar25 = auStack_a0.Value;
                    var GStack_e0 = pLVar25[iVar32];
                    this_07.Add(GStack_e0.mRewardCharID);
                    iVar32 = (iVar32) + (1);
                }
                this_08 = new();
                iVar32 = 0;
                while (true)
                {
                    iVar4 = this_07.Count;
                    if ((iVar4) <= (iVar32))
                    {
                        break;
                    }
                    index = this_02.Count;
                    while (-1 < --index)
                    {
                        iVar4 = this_07[iVar32];
                        iVar5 = this_02[index];
                        if ((iVar4) == (iVar5))
                        {
                            pTVar12 = TableManager.Instance;
                            iVar4 = this_02[index];
                            var auStack_198_2 = pTVar12.GetCharacterTable(iVar4);
                            this_08.Add(auStack_198_2.mAttackRangeTableID);
                            this_02.RemoveAt(index);
                        }
                    }
                    iVar32 = (iVar32) + (1);
                }

                var auStack_198_3 = new CombinationCharacterStr()
                {
                    mPrice = iVar3,
                    mID = iVar31,
                    mCharIDList = this_04,
                    mRequiredGradeList = this_05,
                    mRequiredLevelList = this_06,
                    mRewardCharIDList = this_07,
                    mCreateRangeList = this_08
                };
                this.GDOCPKLJIOI.Add(auStack_198_3);
                pTVar9 = this.transform;
                pTVar9 = pTVar9.Find("Tutorial");
                pGVar10 = pTVar9.gameObject;
                this.GDOECNAGGFK = pGVar10;
                UtilityClass.SetActiveSafe(pGVar10, false);
                uVar24 = uStack_90.MoveNext();
            }
            pUVar26 = UPTutorialManager.Instance;
            bVar2 = pUVar26.IsCleared(0x14a);
            if (bVar2)
            {
                iVar3 = LocalPlayerData.GetInt(LocalPlayerData.Type.COMBINATION_SELECT_INDEX);
                iVar4 = this.GDOCPKLJIOI.Count;
                if ((iVar4) <= (iVar3))
                {
                    iVar3 = 0;
                }
                pPVar23 = UserInfo.Instance;
                var auStack_198_4 = this.GDOCPKLJIOI[iVar3];
                pPVar23.mCombinationCharacterStr = auStack_198_4;
                pPVar23 = UserInfo.Instance;
                var auStack_1d0 = this.GDOCPKLJIOI[iVar3];
                pPVar23.mCombinationTableID = auStack_1d0.mID;
            }
            else
            {
                pPVar23 = UserInfo.Instance;
                pPVar23.mCombinationCharacterStr = new();
                pPVar23 = UserInfo.Instance;
                pPVar23.mCombinationTableID = 0;
                LocalPlayerData.SetData_3(LocalPlayerData.Type.COMBINATION_SELECT_INDEX, 0);
            }
            iVar31 = 0;
            while (true)
            {
                iVar3 = this.GDOCPKLJIOI.Count;
                if ((iVar3) <= (iVar31))
                {
                    break;
                }
                var auStack_198_4 = this.GDOCPKLJIOI[iVar31];
                iVar3 = auStack_198_4.mCreateRangeList.Count;
                if ((0) < (iVar3))
                {
                    this_09 = UserInfo.Instance;
                    auStack_198_4 = this.GDOCPKLJIOI[iVar31];
                    bVar2 = this_09.CombinationFindTableID(auStack_198_4.mID);
                    if (!(bVar2))
                    {
                        this_10 = GameInfo.Instance;
                        auStack_198_4 = this.GDOCPKLJIOI[iVar31];
                        this_10.AddNewBadgeTableIDList(auStack_198_4.mID);
                    }
                }
                iVar31 = (iVar31) + (1);
            }
            this.CreateSelectList();
            this.CreateMaterialList();
            pGVar10 = this.NOGKKOEONBF.gameObject;
            pGVar10.SetActive(false);
            pTVar9 = this.transform;
            pTVar9 = pTVar9.Find("Group_Base/Panel/2DChar");
            this_11 = pTVar9.GetComponent<UISprite>();
            this.JBJPPBKHBLI = this_11;
            pGVar10 = this_11.gameObject;
            pGVar10.SetActive(false);
            pUVar7 = UIManager.Instance;
            this_12 = pUVar7.CreateSubUI(UIManager.eSUB_UI.UI_Screen_Flash) as UI_Screen_Flash;
            this.CKNDHLGGLNC = this_12;
            this_12.Init();
            pTVar9 = this.CKNDHLGGLNC.transform;
            pTVar16 = this.transform;
            pTVar9.parent = pTVar16;
            this.GOPMAAKIHKP = false;
            pUVar26 = UPTutorialManager.Instance;
            bVar2 = pUVar26.IsCleared(0x14a);
            if (bVar2)
            {
                pPVar23 = UserInfo.Instance;
                var pPStack_210 = pPVar23.mCombinationCharacterStr;
                this.SetCombinationCharacter(pPStack_210);
            }
            pTVar9 = this.transform;
            pTVar9 = pTVar9.Find("Btn_chat");
            if ((pTVar9) != (null))
            {
                pUVar17 = pTVar9.GetComponent<UIButton>();
                this.NHFHOFODOOA = pUVar17;
                pLVar30 = pUVar17.onClick;
                EventDelegate.Set(pLVar30, () =>
                {
                    ChatManager this_00;

                    this_00 = ChatManager.Instance;
                    this_00.OpenMainUI();
                    return;
                });
                pTVar9 = this.NHFHOFODOOA.transform;
                pTVar9 = pTVar9.Find("Background/Badge");
                if ((pTVar9) != (null))
                {
                    pGVar10 = pTVar9.gameObject;
                    this.NELPNOHAGDB = pGVar10;
                    UtilityClass.SetActiveSafe(pGVar10, false);
                    pUVar7 = UIManager.Instance;
                    this_13 = pUVar7.CreateSubUI(UIManager.eSUB_UI.UI_ChatBar) as UI_ChatBar;
                    pTVar9 = this.NHFHOFODOOA.transform;
                    this_13.Init_1(pTVar9, UI_ChatBar.eCHAT_TYPE.TYPE_A);
                    SoundHelper.Play("bgm_menu01", 0.0f);
                    return;
                }
            }
        }
    }


    public void OnDestroy()
    {
        this.MHGPNDECLLJ = null;
        return;
    }

    public void Start()
    {
        UPSceneManager this_00;
        SubscribeWhisperBadge this_02;
        GameObject DFHNONAEDNG;

        this_00 = UPSceneManager.Instance;
        this_00.EndFade(() => this.GOPMAAKIHKP = true, 0.5f);
        DFHNONAEDNG = this.NELPNOHAGDB;
        this_02 = new(DFHNONAEDNG);
        this.mIWhisper = this_02;
        return;
    }

    public override void CustomBackFunction()
    {
        bool bVar1;
        GameObject this_00;

        if ((this.GOPMAAKIHKP) != (false))
        {
            bVar1 = this.MONIHIHGKFG.activeSelf;
            if (!(bVar1))
            {
                this.ClickBack();
                return;
            }
            this_00 = this.AEKOOCEJOGI.gameObject;
            bVar1 = this_00.activeSelf;
            if (bVar1)
            {
                this.AEKOOCEJOGI.ClickOK();
                return;
            }
        }
        return;
    }

    public UI_Combination()
    {
        WaitForSeconds pWVar1;

        this.AGCKAJCCLBB = 5;
        this.MGCPFNJFEKK = 6;
        pWVar1 = new(0.5f);
        this.MHGPNDECLLJ = pWVar1;
        pWVar1 = new(0.3f);
        this.HKMIOOPEBOH = pWVar1;
        this.HFELBABFDEE = 5;
        return;
    }

    public void ClickCombination()
    {
        bool bVar1;
        int iVar2;
        UserInfo pPVar3;
        TableManager pTVar4;
        UserInfo this_00;
        CommonMessageBox pCVar5;
        string pSVar6;
        string pSVar7;

        if ((this.GOPMAAKIHKP) == (false))
        {
            return;
        }
        pPVar3 = UserInfo.Instance;
        if ((pPVar3.mCombinationCharacterStr.mID) == (0))
        {
            pCVar5 = CommonMessageBox.Instance;
            pTVar4 = TableManager.Instance;
            pSVar7 = pTVar4.GetDescription("combination_007");
            pSVar6 = string.Empty;
        }
        else
        {
            pTVar4 = TableManager.Instance;
            bVar1 = pTVar4.IsBlockedFunctionControl("309005");
            if (bVar1)
            {
                pPVar3 = UserInfo.Instance;
                iVar2 = pPVar3.mCombinationCharacterStr.mCreateRangeList.Count;
                if ((4) < (iVar2))
                {
                    return;
                }
            }
            bVar1 = this.CombinationMaterialPerfect();
            if (bVar1)
            {
                this_00 = UserInfo.Instance;
                iVar2 = this_00.GetGoodsCount(GameDefine.EGAME_GOODS_TYPE.GOLD);
                pPVar3 = UserInfo.Instance;
                if ((iVar2) < (pPVar3.mCombinationCharacterStr.mPrice))
                {
                    UIUtilityClass.ShowNotEnoughGoodsPopup(GameDefine.EGAME_GOODS_TYPE.GOLD, () =>
                    {
                        UserInfo pPVar1;

                        pPVar1 = UserInfo.Instance;
                        pPVar1.mCombinationCharacterStr = new();
                        pPVar1 = UserInfo.Instance;
                        pPVar1.mCombinationTableID = 0;
                        return;
                    }, null);
                    return;
                }
                pCVar5 = CommonMessageBox.Instance;
                pTVar4 = TableManager.Instance;
                pSVar6 = pTVar4.GetDescription("combination_005");
                pTVar4 = TableManager.Instance;
                pSVar7 = pTVar4.GetDescription("common0003");
                pCVar5.ShowYesNo(pSVar6, string.Empty, pSVar7, (HPKAGJKGDMC) =>
                {
                    int OKPEJFPJIGK;
                    NetworkManager this_00;
                    UserInfo pPVar1;
                    CharacterObj[] MAFKMGBFGNA;
                    HttpData_GetCharCombination this_01;

                    if ((HPKAGJKGDMC) != (UI_MessageBox.Action.Yes))
                    {
                        return;
                    }
                    this.GOPMAAKIHKP = false;
                    if ((this.LJAEEIDLNFC.mIsTest) != (false))
                    {
                        this.ReceiveGetCharCombinaion(null);
                        return;
                    }
                    this_00 = NetworkManager.Instance;
                    pPVar1 = UserInfo.Instance;
                    OKPEJFPJIGK = pPVar1.mCombinationCharacterStr.mID;
                    MAFKMGBFGNA = this.GetMatsToArray();
                    this_01 = new(OKPEJFPJIGK, MAFKMGBFGNA);
                    this_00.SendPacket<HttpData_GetCharCombination>(this_01, this.ReceiveGetCharCombinaion, true);
                    return;
                });
                return;
            }
            pCVar5 = CommonMessageBox.Instance;
            pTVar4 = TableManager.Instance;
            pSVar7 = pTVar4.GetDescription("combination_006");
            pTVar4 = TableManager.Instance;
            pSVar6 = pTVar4.GetDescription("common0003");
        }
        pCVar5.ShowOk(pSVar7, string.Empty, pSVar6, null);
        return;
    }

    public void ClickBack()
    {
        EGRAPHIC_QUALITY_TYPE EODEHPPLFGM;
        SystemOption this_00;
        ScreenFlashManager this_01;
        ChatManager this_02;
        UIManager this_03;

        if (((this.GOPMAAKIHKP) == (false)) || ToReverse.ReverseToBeginnig())
        {
            return;
        }
        EODEHPPLFGM = (EGRAPHIC_QUALITY_TYPE) LocalPlayerData.GetInt(LocalPlayerData.Type.GRAPHIC_QUALITY);
        this_00 = SystemOption.Instance;
        this_00.SetGraphicQualityShader(EODEHPPLFGM, -(1));
        this_01 = ScreenFlashManager.Instance;
        this_01.StopCombinationScreenFlash();
        this_02 = ChatManager.Instance;
        this_02.UnSubscribeWhisper(this.NELPNOHAGDB);
        this_03 = UIManager.Instance;
        this_03.GoPrevMainUI();
        return;
    }

    public void ClickHelp()
    {
        UIManager this_00;
        UI_Settings_Help this_01;

        if ((this.GOPMAAKIHKP) == (false))
        {
            return;
        }
        this_00 = UIManager.Instance;
        this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Settings_Help) as UI_Settings_Help;
        this_01.Init(0x27164, false, null);
        return;
    }

    public void CreateMaterialList()
    {
        UIManager this_00;
        UI_Combination_List2 this_01;
        Transform this_03;
        Transform value;
        UI_Char_Combination_MatSlot[] DMIDJLJMOJJ;

        this_00 = UIManager.Instance;
        this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Combination_List2) as UI_Combination_List2;
        this.NOGKKOEONBF = this_01;
        DMIDJLJMOJJ = this.BKMNMLCLMEJ;
        this_01.Init(DMIDJLJMOJJ, this.ChangeInfo);
        if ((this.NOGKKOEONBF) != (null))
        {
            this_03 = this.NOGKKOEONBF.transform;
            value = this.transform;
            if ((this_03) != (null))
            {
                this_03.parent = value;
                return;
            }
        }
    }

    public void CreateSelectList()
    {
        Transform pTVar1;
        GameObject this_00;
        UI_CombinationList this_01;
        CombinationCharacterStr[] ODNAJNMKPBO;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Base/Group_Bottom/Scroll View");
        this_00 = pTVar1.gameObject;
        this_01 = this_00.AddComponent<UI_CombinationList>();
        this.NOLLALHNDNG = this_01;
        ODNAJNMKPBO = this.GetCombinationChars();
        this_01.Init(ODNAJNMKPBO, null, this.SetCombinationCharacter, this.SetCombinationCharacterRefresh);
        return;
    }

    public void ClickCharacterDetail()
    {
        int KLNBJIGCNCJ;
        UIManager pUVar3;
        TableManager this_00;
        UserInfo pPVar4;
        UI_Collection_Info_Popup this_01;

        if (((this.GOPMAAKIHKP) != (false)) && this.SelectCombinationCharacter())
        {
            pUVar3 = UIManager.Instance;
            pUVar3.DeleteSubUI(UIManager.eSUB_UI.UI_Combination_List2);
            this_00 = TableManager.Instance;
            pPVar4 = UserInfo.Instance;
            KLNBJIGCNCJ = pPVar4.mCombinationCharacterStr.mRewardCharIDList[0];
            var GStack_1a8 = this_00.GetCharacterTable(KLNBJIGCNCJ);
            var auStack_f0 = GStack_1a8;
            pUVar3 = UIManager.Instance;
            this_01 = pUVar3.CreateSubUI(UIManager.eSUB_UI.UI_Collection_Info_Popup) as UI_Collection_Info_Popup;
            var auStack_260 = auStack_f0;
            var GStack_318 = auStack_260;
            this_01.Set(GStack_318);
        }
        return;
    }

    public UI_Char_Combination_MatSlot[] InitSelectedMatSlots()
    {
        UI_Char_Combination_MatSlot[] pUVar1;
        Transform pTVar2;
        GameObject pGVar3;
        UI_Char_Combination_MatSlot pUVar4;
        int uVar8;

        pUVar1 = new UI_Char_Combination_MatSlot[this.HFELBABFDEE];
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Base/Group_Slot/Btn_Rook");
        pGVar3 = pTVar2.gameObject;
        pUVar4 = pGVar3.AddComponent<UI_Char_Combination_MatSlot>();
        pUVar1[0] = pUVar4;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Base/Group_Slot/Btn_Bishop");
        pGVar3 = pTVar2.gameObject;
        pUVar4 = pGVar3.AddComponent<UI_Char_Combination_MatSlot>();
        pUVar1[1] = pUVar4;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Base/Group_Slot/Btn_King");
        pGVar3 = pTVar2.gameObject;
        pUVar4 = pGVar3.AddComponent<UI_Char_Combination_MatSlot>();
        pUVar1[2] = pUVar4;
        pTVar2 = this.transform;
        if ((pTVar2) != (null))
        {
            pTVar2 = pTVar2.Find("Group_Base/Group_Slot/Btn_Knight");
            pGVar3 = pTVar2.gameObject;
            pUVar4 = pGVar3.AddComponent<UI_Char_Combination_MatSlot>();
            pUVar1[3] = pUVar4;
            pTVar2 = this.transform;
            if ((pTVar2) != (null))
            {
                pTVar2 = pTVar2.Find("Group_Base/Group_Slot/Btn_Queen");
                pGVar3 = pTVar2.gameObject;
                pUVar4 = pGVar3.AddComponent<UI_Char_Combination_MatSlot>();
                var iVar7 = pUVar1.Length;
                pUVar1[4] = pUVar4;
                if ((0) < (iVar7))
                {
                    uVar8 = 0;
                    do
                    {
                        pUVar4 = pUVar1[uVar8];
                        pUVar4.Init(this.ShowSelectedMatList, (uVar8) + (100));
                        iVar7 = pUVar1.Length;
                        uVar8 = (uVar8) + (1);
                    } while ((uVar8) < (iVar7));
                }
                return pUVar1;
            }
        }
        return null;
    }

    public void SetCombinationCharacter(CombinationCharacterStr CGPLAJNDFDA)
    {
        string LNENGBAHBKI;
        string this_00;
        byte bVar5;
        bool bVar6;
        int iVar7;
        int AIPDHOIMGJJ;
        int uVar8;
        TableManager pTVar9;
        SystemOption this_01;
        GameObject pGVar10;
        UserInfo pPVar11;
        bool uVar14;
        UserInfo this_02;
        GameInfo this_03;
        CommonMessageBox this_04;
        string pSVar16;
        GameObject pDVar18;
        StringBuilder this_05;
        UIAtlas LNENGBAHBKI_00;
        char[] pCVar19;
        string[] pSVar21;
        UPResourceManager this_06;
        ScreenFlashEffectScriptableObjectData pMVar22;
        UILabel pUVar25;
        UI_Combination_Effect this_07;
        int iVar26;
        List<GameObject> pLVar27;
        string IBCMBJBAJOD;
        UI_Char_Combination_MatSlot[] pUVar29;
        UI_Char_Combination_MatSlot this_08;
        UISprite this_09;
        CharacterObj GStack_4a0;

        pTVar9 = TableManager.Instance;
        bVar6 = pTVar9.IsBlockedFunctionControl("309005");
        if (bVar6)
        {
            iVar7 = CGPLAJNDFDA.mCreateRangeList.Count;
            if ((4) < (iVar7))
            {
                this_04 = CommonMessageBox.Instance;
                pTVar9 = TableManager.Instance;
                if ((pTVar9) != (null))
                {
                    pSVar16 = pTVar9.GetDescription("combination_011");
                    if ((this_04) != (null))
                    {
                        this_04.ShowOk(pSVar16, string.Empty, string.Empty, null);
                        return;
                    }
                }
            }
        }
        this_01 = SystemOption.Instance;
        this_01.SetGraphicQualityShader(GameDefine.EGRAPHIC_QUALITY_TYPE.NONE, 1000);
        pGVar10 = this.OFLHJMIMBHJ.gameObject;
        pGVar10.SetActive(false);
        pPVar11 = UserInfo.Instance;
        pPVar11.mCombinationCharacterStr = CGPLAJNDFDA;
        iVar26 = 0;
        while (true)
        {
            iVar7 = this.GDOCPKLJIOI.Count;
            if ((iVar7) <= (iVar26))
            {
                break;
            }
            var auStack_320_1 = this.GDOCPKLJIOI[iVar26];
            var pPStack_190 = auStack_320_1;
            var auStack_3e0_1 = CGPLAJNDFDA.mID;
            uVar14 = pPStack_190.Equals(auStack_3e0_1);
            if (uVar14)
            {
                goto LAB_01caf068;
            }
            iVar26 = (iVar26) + (1);
        }
        iVar26 = 0;
    LAB_01caf068:
        LocalPlayerData.SetData_3(LocalPlayerData.Type.COMBINATION_SELECT_INDEX, iVar26);
        this_02 = UserInfo.Instance;
        bVar6 = this_02.CombinationFindTableID(CGPLAJNDFDA.mID);
        if (!(bVar6))
        {
            this_03 = GameInfo.Instance;
            this_03.AddNewBadgeTableIDList(CGPLAJNDFDA.mID);
            this.NOLLALHNDNG.RefreshCombinationChars_1();
        }
        var uStack_a0 = CGPLAJNDFDA;
        pPVar11 = UserInfo.Instance;
        pPVar11.mCombinationTableID = CGPLAJNDFDA.mID;
        iVar7 = CGPLAJNDFDA.mRewardCharIDList[0];
        var auStack_320 = UtilityClass.ChangeToInitCharObj(iVar7, 1);
        iVar7 = auStack_320.mID;
        pTVar9 = TableManager.Instance;
        var auStack_3e0 = pTVar9.GetCharacterTable(iVar7);
        var GStack_158 = auStack_3e0;
        uVar8 = 0;
        while (true)
        {
            if ((this.BKMNMLCLMEJ.Length) <= (uVar8))
            {
                break;
            }
            iVar7 = uStack_a0.mCharIDList[uVar8];
            if ((iVar7) == (0))
            {
                pUVar29 = this.BKMNMLCLMEJ;
                pUVar29[uVar8].Clear();
            }
            else
            {
                iVar7 = CGPLAJNDFDA.mCharIDList[uVar8];
                AIPDHOIMGJJ = uStack_a0.mRequiredLevelList[uVar8];
                auStack_320 = UtilityClass.ChangeToInitCharObj(iVar7, AIPDHOIMGJJ);
                var auStack_250 = auStack_320;
                pUVar29 = this.BKMNMLCLMEJ;
                this_08 = pUVar29[uVar8];
                var auStack_3e0_1 = auStack_250;
                GStack_4a0 = auStack_3e0_1;
                this_08.SetData(GStack_4a0);
            }
            uVar8 = (uVar8) + (1);
        }
        this.GEGFHGMODLK.text = String.Empty;
        this.MFLCAHFANCH.text = String.Empty;
        iVar26 = 0;
        while (true)
        {
            iVar7 = this.OCMCCGCFBGL.Count;
            if ((iVar7) <= (iVar26))
            {
                break;
            }
            pDVar18 = this.OCMCCGCFBGL[iVar26];
            pDVar18.SetActive(false);
            iVar26 = (iVar26) + (1);
        }
        pTVar9 = TableManager.Instance;
        bVar6 = pTVar9.IsBlockedFunctionControl("309005");
        var puVar17 = 0;
        if (bVar6)
        {
            iVar26 = 0;
            while (true)
            {
                iVar7 = uStack_a0.mCreateRangeList.Count;
                if ((iVar7) <= (iVar26))
                {
                    break;
                }
                pLVar27 = this.OCMCCGCFBGL;
                iVar7 = uStack_a0.mCreateRangeList[iVar26];
                pDVar18 = pLVar27[(iVar7) + (-(0x65))];
                pDVar18.SetActive(true);
                iVar26 = (iVar26) + (1);
            }
            iVar7 = uStack_a0.mCreateRangeList.Count;
            pGVar10 = this.BKALILNOGOE.gameObject;
            if ((4) < (iVar7))
            {
                pGVar10.SetActive(true);
                pUVar25 = this.KLPKBJAFNKE;
                pTVar9 = TableManager.Instance;
                pSVar16 = pTVar9.GetDescription("combination_008");
                pUVar25.text = pSVar16;
                pUVar25 = this.NPHIFJOFMLP;
                puVar17 = 0;
                goto LAB_01caf998;
            }
        }
        else
        {
            iVar7 = CGPLAJNDFDA.mCreateRangeList.Count;
            if ((iVar7) < (5))
            {
                iVar26 = 0;
                while (true)
                {
                    iVar7 = uStack_a0.mCreateRangeList.Count;
                    if ((iVar7) <= (iVar26))
                    {
                        break;
                    }
                    pLVar27 = this.OCMCCGCFBGL;
                    iVar7 = uStack_a0.mCreateRangeList[iVar26];
                    pDVar18 = pLVar27[(iVar7) + (-(0x65))];
                    UtilityClass.SetActiveSafe(pDVar18, true);
                    iVar26 = (iVar26) + (1);
                }
            }
            else
            {
                iVar26 = 0;
                while (true)
                {
                    iVar7 = uStack_a0.mCreateRangeList.Count;
                    if ((iVar7) <= (iVar26))
                    {
                        break;
                    }
                    pLVar27 = this.OCMCCGCFBGL;
                    iVar7 = uStack_a0.mCreateRangeList[iVar26];
                    pDVar18 = pLVar27[(iVar7) + (-(0x65))];
                    UtilityClass.SetActiveSafe(pDVar18, false);
                    iVar26 = (iVar26) + (1);
                }
            }
            pGVar10 = this.BKALILNOGOE.gameObject;
        }
        pGVar10.SetActive(false);
        pUVar25 = this.KLPKBJAFNKE;
        pTVar9 = TableManager.Instance;
        pSVar16 = pTVar9.GetDescription("combination_002");
        pUVar25.text = pSVar16;
        pUVar25 = this.NPHIFJOFMLP;
        puVar17 = uStack_a0.mPrice;
    LAB_01caf998:
        pSVar16 = Inlined.FUN_024e6208(puVar17, "N0");
        pUVar25.text = pSVar16;
        if ((0) < (this.MGCPFNJFEKK))
        {
            iVar26 = 0;
            do
            {
                bVar5 = GStack_158.mGrade;
                pDVar18 = this.JHIOKKJNALF[iVar26];
                pDVar18.SetActive((iVar26) < (bVar5));
                iVar26 = (iVar26) + (1);
            } while ((iVar26) < (this.MGCPFNJFEKK));
        }
        this.AFKFMCNCGMB.text = GStack_158.mCharNameStr;
        this.PELKPBAOBHH.SetActive(true);
        this_07 = this.LJAEEIDLNFC;
        uVar8 = Inlined.FUN_01a25718(GStack_158);
        this_07.ShowAppearance(uVar8);
        this.RefreshCombinationButton();
        pTVar9 = TableManager.Instance;
        iVar7 = Inlined.FUN_01a25718(GStack_158);
        var auStack_320_2 = pTVar9.GetCharResourceTable(iVar7);
        this_00 = auStack_320_2.mAnimatorControllerNameStr;
        LNENGBAHBKI = auStack_320_2.mTableIDStr;
        pGVar10 = this.JBJPPBKHBLI.gameObject;
        pGVar10.SetActive(false);
        this_05 = new();
        this_05.AppendFormat("UI/Atlas/atlas_combination_{0}_A", LNENGBAHBKI);
        this_09 = this.JBJPPBKHBLI;
        pSVar16 = this_05.ToString();
        LNENGBAHBKI_00 = UIUtilityClass.LoadAtlas(pSVar16);
        this_09.atlas = LNENGBAHBKI_00;
        this.JBJPPBKHBLI.spriteName = LNENGBAHBKI;
        pCVar19 = new char[1];
        pCVar19[0] = '\\';
        pSVar21 = this_00.Split(pCVar19);
        if ((pSVar21.Length) != (0))
        {
            pSVar16 = pSVar21[pSVar21.Length - 1];
            pCVar19 = new char[1];
            pCVar19[0] = '_';
            pSVar21 = pSVar16.Split(pCVar19);
            this_06 = UPResourceManager.Instance;
            pSVar16 = GameDefine.EFFECT_COMBINATION_SCREEN_EFFECT;
            IBCMBJBAJOD = pSVar21[0];
            pSVar16 = UtilityClass.StrFormat("{0}{1}", pSVar16, IBCMBJBAJOD);
            pMVar22 = this_06.LoadResource<ScreenFlashEffectScriptableObjectData>(pSVar16, null, -(1), null, UPSoundManager.Type.None);
            if ((pMVar22.mSkillDamageScreenFlash) != (null))
            {
                bVar6 = pMVar22.mSkillDamageScreenFlash.IsActive();
                if (bVar6)
                {
                    this.BJAIMBPKNJP.mInTime = pMVar22.mSkillDamageScreenFlash.mInTime;
                    this.BJAIMBPKNJP.mKeepTime = pMVar22.mSkillDamageScreenFlash.mKeepTime;
                    this.BJAIMBPKNJP.mOutTime = pMVar22.mSkillDamageScreenFlash.mOutTime;
                    this.BJAIMBPKNJP.mColor = pMVar22.mSkillDamageScreenFlash.mColor;
                    this.BJAIMBPKNJP.mSpriteName = pMVar22.mSkillDamageScreenFlash.mSpriteName;
                }
                if ((this.EGIADEKGHIB) != (null))
                {
                    this.EGIADEKGHIB.SetActive(false);
                    return;
                }
            }
        }
    }

    public void ChangeInfo()
    {
        bool POCNBNHDDBG;
        UserInfo pPVar1;
        UI_Char_Combination_MatSlot[] pUVar3;
        int uVar4;

        pPVar1 = UserInfo.Instance;
        this.GEGFHGMODLK.text = string.Empty;
        this.MFLCAHFANCH.text = string.Empty;
        POCNBNHDDBG = this.CombinationMaterialPerfect();
        uVar4 = 0;
        while (true)
        {
            if ((this.BKMNMLCLMEJ.Length) <= (uVar4))
            {
                return;
            }
            pUVar3 = this.BKMNMLCLMEJ;
            if ((pUVar3.Length) <= (uVar4))
            {
                break;
            }
            pUVar3[uVar4].ShowSelect(POCNBNHDDBG);
            uVar4 = (uVar4) + (1);
        }
    }

    public bool CombinationMaterialPerfect()
    {
        int iVar1;
        int iVar2;
        UserInfo pPVar4;
        int index;
        UI_Char_Combination_MatSlot[] pUVar5;
        uint uVar6;
        List<int> this_00;
        CharacterObj GStack_120;

        uVar6 = 0;
        do
        {
            if ((this.BKMNMLCLMEJ.Length) <= (uVar6))
            {
                pPVar4 = UserInfo.Instance;
                this_00 = pPVar4.mCombinationCharacterStr.mCharIDList;
                index = 0;
                do
                {
                    iVar2 = this_00.Count;
                    if ((iVar2) <= (index))
                    {
                        return true;
                    }
                    iVar2 = this_00[index];
                    if ((iVar2) != (0))
                    {
                        uVar6 = 0;
                        do
                        {
                            if ((this.BKMNMLCLMEJ.Length) <= (uVar6))
                            {
                                return false;
                            }
                            pUVar5 = this.BKMNMLCLMEJ;
                            GStack_120 = pUVar5[uVar6].mCharObj;
                            iVar1 = GStack_120.mID;
                            iVar2 = this_00[index];
                            uVar6 = (uVar6) + (1);
                        } while ((iVar1) != (iVar2));
                    }
                    index = (index) + (1);
                } while (true);
            }
            pUVar5 = this.BKMNMLCLMEJ;
            GStack_120 = pUVar5[uVar6].mCharObj;
            uVar6 = (uVar6) + (1);
        } while ((GStack_120.mUID) != (0));
        return false;
    }

    public CombinationCharacterStr[] GetCombinationChars()
    {
        CombinationCharacterStr[] pGVar1;

        pGVar1 = this.GDOCPKLJIOI.ToArray();
        return pGVar1;
    }

    public void RefreshCombinationButton()
    {
        int iVar1;
        UserInfo this_00;
        UserInfo pPVar2;
        UILabel this_01;
        Color CVar3;
        Color CStack_60;

        this_00 = UserInfo.Instance;
        iVar1 = this_00.GetGoodsCount(GameDefine.EGAME_GOODS_TYPE.GOLD);
        pPVar2 = UserInfo.Instance;
        this_01 = this.NPHIFJOFMLP;
        if ((iVar1) < (pPVar2.mCombinationCharacterStr.mPrice))
        {
            CStack_60 = new(1.0f, 0.15f, 0.15f, 1.0f);
            CVar3 = CStack_60;
            this_01.color = CVar3;
            return;
        }
        CVar3 = Color.white;
        this_01.color = CVar3;
        return;
    }

    public bool SelectCombinationCharacter()
    {
        int iVar1;
        bool bVar2;
        UserInfo pPVar3;
        CommonMessageBox this_00;
        TableManager this_01;
        string NIALLLEJJJA;

        pPVar3 = UserInfo.Instance;
        iVar1 = pPVar3.mCombinationTableID;
        if ((iVar1) == (0))
        {
            this_00 = CommonMessageBox.Instance;
            this_01 = TableManager.Instance;
            NIALLLEJJJA = this_01.GetDescription("combination_007");
            this_00.ShowOk(NIALLLEJJJA, string.Empty, string.Empty, null);
            bVar2 = false;
        }
        else
        {
            bVar2 = true;
        }
        return bVar2;
    }

    public void SetCombinationCharacterRefresh(CombinationCharacterStr EANLOPNHBIE)
    {
        return;
    }

    public void ShowSelectedMatList(int CIHMPFHEDFF)
    {
        int index;
        bool bVar1;
        int iVar2;
        int iVar3;
        int iVar4;
        UserInfo pPVar5;
        UserInfo this_00;
        CommonMessageBox this_01;
        TableManager this_02;
        string NIALLLEJJJA;
        List<int> pUVar7;
        UI_Combination_List2 this_03;
        List<int> this_04;
        List<int> this_05;
        List<int> this_06;

        if ((this.GOPMAAKIHKP) != (false))
        {
            pPVar5 = UserInfo.Instance;
            if ((pPVar5.mCombinationCharacterStr.mID) == (0))
            {
                this_01 = CommonMessageBox.Instance;
                this_02 = TableManager.Instance;
                NIALLLEJJJA = this_02.GetDescription("combination_007");
                this_01.ShowOk(NIALLLEJJJA, string.Empty, string.Empty, null);
                return;
            }
            var pUVar7_1 = this.NOGKKOEONBF;
            bVar1 = pUVar7_1 == null;
            if (bVar1)
            {
                this.CreateMaterialList();
            }
            this_00 = UserInfo.Instance;
            this_05 = this_00.mCombinationCharacterStr.mCharIDList;
            pUVar7 = this_00.mCombinationCharacterStr.mRequiredGradeList;
            this_04 = this_00.mCombinationCharacterStr.mRequiredLevelList;
            this_06 = this_00.mCombinationCharacterStr.mRewardCharIDList;
            bVar1 = this.SelectCombinationCharacter();
            if (bVar1)
            {
                this_03 = this.NOGKKOEONBF;
                index = (CIHMPFHEDFF) - (100);
                iVar2 = this_05[index];
                //this_06[index];
                iVar3 = pUVar7[index];
                iVar4 = this_04[index];
                this_03.LCANCCCLPOD = index;
                this_03.BFCFBIAOKGD = iVar3;
                this_03.BLJAJHKEEPJ = iVar4;
                this_03.IGPNMMKCEJE = iVar2;
                this_03.UpdateContents();
                this.NOGKKOEONBF.Show();
                return;
            }
        }
        return;
    }

    public void AppearResultEnd()
    {
        UI_Combination_Result this_00;
        GameObject GJGPMOFDBLA;
        CharacterObj GStack_f0;

        this.MONIHIHGKFG.SetActive(true);
        this_00 = this.AEKOOCEJOGI;
        var auStack_1b0 = this._JPPNLNBIKBJ_k__BackingField;
        GJGPMOFDBLA = this.LJAEEIDLNFC._GKHDJBCBNFH_k__BackingField;
        GStack_f0 = auStack_1b0;
        this_00.SetCharInfo(GStack_f0, GJGPMOFDBLA, false);
        this.GOPMAAKIHKP = true;
        return;
    }

    public void AppearResultStart()
    {
        bool bVar1;
        int ALDBJDMLJFN;
        int DJEALHEMHFO;
        UserInfo pPVar2;
        TableManager this_00;
        GameObject x;
        UI_Combination_Effect this_01;
        CharacterTableStr GStack_270;
        CharacterObj GStack_1b8;
        CharacterTableStr GStack_f8;

        x = this.LJAEEIDLNFC._GKHDJBCBNFH_k__BackingField;
        bVar1 = x == null;
        if (bVar1)
        {
            pPVar2 = UserInfo.Instance;
            ALDBJDMLJFN = pPVar2.mCombinationCharacterStr.mRewardCharIDList[0];
            GStack_1b8 = UtilityClass.ChangeToInitCharObj(ALDBJDMLJFN, 1);
            this_01 = this.LJAEEIDLNFC;
            this_00 = TableManager.Instance;
            GStack_270 = this_00.GetCharacterTable(GStack_1b8.mID);
            GStack_f8 = GStack_270;
            DJEALHEMHFO = Inlined.FUN_01a25718(GStack_f8);
            this_01.CharacterSetting(DJEALHEMHFO);
        }
        this.LJAEEIDLNFC.ResultEffectFx();
        this.LJAEEIDLNFC.PlayAnimationCamera(UI_Combination_Effect.ECAMERA_STATE.RESULT_END);
        this.LJAEEIDLNFC.PlayAnimationCharacter(UI_Combination_Effect.ECHARACTER_STATE.RESULT_APPEAR);
        this.RefreshCombinationButton();
        SoundHelper.Play("se_ui_smon_result", 0.0f);
        return;
    }

    public void ClickResultOK()
    {
        this.LJAEEIDLNFC.EffectInit();
        this.CombinationSetting();
        this.RefreshCombinationButton();
        this.GOPMAAKIHKP = true;
        return;
    }

    public CharacterObj[] GetMatsToArray()
    {
        List<CharacterObj> this_00;
        CharacterObj[] pGVar2;
        UI_Char_Combination_MatSlot[] pUVar3;
        int uVar4;
        CharacterObj GStack_1d0;
        CharacterObj GStack_110;

        this_00 = new();
        uVar4 = 0;
        while (true)
        {
            if ((this.BKMNMLCLMEJ.Length) <= (uVar4))
            {
                pGVar2 = this_00.ToArray();
                return pGVar2;
            }
            pUVar3 = this.BKMNMLCLMEJ;
            if ((pUVar3.Length) <= (uVar4))
            {
                break;
            }
            GStack_1d0 = pUVar3[uVar4].mCharObj;
            GStack_110 = GStack_1d0;
            this_00.Add(GStack_110);
            uVar4 = (uVar4) + (1);
        }
        return null;
    }

    public void ReceiveGetCharCombinaion(Dictionary<string, object> GDCDAPAAKAG)
    {
        EGRAPHIC_QUALITY_TYPE EODEHPPLFGM;
        int ALDBJDMLJFN;
        SystemOption this_00;
        UserInfo pPVar3;
        Dictionary<string, object> GDCDAPAAKAG_00;
        CharacterObj[] pGVar4;
        UserInfo pUVar5;
        CombinationCharacterStr[] pGVar6;
        IEnumerator routine;
        UI_CombinationList this_01;
        UI_Char_Combination_MatSlot[] pUVar9;
        int uVar10;
        RewardItemObj GVar11;
        RewardItemObj.Item GStack_450;
        RewardItemObj.Item GStack_198;

        EODEHPPLFGM = (EGRAPHIC_QUALITY_TYPE)LocalPlayerData.GetInt(LocalPlayerData.Type.GRAPHIC_QUALITY);
        this_00 = SystemOption.Instance;
        this_00.SetGraphicQualityShader(EODEHPPLFGM, -(1));
        if ((this.LJAEEIDLNFC.mIsTest) == (false))
        {
            GDCDAPAAKAG_00 = GDCDAPAAKAG["reward_obj"] as Dictionary<string, object>;
            GVar11 = ServerObjectParser.ParseRewardItemObj(GDCDAPAAKAG_00, false);
            var pMVar8 = GVar11.mReward_item_obj_list;
            pGVar4 = this.GetMatsToArray();
            uVar10 = 0;
            while (true)
            {
                if ((pGVar4.Length) <= (uVar10))
                {
                    break;
                }
                pUVar5 = UserInfo.Instance;
                pUVar5.RemoveChar(pGVar4[uVar10].mUID);
                uVar10 = (uVar10) + (1);
            }
            pUVar5 = UserInfo.Instance;
            GStack_198 = pMVar8[0];
            var auStack_258 = GStack_198;
            var GStack_318_1 = auStack_258;
            pUVar5.AddNewChar(GStack_318_1.mCharObj);
            GStack_450 = pMVar8[0];
            this._JPPNLNBIKBJ_k__BackingField = GStack_450.mCharObj;
            pPVar3 = UserInfo.Instance;
            uVar10 = this._JPPNLNBIKBJ_k__BackingField.mID;
            pPVar3.mCombinationRewardList.Add(uVar10);
            this_01 = this.NOLLALHNDNG;
            pGVar6 = this.GetCombinationChars();
            this_01.FKELJBPLBHC = pGVar6;
            this_01.RefreshCombinationChars_1();
        }
        else
        {
            pPVar3 = UserInfo.Instance;
            ALDBJDMLJFN = pPVar3.mCombinationCharacterStr.mRewardCharIDList[0];
            GStack_198.mCharObj = UtilityClass.ChangeToInitCharObj(ALDBJDMLJFN, 1);
            this._JPPNLNBIKBJ_k__BackingField = GStack_198.mCharObj;
        }
        uVar10 = 0;
        while (true)
        {
            if ((this.BKMNMLCLMEJ.Length) <= (uVar10))
            {
                var pMVar8 = this.CoroutineBlock();
                this.StartCoroutine(pMVar8);
                routine = this.CoroutineShowResult();
                this.StartCoroutine(routine);
                SoundHelper.Play("se_ui_smon_start", 0.0f);
                return;
            }
            pUVar9 = this.BKMNMLCLMEJ;
            if ((pUVar9.Length) <= (uVar10))
            {
                break;
            }
            pUVar9[uVar10].FxTweenPlayForward();
            uVar10 = (uVar10) + (1);
        }
    }

    public void StopScreenFlash()
    {
        GameObject BGPFPBHEKJL;

        BGPFPBHEKJL = this.CKNDHLGGLNC.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
        return;
    }

    public void CombinationSetting()
    {
        bool bVar2;
        int iVar3;
        TableManager pTVar4;
        UserInfo pPVar5;
        GameObject pGVar6;
        string pSVar9;
        CommonMessageBox pCVar10;
        string pSVar11;
        string AHFAENKFOJE;
        GameObject pDVar12;
        int iVar15;
        UILabel pUVar16;
        UI_Char_Combination_MatSlot[] pUVar17;
        int uVar18;
        List<GameObject> pLVar19;

        pTVar4 = TableManager.Instance;
        bVar2 = pTVar4.IsBlockedFunctionControl("309005");
        if (bVar2)
        {
            pPVar5 = UserInfo.Instance;
            iVar3 = pPVar5.mCombinationCharacterStr.mCreateRangeList.Count;
            if ((4) < (iVar3))
            {
                pPVar5 = UserInfo.Instance;
                pPVar5.mCombinationCharacterStr = new();
                pPVar5 = UserInfo.Instance;
                pPVar5.mCombinationTableID = 0;
                this.PELKPBAOBHH.SetActive(false);
                pGVar6 = this.OFLHJMIMBHJ.gameObject;
                pGVar6.SetActive(true);
                pUVar16 = this.GEGFHGMODLK;
                pSVar9 = UtilityClass.StrFormat("{0}/{1}", 0, 0);
                pUVar16.text = pSVar9;
                pUVar16 = this.MFLCAHFANCH;
                pSVar9 = UtilityClass.StrFormat("{0}/{1}", 0, 0);
                pUVar16.text = pSVar9;
                this.NPHIFJOFMLP.text = "0";
                pGVar6 = this.JBJPPBKHBLI.gameObject;
                pGVar6.SetActive(false);
                this.NOLLALHNDNG.RefreshCombinationChars_1();
                this.LJAEEIDLNFC.ShowGem(true);
                this.LJAEEIDLNFC.ShowGemEffect();
                this.EGIADEKGHIB.SetActive(true);
                pCVar10 = CommonMessageBox.Instance;
                pTVar4 = TableManager.Instance;
                pSVar9 = pTVar4.GetDescription("combination_011");
                pTVar4 = TableManager.Instance;
                pSVar11 = pTVar4.GetDescription("common0003");
                pCVar10.ShowOk(pSVar9, string.Empty, pSVar11, null);
                goto LAB_01cb0f28;
            }
        }
        else
        {
            pPVar5 = UserInfo.Instance;
            iVar3 = pPVar5.mCombinationCharacterStr.mCreateRangeList.Count;
            if ((iVar3) == (5))
            {
                pCVar10 = CommonMessageBox.Instance;
                pTVar4 = TableManager.Instance;
                pSVar9 = pTVar4.GetDescription("combination_011");
                pTVar4 = TableManager.Instance;
                pSVar11 = pTVar4.GetDescription("combination_013");
                pTVar4 = TableManager.Instance;
                AHFAENKFOJE = pTVar4.GetDescription("common0003");
                pCVar10.ShowOk(pSVar9, pSVar11, AHFAENKFOJE, null);
            }
            pPVar5 = UserInfo.Instance;
            iVar3 = pPVar5.mCombinationCharacterStr.mCreateRangeList.Count;
            if ((iVar3) < (5))
            {
                iVar15 = 0;
                while (true)
                {
                    pPVar5 = UserInfo.Instance;
                    iVar3 = pPVar5.mCombinationCharacterStr.mCreateRangeList.Count;
                    if ((iVar3) <= (iVar15))
                    {
                        break;
                    }
                    pLVar19 = this.OCMCCGCFBGL;
                    pPVar5 = UserInfo.Instance;
                    iVar3 = pPVar5.mCombinationCharacterStr.mCreateRangeList[iVar15];
                    pDVar12 = pLVar19[(iVar3) + (-(0x65))];
                    UtilityClass.SetActiveSafe(pDVar12, true);
                    iVar15 = (iVar15) + (1);
                }
            }
            else
            {
                iVar15 = 0;
                while (true)
                {
                    pPVar5 = UserInfo.Instance;
                    iVar3 = pPVar5.mCombinationCharacterStr.mCreateRangeList.Count;
                    if ((iVar3) <= (iVar15))
                    {
                        break;
                    }
                    pLVar19 = this.OCMCCGCFBGL;
                    pPVar5 = UserInfo.Instance;
                    iVar3 = pPVar5.mCombinationCharacterStr.mCreateRangeList[iVar15];
                    pDVar12 = pLVar19[(iVar3) + (-(0x65))];
                    UtilityClass.SetActiveSafe(pDVar12, false);
                    iVar15 = (iVar15) + (1);
                }
            }
        }
        this.GEGFHGMODLK.text = String.Empty;
        this.MFLCAHFANCH.text = String.Empty;
    LAB_01cb0f28:
        pGVar6 = this.HEFEKHLDEBK.gameObject;
        pGVar6.SetActive(true);
        this.IHOKKNJMEPH.SetActive(true);
        this.MONIHIHGKFG.SetActive(false);
        pGVar6 = this.NHFHOFODOOA.gameObject;
        pGVar6.SetActive(true);
        uVar18 = 0;
        while (true)
        {
            if ((this.BKMNMLCLMEJ.Length) <= (uVar18))
            {
                uVar18 = 0;
                while (true)
                {
                    if ((this.BKMNMLCLMEJ.Length) <= (uVar18))
                    {
                        return;
                    }
                    pUVar17 = this.BKMNMLCLMEJ;
                    if ((pUVar17.Length) <= (uVar18))
                    {
                        break;
                    }
                    pUVar17[uVar18].ShowSelect(false);
                    uVar18 = (uVar18) + (1);
                }
            }
            pUVar17 = this.BKMNMLCLMEJ;
            pUVar17[uVar18].Clear();
            pUVar17 = this.BKMNMLCLMEJ;
            if ((pUVar17[uVar18]) == (null))
            {
                break;
            }
            pUVar17[uVar18].FxTweenInit();
            uVar18 = (uVar18) + (1);
        }
    }

    public IEnumerator CoroutineBlock()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        UIManager pUVar1;
        WaitForSeconds pWVar2;
        UI_Combination pUVar3;

        while (true)
        {
            if ((DKPPOLODFOJ) == (1))
            {
                DKPPOLODFOJ = -(1);
                pUVar1 = UIManager.Instance;
                pUVar1.DeleteSubUI(UIManager.eSUB_UI.UI_Block);
            }
            else if (DKPPOLODFOJ == 0)
            {
                DKPPOLODFOJ = -(1);
                pUVar3 = this;
                pUVar1 = UIManager.Instance;
                if ((pUVar1) != (null))
                {
                    pUVar1.CreateSubUI(UIManager.eSUB_UI.UI_Block);
                    if ((pUVar3) != (null))
                    {
                        pWVar2 = pUVar3.MHGPNDECLLJ;
                        DKPPOLODFOJ = 1;
                        HNDLHAEMIJF = pWVar2;
                        yield return HNDLHAEMIJF; continue;
                    }
                }
            }
            yield break;
        }
    }

    public IEnumerator CoroutineShowResult()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        GameObject pGVar1;
        WaitForSeconds pWVar2;
        UI_Combination this_00;

        while (true)
        {
            this_00 = this;
            if ((DKPPOLODFOJ) == (1))
            {
                DKPPOLODFOJ = -(1);
                pGVar1 = this_00.HEFEKHLDEBK.gameObject;
                pGVar1.SetActive(false);
                this_00.IHOKKNJMEPH.SetActive(false);
                pGVar1 = this_00.NHFHOFODOOA.gameObject;
                pGVar1.SetActive(false);
                this_00.LJAEEIDLNFC.PlayAnimationCamera(UI_Combination_Effect.ECAMERA_STATE.END);
                this_00.LJAEEIDLNFC.ResultEffectBG();
                this_00.ClearUpdate(this_00._JPPNLNBIKBJ_k__BackingField.mID);
            }
            else if (DKPPOLODFOJ == 0)
            {
                DKPPOLODFOJ = -(1);
                if ((this_00) != (null))
                {
                    pWVar2 = this_00.HKMIOOPEBOH;
                    DKPPOLODFOJ = 1;
                    HNDLHAEMIJF = pWVar2;
                    yield return HNDLHAEMIJF; continue;
                }
            }
            yield break;
        }
    }

    public void EndAppear()
    {
        ScreenFlashManager this_00;
        GameObject this_01;

        this_00 = ScreenFlashManager.Instance;
        this_00.PlayCombinationScreenFlash(this.BJAIMBPKNJP);
        this_01 = this.JBJPPBKHBLI.gameObject;
        this_01.SetActive(true);
        return;
    }

    public void ClearUpdate(int EOFAECOMDFL)
    {
        int iVar1;
        TableManager this_00;
        int index;
        int index_00;
        CombinationCharacterStr GStack_150;

        index = 0;
        do
        {
            iVar1 = this.GDOCPKLJIOI.Count;
            if ((iVar1) <= (index))
            {
                return;
            }
            index_00 = 0;
            while (true)
            {
                var auStack_118 = this.GDOCPKLJIOI[index];
                iVar1 = auStack_118.mRewardCharIDList.Count;
                if ((iVar1) <= (index_00))
                {
                    break;
                }
                auStack_118 = this.GDOCPKLJIOI[index];
                iVar1 = auStack_118.mRewardCharIDList[index_00];
                index_00 = (index_00) + (1);
                if ((iVar1) == (EOFAECOMDFL))
                {
                    this_00 = TableManager.Instance;
                    var auStack_118_1 = this_00.GetCharacterTable(EOFAECOMDFL);
                    GStack_150 = this.GDOCPKLJIOI[index];
                    if ((GStack_150.mCreateRangeList) != (null))
                    {
                        GStack_150.mCreateRangeList.Add(auStack_118_1.mAttackRangeTableID);
                        var this_01 = this.OCMCCGCFBGL[(auStack_118_1.mAttackRangeTableID) + (-(0x65))];
                        if ((this_01) != (null))
                        {
                            this_01.SetActive(true);
                            return;
                        }
                    }
                }
            }
            index = (index) + (1);
        } while (true);
    }

    public void SetScreenFlash(float FLPFOMNADLJ, float MJAFHDDBMID, float BEJJHEMFKDB, Color EBABLLOEBML, string DAJPGGGHDHI)
    {
        GameObject BGPFPBHEKJL;
        BGPFPBHEKJL = this.CKNDHLGGLNC.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
        this.CKNDHLGGLNC.DoFade(FLPFOMNADLJ, MJAFHDDBMID, BEJJHEMFKDB, EBABLLOEBML, DAJPGGGHDHI);
        return;
    }

    public void PlayVFXTutorial(bool PDDAFEAEAKA)
    {
        int iVar1;
        bool bVar2;
        string n;
        Transform pTVar3;
        TweenScale this_00;
        TweenAlpha this_01;
        GameObject BGPFPBHEKJL;
        GameObject x;
        int iVar4;
        float fVar5;
        int iStack_74;

        BGPFPBHEKJL = this.GDOECNAGGFK;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, PDDAFEAEAKA);
        x = this.GDOECNAGGFK;
        bVar2 = x != null;
        if ((bVar2) && (PDDAFEAEAKA))
        {
            iVar4 = 0;
            do
            {
                iVar1 = (iVar4) + (1);
                iStack_74 = iVar1;
                n = UtilityClass.StrFormat("Brim_{0}", iStack_74);
                pTVar3 = this.GDOECNAGGFK.transform;
                pTVar3 = pTVar3.Find(n);
                this_00 = pTVar3.GetComponent<TweenScale>();
                pTVar3 = this.GDOECNAGGFK.transform;
                pTVar3 = pTVar3.Find(n);
                this_01 = pTVar3.GetComponent<TweenAlpha>();
                fVar5 = ((iVar4) * (0.3f)) + (0.1f);
                this_00.duration = 0.35f;
                this_00.delay = fVar5;
                this_00.ignoreTimeScale = true;
                this_00.ResetToBeginning();
                this_00.PlayForward();
                this_01.duration = 0.35f;
                this_01.delay = fVar5;
                this_01.ignoreTimeScale = true;
                this_01.ResetToBeginning();
                this_01.PlayForward();
                iVar4 = iVar1;
            } while ((iVar1) != (5));
        }
        return;
    }
}