using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

[CanBack]
public class UI_Char_Enchant_Bundle : BaseSubUI
{
    private GameDefine.CharacterObj FHKHNNOKAMK;
    private UI_PortraitInfo LHALJGKIHAE;
    private UILabel BCNEHLGKABM;
    private UIProgressBar MEIACEDBGEO;
    private UILabel FKPECNLGAGK;
    private UILabel KPIMPMHELBO;
    private UILabel EINJCOLMKIC;
    private UILabel NDAMDNLJIBP;
    private UILabel MAOMJBHKCDD;
    private Effect CONNMJNGAJE;
    private Effect AAKPFPHIIKF;
    private UIToggle GEPEEGJBBKG;
    private UIToggle FMBIHPNAAIC;
    private UIToggle DEGDKGLMKHP;
    private UIToggle KELOLPLMFJG;
    private UIToggle BIHNENEELAG;
    private UIToggle EMFPFBCPLMF;
    private UILabel GFMDDLDONNG;
    private UILabel PMMGHCAMOFN;
    private GameObject KPMMGNJEAGA;
    private bool MKAPDAMKIGP;
    private List<GameDefine.CharacterObj> KODFCPCDGDD;
    private bool APHKNKIECDM;
    private readonly float BHGAEKJMIKJ;
    private readonly string KBBGLIBIACA;
    private readonly string KODAMLLJOJH;
    private WaitForSeconds IOKJIAJMDCA;
    private WaitForSeconds DBLNJBIJAJA;
    private GameObject BOJEDACNLGE;

    public struct Stat
    {
        public Dictionary<GameDefine.ECHAR_STAT_TYPE, UILabel> mDicStats;
        public UILabel mLbEnchantLv;
    }

    public struct Effect
    {
        public ParticleSystem[] mPss;
        public UIPlayTween mPt;
        public UISpriteAnimation[] mSas;
    }

    [Serializable]
    public struct SaveData
    {
        public bool mGrade1;
        public bool mGrade2;
        public bool mGrade3;
        public bool mFlora;
        public bool mLv2More;
        public bool mEquip;
    }

    public void Init(CharacterObj EANLOPNHBIE)
    {
        Transform pTVar1;
        UILabel this_00;
        TableManager this_01;
        CharacterObj GStack_f0;

        this.FHKHNNOKAMK = EANLOPNHBIE;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Tween/Base/Title/Label");
        this_00 = pTVar1.GetComponent<UILabel>();
        this_01 = TableManager.Instance;
        var pMVar2 = this_01.GetDescription("guardianmanage_0268");
        this_00.text = pMVar2;
        this.InitButtons();
        this.InitCheckBox();
        this.InitPrice();
        GStack_f0 = EANLOPNHBIE;
        this.InitChar(GStack_f0);
        return;
    }

