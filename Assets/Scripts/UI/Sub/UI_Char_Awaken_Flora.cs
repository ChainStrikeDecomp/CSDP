using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

public class UI_Char_Awaken_Flora : BaseSubUI
{
    private GameDefine.CharacterObj FHKHNNOKAMK;
    private Transform CGDAJOLOFKG;
    private Transform MCOLLABHEOP;
    private UISprite HEKPEDKFAFI;
    private UISprite PGOJJPHFMNI;
    private UILabel DAGBHLBLNIB;
    private UILabel JEGAFAPHPOE;
    private UILabel KHHIHBKEFNE;
    private UILabel LIIJFEDBPLA;
    private GameObject[] FLEBOGLGJOF;
    private GameObject[] NAMNOFNBBDD;
    private Material GGNOOIAMCLA;
    private BoxCollider NCFMHOMADNH;
    private TweenAlpha EILMLAHEKKH;
    private UIButton KLBHOPKIMLI;
    private List<MaterialSlot> JMFPIJDGNEA;
    private List<int> CPMJBEMABNB;
    private eSTATE LLADDCOAGMM;
    public int mMaterialID;
    public int mTotalCount;
    private GameDefine.eBEAWAKEN_OPTION JEDHNJELMCB;

    public enum eSTATE
    {
        NOT_ENOUGH_MATERIAL = 0,
        NOT_ENOUGH_GOLD = 1,
        ENOUGH = 2
    }

    public struct Material
    {
        public UISprite mSpIcon;
        public UILabel mLbNeedNum;
        public UILabel mLbCurNum_enough;
        public UILabel mLbCurNum_notEnough;
        public UILabel mLbName;
        public Transform mTrPos;
    }

    public class MaterialSlot : MonoBehaviour
    {
        public Transform mDimd;
        public Transform mSelectLight;
        public UILabel mLbCount;
        public TweenPosition mTP;
        public TweenAlpha mTA;

        public void Init()
        {
            Transform pTVar1;
            UILabel pUVar2;
            TweenPosition pTVar3;
            TweenAlpha pTVar4;

            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("Dimd");
            this.mDimd = pTVar1;
            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("SelectLight");
            this.mSelectLight = pTVar1;
            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("Label_Count");
            pUVar2 = pTVar1.GetComponent<UILabel>();
            this.mLbCount = pUVar2;
            pTVar1 = this.transform;
            pTVar3 = pTVar1.GetComponent<TweenPosition>();
            this.mTP = pTVar3;
            pTVar1 = this.transform;
            pTVar4 = pTVar1.GetComponent<TweenAlpha>();
            this.mTA = pTVar4;
            return;
        }

        public void SetCount(int AEPDIAIEBAP)
        {
            string ppSVar1;
            GameObject pGVar2;
            UILabel this_00;
            string pSVar3;
            int iStack_34;

            pGVar2 = this.mDimd.gameObject;
            UtilityClass.SetActiveSafe(pGVar2, (AEPDIAIEBAP) == (0));
            pGVar2 = this.mSelectLight.gameObject;
            ppSVar1 = "[FFFFFF]";
            if ((AEPDIAIEBAP) != (0))
            {
                ppSVar1 = "[9ff21e]";
            }
            UtilityClass.SetActiveSafe(pGVar2, (AEPDIAIEBAP) != (0));
            pSVar3 = ppSVar1;
            this_00 = this.mLbCount;
            iStack_34 = AEPDIAIEBAP;
            pSVar3 = UtilityClass.StrFormat_1("{0}x{1}", pSVar3, iStack_34);
            this_00.text = pSVar3;
            return;
        }

        public void ShowOnOff(bool EHBAEIFKANF, Action HDGCLIFLPGN)
        {
            TweenAlpha this_02;
            TweenPosition this_03;

            var act = HDGCLIFLPGN;
            if ((HDGCLIFLPGN) != (null))
            {
                this_03 = this.mTP;
                this_03.SetOnFinished(() => act.Invoke());
            }
            this_02 = this.mTA;
            if (!(EHBAEIFKANF))
            {
                this_02.PlayReverse();
                if ((this.mTP) != (null))
                {
                    this.mTP.PlayReverse();
                    return;
                }
            }
            this_02.ResetToBeginning();
            this.mTP.ResetToBeginning();
            this.mTA.PlayForward();
            if ((this.mTP) != (null))
            {
                this.mTP.PlayForward();
                return;
            }
        }
    }