    public override void CustomBackFunction()
    {
        UIManager this_00;

        this_00 = UIManager.Instance;
        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Enchant_Bundle);
        this.Save();
        return;
    }

    public void Start()
    {
        this.MKAPDAMKIGP = true;
        this.ChangeValue();
        return;
    }

    public void Update()
    {
        bool bVar1;

        if ((this.APHKNKIECDM) != (false))
        {
            bVar1 = UtilityClass.GetMouseButtonDown();
            if (bVar1)
            {
                this.APHKNKIECDM = false;
                Time.timeScale = 100.0f;
                return;
            }
        }
        return;
    }

    public UI_Char_Enchant_Bundle()
    {
        List<CharacterObj> this_00;
        WaitForSeconds pWVar1;

        this_00 = new();
        this.KODFCPCDGDD = this_00;
        this.BHGAEKJMIKJ = 1.2f;
        this.KBBGLIBIACA = "9FF21E";
        this.KODAMLLJOJH = "FFFFFF";
        pWVar1 = new(0.3f);
        this.IOKJIAJMDCA = pWVar1;
        pWVar1 = new(0.2f);
        this.DBLNJBIJAJA = pWVar1;
        return;
    }

    public void ChangeValue()
    {
        int iVar1;
        List<CharacterObj> this_00;
        GameObject this_01;
        UILabel pUVar3;
        int iStack_34;

        if ((this.MKAPDAMKIGP) != (false))
        {
            this_00 = this.GetCharMats();
            pUVar3 = this.GFMDDLDONNG;
            this.KODFCPCDGDD = this_00;
            iStack_34 = this_00.Count;
            var pMVar2 = Inlined.FUN_024e6208(iStack_34, "N0");
            pUVar3.text = pMVar2;
            pUVar3 = this.PMMGHCAMOFN;
            iStack_34 = this.GetPrice();
            pMVar2 = Inlined.FUN_024e6208(iStack_34, "N0");
            pUVar3.text = pMVar2;
            this.SetNextInfo();
            this_01 = this.KPMMGNJEAGA;
            iVar1 = this.KODFCPCDGDD.Count;
            this_01.SetActive((iVar1) < (1));
        }
        return;
    }

    public void InitButtons()
    {
        Transform pTVar1;
        UIButton pUVar2;
        UILabel this_00;
        TableManager this_01;
        string LNENGBAHBKI;
        GameObject pGVar4;
        List<EventDelegate> pLVar5;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Tween/Base/Btn_x");
        pUVar2 = pTVar1.GetComponent<UIButton>();
        pLVar5 = pUVar2.onClick;
        EventDelegate.Set(pLVar5, this.ClickBack);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Tween/UI_Char_Enchant_Bundle_Button_Enchant");
        pUVar2 = pTVar1.GetComponent<UIButton>();
        pLVar5 = pUVar2.onClick;
        EventDelegate.Set(pLVar5, () =>
        {
            bool bVar2;
            int OIBALPNOHPD;
            UIManager this_00;
            UI_Char_Enchant_Bundle_List this_01;

            OIBALPNOHPD = this.GetPrice();
            bVar2 = UIUtilityClass.IsEnoughGoods(GameDefine.EGAME_GOODS_TYPE.GOLD, OIBALPNOHPD);
            if (bVar2)
            {
                this_00 = UIManager.Instance;
                this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Char_Enchant_Bundle_List) as UI_Char_Enchant_Bundle_List;
                this_01.Init(this.KODFCPCDGDD, this.SendEnchant, this.ChangeValue);
            }
            else
            {
                UIUtilityClass.ShowNotEnoughGoodsPopup(GameDefine.EGAME_GOODS_TYPE.GOLD, null, null);
            }
            this.Save();
            return;
        });
        pTVar1 = pUVar2.transform;
        pTVar1 = pTVar1.Find("Label_Sell");
        this_00 = pTVar1.GetComponent<UILabel>();
        this_01 = TableManager.Instance;
        LNENGBAHBKI = this_01.GetDescription("guardianmanage_0039");
        this_00.text = LNENGBAHBKI;
        pTVar1 = pUVar2.transform;
        pTVar1 = pTVar1.Find("Dim");
        pGVar4 = pTVar1.gameObject;
        this.KPMMGNJEAGA = pGVar4;
        return;
    }

    public void InitChar(CharacterObj EANLOPNHBIE)
    {
        Transform pTVar1;
        GameObject pGVar2;
        UI_PortraitInfo pUVar3;
        UIPlayTween pUVar4;
        ParticleSystem[] pSVar5;
        UISpriteAnimation[] pUVar6;
        UILabel pUVar8;
        TableManager pTVar9;
        string pSVar10;
        UIPlayTween pUVar11;
        int uVar12;
        long lVar13;
        CharacterObj GStack_1d0;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Tween/Slot/Common_CharacterInfo");
        pGVar2 = pTVar1.gameObject;
        pUVar3 = pGVar2.AddComponent<UI_PortraitInfo>();
        this.LHALJGKIHAE = pUVar3;
        pUVar3.Init();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Tween/Slot/Frame_Legend");
        pGVar2 = pTVar1.gameObject;
        this.BOJEDACNLGE = pGVar2;
        pUVar3 = this.LHALJGKIHAE;
        var auStack_110 = EANLOPNHBIE;
        GStack_1d0 = auStack_110;
        pUVar3.SetData(GStack_1d0, GameDefine.EPARTY_TYPE.USER, () =>
        {
            GameObject BGPFPBHEKJL;

            BGPFPBHEKJL = this.BOJEDACNLGE;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
            return;
        });
        this.CONNMJNGAJE.mPt = null;
        this.CONNMJNGAJE.mSas = null;
        this.CONNMJNGAJE.mPss = null;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Tween/Group_Enchant Fx/Group_Gauge Fx");
        pUVar4 = pTVar1.GetComponent<UIPlayTween>();
        this.CONNMJNGAJE.mPt = pUVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Tween/Group_Enchant Fx/Group_Gauge Fx");
        pSVar5 = pTVar1.GetComponentsInChildren<ParticleSystem>(true);
        pUVar11 = this.CONNMJNGAJE.mPt;
        this.CONNMJNGAJE.mPss = pSVar5;
        var pSVar5_1 = pUVar11.GetComponentsInChildren<UITweener>(true);
        uVar12 = 0;
        while (true)
        {
            if ((pSVar5_1.Length) <= (uVar12))
            {
                break;
            }
            lVar13 = uVar12;
            uVar12 = (uVar12) + (1);
            pSVar5_1[lVar13].ignoreTimeScale = false;
        }
        pUVar11 = this.CONNMJNGAJE.mPt;
        pGVar2 = pUVar11.gameObject;
        UtilityClass.SetActiveSafe(pGVar2, false);
        this.AAKPFPHIIKF.mPt = null;
        this.AAKPFPHIIKF.mSas = null;
        this.AAKPFPHIIKF.mPss = null;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Tween/Group_Enchant Fx/Group_Info Fx");
        pUVar4 = pTVar1.GetComponent<UIPlayTween>();
        this.AAKPFPHIIKF.mPt = pUVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Tween/Group_Enchant Fx/Group_Info Fx");
        pSVar5 = pTVar1.GetComponentsInChildren<ParticleSystem>(true);
        this.AAKPFPHIIKF.mPss = pSVar5;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Tween/Group_Enchant Fx/Group_Info Fx");
        pUVar6 = pTVar1.GetComponentsInChildren<UISpriteAnimation>(true);
        pUVar11 = this.AAKPFPHIIKF.mPt;
        this.AAKPFPHIIKF.mSas = pUVar6;
        pSVar5_1 = pUVar11.GetComponentsInChildren<UITweener>(true);
        uVar12 = 0;
        while (true)
        {
            if ((pSVar5.Length) <= (uVar12))
            {
                break;
            }
            lVar13 = uVar12;
            uVar12 = (uVar12) + (1);
            pSVar5_1[lVar13].ignoreTimeScale = false;
        }
        pUVar11 = this.AAKPFPHIIKF.mPt;
        pGVar2 = pUVar11.gameObject;
        UtilityClass.SetActiveSafe(pGVar2, false);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Tween/Group_Exp/Gauge");
        var pUVar4_1 = pTVar1.GetComponent<UIProgressBar>();
        this.MEIACEDBGEO = pUVar4_1;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Tween/Group_Exp/Label_per");
        pUVar8 = pTVar1.GetComponent<UILabel>();
        this.BCNEHLGKABM = pUVar8;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Tween/Group_Exp/Label_data_Enchant Complete");
        pUVar8 = pTVar1.GetComponent<UILabel>();
        this.FKPECNLGAGK = pUVar8;
        pTVar9 = TableManager.Instance;
        pSVar10 = pTVar9.GetDescription("guardianmanage_0255");
        pUVar8.text = pSVar10;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Tween/Group_Exp/Label_data_Enchant Complete/Label_data_Skill");
        pUVar8 = pTVar1.GetComponent<UILabel>();
        this.KPIMPMHELBO = pUVar8;
        pTVar9 = TableManager.Instance;
        pSVar10 = pTVar9.GetDescription("guardianmanage_0256");
        pUVar8.text = pSVar10;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Tween/Group_Exp/Label_data_Enchant Complete/Label_data_Skill_Complete");
        pUVar8 = pTVar1.GetComponent<UILabel>();
        this.EINJCOLMKIC = pUVar8;
        pTVar9 = TableManager.Instance;
        pSVar10 = pTVar9.GetDescription("guardianmanage_0241");
        pUVar8.text = pSVar10;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Tween/Group_Exp/Label_data_Next/Label_data");
        pUVar8 = pTVar1.GetComponent<UILabel>();
        this.NDAMDNLJIBP = pUVar8;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Tween/Group_Exp/Label_data_Next");
        pUVar8 = pTVar1.GetComponent<UILabel>();
        this.MAOMJBHKCDD = pUVar8;
        return;
    }

    public void InitCheckBox()
    {
        bool bVar1;
        SaveData UVar2;
        Transform pTVar3;
        UIToggle pUVar4;
        UILabel pUVar5;
        TableManager pTVar6;
        string pSVar7;
        List<EventDelegate> pLVar9;

        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Group_Tween/Group_Check_List/Group_List/Toggle00");
        pUVar4 = pTVar3.GetComponent<UIToggle>();
        this.GEPEEGJBBKG = pUVar4;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Group_Tween/Group_Check_List/Group_List/Toggle01");
        pUVar4 = pTVar3.GetComponent<UIToggle>();
        this.FMBIHPNAAIC = pUVar4;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Group_Tween/Group_Check_List/Group_List/Toggle02");
        pUVar4 = pTVar3.GetComponent<UIToggle>();
        this.DEGDKGLMKHP = pUVar4;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Group_Tween/Group_Check_List/Group_List/Toggle03");
        pUVar4 = pTVar3.GetComponent<UIToggle>();
        this.KELOLPLMFJG = pUVar4;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Group_Tween/Group_Check_List/Group_List/Toggle04");
        pUVar4 = pTVar3.GetComponent<UIToggle>();
        this.BIHNENEELAG = pUVar4;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Group_Tween/Group_Check_List/Group_List/Toggle05");
        pUVar4 = pTVar3.GetComponent<UIToggle>();
        this.EMFPFBCPLMF = pUVar4;
        pTVar3 = this.KELOLPLMFJG.transform;
        pTVar3 = pTVar3.Find("Background/Label_Num");
        pUVar5 = pTVar3.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar7 = pTVar6.GetDescription("guardianmanage_0269");
        pUVar5.text = pSVar7;
        pTVar3 = this.BIHNENEELAG.transform;
        pTVar3 = pTVar3.Find("Background/Label_Num");
        pUVar5 = pTVar3.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar7 = pTVar6.GetDescription("guardianmanage_0270");
        pUVar5.text = pSVar7;
        pTVar3 = this.EMFPFBCPLMF.transform;
        pTVar3 = pTVar3.Find("Background/Label_Num");
        pUVar5 = pTVar3.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar7 = pTVar6.GetDescription("guardianmanage_0271");
        pUVar5.text = pSVar7;
        pSVar7 = LocalPlayerData.GetString(LocalPlayerData.Type.BUNDLE_ENCHANT);
        bVar1 = string.IsNullOrEmpty(pSVar7);
        if (bVar1)
        {
            UVar2 = new();
        }
        else
        {
            UVar2 = JsonUtility.FromJson<SaveData>(pSVar7);
        }
        this.GEPEEGJBBKG.value = UVar2.mGrade1;
        this.FMBIHPNAAIC.value = UVar2.mGrade2;
        this.DEGDKGLMKHP.value = UVar2.mGrade3;
        this.KELOLPLMFJG.value = UVar2.mFlora;
        this.BIHNENEELAG.value = UVar2.mLv2More;
        this.EMFPFBCPLMF.value = UVar2.mEquip;
        pLVar9 = this.GEPEEGJBBKG.onChange;
        EventDelegate.Set(pLVar9, this.ChangeValue);
        pLVar9 = this.FMBIHPNAAIC.onChange;
        EventDelegate.Set(pLVar9, this.ChangeValue);
        pLVar9 = this.DEGDKGLMKHP.onChange;
        EventDelegate.Set(pLVar9, this.ChangeValue);
        pLVar9 = this.KELOLPLMFJG.onChange;
        EventDelegate.Set(pLVar9, this.ChangeValue);
        pLVar9 = this.BIHNENEELAG.onChange;
        EventDelegate.Set(pLVar9, this.ChangeValue);
        pLVar9 = this.EMFPFBCPLMF.onChange;
        EventDelegate.Set(pLVar9, this.ChangeValue);
        return;
    }

    public void InitPrice()
    {
        Transform pTVar1;
        UILabel pUVar2;
        TableManager pTVar3;
        string pSVar4;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Tween/Group_Total/Label_Text01");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("guardianmanage_0272");
        pUVar2.text = pSVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Tween/Group_Total/Label_Text01/Label_Num");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.GFMDDLDONNG = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Tween/Group_Total/Label_Text02");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("refinery_0021");
        pUVar2.text = pSVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Tween/Group_Total/Label_Text02/Label_Num");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.PMMGHCAMOFN = pUVar2;
        return;
    }

    public void Save()
    {
        string HHHAAPFAKPI;

        var uStack_48 = new SaveData()
        {
            mGrade1 = this.GEPEEGJBBKG.value,
            mGrade2 = this.FMBIHPNAAIC.value,
            mGrade3 = this.DEGDKGLMKHP.value,
            mFlora = this.KELOLPLMFJG.value,
            mLv2More = this.BIHNENEELAG.value,
            mEquip = this.EMFPFBCPLMF.value
        };
        HHHAAPFAKPI = JsonUtility.ToJson(uStack_48);
        LocalPlayerData.SetData_2(LocalPlayerData.Type.BUNDLE_ENCHANT, HHHAAPFAKPI);
        return;
    }

    public void ClickBack()
    {
        UIManager this_00;

        this_00 = UIManager.Instance;
        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Enchant_Bundle);
        this.Save();
        return;
    }

    public List<CharacterObj> GetCharMats()
    {
        int NIFONIMPPDO;
        int KBMJNAPLJIF;
        bool bVar4;
        int iVar5;
        int iVar6;
        List<CharacterObj> this_00;
        UserInfo pUVar7;
        CharacterObj[] collection;
        TableManager pTVar8;
        List<EquipmentObj> this_02;
        int EEKAKJJGMOP;
        int iVar10;
        int iVar11;
        GameTableDataStr GVar12;
        CharacterTableStr GStack_118;
        Dictionary<int, int> pOVar9;

        this_00 = new();
        if ((4) < (this.FHKHNNOKAMK.mEnchant_level))
        {
            return this_00;
        }
        pUVar7 = UserInfo.Instance;
        collection = pUVar7.GetCharObjs();
        this_00.AddRange(collection);
        pTVar8 = TableManager.Instance;
        var auStack_2a0 = pTVar8.GetCharacterTable(this.FHKHNNOKAMK.mID);
        iVar11 = 0;
        EEKAKJJGMOP = auStack_2a0.mBorn_grade;
        NIFONIMPPDO = auStack_2a0.mGrade;
        iVar10 = auStack_2a0.mAttackRangeTableID;
        do
        {
            iVar5 = this_00.Count;
            if ((iVar5) <= (iVar11))
            {
                pOVar9 = new();
                var dicExp = pOVar9;
                iVar11 = 0;
                while (true)
                {
                    iVar5 = this_00.Count;
                    if ((iVar5) <= (iVar11))
                    {
                        this_00.Sort((CharacterObj LGMPNDOONNL, CharacterObj OAFDACCHLCL) =>
                        {
                            int iVar1;
                            int iStack_34;

                            iStack_34 = 0;
                            iStack_34 = dicExp[LGMPNDOONNL.mUID];
                            iVar1 = dicExp[OAFDACCHLCL.mUID];
                            iVar1 = Inlined.FUN_024e6118(iStack_34, iVar1);
                            return iVar1;
                        });
                        pTVar8 = TableManager.Instance;
                        var auStack_2a0_1 = pTVar8.GetCharGradeTable(EEKAKJJGMOP, NIFONIMPPDO, iVar10, GameDefine.ELEGEND_CHAR_TYPE.NONE);
                        iVar11 = 0;
                        iVar10 = (((5) - (this.FHKHNNOKAMK.mEnchant_level)) * (auStack_2a0_1.mEnchant_total_exp)) - (this.FHKHNNOKAMK.mEnchant_exp);
                        do
                        {
                            iVar5 = this_00.Count;
                            if ((iVar5) <= (iVar11))
                            {
                                iVar11 = 0;
                                while (true)
                                {
                                    iVar5 = this_00.Count;
                                    if ((iVar5) <= (iVar11))
                                    {
                                        return this_00;
                                    }
                                    pOVar9 = dicExp;
                                    if ((this_00) == (null))
                                    {
                                        break;
                                    }
                                    var auStack_2a0_2 = this_00[iVar11];
                                    iVar5 = pOVar9[auStack_2a0_2.mUID];
                                    if (((iVar5) + (iVar10)) < (1))
                                    {
                                        pOVar9 = dicExp;
                                        auStack_2a0_2 = this_00[iVar11];
                                        iVar5 = pOVar9[auStack_2a0_2.mUID];
                                        iVar10 = (iVar5) + (iVar10);
                                        this_00.RemoveAt(iVar11);
                                        iVar11 = (iVar11) + (-(1));
                                    }
                                    iVar11 = (iVar11) + (1);
                                }
                            }
                            if ((iVar10) < (1))
                            {
                                this_00.RemoveAt(iVar11);
                                iVar11 = (iVar11) + (-(1));
                            }
                            else
                            {
                                pOVar9 = dicExp;
                                var auStack_2a0_2 = this_00[iVar11];
                                iVar5 = pOVar9[auStack_2a0_2.mUID];
                                iVar10 = (iVar10) - (iVar5);
                            }
                            iVar11 = (iVar11) + (1);
                        } while (true);
                    }
                    pTVar8 = TableManager.Instance;
                    var auStack_2a0_3 = this_00[iVar11];
                    var auStack_1d8 = pTVar8.GetCharacterTable(auStack_2a0_3.mID);
                    var uVar1_1 = auStack_1d8.mMaterial_type;
                    KBMJNAPLJIF = auStack_1d8.mGrade;
                    pTVar8 = TableManager.Instance;
                    if ((pTVar8) == (null))
                    {
                        break;
                    }
                    iVar6 = pTVar8.GetCharEnchantExp(EEKAKJJGMOP, NIFONIMPPDO, iVar10, KBMJNAPLJIF, auStack_2a0.mLegendType);
                    if ((uVar1_1) == EMATERIAL_TYPE.AWAKEN_FLORA)
                    {
                        pTVar8 = TableManager.Instance;
                        GVar12 = pTVar8.GetGameInfo(0x495d5, 0);
                        iVar6 = (iVar6) * (GVar12.mValue01);
                    }
                    pOVar9 = dicExp;
                    auStack_2a0_3 = this_00[iVar11];
                    pOVar9.Add(auStack_2a0_3.mUID, iVar6);
                    iVar11 = (iVar11) + (1);
                }
            }
            pTVar8 = TableManager.Instance;
            var auStack_2a0_4 = this_00[iVar11];
            GStack_118 = pTVar8.GetCharacterTable(auStack_2a0_4.mID);
            var sVar3 = GStack_118.mCharacterGroupUID;
            var bVar2 = GStack_118.mMaterial_type;
            var uVar1 = GStack_118.mGrade;
            var auStack_1d8_1 = this_00[iVar11];
            if (((auStack_1d8_1.mUID) == (this.FHKHNNOKAMK.mUID)) || uVar1 >= 4)
            {
                this_00.RemoveAt(iVar11);
                iVar11 = (iVar11) + (-(1));
            }
            else
            {
                auStack_1d8_1 = this_00[iVar11];
                iVar6 = auStack_1d8_1.mUID;
                pUVar7 = UserInfo.Instance;
                var auStack_2a0_1 = pUVar7.UserInfoObj;
                if ((iVar6) == (auStack_2a0_1.mRepresentative))
                {
                    this_00.RemoveAt(iVar11);
                    iVar11 = (iVar11) + (-(1));
                    iVar11 = (iVar11) + (1);
                    continue;
                }
                var auStack_2a0_2 = this_00[iVar11];
                if ((0) < (auStack_2a0_2.mLobbyCharNum))
                {
                    this_00.RemoveAt(iVar11);
                    iVar11 = (iVar11) + (-(1));
                    iVar11 = (iVar11) + (1);
                    continue;
                }
                auStack_2a0_2 = this_00[iVar11];
                if ((auStack_2a0_2.mIs_lock) != (false))
                {
                    this_00.RemoveAt(iVar11);
                    iVar11 = (iVar11) + (-(1));
                    iVar11 = (iVar11) + (1);
                    continue;
                }
                auStack_2a0_2 = this_00[iVar11];
                if ((auStack_2a0_2.mExpeditionState) != (0))
                {
                    this_00.RemoveAt(iVar11);
                    iVar11 = (iVar11) + (-(1));
                    iVar11 = (iVar11) + (1);
                    continue;
                }
                auStack_2a0_2 = this_00[iVar11];
                if ((auStack_2a0_2.mBattle_deck) != (false))
                {
                    this_00.RemoveAt(iVar11);
                    iVar11 = (iVar11) + (-(1));
                    iVar11 = (iVar11) + (1);
                    continue;
                }
                auStack_2a0_2 = this_00[iVar11];
                if ((auStack_2a0_2.mGuild_battle_deck) != (false))
                {
                    this_00.RemoveAt(iVar11);
                    iVar11 = (iVar11) + (-(1));
                    iVar11 = (iVar11) + (1);
                    continue;
                }
                auStack_2a0_2 = this_00[iVar11];
                if ((sVar3 == auStack_2a0.mCharacterGroupUID) || ((((bVar2) == EMATERIAL_TYPE.LEGEND_SKILL)) || (bVar2 == EMATERIAL_TYPE.SKILL_4 || bVar2 == EMATERIAL_TYPE.LEGEND_AWAKEN) || (bVar2 == EMATERIAL_TYPE.AWAKEN || bVar2 == EMATERIAL_TYPE.SKILL) || ((0) < (auStack_2a0_2.mEnchant_level))))
                {
                    this_00.RemoveAt(iVar11);
                    iVar11 = (iVar11) + (-(1));
                    iVar11 = (iVar11) + (1);
                    continue;
                }
                if ((bVar2) == (0))
                {
                    auStack_2a0_2 = this_00[iVar11];
                    if ((auStack_2a0_2.mAwaken) == (1))
                    {
                        this_00.RemoveAt(iVar11);
                        iVar11 = (iVar11) + (-(1));
                        iVar11 = (iVar11) + (1);
                        continue;
                    }
                }
                bVar4 = this.GEPEEGJBBKG.value;
                if (((uVar1) == (1)) && (!(bVar4)))
                {
                    this_00.RemoveAt(iVar11);
                    iVar11 = (iVar11) + (-(1));
                    iVar11 = (iVar11) + (1);
                    continue;
                }
                bVar4 = this.FMBIHPNAAIC.value;
                if (((uVar1) == (2)) && (!(bVar4)))
                {
                    this_00.RemoveAt(iVar11);
                    iVar11 = (iVar11) + (-(1));
                    iVar11 = (iVar11) + (1);
                    continue;
                }
                bVar4 = this.DEGDKGLMKHP.value;
                if (((uVar1) == (3)) && (!(bVar4)))
                {
                    this_00.RemoveAt(iVar11);
                    iVar11 = (iVar11) + (-(1));
                    iVar11 = (iVar11) + (1);
                    continue;
                }
                bVar4 = this.KELOLPLMFJG.value;
                if (((bVar2) == EMATERIAL_TYPE.ENCHANT) && (!(bVar4)))
                {
                    this_00.RemoveAt(iVar11);
                    iVar11 = (iVar11) + (-(1));
                    iVar11 = (iVar11) + (1);
                    continue;
                }
                bVar4 = this.BIHNENEELAG.value;
                if (!(bVar4))
                {
                    auStack_2a0_2 = this_00[iVar11];
                    if ((1) < (auStack_2a0_2.mLevel))
                    {
                        this_00.RemoveAt(iVar11);
                        iVar11 = (iVar11) + (-(1));
                        iVar11 = (iVar11) + (1);
                        continue;
                    }
                }
                bVar4 = this.EMFPFBCPLMF.value;
                if (!(bVar4))
                {
                    pUVar7 = UserInfo.Instance;
                    auStack_2a0_2 = this_00[iVar11];
                    this_02 = pUVar7.GetInstalledEquips(auStack_2a0_2.mUID);
                    iVar5 = this_02.Count;
                    if ((iVar5) < (1))
                    {
                        pUVar7 = UserInfo.Instance;
                        auStack_2a0_2 = this_00[iVar11];
                        var auStack_1d8 = pUVar7.GetEquipCostumeStr(auStack_2a0_2.mUID);
                        if ((auStack_1d8.mTableID) < (1))
                        {
                            iVar11 = (iVar11) + (1);
                            continue;
                        }
                    }
                    this_00.RemoveAt(iVar11);
                    iVar11 = (iVar11) + (-(1));
                    iVar11 = (iVar11) + (1);
                    continue;
                }
            }
            iVar11 = (iVar11) + (1);
        } while (true);
    }

    public int GetPrice()
    {
        int iVar1;
        TableManager pTVar2;
        int iVar3;
        int iVar4;
        CharGradeTable GStack_188;
        CharacterTableStr GStack_108;

        pTVar2 = TableManager.Instance;
        GStack_108 = pTVar2.GetCharacterTable(this.FHKHNNOKAMK.mID);
        pTVar2 = TableManager.Instance;
        GStack_188 = pTVar2.GetCharGradeTable(GStack_108.mBorn_grade, GStack_108.mGrade, GStack_108.mAttackRangeTableID, GStack_108.mLegendType);
        iVar4 = 0;
        iVar3 = 0;
        while (true)
        {
            iVar1 = this.KODFCPCDGDD.Count;
            if ((iVar1) <= (iVar4))
            {
                break;
            }
            iVar3 = (iVar3) + (GStack_188.mEnchant_gold_price);
            iVar4 = (iVar4) + (1);
        }
        return iVar3;
    }

    public void SetNextInfo()
    {
        int iVar2;
        bool bVar3;
        TableManager pTVar4;
        string pSVar5;
        GameObject pGVar6;
        UIProgressBar this_00;
        UILabel pUVar8;
        int iVar9;
        int iStack_31c;
        CharGradeTable GStack_318;
        CharacterObj GStack_298;
        CharacterObj GStack_1d8;
        CharacterTableStr GStack_118;

        if ((this.FHKHNNOKAMK.mEnchant_level) == (5))
        {
            this.MEIACEDBGEO.value = 1.0f;
            pUVar8 = this.BCNEHLGKABM;
            pTVar4 = TableManager.Instance;
            pSVar5 = pTVar4.GetDescription("common0024");
            pUVar8.text = pSVar5;
            pGVar6 = this.MAOMJBHKCDD.gameObject;
            UtilityClass.SetActiveSafe(pGVar6, false);
            pGVar6 = this.FKPECNLGAGK.gameObject;
            UtilityClass.SetActiveSafe(pGVar6, true);
            GStack_1d8 = this.FHKHNNOKAMK;
            bVar3 = UIUtilityClass.IsMaxSkillLv(GStack_1d8);
            pGVar6 = this.EINJCOLMKIC.gameObject;
            if (!(bVar3))
            {
                UtilityClass.SetActiveSafe(pGVar6, false);
                pGVar6 = this.KPIMPMHELBO.gameObject;
                bVar3 = true;
                UtilityClass.SetActiveSafe(pGVar6, bVar3);
                return;
            }
            UtilityClass.SetActiveSafe(pGVar6, true);
            pUVar8 = this.KPIMPMHELBO;
        }
        else
        {
            int uStack_58_4 = 0;
            int uStack_58 = 0;
            GStack_298 = this.FHKHNNOKAMK;
            this.GetNextEnchant_RemainExp(GStack_298, ref uStack_58_4, ref uStack_58);
            pTVar4 = TableManager.Instance;
            GStack_118 = pTVar4.GetCharacterTable(this.FHKHNNOKAMK.mID);
            pTVar4 = TableManager.Instance;
            GStack_318 = pTVar4.GetCharGradeTable(GStack_118.mBorn_grade, GStack_118.mGrade, GStack_118.mAttackRangeTableID, GameDefine.ELEGEND_CHAR_TYPE.NONE);
            iVar2 = uStack_58_4;
            this_00 = this.MEIACEDBGEO;
            if ((this.FHKHNNOKAMK.mEnchant_level) < (uStack_58_4))
            {
                this_00.value = 1.0f;
                iVar9 = uStack_58;
            }
            else
            {
                iVar9 = uStack_58;
                this_00.value = (uStack_58) / ((float)GStack_318.mEnchant_total_exp);
            }
            pUVar8 = this.BCNEHLGKABM;
            pSVar5 = UtilityClass.StrFormat("{0:F1}%", (((iVar9) / ((float)GStack_318.mEnchant_total_exp)) + ((iVar2) - (this.FHKHNNOKAMK.mEnchant_level))) * (100.0f));
            pUVar8.text = pSVar5;
            pUVar8 = this.NDAMDNLJIBP;
            pSVar5 = UtilityClass.StrFormat("+{0}", this.FHKHNNOKAMK.mEnchant_level);
            pUVar8.text = pSVar5;
            pUVar8 = this.MAOMJBHKCDD;
            iStack_31c = iVar2;
            pSVar5 = UtilityClass.StrFormat("+{0}", iStack_31c);
            pUVar8.text = pSVar5;
            this.SetColor(this.MAOMJBHKCDD, (iVar2) - (this.FHKHNNOKAMK.mEnchant_level));
            pGVar6 = this.MAOMJBHKCDD.gameObject;
            UtilityClass.SetActiveSafe(pGVar6, true);
            pUVar8 = this.FKPECNLGAGK;
        }
        pGVar6 = pUVar8.gameObject;
        bVar3 = false;
        UtilityClass.SetActiveSafe(pGVar6, bVar3);
        return;
    }

    public void GetNextEnchant_RemainExp(CharacterObj EANLOPNHBIE, ref int BKAEDABANFG, ref int FILNDOEFHBM)
    {
        int NIFONIMPPDO;
        int iVar2;
        int iVar3;
        TableManager pTVar4;
        int EEKAKJJGMOP;
        EMATERIAL_TYPE uVar5;
        int iVar6;
        int iVar7;
        GameTableDataStr GVar8;
        CharacterTableStr GStack_1d8;

        pTVar4 = TableManager.Instance;
        var auStack_120 = pTVar4.GetCharacterTable(EANLOPNHBIE.mID);
        iVar7 = 0;
        iVar6 = 0;
        EEKAKJJGMOP = auStack_120.mBorn_grade;
        NIFONIMPPDO = auStack_120.mGrade;
        while (true)
        {
            iVar3 = this.KODFCPCDGDD.Count;
            if ((iVar3) <= (iVar7))
            {
                break;
            }
            pTVar4 = TableManager.Instance;
            var auStack_120_1 = this.KODFCPCDGDD[iVar7];
            GStack_1d8 = pTVar4.GetCharacterTable(auStack_120_1.mID);
            var bVar1 = GStack_1d8.mGrade;
            uVar5 = GStack_1d8.mMaterial_type;
            if (uVar5 != EMATERIAL_TYPE.SKILL && uVar5 != EMATERIAL_TYPE.SKILL_4 && uVar5 != EMATERIAL_TYPE.LEGEND_SKILL)
            {
                pTVar4 = TableManager.Instance;
                iVar2 = pTVar4.GetCharEnchantExp(EEKAKJJGMOP, NIFONIMPPDO, auStack_120.mAttackRangeTableID, bVar1, auStack_120.mLegendType);
                if ((uVar5) == EMATERIAL_TYPE.AWAKEN_FLORA)
                {
                    pTVar4 = TableManager.Instance;
                    GVar8 = pTVar4.GetGameInfo(0x495d5, 0);
                    iVar2 = (iVar2) * (GVar8.mValue01);
                }
                iVar6 = (iVar2) + (iVar6);
            }
            iVar7 = (iVar7) + (1);
        }
        BKAEDABANFG = EANLOPNHBIE.mEnchant_level;
        FILNDOEFHBM = (EANLOPNHBIE.mEnchant_exp) + (iVar6);
        pTVar4 = TableManager.Instance;
        if ((pTVar4) != (null))
        {
            var auStack_120_1 = pTVar4.GetCharGradeTable(EEKAKJJGMOP, NIFONIMPPDO, auStack_120.mAttackRangeTableID, GameDefine.ELEGEND_CHAR_TYPE.NONE);
            iVar7 = BKAEDABANFG;
            if ((iVar7) != (5))
            {
                iVar3 = FILNDOEFHBM;
                do
                {
                    if ((iVar3) < (auStack_120_1.mEnchant_total_exp))
                    {
                        return;
                    }
                    BKAEDABANFG = (iVar7) + (1);
                    iVar3 = (FILNDOEFHBM) - (auStack_120_1.mEnchant_total_exp);
                    FILNDOEFHBM = iVar3;
                    iVar7 = BKAEDABANFG;
                } while ((iVar7) != (5));
            }
            FILNDOEFHBM = 0;
            return;
        }
    }

    public void SendEnchant()
    {
        int AGDONBEFDEF;
        NetworkManager this_00;
        CharacterObj[] MAFKMGBFGNA;
        HttpData_SetCharEnchant this_01;

        this_00 = NetworkManager.Instance;
        AGDONBEFDEF = this.FHKHNNOKAMK.mUID;
        MAFKMGBFGNA = this.KODFCPCDGDD.ToArray();
        this_01 = new(AGDONBEFDEF, MAFKMGBFGNA);
        this_00.SendPacket<HttpData_SetCharEnchant>(this_01, (KPKFOPLHEJN) =>
        {
            UIManager this_00;
            this.ReceiveEnchant(KPKFOPLHEJN);
            this_00 = UIManager.Instance;
            this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Enchant_Bundle_List);
            return;
        }, true);
        return;
    }

    public void SetColor(UILabel EPJCBLKHBGN, int GJFGDJHLAGM)
    {
        string ppSVar1;
        string IBCMBJBAJOD;
        string pSVar2;

        ppSVar1 = this.KODAMLLJOJH;
        if ((GJFGDJHLAGM) != (0))
        {
            ppSVar1 = this.KBBGLIBIACA;
        }
        pSVar2 = ppSVar1;
        IBCMBJBAJOD = EPJCBLKHBGN.text;
        pSVar2 = UtilityClass.StrFormat_1("[{0}]{1}[-]", pSVar2, IBCMBJBAJOD);
        EPJCBLKHBGN.text = pSVar2;
        return;
    }

    public void ReceiveEnchant(Dictionary<string, object> GDCDAPAAKAG)
    {
        bool bVar1;
        int iVar2;
        IEnumerator routine;
        UserInfo this_00;
        int index;
        CharacterObj GStack_120;

        routine = this.PlayEffect(GDCDAPAAKAG);
        this.StartCoroutine(routine);
        index = 0;
        while (true)
        {
            iVar2 = this.KODFCPCDGDD.Count;
            if ((iVar2) <= (index))
            {
                break;
            }
            this_00 = UserInfo.Instance;
            GStack_120 = this.KODFCPCDGDD[index];
            this_00.RemoveChar(GStack_120.mUID);
            index = (index) + (1);
        }
        bVar1 = EditorGameOption.IsValid_HiveModule;
        if (bVar1)
        {
            MarketAnalytics.SendEvent(MarketAnalytics.Event.First_Power_Up);
        }
        return;
    }

    public IEnumerator PlayEffect(Dictionary<string, object> receiveData)
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        CharacterObj pGVar1;
        bool bVar3;
        UIManager pUVar4;
        UserInfo this_00;
        Dictionary<string, object> DGHADNOFDPD;
        UI_Char_Enchant_SkillLvUp this_01;
        UI_Char this_02;
        IEnumerator routine;
        Coroutine pCVar6;
        UI_Char_Enchant_Bundle this_03;
        CharacterObj GStack_590;
        CharacterObj GStack_410;
        CharacterObj GStack_350;
        CharacterObj GStack_1d0;
        CharacterObj GStack_110;

        CharacterObj PNAHOLDGPHM = new();

        while (true)
        {
            this_03 = this;
            if ((DKPPOLODFOJ) == (1))
            {
                DKPPOLODFOJ = -(1);
                pUVar4 = UIManager.Instance;
                this_01 = pUVar4.CreateSubUI(UIManager.eSUB_UI.UI_Char_Enchant_SkillLvUp) as UI_Char_Enchant_SkillLvUp;
                GStack_110 = this_03.FHKHNNOKAMK;
                pGVar1 = PNAHOLDGPHM;
                var auStack_290 = pGVar1;
                GStack_350 = GStack_110;
                GStack_410 = auStack_290;
                this_01.SetData(GStack_350, GStack_410);
                pUVar4 = UIManager.Instance;
                this_02 = pUVar4.GetCurrentMainUI() as UI_Char;
                var auStack_4d0 = pGVar1;
                GStack_590 = auStack_4d0;
                this_02.Refresh(GStack_590, false);
                this_03.FHKHNNOKAMK =  pGVar1;
                this_03.ChangeValue();
                pGVar1 = new();
                this_03.APHKNKIECDM = false;
                Time.timeScale = 1.0f;
                pUVar4 = UIManager.Instance;
                pUVar4.DeleteSubUI(UIManager.eSUB_UI.UI_Block);
                yield break;
            }
            if ((DKPPOLODFOJ) != (0))
            {
                yield break;
            }
            DKPPOLODFOJ = -(1);
            this_03.APHKNKIECDM = true;
            pUVar4 = UIManager.Instance;
            pUVar4.CreateSubUI(UIManager.eSUB_UI.UI_Block);
            bVar3 = receiveData.ContainsKey("char");
            if (!(bVar3))
            {
                this_03.APHKNKIECDM = false;
                Time.timeScale = 1.0f;
                pUVar4 = UIManager.Instance;
                pUVar4.DeleteSubUI(UIManager.eSUB_UI.UI_Block);
                yield break;
            }
            this_00 = UserInfo.Instance;
            DGHADNOFDPD = receiveData["char"] as Dictionary<string, object>;
            GStack_110 = this_00.UpdateCharacter(DGHADNOFDPD);
            PNAHOLDGPHM = GStack_110;
            GStack_1d0 = GStack_110;
            routine = this_03.PlayEffect_Progress(GStack_1d0);
            pCVar6 = this_03.StartCoroutine(routine);
            HNDLHAEMIJF = pCVar6;
            DKPPOLODFOJ = 1;
            yield return HNDLHAEMIJF; continue;
        }
    }

    public IEnumerator PlayEffect_Progress(CharacterObj enchantedCharObj)
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        int iVar1;
        int iVar2;
        int iVar3;
        bool bVar4;
        string pSVar6;
        IEnumerator pIVar7;
        TableManager pTVar8;
        Coroutine pCVar9;
        int iVar11;
        WaitForSeconds pWVar12;
        UI_Char_Enchant_Bundle this_00;
        int piVar13;
        UIProgressBar this_01;
        UILabel pUVar14;
        UIProgressBar ppUVar15;
        int iVar16;
        float fVar17;
        float fVar18;
        CharacterObj GStack_4d0;
        Effect UStack_410;
        Effect UStack_330;
        Effect UStack_310;
        CharGradeTable GStack_2f0;
        CharacterTableStr GStack_270;
        CharGradeTable GStack_1b8;
        CharacterTableStr GStack_138;
        float fStack_74;

        int EHDEBAJAFOO = 0;
        int CGJOJMAFMHB = 0;
        int DEPJHIELHOM = 0;
        int FFBBHGPGEPP = 0;
        int KFKABKCFMCH = 0;
        float FJNFIIFNKDN = 0;

        while (true)
        {
            fStack_74 = 0.0f;
            if ((4) < (DKPPOLODFOJ))
            {
                yield break;
            }
            this_00 = this;
            switch (DKPPOLODFOJ)
            {
                case 0:
                    iVar11 = enchantedCharObj.mEnchant_exp;
                    iVar1 = enchantedCharObj.mEnchant_level;
                    DKPPOLODFOJ = -(1);
                    EHDEBAJAFOO = iVar1;
                    CGJOJMAFMHB = iVar11;
                    iVar16 = this_00.FHKHNNOKAMK.mEnchant_exp;
                    iVar11 = this_00.FHKHNNOKAMK.mEnchant_level;
                    DEPJHIELHOM = iVar11;
                    FFBBHGPGEPP = iVar11;
                    pTVar8 = TableManager.Instance;
                    fVar17 = iVar16;
                    GStack_138 = pTVar8.GetCharacterTable(this_00.FHKHNNOKAMK.mID);
                    pTVar8 = TableManager.Instance;
                    GStack_1b8 = pTVar8.GetCharGradeTable(GStack_138.mBorn_grade, GStack_138.mGrade, GStack_138.mAttackRangeTableID, GameDefine.ELEGEND_CHAR_TYPE.NONE);
                    KFKABKCFMCH = GStack_1b8.mEnchant_total_exp;
                    iVar16 = this_00.FHKHNNOKAMK.mEnchant_level;
                    pTVar8 = TableManager.Instance;
                    GStack_270 = pTVar8.GetCharacterTable(enchantedCharObj.mID);
                    iVar3 = enchantedCharObj.mEnchant_exp;
                    iVar2 = enchantedCharObj.mEnchant_level;
                    pTVar8 = TableManager.Instance;
                    GStack_2f0 = pTVar8.GetCharGradeTable(GStack_270.mBorn_grade, GStack_270.mGrade, GStack_270.mAttackRangeTableID, GameDefine.ELEGEND_CHAR_TYPE.NONE);
                    FJNFIIFNKDN = (((iVar3) / ((float)GStack_2f0.mEnchant_total_exp)) + (iVar2)) - (((fVar17) / ((float)GStack_1b8.mEnchant_total_exp)) + (iVar16));
                    this_00.MEIACEDBGEO.value = (fVar17) / (KFKABKCFMCH);
                    break;
                case 1:
                    DKPPOLODFOJ = -(1);
                    goto code_r0x00f2d934;
                case 2:
                    DKPPOLODFOJ = -(1);
                    break;
                case 3:
                    DKPPOLODFOJ = -(1);
                    pWVar12 = this_00.IOKJIAJMDCA;
                    DKPPOLODFOJ = 4;
                    HNDLHAEMIJF = pWVar12;
                    yield return HNDLHAEMIJF; continue;
                case 4:
                    DKPPOLODFOJ = -(1);
                    yield break;
            }
            SoundHelper.Play("se_ui_reinforce_gauge", 0.0f);
        code_r0x00f2d934:
            fVar18 = FJNFIIFNKDN;
            fVar17 = Time.deltaTime;
            piVar13 = DEPJHIELHOM;
            fVar17 = ((fVar18) * (fVar17)) / (this_00.BHGAEKJMIKJ);
            if ((piVar13) == (EHDEBAJAFOO))
            {
                iVar16 = CGJOJMAFMHB;
                iVar3 = KFKABKCFMCH;
                fVar18 = this_00.MEIACEDBGEO.value;
                fVar17 = Mathf.Min(((iVar16) / ((float)iVar3)) - (fVar18), fVar17);
            }
            ppUVar15 = this_00.MEIACEDBGEO;
            this_01 = ppUVar15;
            fVar18 = this_01.value;
            this_01.value = (fVar17) + (fVar18);
            pUVar14 = this_00.BCNEHLGKABM;
            pSVar6 = UtilityClass.StrFormat("{0:F1}%", (this_00.MEIACEDBGEO.value) * (100.0));
            pUVar14.text = pSVar6;
            if ((this_00.APHKNKIECDM) == (false))
            {
                DEPJHIELHOM = EHDEBAJAFOO;
                ppUVar15.value = (CGJOJMAFMHB) / (KFKABKCFMCH);
                pUVar14 = this_00.BCNEHLGKABM;
                pSVar6 = UtilityClass.StrFormat("{0:F1}%", (this_00.MEIACEDBGEO.value) * (100.0));
                pUVar14.text = pSVar6;
            }
            else
            {
                fVar17 = ppUVar15.value;
                if ((fVar17) < (1.0))
                {
                    if ((DEPJHIELHOM) != (EHDEBAJAFOO))
                    {
                        HNDLHAEMIJF = null;
                        DKPPOLODFOJ = 1;
                        yield return HNDLHAEMIJF; continue;
                    }
                    fStack_74 = (CGJOJMAFMHB) / (KFKABKCFMCH);
                    fVar17 = ppUVar15.value;
                    bVar4 = Inlined.CompareFloat(fStack_74, fVar17);
                    if (!(bVar4))
                    {
                        HNDLHAEMIJF = null;
                        DKPPOLODFOJ = 1;
                        yield return HNDLHAEMIJF; continue;
                    }
                }
                else
                {
                    UStack_310.mSas = this_00.CONNMJNGAJE.mSas;
                    UStack_310.mPt = this_00.CONNMJNGAJE.mPt;
                    UStack_310.mPss = this_00.CONNMJNGAJE.mPss;
                    this.PlayEffect_1(UStack_310);
                }
            }
            iVar11 = DEPJHIELHOM;
            if ((iVar11) < (EHDEBAJAFOO))
            {
                DEPJHIELHOM = (iVar11) + (1);
                UStack_330.mSas = this_00.AAKPFPHIIKF.mSas;
                UStack_330.mPt = this_00.AAKPFPHIIKF.mPt;
                UStack_330.mPss = this_00.AAKPFPHIIKF.mPss;
                this.PlayEffect_1(UStack_330);
                var auStack_3f0 = enchantedCharObj;
                pIVar7 = this_00.StartSetPortrait(auStack_3f0);
                this_00.StartCoroutine(pIVar7);
                pTVar8 = TableManager.Instance;
                pSVar6 = pTVar8.GetDescription("guardianmanage_0035");
                pUVar14 = this_00.NDAMDNLJIBP;
                var IPJKHGDPJFJ = Inlined.FUN_024e61d4(piVar13);
                pSVar6 = UtilityClass.StrFormat(pSVar6, IPJKHGDPJFJ);
                pUVar14.text = pSVar6;
                if ((piVar13) != (5))
                {
                    ppUVar15.value = 0.0f;
                    SoundHelper.Play("se_ui_reinforce", 0.0f);
                    iVar11 = 2;
                    HNDLHAEMIJF = null;
                    DKPPOLODFOJ = iVar11;
                    yield return HNDLHAEMIJF; continue;
                }
                iVar11 = EHDEBAJAFOO;
            }
            else if (iVar11 != EHDEBAJAFOO)
            {
                iVar11 = 2;
                HNDLHAEMIJF = null;
                DKPPOLODFOJ = iVar11;
                yield return HNDLHAEMIJF; continue;
            }
            if ((FFBBHGPGEPP) == (iVar11))
            {
                yield break;
            }
            UStack_410.mSas = this_00.AAKPFPHIIKF.mSas;
            UStack_410.mPt = this_00.AAKPFPHIIKF.mPt;
            UStack_410.mPss = this_00.AAKPFPHIIKF.mPss;
            this.PlayEffect_1(UStack_410);
            GStack_4d0 = enchantedCharObj;
            pIVar7 = this_00.StartSetPortrait(GStack_4d0);
            pCVar9 = this_00.StartCoroutine(pIVar7);
            HNDLHAEMIJF = pCVar9;
            iVar11 = 3;
            DKPPOLODFOJ = iVar11;
            yield return HNDLHAEMIJF; continue;
        }
    }

    public void PlayEffect_1(Effect FIKNACCLJFO)
    {
        GameObject BGPFPBHEKJL;
        ParticleSystem[] pPVar2;
        UISpriteAnimation[] pUVar3;
        uint uVar4;
        BGPFPBHEKJL = FIKNACCLJFO.mPt.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
        FIKNACCLJFO.mPt.Play(true);
        pPVar2 = FIKNACCLJFO.mPss;
        if ((pPVar2) != (null))
        {
            uVar4 = 0;
            while (true)
            {
                if ((pPVar2.Length) <= (uVar4))
                {
                    break;
                }
                pPVar2 = FIKNACCLJFO.mPss;
                pPVar2[uVar4].Play();
                pPVar2 = FIKNACCLJFO.mPss;
                uVar4 = (uVar4) + (1);
            }
        }
        pUVar3 = FIKNACCLJFO.mSas;
        if ((pUVar3) != (null))
        {
            uVar4 = 0;
            while (true)
            {
                if ((pUVar3.Length) <= (uVar4))
                {
                    break;
                }
                pUVar3 = FIKNACCLJFO.mSas;
                pUVar3[uVar4].Play();
                pUVar3 = FIKNACCLJFO.mSas;
                uVar4 = (uVar4) + (1);
            }
        }
        return;
    }

    public IEnumerator StartSetPortrait(CharacterObj charObj)
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        WaitForSeconds pWVar1;
        UI_Char_Enchant_Bundle pUVar2;
        UI_PortraitInfo this_00;
        CharacterObj GStack_1b0;

        while (true)
        {
            pUVar2 = this;
            if ((DKPPOLODFOJ) == (1))
            {
                DKPPOLODFOJ = -(1);
                this_00 = pUVar2.LHALJGKIHAE;
                var auStack_f0 = charObj;
                GStack_1b0 = auStack_f0;
                this_00.SetData(GStack_1b0, GameDefine.EPARTY_TYPE.USER, null);
            }
            else if (DKPPOLODFOJ == 0)
            {
                DKPPOLODFOJ = -(1);
                if ((pUVar2) != (null))
                {
                    pWVar1 = pUVar2.DBLNJBIJAJA;
                    DKPPOLODFOJ = 1;
                    HNDLHAEMIJF = pWVar1;
                    yield return HNDLHAEMIJF; continue;
                }
            }
            yield break;
        }
    }
}