    public override void Awake()
    {
        int uVar1;
        Transform pTVar2;
        TweenAlpha pTVar3;
        UISprite pUVar5;
        UILabel pUVar6;
        TableManager pTVar7;
        string pSVar8;
        GameObject pGVar10;
        UIButton pUVar13;
        UIButton this_00;
        MaterialSlot this_01;
        List<EventDelegate> pLVar15;
        int iVar16;
        GameObject[] pGVar17;

        base.Awake();
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Single");
        this.CGDAJOLOFKG = pTVar2;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Multi");
        this.MCOLLABHEOP = pTVar2;
        pTVar2 = this.CGDAJOLOFKG.transform;
        pTVar2 = pTVar2.Find("Group_Awaken");
        pTVar3 = pTVar2.GetComponent<TweenAlpha>();
        this.EILMLAHEKKH = pTVar3;
        pLVar15 = pTVar3.onFinished;
        EventDelegate.Set(pLVar15, () =>
        {
            eBEAWAKEN_OPTION iVar1;
            GameObject BGPFPBHEKJL;

            BGPFPBHEKJL = this.CGDAJOLOFKG.gameObject;
            iVar1 = this.JEDHNJELMCB;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, (iVar1) == (0));
            return;
        });
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Single/Group_Awaken/Slot/Common_CharacterInfo/Portrait");
        pUVar5 = pTVar2.GetComponent<UISprite>();
        this.HEKPEDKFAFI = pUVar5;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Single/Group_Awaken/Slot_Awaken/Common_CharacterInfo/Portrait");
        pUVar5 = pTVar2.GetComponent<UISprite>();
        this.PGOJJPHFMNI = pUVar5;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Single/Group_Awaken/Label_Description");
        pUVar6 = pTVar2.GetComponent<UILabel>();
        this.KHHIHBKEFNE = pUVar6;
        pTVar7 = TableManager.Instance;
        pSVar8 = pTVar7.GetDescription("guardianmanage_0235");
        pUVar6.text = pSVar8;
        var uVar18 = 0;
        do
        {
            pGVar17 = this.FLEBOGLGJOF;
            pTVar2 = this.transform;
            pSVar8 = UtilityClass.StrFormat("Group_Single/Group_Awaken/Slot/Common_CharacterInfo/GradeGroup/Grade{0}", uVar18);
            pTVar2 = pTVar2.Find(pSVar8);
            pGVar10 = pTVar2.gameObject;
            pGVar17[uVar18] = pGVar10;
            pGVar17 = this.NAMNOFNBBDD;
            pTVar2 = this.transform;
            pSVar8 = UtilityClass.StrFormat("Group_Single/Group_Awaken/Slot_Awaken/Common_CharacterInfo/GradeGroup/Grade{0}", uVar18);
            pTVar2 = pTVar2.Find(pSVar8);
            pGVar10 = pTVar2.gameObject;
            uVar1 = (uVar18) + (1);
            pGVar17[uVar18] = pGVar10;
            uVar18 = uVar1;
        } while ((uVar1) != (6));
        this.InitMats();
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Single/Group_Cost/Label_Cost");
        pUVar6 = pTVar2.GetComponent<UILabel>();
        this.DAGBHLBLNIB = pUVar6;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Single/Group_Cost/UI_Char_Awaken_Flora_Btn_Awaken");
        pUVar13 = pTVar2.GetComponent<UIButton>();
        pLVar15 = pUVar13.onClick;
        EventDelegate.Set(pLVar15, this.ClickAwaken);
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Single/Group_Cost/UI_Char_Awaken_Flora_Btn_Awaken/Label_Awaken");
        pUVar6 = pTVar2.GetComponent<UILabel>();
        pTVar7 = TableManager.Instance;
        pSVar8 = pTVar7.GetDescription("guardianmanage_0142");
        pUVar6.text = pSVar8;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Single/Group_Cost/UI_Char_Awaken_Flora_Btn_Awaken_All1");
        pUVar13 = pTVar2.GetComponent<UIButton>();
        pLVar15 = pUVar13.onClick;
        EventDelegate.Set(pLVar15, () =>
        {
            this.JEDHNJELMCB = eBEAWAKEN_OPTION.MULTI;
            this.SetAwakenOption();
            return;
        });
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Single/Group_Cost/UI_Char_Awaken_Flora_Btn_Awaken_All1/Label_Awaken");
        pUVar6 = pTVar2.GetComponent<UILabel>();
        pTVar7 = TableManager.Instance;
        pSVar8 = pTVar7.GetDescription("guardianmanage_0008_f");
        pUVar6.text = pSVar8;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Multi/Group_Cost_All/Label_Cost");
        pUVar6 = pTVar2.GetComponent<UILabel>();
        this.JEGAFAPHPOE = pUVar6;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Multi/Group_Cost_All/Label_Flora_Count");
        pUVar6 = pTVar2.GetComponent<UILabel>();
        this.LIIJFEDBPLA = pUVar6;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Multi/Group_Cost_All/UI_Char_Awaken_Flora_Btn_Awaken_All2");
        this_00 = pTVar2.GetComponent<UIButton>();
        this.KLBHOPKIMLI = this_00;
        var pUVar13_1 = this_00.GetComponent<BoxCollider>();
        this.NCFMHOMADNH = pUVar13_1;
        if ((this.KLBHOPKIMLI) != (null))
        {
            pLVar15 = this.KLBHOPKIMLI.onClick;
            EventDelegate.Set(pLVar15, this.ClickAwakenAll);
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Group_Multi/Group_Cost_All/UI_Char_Awaken_Flora_Btn_Awaken_All2/Label_Awaken");
            pUVar6 = pTVar2.GetComponent<UILabel>();
            pTVar7 = TableManager.Instance;
            pSVar8 = pTVar7.GetDescription("guardianmanage_0142");
            pUVar6.text = pSVar8;
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Group_Multi/Group_Cost_All/UI_Char_Awaken_Flora_Btn_Awaken_Cancel");
            pUVar13 = pTVar2.GetComponent<UIButton>();
            pLVar15 = pUVar13.onClick;
            EventDelegate.Set(pLVar15, () =>
            {
                UIManager this_00;
                UI_Char this_01;
                IEnumerator routine;
                CharacterObj GStack_e0;

                this_00 = UIManager.Instance;
                this_01 = this_00.GetCurrentMainUI() as UI_Char;
                this.JEDHNJELMCB = 0;
                this.SetAwakenOption();
                GStack_e0 = this_01.FNFGNLGLPEC;
                routine = this_01.Set3dChar(GStack_e0, true);
                this_01.StartCoroutine(routine);
                return;
            });
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Group_Multi/Group_Cost_All/UI_Char_Awaken_Flora_Btn_Awaken_Cancel/Label_Awaken");
            pUVar6 = pTVar2.GetComponent<UILabel>();
            pTVar7 = TableManager.Instance;
            pSVar8 = pTVar7.GetDescription("common0008");
            pUVar6.text = pSVar8;
            this.JMFPIJDGNEA.Clear();
            iVar16 = 1;
            do
            {
                pSVar8 = UtilityClass.StrFormat("Group_Multi/Group_Awaken_All/Slot{0}", iVar16);
                pTVar2 = this.transform;
                pTVar2 = pTVar2.Find(pSVar8);
                pGVar10 = pTVar2.gameObject;
                this_01 = pGVar10.AddComponent<MaterialSlot>();
                this_01.Init();
                this.JMFPIJDGNEA.Add(this_01);
                iVar16 = (iVar16) + (1);
            } while ((iVar16) != (6));
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Group_Single/Btn_guide");
            pUVar13 = pTVar2.GetComponent<UIButton>();
            pLVar15 = pUVar13.onClick;
            EventDelegate.Set(pLVar15, () =>
            {
                UIManager this_00;
                UI_Settings_Help this_01;

                this_00 = UIManager.Instance;
                this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Settings_Help) as UI_Settings_Help;
                this_01.Init(0x271c8, false, null);
                return;
            });
            if ((this.MCOLLABHEOP) != (null))
            {
                pGVar10 = this.MCOLLABHEOP.gameObject;
                UtilityClass.SetActiveSafe(pGVar10, false);
                if ((this.CGDAJOLOFKG) != (null))
                {
                    pGVar10 = this.CGDAJOLOFKG.gameObject;
                    UtilityClass.SetActiveSafe(pGVar10, true);
                    if ((this.EILMLAHEKKH) != (null))
                    {
                        this.EILMLAHEKKH.PlayReverse();
                        return;
                    }
                }
            }
        }
    }

    public UI_Char_Awaken_Flora()
    {
        GameObject[] pGVar1;
        List<MaterialSlot> this_00;
        List<int> this_01;

        pGVar1 = new GameObject[6];
        this.FLEBOGLGJOF = pGVar1;
        pGVar1 = new GameObject[6];
        this.NAMNOFNBBDD = pGVar1;
        this_00 = new();
        this.JMFPIJDGNEA = this_00;
        this_01 = new();
        this.CPMJBEMABNB = this_01;
        this.LLADDCOAGMM = eSTATE.ENOUGH;
        return;
    }

    public void ClickAwaken()
    {
        bool bVar1;
        UI_Char_Awaken_Flora.eSTATE UVar2;
        TableManager pTVar3;
        CommonMessageBox pCVar4;
        string pSVar5;
        string AACDGMKJPIM;

        pTVar3 = TableManager.Instance;
        bVar1 = pTVar3.IsBlockedFunctionControl("CharAwaken");
        if (!(bVar1))
        {
            UVar2 = this.GetState();
            if ((UVar2) == (eSTATE.ENOUGH))
            {
                pTVar3 = TableManager.Instance;
                pSVar5 = pTVar3.GetDescription("guardianmanage_0062");
                pCVar4 = CommonMessageBox.Instance;
                AACDGMKJPIM = string.Empty;
                pCVar4.ShowYesNo(pSVar5, AACDGMKJPIM, AACDGMKJPIM, (HPKAGJKGDMC) =>
                {
                    int LHKPECKFEBM;
                    NetworkManager this_00;
                    HttpData_SetCharAwaken BMNGCPCMGPJ;

                    if ((HPKAGJKGDMC) != (UI_MessageBox.Action.Yes))
                    {
                        return;
                    }
                    this_00 = NetworkManager.Instance;
                    LHKPECKFEBM = this.FHKHNNOKAMK.mUID;
                    BMNGCPCMGPJ = new(LHKPECKFEBM);
                    this_00.SendPacket<HttpData_SetCharAwaken>(BMNGCPCMGPJ, this.ReceiveAwaken, true);
                    return;
                });
                return;
            }
            else
            {
                if ((UVar2) != (eSTATE.NOT_ENOUGH_GOLD))
                {
                    if ((UVar2) != (eSTATE.NOT_ENOUGH_MATERIAL))
                    {
                        return;
                    }
                    pTVar3 = TableManager.Instance;
                    pSVar5 = pTVar3.GetDescription("guardianmanage_0201");
                    pCVar4 = CommonMessageBox.Instance;
                    pCVar4.ShowOk(pSVar5, string.Empty, string.Empty, null);
                    return;
                }
                pTVar3 = TableManager.Instance;
                pSVar5 = pTVar3.GetDescription("common_msg0009");
                pCVar4 = CommonMessageBox.Instance;
                AACDGMKJPIM = string.Empty;
                pCVar4.ShowYesNo(pSVar5, AACDGMKJPIM, AACDGMKJPIM, (HPKAGJKGDMC) =>
                {
                    UIManager this_00;
                    UI_Shop this_01;
                    if ((HPKAGJKGDMC) == (UI_MessageBox.Action.Yes))
                    {
                        this_00 = UIManager.Instance;
                        this_01 = this_00.CreateMainUI(UIManager.eMAIN_UI.UI_Shop) as UI_Shop;
                        this_01.Init(UI_Shop.TabType.ChargeGoods, false);
                        this_01.SetFocus(1.0f);
                        return;
                    }
                    return;
                });
                return;
            }
        }
        pCVar4 = CommonMessageBox.Instance;
        pTVar3 = TableManager.Instance;
        pSVar5 = pTVar3.GetDescription("common_msg0052");
        pCVar4.ShowOk(pSVar5, string.Empty, string.Empty, null);
        return;
    }

    public void ClickAwakenAll()
    {
        eSTATE iVar1;
        TableManager pTVar2;
        string pSVar3;
        CommonMessageBox pCVar4;
        string AACDGMKJPIM;

        iVar1 = this.LLADDCOAGMM;
        if ((iVar1) == eSTATE.ENOUGH)
        {
            pTVar2 = TableManager.Instance;
            pSVar3 = pTVar2.GetDescription("guardianmanage_0062_f");
            pCVar4 = CommonMessageBox.Instance;
            AACDGMKJPIM = string.Empty;
            pCVar4.ShowYesNo(pSVar3, AACDGMKJPIM, AACDGMKJPIM, (HPKAGJKGDMC) =>
            {
                NetworkManager this_00;
                HttpData_SetFloraAwaken this_01;
                List<int> NGDLEGNGNAP;

                if ((HPKAGJKGDMC) != (UI_MessageBox.Action.Yes))
                {
                    return;
                }
                this_00 = NetworkManager.Instance;
                NGDLEGNGNAP = this.CPMJBEMABNB;
                this_01 = new(NGDLEGNGNAP);
                this_00.SendPacket<HttpData_SetFloraAwaken>(this_01, this.ReceiveAwakenAll, true);
                return;
            });
            return;
        }
        else
        {
            if ((iVar1) != eSTATE.NOT_ENOUGH_GOLD)
            {
                if ((iVar1) != eSTATE.NOT_ENOUGH_MATERIAL)
                {
                    return;
                }
                pTVar2 = TableManager.Instance;
                pSVar3 = pTVar2.GetDescription("guardianmanage_0201");
                pCVar4 = CommonMessageBox.Instance;
                pCVar4.ShowOk(pSVar3, string.Empty, string.Empty, null);
                return;
            }
            pTVar2 = TableManager.Instance;
            pSVar3 = pTVar2.GetDescription("common_msg0009");
            pCVar4 = CommonMessageBox.Instance;
            AACDGMKJPIM = string.Empty;
            pCVar4.ShowYesNo(pSVar3, AACDGMKJPIM, AACDGMKJPIM, (HPKAGJKGDMC) =>
            {
                UIManager this_00;
                UI_Shop this_01;
                if ((HPKAGJKGDMC) == (UI_MessageBox.Action.Yes))
                {
                    this_00 = UIManager.Instance;
                    this_01 = this_00.CreateMainUI(UIManager.eMAIN_UI.UI_Shop) as UI_Shop;
                    this_01.Init(UI_Shop.TabType.ChargeGoods, false);
                    this_01.SetFocus(1.0f);
                    return;
                }
                return;
            });
            return;
        }
    }

    public void InitMats()
    {
        Transform pTVar1;
        UISprite pUVar2;
        UILabel pUVar3;
        UIEventTrigger pUVar4;
        List<EventDelegate> pLVar7;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_material/Slot1/Item");
        pUVar2 = pTVar1.GetComponent<UISprite>();
        this.GGNOOIAMCLA.mSpIcon = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_material/Slot1/Label_data");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.GGNOOIAMCLA.mLbNeedNum = pUVar3;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_material/Slot1/Label_data/Label_data2");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.GGNOOIAMCLA.mLbCurNum_enough = pUVar3;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_material/Slot1/Label_data/Label_data3");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.GGNOOIAMCLA.mLbCurNum_notEnough = pUVar3;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_material/Slot1/Label_Name");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.GGNOOIAMCLA.mLbName = pUVar3;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_material/Slot1/Tooltip_Position");
        this.GGNOOIAMCLA.mTrPos = pTVar1;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_material/Slot1");
        pUVar4 = pTVar1.GetComponent<UIEventTrigger>();
        pLVar7 = pUVar4.onPress;
        EventDelegate.Set(pLVar7, () =>
        {
            TableManager pTVar1;
            Transform OHJPMCMDAFE;
            ItemTableStr GStack_228;
            ItemTableStr GStack_1d8;
            CharGradeTable GStack_188;
            CharacterTableStr GStack_108;

            pTVar1 = TableManager.Instance;
            GStack_108 = pTVar1.GetCharacterTable(this.FHKHNNOKAMK.mID);
            pTVar1 = TableManager.Instance;
            GStack_188 = pTVar1.GetCharGradeTable(GStack_108.mBorn_grade, GStack_108.mGrade, GStack_108.mAttackRangeTableID, GameDefine.ELEGEND_CHAR_TYPE.NONE);
            pTVar1 = TableManager.Instance;
            GStack_1d8 = pTVar1.GetItemInfo(GStack_188.mAwk_material_1_id);
            OHJPMCMDAFE = this.GGNOOIAMCLA.mTrPos;
            GStack_228 = GStack_1d8;
            this.ShowTooltip(OHJPMCMDAFE, GStack_228);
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
        return;
    }

    public void SetCheckedFlora(List<CharacterObj> GKMEFHBPPKM)
    {
        int key;
        int iVar1;
        bool bVar4;
        int iVar5;
        Dictionary<int, int> this_00;
        TableManager pTVar6;
        string LNENGBAHBKI;
        MaterialSlot this_01;
        int FNJBFIIENIL;
        UILabel this_02;
        int FLKCJOEJJFM;
        int iVar7;
        List<int> this_03;
        int iVar8;
        GameTableDataStr GVar9;
        CharGradeTable GStack_258;
        CharacterTableStr GStack_1d8;
        CharacterObj GStack_120;

        this_00 = new();
        this.CPMJBEMABNB.Clear();
        iVar7 = 0;
        FNJBFIIENIL = 0;
        FLKCJOEJJFM = 0;
        while (true)
        {
            iVar5 = GKMEFHBPPKM.Count;
            if ((iVar5) <= (iVar7))
            {
                break;
            }
            pTVar6 = TableManager.Instance;
            GStack_120 = GKMEFHBPPKM[iVar7];
            GStack_1d8 = pTVar6.GetCharacterTable(GStack_120.mID);
            var bVar3 = GStack_1d8.mGrade;
            var bVar2 = GStack_1d8.mBorn_grade;
            iVar8 = GStack_1d8.mAttackRangeTableID;
            pTVar6 = TableManager.Instance;
            GStack_258 = pTVar6.GetCharGradeTable(bVar2, bVar3, iVar8, GameDefine.ELEGEND_CHAR_TYPE.NONE);
            iVar1 = GStack_258.mAwk_gold_price;
            iVar8 = GStack_258.mAwk_material_1_count;
            key = (bVar3) - (1);
            bVar4 = this_00.ContainsKey(key);
            if (bVar4)
            {
                iVar5 = this_00[key];
                this_00[key] = (iVar5) + (1);
            }
            else
            {
                this_00.Add(key, 1);
            }
            this_03 = this.CPMJBEMABNB;
            FLKCJOEJJFM = (iVar1) + (FLKCJOEJJFM);
            FNJBFIIENIL = (iVar8) + (FNJBFIIENIL);
            GStack_120 = GKMEFHBPPKM[iVar7];
            this_03.Add(GStack_120.mUID);
            iVar7 = (iVar7) + (1);
        }
        this.mTotalCount = FNJBFIIENIL;
        this.SetPrice(FLKCJOEJJFM);
        if (((GKMEFHBPPKM) == (null)) || GKMEFHBPPKM.Count == 0)
        {
            this_00.Clear();
            this.NCFMHOMADNH.enabled = false;
            this.KLBHOPKIMLI.normalSprite = "ui_btn_1";
        }
        else
        {
            this.KLBHOPKIMLI.normalSprite = "ui_btn_2";
            this.NCFMHOMADNH.enabled = true;
        }
        this.SetMatCount(FNJBFIIENIL);
        this.SetState(FLKCJOEJJFM, FNJBFIIENIL);
        this_02 = this.LIIJFEDBPLA;
        pTVar6 = TableManager.Instance;
        if ((pTVar6) != (null))
        {
            GVar9 = pTVar6.GetGameInfo(0x495d6, 0);
            LNENGBAHBKI = UtilityClass.StrFormat_1("{0}/{1}", GKMEFHBPPKM.Count, GVar9.mValue01);
            this_02.text = LNENGBAHBKI;
            iVar7 = 0;
            while (true)
            {
                iVar5 = this.JMFPIJDGNEA.Count;
                if ((iVar5) <= (iVar7))
                {
                    return;
                }
                bVar4 = this_00.ContainsKey(iVar7);
                if ((this.JMFPIJDGNEA) == (null))
                {
                    break;
                }
                this_01 = this.JMFPIJDGNEA[iVar7];
                if (bVar4)
                {
                    iVar5 = this_00[iVar7];
                }
                else
                {
                    iVar5 = 0;
                }
                this_01.SetCount(iVar5);
                iVar7 = (iVar7) + (1);
            }
        }
    }

    public eSTATE GetState()
    {
        int iVar1;
        int iVar2;
        TableManager pTVar3;
        UserInfo pUVar4;
        ItemObj GVar5;
        CharGradeTable GStack_198;
        CharacterTableStr local_118;

        if ((this.JEDHNJELMCB) == (0))
        {
            pTVar3 = TableManager.Instance;
            local_118 = pTVar3.GetCharacterTable(this.FHKHNNOKAMK.mID);
            pTVar3 = TableManager.Instance;
            GStack_198 = pTVar3.GetCharGradeTable(local_118.mBorn_grade, local_118.mGrade, local_118.mAttackRangeTableID, GameDefine.ELEGEND_CHAR_TYPE.NONE);
            pUVar4 = UserInfo.Instance;
            iVar1 = pUVar4.GetGoodsCount(GameDefine.EGAME_GOODS_TYPE.GOLD);
            iVar2 = this.GetPrice();
            if ((iVar1) < (iVar2))
            {
                return eSTATE.NOT_ENOUGH_GOLD;
            }
            pTVar3 = TableManager.Instance;
            var local_118_1 = pTVar3.GetItemInfo(GStack_198.mAwk_material_1_id);
            iVar1 = local_118_1.mTableID;
            pUVar4 = UserInfo.Instance;
            GVar5 = pUVar4.GetItemObj(iVar1);
            if ((GVar5.mCount) < (GStack_198.mAwk_material_1_count))
            {
                return eSTATE.NOT_ENOUGH_MATERIAL;
            }
            if ((local_118.mMaterial_type) != EMATERIAL_TYPE.ENCHANT)
            {
                pTVar3 = TableManager.Instance;
                local_118_1 = pTVar3.GetItemInfo(GStack_198.mAwk_material_2_id);
                pUVar4 = UserInfo.Instance;
                GVar5 = pUVar4.GetItemObj(local_118_1.mTableID);
                if ((GVar5.mCount) < (GStack_198.mAwk_material_2_count))
                {
                    return eSTATE.NOT_ENOUGH_MATERIAL;
                }
            }
        }
        return eSTATE.ENOUGH;
    }

    public void SetAwakenOption()
    {
        byte bVar1;
        int iVar2;
        UIManager this_00;
        UI_Char this_01;
        MaterialSlot pUVar4;
        GameObject pGVar5;
        int index;
        TweenAlpha pTVar8;
        CharacterObj GStack_1d0;
        CharacterObj GStack_110;

        this_00 = UIManager.Instance;
        this_01 = this_00.GetCurrentMainUI() as UI_Char;
        this_01.SetMode(this.JEDHNJELMCB);
        if ((this.JEDHNJELMCB) == (0))
        {
            pGVar5 = this.MCOLLABHEOP.gameObject;
            UtilityClass.SetActiveSafe(pGVar5, false);
            pGVar5 = this.CGDAJOLOFKG.gameObject;
            UtilityClass.SetActiveSafe(pGVar5, true);
            pTVar8 = this.EILMLAHEKKH;
            pTVar8.SetOnFinished(() => { });
            this.EILMLAHEKKH.PlayReverse();
            GStack_1d0 = this_01.FNFGNLGLPEC;
            this.SetData(GStack_1d0);
        }
        else
        {
            this.EILMLAHEKKH.ResetToBeginning();
            pTVar8 = this.EILMLAHEKKH;
            pTVar8.SetOnFinished(() =>
            {
                GameObject pGVar1;

                pGVar1 = this.CGDAJOLOFKG.gameObject;
                UtilityClass.SetActiveSafe(pGVar1, false);
                pGVar1 = this.MCOLLABHEOP.gameObject;
                UtilityClass.SetActiveSafe(pGVar1, true);
                return;
            });
            this.EILMLAHEKKH.PlayForward();
            index = 0;
            while (true)
            {
                iVar2 = this.JMFPIJDGNEA.Count;
                if ((iVar2) <= (index))
                {
                    break;
                }
                pUVar4 = this.JMFPIJDGNEA[index];
                pUVar4.SetCount(0);
                pUVar4 = this.JMFPIJDGNEA[index];
                pUVar4.ShowOnOff(true, null);
                index = (index) + (1);
            }
            this.SetPrice(0);
            this.SetMatCount(0);
            GStack_110 = this_01.FNFGNLGLPEC;
            this_01.ClickAddToAwakenList(GStack_110);
        }
        return;
    }

    public void SetMatCount(int FNJBFIIENIL)
    {
        string ppSVar1;
        int iVar2;
        string LNENGBAHBKI;
        string IBCMBJBAJOD;
        GameObject pGVar3;
        string pSVar4;
        UILabel pUVar5;
        int iStack_38;
        int iStack_34;

        iStack_34 = FNJBFIIENIL;
        ppSVar1 = "[FFFFFFFF]";
        if ((FNJBFIIENIL) != (0))
        {
            ppSVar1 = "[9FF21EFF]";
        }
        pSVar4 = ppSVar1;
        iVar2 = this.GetUserMaterialCount();
        pUVar5 = this.GGNOOIAMCLA.mLbNeedNum;
        iStack_38 = iVar2;
        LNENGBAHBKI = UtilityClass.StrFormat("/{0}", iStack_38);
        pUVar5.text = LNENGBAHBKI;
        pUVar5 = this.GGNOOIAMCLA.mLbCurNum_enough;
        IBCMBJBAJOD = Inlined.FUN_024e61d4(iStack_34);
        pSVar4 = UtilityClass.StrFormat_1("{0}{1}", pSVar4, IBCMBJBAJOD);
        pUVar5.text = pSVar4;
        pUVar5 = this.GGNOOIAMCLA.mLbCurNum_notEnough;
        pSVar4 = Inlined.FUN_024e61d4(iStack_34);
        pUVar5.text = pSVar4;
        pUVar5 = this.GGNOOIAMCLA.mLbCurNum_enough;
        pGVar3 = pUVar5.gameObject;
        UtilityClass.SetActiveSafe(pGVar3, (iStack_34) <= (iVar2));
        pUVar5 = this.GGNOOIAMCLA.mLbCurNum_notEnough;
        pGVar3 = pUVar5.gameObject;
        UtilityClass.SetActiveSafe(pGVar3, (iVar2) < (iStack_34));
        return;
    }

    public void SetPrice(int FLKCJOEJJFM)
    {
        int piVar1;
        string LNENGBAHBKI;
        UILabel this_00;
        int local_28;
        int local_24;

        local_24 = FLKCJOEJJFM;
        local_28 = 0;
        if ((this.JEDHNJELMCB) == (0))
        {
            this_00 = this.DAGBHLBLNIB;
            local_28 = this.GetPrice();
            piVar1 = local_28;
        }
        else
        {
            this_00 = this.JEGAFAPHPOE;
            piVar1 = local_24;
        }
        LNENGBAHBKI = Inlined.FUN_024e6208(piVar1, "N0");
        this_00.text = LNENGBAHBKI;
        return;
    }

    public void SetState(int LFCIEGEPCHK, int JFDHLNILEOB)
    {
        eSTATE iVar1;
        UserInfo pUVar2;
        TableManager this_00;
        ItemObj GVar3;
        ItemTableStr GStack_a0;

        pUVar2 = UserInfo.Instance;
        var iVar1_1 = pUVar2.GetGoodsCount(GameDefine.EGAME_GOODS_TYPE.GOLD);
        if ((iVar1_1) < (LFCIEGEPCHK))
        {
            this.LLADDCOAGMM = eSTATE.NOT_ENOUGH_GOLD;
        }
        this_00 = TableManager.Instance;
        GStack_a0 = this_00.GetItemInfo(this.mMaterialID);
        pUVar2 = UserInfo.Instance;
        GVar3 = pUVar2.GetItemObj(GStack_a0.mTableID);
        if (((LFCIEGEPCHK) <= (iVar1_1)) || ((GVar3.mCount) < (JFDHLNILEOB)))
        {
            iVar1 = eSTATE.NOT_ENOUGH_MATERIAL;
            if ((JFDHLNILEOB) <= (GVar3.mCount))
            {
                iVar1 = eSTATE.ENOUGH;
            }
            this.LLADDCOAGMM = iVar1;
        }
        return;
    }

    public int GetPrice()
    {
        TableManager pTVar1;
        CharGradeTable GStack_178;
        CharacterTableStr GStack_f8;

        pTVar1 = TableManager.Instance;
        GStack_f8 = pTVar1.GetCharacterTable(this.FHKHNNOKAMK.mID);
        pTVar1 = TableManager.Instance;
        GStack_178 = pTVar1.GetCharGradeTable(GStack_f8.mBorn_grade, GStack_f8.mGrade, GStack_f8.mAttackRangeTableID, GameDefine.ELEGEND_CHAR_TYPE.NONE);
        return GStack_178.mAwk_gold_price;
    }

    public int GetUserMaterialCount()
    {
        TableManager pTVar1;
        UserInfo this_00;
        ItemObj GVar2;
        ItemTableStr GStack_1c8;
        CharGradeTable GStack_178;
        CharacterTableStr GStack_f8;

        pTVar1 = TableManager.Instance;
        GStack_f8 = pTVar1.GetCharacterTable(this.FHKHNNOKAMK.mID);
        pTVar1 = TableManager.Instance;
        GStack_178 = pTVar1.GetCharGradeTable(GStack_f8.mBorn_grade, GStack_f8.mGrade, GStack_f8.mAttackRangeTableID, GameDefine.ELEGEND_CHAR_TYPE.NONE);
        pTVar1 = TableManager.Instance;
        GStack_1c8 = pTVar1.GetItemInfo(GStack_178.mAwk_material_1_id);
        this_00 = UserInfo.Instance;
        GVar2 = this_00.GetItemObj(GStack_1c8.mTableID);
        return GVar2.mCount;
    }

    public void ReceiveAwaken(Dictionary<string, object> LEKKKKHNMBI)
    {
        int iVar1;
        bool bVar3;
        TableManager pTVar4;
        UserInfo pUVar5;
        ItemObj GVar6;
        Dictionary<string, object> pDVar7;
        UIManager this_00;
        UI_Char this_01;
        CharacterObj GStack_3b8;
        CharGradeTable GStack_2f8;

        pTVar4 = TableManager.Instance;
        var auStack_238 = pTVar4.GetCharacterTable(this.FHKHNNOKAMK.mID);
        pTVar4 = TableManager.Instance;
        GStack_2f8 = pTVar4.GetCharGradeTable(auStack_238.mBorn_grade, auStack_238.mGrade, auStack_238.mAttackRangeTableID, GameDefine.ELEGEND_CHAR_TYPE.NONE);
        pTVar4 = TableManager.Instance;
        var GStack_170 = pTVar4.GetItemInfo(GStack_2f8.mAwk_material_1_id);
        pUVar5 = UserInfo.Instance;
        GVar6 = pUVar5.GetItemObj(GStack_170.mTableID);
        pUVar5 = UserInfo.Instance;
        GVar6 = new()
        {
            mId = GVar6.mId,
            mCount = (GVar6.mCount) - (GStack_2f8.mAwk_material_1_count)
        };
        pUVar5.UpdateItem(GVar6);
        if ((GStack_2f8.mAwk_material_2_id) != (0))
        {
            pTVar4 = TableManager.Instance;
            var auStack_238_1 = pTVar4.GetItemInfo(GStack_2f8.mAwk_material_2_id);
            pUVar5 = UserInfo.Instance;
            GVar6 = pUVar5.GetItemObj(auStack_238_1.mTableID);
            pUVar5 = UserInfo.Instance;
            GVar6 = new()
            {
                mId = GVar6.mId,
                mCount = (GVar6.mCount) - (GStack_2f8.mAwk_material_2_count)
            };
            pUVar5.UpdateItem(GVar6);
        }
        pUVar5 = UserInfo.Instance;
        var auStack_238_2 = pUVar5.UserInfoObj;
        iVar1 = this.FHKHNNOKAMK.mUID;
        bVar3 = LEKKKKHNMBI.ContainsKey("char");
        if (!(bVar3))
        {
            Achievement.Clear(0x19);
            return;
        }
        pUVar5 = UserInfo.Instance;
        pDVar7 = LEKKKKHNMBI["char"] as Dictionary<string, object>;
        var auStack_120 = pUVar5.UpdateCharacter(pDVar7);
        this_00 = UIManager.Instance;
        this_01 = this_00.GetCurrentMainUI() as UI_Char;
        var GStack_2f8_1 = auStack_120;
        GStack_3b8 = GStack_2f8_1;
        this_01.StartAwakenEffect(GStack_3b8);
        SoundHelper.Play("se_ui_awaken01", 0.0f);
        if ((auStack_238_2.mRepresentative) != (iVar1))
        {
            Achievement.Clear(0x19);
            return;
        }
        bVar3 = LEKKKKHNMBI.ContainsKey("user_info");
        if (!(bVar3))
        {
            Achievement.Clear(0x19);
            return;
        }
        pUVar5 = UserInfo.Instance;
        pDVar7 = LEKKKKHNMBI["user_info"] as Dictionary<string, object>;
        pUVar5.UpdateUserInfo(pDVar7);
        Achievement.Clear(0x19);
        return;
    }

    public void ReceiveAwakenAll(Dictionary<string, object> LEKKKKHNMBI)
    {
        int iVar1;
        bool bVar6;
        int iVar7;
        TableManager pTVar8;
        UserInfo pUVar9;
        ItemObj GVar10;
        List<object> EKPMONBKLDC;
        List<CharacterObj> pLVar11;
        List<CharacterObj> this_01;
        List<CharacterObj> this_02;
        List<int> this_03;
        UIManager this_05;
        UI_Char pUVar13;
        Dictionary<string, object> IAKILILEHAE;

        pTVar8 = TableManager.Instance;
        var auStack_350 = pTVar8.GetCharacterTable(this.FHKHNNOKAMK.mID);
        var bVar5 = auStack_350.mGrade;
        var bVar2 = auStack_350.mBorn_grade;
        pTVar8 = TableManager.Instance;
        var GStack_410 = pTVar8.GetCharGradeTable(bVar2, bVar5, auStack_350.mAttackRangeTableID, GameDefine.ELEGEND_CHAR_TYPE.NONE);
        pTVar8 = TableManager.Instance;
        var GStack_4c8 = pTVar8.GetItemInfo(GStack_410.mAwk_material_1_id);
        pUVar9 = UserInfo.Instance;
        GVar10 = pUVar9.GetItemObj(GStack_4c8.mTableID);
        iVar1 = this.mTotalCount;
        pUVar9 = UserInfo.Instance;
        GVar10 = new()
        {
            mId = GVar10.mId,
            mCount = (GVar10.mCount) - iVar1
        };
        pUVar9.UpdateItem(GVar10);
        pUVar9 = UserInfo.Instance;
        var auStack_290 = pUVar9.UserInfoObj;
        iVar1 = this.FHKHNNOKAMK.mUID;
        bVar6 = LEKKKKHNMBI.ContainsKey("char_array");
        if (!(bVar6))
        {
            Achievement.Clear(0x19);
            return;
        }
        pUVar9 = UserInfo.Instance;
        EKPMONBKLDC = LEKKKKHNMBI["char_array"] as List<object>;
        pLVar11 = pUVar9.UpdateCharacterAll(EKPMONBKLDC);
        this_01 = new();
        this_02 = new();
        var resultList = this_02;
        this_03 = new();
        var cntList = this_03;
        var iVar15 = 0;
        var uVar14 = 0;
        var auStack_114 = new CharacterObj();
        while (true)
        {
            iVar7 = pLVar11.Count;
            if ((iVar7) <= (iVar15))
            {
                break;
            }
            var auStack_350_1 = pLVar11[iVar15];
            pTVar8 = TableManager.Instance;
            var GStack_410_1 = pLVar11[iVar15];
            var GStack_4c8_1 = pTVar8.GetCharacterTable(GStack_410_1.mID);
            bVar2 = GStack_4c8_1.mGrade;
            auStack_350_1.mGrade = bVar2;
            this_01.Add(auStack_350_1);
            var uVar16 = bVar2;
            if ((uVar14) < (uVar16))
            {
                auStack_114 = auStack_350_1;
            }
            iVar15 = (iVar15) + (1);
        }
        var i = 0;
        do
        {
            pLVar11 = this_01.FindAll((LGMPNDOONNL) => LGMPNDOONNL.mGrade == i);
            iVar7 = pLVar11.Count;
            if ((0) < (iVar7))
            {
                cntList.Add(iVar7);
                pLVar11 = resultList;
                var auStack_290_2 = this_01.Find((LGMPNDOONNL) => LGMPNDOONNL.mGrade == i);
                pLVar11.Add(auStack_290_2);
            }
            iVar15 = (i) + (1);
            i = iVar15;
        } while ((iVar15) < (6));
        this_05 = UIManager.Instance;
        pUVar13 = this_05.GetCurrentMainUI() as UI_Char;
        var uiChar = pUVar13;
        pUVar13 = uiChar;
        var auStack_640 = auStack_114;
        pUVar13.StartAwakenEffectFlora(auStack_640, () => uiChar.SetMode(eBEAWAKEN_OPTION.SINGLE), () =>
        {
            bool bVar2;
            UIManager pUVar3;
            UI_Char_Awaken_Flora_Result this_00;
            List<int> OEHFFOJANAO;
            List<CharacterObj> IHIGGLEEMHF;

            pUVar3 = UIManager.Instance;
            this_00 = pUVar3.GetSubUI(UIManager.eSUB_UI.UI_Char_Awaken_Flora_Result) as UI_Char_Awaken_Flora_Result;
            bVar2 = this_00 == null;
            if (bVar2)
            {
                pUVar3 = UIManager.Instance;
                this_00 = pUVar3.CreateSubUI(UIManager.eSUB_UI.UI_Char_Awaken_Flora_Result) as UI_Char_Awaken_Flora_Result;
                IHIGGLEEMHF = resultList;
                OEHFFOJANAO = cntList;
                this_00.SetData(IHIGGLEEMHF, OEHFFOJANAO, null);
                return;
            }
            else
            {
                IHIGGLEEMHF = resultList;
                OEHFFOJANAO = cntList;
                if ((this_00) != (null))
                {
                    this_00.SetData(IHIGGLEEMHF, OEHFFOJANAO, null);
                    return;
                }
            }
        });
        SoundHelper.Play("se_ui_awaken01", 0.0f);
        if ((auStack_290.mRepresentative) != (iVar1))
        {
            Achievement.Clear(0x19);
            return;
        }
        bVar6 = LEKKKKHNMBI.ContainsKey("user_info");
        if (!(bVar6))
        {
            Achievement.Clear(0x19);
            return;
        }
        pUVar9 = UserInfo.Instance;
        IAKILILEHAE = LEKKKKHNMBI["user_info"] as Dictionary<string, object>;
        pUVar9.UpdateUserInfo(IAKILILEHAE);
        Achievement.Clear(0x19);
        return;
    }

    public void SetData(CharacterObj EANLOPNHBIE)
    {
        int iVar1;
        TableManager pTVar2;
        UISprite pUVar4;
        CharRscTableStr GStack_430;
        CharRscTableStr GStack_3a8;
        CharacterTableStr GStack_320;
        CharacterTableStr GStack_268;
        CharacterTableStr GStack_1b0;
        CharacterTableStr GStack_f8;

        this.FHKHNNOKAMK = EANLOPNHBIE;
        iVar1 = this.GetMaterialId();
        this.mMaterialID = iVar1;
        pTVar2 = TableManager.Instance;
        GStack_268 = pTVar2.GetCharacterTable(EANLOPNHBIE.mID);
        GStack_f8 = GStack_268;
        GStack_320 = GStack_268;
        GStack_1b0 = this.GetAwakenTable(GStack_320);
        pTVar2 = TableManager.Instance;
        iVar1 = Inlined.FUN_01a25718(GStack_f8);
        GStack_3a8 = pTVar2.GetCharResourceTable(iVar1);
        pUVar4 = this.HEKPEDKFAFI;
        UIUtilityClass.SetSprite(GStack_3a8.mPortraitSprite, pUVar4);
        pTVar2 = TableManager.Instance;
        iVar1 = Inlined.FUN_01a25718(GStack_1b0);
        GStack_430 = pTVar2.GetCharResourceTable(iVar1);
        pUVar4 = this.PGOJJPHFMNI;
        UIUtilityClass.SetSprite(GStack_430.mPortraitSprite, pUVar4);
        this.SetMaterial_AwakenFlora();
        this.SetPrice(0);
        return;
    }

    public void ShowTooltip(Transform OHJPMCMDAFE, ItemTableStr IEKHCBHNJPG)
    {
        UIManager this_00;

        this_00 = UIManager.Instance;
        var this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip_Location) as UI_Popup_Material_Tooltip_Location;
        this_01.Set_1(OHJPMCMDAFE, IEKHCBHNJPG.mNameStr, IEKHCBHNJPG.mDrop_infoStr);
        return;
    }

    public CharacterTableStr GetAwakenTable(CharacterTableStr HPFPEOIINDC)
    {
        TableManager this_00;
        int KLNBJIGCNCJ;

        KLNBJIGCNCJ = HPFPEOIINDC.mCharacterTableID_Upgrade;
        while (true)
        {
            this_00 = TableManager.Instance;
            if ((this_00) == (null))
            {
                break;
            }
            var local_1d8 = this_00.GetCharacterTable(KLNBJIGCNCJ);
            KLNBJIGCNCJ = local_1d8.mCharacterTableID_Upgrade;
            if ((local_1d8.mIsAwaken) != (false))
            {
                return local_1d8;
            }
        }
        return new();
    }

    public int GetMaterialId()
    {
        TableManager pTVar1;
        CharGradeTable GStack_178;
        CharacterTableStr GStack_f8;

        pTVar1 = TableManager.Instance;
        GStack_f8 = pTVar1.GetCharacterTable(this.FHKHNNOKAMK.mID);
        pTVar1 = TableManager.Instance;
        GStack_178 = pTVar1.GetCharGradeTable(GStack_f8.mBorn_grade, GStack_f8.mGrade, GStack_f8.mAttackRangeTableID, GameDefine.ELEGEND_CHAR_TYPE.NONE);
        return GStack_178.mAwk_material_1_id;
    }

    public void SetMaterial_AwakenFlora()
    {
        UIManager pUVar1;
        TableManager pTVar2;
        string pSVar3;
        UserInfo this_00;
        ItemObj GVar4;
        string IPJKHGDPJFJ_00;
        GameObject pGVar5;
        GameObject[] pGVar7;
        UILabel pUVar8;
        int lVar9;
        int uVar10;
        ItemTableStr local_1f8;
        CharGradeTable GStack_1a0;
        CharacterTableStr GStack_120;
        int local_64;

        local_64 = 0;
        pUVar1 = UIManager.Instance;
        pUVar1.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Enchant);
        pUVar1 = UIManager.Instance;
        pUVar1.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Evolution);
        pUVar1 = UIManager.Instance;
        pUVar1.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Evolution_Complete);
        pUVar1 = UIManager.Instance;
        pUVar1.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Awaken_Complete);
        pUVar1 = UIManager.Instance;
        pUVar1.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Trans);
        pUVar1 = UIManager.Instance;
        pUVar1.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Trans_Legend);
        pUVar1 = UIManager.Instance;
        pUVar1.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Trans_Complete);
        pTVar2 = TableManager.Instance;
        GStack_120 = pTVar2.GetCharacterTable(this.FHKHNNOKAMK.mID);
        pTVar2 = TableManager.Instance;
        GStack_1a0 = pTVar2.GetCharGradeTable(GStack_120.mBorn_grade, GStack_120.mGrade, GStack_120.mAttackRangeTableID, GameDefine.ELEGEND_CHAR_TYPE.NONE);
        pUVar8 = this.GGNOOIAMCLA.mLbNeedNum;
        pSVar3 = UtilityClass.StrFormat("/{0}", GStack_1a0.mAwk_material_1_count);
        pUVar8.text = pSVar3;
        pTVar2 = TableManager.Instance;
        local_1f8 = pTVar2.GetItemInfo(GStack_1a0.mAwk_material_1_id);
        pUVar8 = this.GGNOOIAMCLA.mLbName;
        pTVar2 = TableManager.Instance;
        pSVar3 = UtilityClass.StrFormat("{0}_enter", local_1f8.mNameDescriptionIDStr);
        pSVar3 = pTVar2.GetDescription(pSVar3);
        pUVar8.text = pSVar3;
        this_00 = UserInfo.Instance;
        GVar4 = this_00.GetItemObj(local_1f8.mTableID);
        local_64 = GVar4.mCount;
        pUVar8 = this.GGNOOIAMCLA.mLbCurNum_enough;
        IPJKHGDPJFJ_00 = Inlined.FUN_024e61d4(local_64);
        pSVar3 = UtilityClass.StrFormat("[9FF21EFF]{0}", IPJKHGDPJFJ_00);
        pUVar8.text = pSVar3;
        pUVar8 = this.GGNOOIAMCLA.mLbCurNum_notEnough;
        pSVar3 = Inlined.FUN_024e61d4(local_64);
        pUVar8.text = pSVar3;
        pUVar8 = this.GGNOOIAMCLA.mLbCurNum_enough;
        pGVar5 = pUVar8.gameObject;
        UtilityClass.SetActiveSafe(pGVar5, (GStack_1a0.mAwk_material_1_count) <= (local_64));
        pUVar8 = this.GGNOOIAMCLA.mLbCurNum_notEnough;
        pGVar5 = pUVar8.gameObject;
        UtilityClass.SetActiveSafe(pGVar5, (local_64) < (GStack_1a0.mAwk_material_1_count));
        pUVar8 = this.KHHIHBKEFNE;
        pTVar2 = TableManager.Instance;
        pSVar3 = pTVar2.GetDescription("guardianmanage_0235_f");
        pUVar8.text = pSVar3;
        lVar9 = 4;
        do
        {
            pGVar7 = this.FLEBOGLGJOF;
            uVar10 = (lVar9) - (4);
            pGVar5 = pGVar7[(lVar9) + (-(4))];
            UtilityClass.SetActiveSafe(pGVar5, (uVar10) < (GStack_120.mGrade));
            pGVar7 = this.NAMNOFNBBDD;
            UtilityClass.SetActiveSafe(pGVar7[(lVar9) + (-(4))], (uVar10) < (GStack_120.mGrade));
            lVar9 = (lVar9) + (1);
        } while ((lVar9) != (10));
        return;
    }
}