using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

public class UI_Summon_Result : MonoBehaviour
{
    public UI_Summon CAGAMGOHHOE;
    public GameDefine.SummonInfoStr PMKAFBJIKHL;
    private GameObject KGHPHJOLNGL;
    private GameObject CHOFEECAMFG;
    private CharInfoUI MCLPEDHHOBP;
    private CharInfoUI IFNHHFJFEGC;
    private UI_UPGridReuse OKANNJAGFLH;
    private GameDefine.CharacterObj FNFGNLGLPEC;
    public ViewPawn NIJLCLJGDBC;
    private UI_CommonRolling HJNNPIKBPHB;
    private UI_Char_InfoSkill[] IDBNGPNOMIO;
    private UIGrid IIOLLOEBJGH;
    private UI_Popup_Skill_Tooltip MBBMIOKPGNM;
    private WaitForSeconds ABCMJKIIJCN;
    private WaitForSeconds FMIIAJDMFPK;
    private bool PLCAAACILCN;
    private UIButton HGJMOCNIGEL;
    private UILabel ACPEKCAPFBB;
    private UILabel BBOPNEEHJEG;
    private UILabel HLJMKALEHPK;
    private UILabel EHIEKNMPMIJ;
    private UISprite KJPIAIHKODM;
    private GameObject DLFMDCMEJHJ;
    private List<UI_Summon_Result_Slot> PMHIPKLOGCE;
    private GameObject APOOILPOFIC;
    private readonly int LOMCBACKCKN;
    private UIProgressBar FAEEHLGHCHL;
    private UILabel AEPCGLJFFNM;
    private UILabel DLJPABNLDDM;
    private GameObject JAPNOIAKFPK;
    private TweenPosition MCDIFOIDLFH;
    private TweenAlpha LLABGHCAHLL;
    private TweenScale NGMBECMDHAB;
    private Transform KIEEICGHPMF;
    private Transform CHEEDPNNFIK;
    private bool GEPIKEPPINL;
    private ViewPawn ANLDLLJHJIF;

    public struct CharInfoUI
    {
        public UISprite[] mSpGrades;
        public UISprite mSpRange;
        public UILabel mLbName;
        public UILabel mLbClass;
        public UIGrid mGrid;
        public UILabel mLbDesc;
        public UIPlayTween mPt;
    }

    public void Awake()
    {
        Transform pTVar1;
        GameObject pGVar2;
        UIButton pUVar3;
        Callback pEVar4;
        UILabel pUVar5;
        TableManager pTVar6;
        string pSVar7;
        UISprite[] pUVar8;
        UISprite pUVar9;
        UI_CommonRolling pUVar10;
        UI_Char_InfoSkill[] pUVar11;
        UI_Char_InfoSkill pUVar12;
        Transform pTVar15;
        UIButton pUVar16;
        List<UI_Summon_Result_Slot> pLVar17;
        TweenPosition this_01;
        TweenAlpha pTVar18;
        TweenScale pTVar19;
        UI_Summon_Result_Slot item;
        List<EventDelegate> pLVar21;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Once");
        pGVar2 = pTVar1.gameObject;
        this.KGHPHJOLNGL = pGVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Ten");
        pGVar2 = pTVar1.gameObject;
        this.CHOFEECAMFG = pGVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Once/Btn_Once_Ok");
        pUVar3 = pTVar1.GetComponent<UIButton>();
        pLVar21 = pUVar3.onClick;
        EventDelegate.Set(pLVar21, this.ClickOnceOK);
        pTVar1 = pUVar3.transform;
        pTVar1 = pTVar1.Find("Label");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar7 = pTVar6.GetDescription("common0001");
        pUVar5.text = pSVar7;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Ten/Btn_Ten_Ok");
        pUVar3 = pTVar1.GetComponent<UIButton>();
        pLVar21 = pUVar3.onClick;
        EventDelegate.Set(pLVar21, this.ClickTenOK);
        pTVar1 = pUVar3.transform;
        pTVar1 = pTVar1.Find("Label");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar7 = pTVar6.GetDescription("common0001");
        pUVar5.text = pSVar7;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Btn/Btn_User");
        pUVar3 = pTVar1.GetComponent<UIButton>();
        pLVar21 = pUVar3.onClick;
        EventDelegate.Set(pLVar21, this.ClickUser);
        pUVar8 = new UISprite[6];
        this.MCLPEDHHOBP.mSpGrades = pUVar8;
        var uVar22 = 0;
        while (true)
        {
            if ((pUVar8.Length) <= (uVar22))
            {
                break;
            }
            pUVar8 = this.MCLPEDHHOBP.mSpGrades;
            pTVar1 = this.transform;
            pSVar7 = UtilityClass.StrFormat("Group_Once/Group_Data/GradeGroup/{0}", (uVar22) + (1));
            pTVar1 = pTVar1.Find(pSVar7);
            pUVar9 = pTVar1.GetComponent<UISprite>();
            pUVar8[uVar22] = pUVar9;
            pUVar8 = this.MCLPEDHHOBP.mSpGrades;
            uVar22 = (uVar22) + (1);
        }
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Once/Group_Data/GradeGroup");
        var pUVar3_1 = pTVar1.GetComponent<UIGrid>();
        this.MCLPEDHHOBP.mGrid = pUVar3_1;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Once/Group_Data/Label_Name");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        this.MCLPEDHHOBP.mLbName = pUVar5;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Once/Group_Data/Label_Value");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        this.MCLPEDHHOBP.mLbClass = pUVar5;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Once/Group_Data/Moverange");
        pUVar9 = pTVar1.GetComponent<UISprite>();
        this.MCLPEDHHOBP.mSpRange = pUVar9;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Once/DescriptionBox/Label_Description");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        this.MCLPEDHHOBP.mLbDesc = pUVar5;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Once/Group_Data/GradeGroup");
        var pUVar3_2 = pTVar1.GetComponent<UIPlayTween>();
        this.MCLPEDHHOBP.mPt = pUVar3_2;
        pUVar8 = new UISprite[6];
        this.IFNHHFJFEGC.mSpGrades = pUVar8;
        uVar22 = 0;
        while (true)
        {
            if ((pUVar8.Length) <= (uVar22))
            {
                break;
            }
            pUVar8 = this.IFNHHFJFEGC.mSpGrades;
            pTVar1 = this.transform;
            pSVar7 = UtilityClass.StrFormat("Group_Ten/Group_Data/GradeGroup/{0}", (uVar22) + (1));
            pTVar1 = pTVar1.Find(pSVar7);
            pUVar9 = pTVar1.GetComponent<UISprite>();
            pUVar8[uVar22] = pUVar9;
            pUVar8 = this.IFNHHFJFEGC.mSpGrades;
            uVar22 = (uVar22) + (1);
        }
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Ten/Group_Data/GradeGroup");
        pUVar3_1 = pTVar1.GetComponent<UIGrid>();
        this.IFNHHFJFEGC.mGrid = pUVar3_1;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Ten/Group_Data/Label_Name");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        this.IFNHHFJFEGC.mLbName = pUVar5;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Ten/Group_Data/Label_Value");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        this.IFNHHFJFEGC.mLbClass = pUVar5;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Ten/Group_Data/Moverange");
        pUVar9 = pTVar1.GetComponent<UISprite>();
        this.IFNHHFJFEGC.mSpRange = pUVar9;
        this.IFNHHFJFEGC.mLbDesc = null;
        this.IFNHHFJFEGC.mPt = null;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Ten/CollectBox/Scroll View/Grid");
        var pUVar3_3 = pTVar1.GetComponent<UI_UPGridReuse>();
        this.OKANNJAGFLH = pUVar3_3;
        pUVar3_3.InitSlots<UI_Summon_Result_Slot>(this.InitSlot);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("3DChar/Position");
        pGVar2 = pTVar1.gameObject;
        pUVar10 = pGVar2.AddComponent<UI_CommonRolling>();
        this.HJNNPIKBPHB = pUVar10;
        pUVar11 = new UI_Char_InfoSkill[5];
        this.IDBNGPNOMIO = pUVar11;
        uVar22 = 0;
        while (true)
        {
            if ((pUVar11.Length) <= (uVar22))
            {
                break;
            }
            pSVar7 = UtilityClass.StrFormat("Skills/Skill{0}", uVar22);
            pUVar11 = this.IDBNGPNOMIO;
            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find(pSVar7);
            pGVar2 = pTVar1.gameObject;
            pUVar12 = pGVar2.AddComponent<UI_Char_InfoSkill>();
            pUVar11[uVar22] = pUVar12;
            pUVar11 = this.IDBNGPNOMIO;
            pGVar2 = pUVar11[uVar22].gameObject;
            UtilityClass.SetActiveSafe(pGVar2, false);
            pUVar11 = this.IDBNGPNOMIO;
            uVar22 = (uVar22) + (1);
        }
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Skills");
        pUVar3_1 = pTVar1.GetComponent<UIGrid>();
        this.IIOLLOEBJGH = pUVar3_1;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Once");
        pTVar15 = pTVar1.Find("Btn_Resummon");
        pUVar16 = pTVar15.GetComponent<UIButton>();
        this.HGJMOCNIGEL = pUVar16;
        pLVar21 = pUVar16.onClick;
        EventDelegate.Set(pLVar21, this.ClickResummon);
        pTVar15 = this.HGJMOCNIGEL.transform;
        pTVar15 = pTVar15.Find("Type_Label1");
        pUVar5 = pTVar15.GetComponent<UILabel>();
        this.ACPEKCAPFBB = pUVar5;
        pTVar15 = this.HGJMOCNIGEL.transform;
        pTVar15 = pTVar15.Find("Type_Label2");
        pUVar5 = pTVar15.GetComponent<UILabel>();
        this.BBOPNEEHJEG = pUVar5;
        pUVar5 = this.ACPEKCAPFBB;
        pTVar6 = TableManager.Instance;
        pSVar7 = pTVar6.GetDescription("summon_0131");
        pUVar5.text = pSVar7;
        pUVar5 = this.BBOPNEEHJEG;
        pTVar6 = TableManager.Instance;
        pSVar7 = pTVar6.GetDescription("summon_0131");
        pUVar5.text = pSVar7;
        pTVar15 = this.ACPEKCAPFBB.transform;
        pTVar15 = pTVar15.Find("Label_Cost");
        pUVar5 = pTVar15.GetComponent<UILabel>();
        this.HLJMKALEHPK = pUVar5;
        pTVar1 = pTVar1.Find("Goods_Info");
        pGVar2 = pTVar1.gameObject;
        this.DLFMDCMEJHJ = pGVar2;
        pTVar1 = pGVar2.transform;
        pTVar1 = pTVar1.Find("Label");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        this.EHIEKNMPMIJ = pUVar5;
        if ((this.DLFMDCMEJHJ) != (null))
        {
            pTVar1 = this.DLFMDCMEJHJ.transform;
            pTVar1 = pTVar1.Find("Icon");
            pUVar9 = pTVar1.GetComponent<UISprite>();
            this.KJPIAIHKODM = pUVar9;
            pLVar17 = new();
            this.PMHIPKLOGCE = pLVar17;
            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("Characters");
            pGVar2 = pTVar1.gameObject;
            this.APOOILPOFIC = pGVar2;
            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("Gauge");
            pGVar2 = pTVar1.gameObject;
            pGVar2.SetActive(true);
            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("Gauge");
            var pUVar3_4 = pTVar1.GetComponent<UIProgressBar>();
            this.FAEEHLGHCHL = pUVar3_4;
            pTVar1 = pUVar3_4.transform;
            pTVar1 = pTVar1.Find("UI_Summon_Result_Label_Description/UI_Summon_Result_Label_Point");
            pUVar5 = pTVar1.GetComponent<UILabel>();
            this.DLJPABNLDDM = pUVar5;
            pTVar1 = this.FAEEHLGHCHL.transform;
            pTVar1 = pTVar1.Find("UI_Summon_Result_Label_Count");
            pUVar5 = pTVar1.GetComponent<UILabel>();
            this.AEPCGLJFFNM = pUVar5;
            pTVar1 = this.FAEEHLGHCHL.transform;
            pTVar1 = pTVar1.Find("UI_Summon_Result_Label_Description");
            pUVar5 = pTVar1.GetComponent<UILabel>();
            pTVar6 = TableManager.Instance;
            pSVar7 = pTVar6.GetDescription("summon_point_07");
            pUVar5.text = pSVar7;
            pTVar1 = this.FAEEHLGHCHL.transform;
            pTVar1 = pTVar1.Find("Full");
            pGVar2 = pTVar1.gameObject;
            this.JAPNOIAKFPK = pGVar2;
            pTVar1 = this.FAEEHLGHCHL.transform;
            pTVar1 = pTVar1.Find("UI_Summon_Result_Label_Description");
            this_01 = pTVar1.GetComponent<TweenPosition>();
            this.MCDIFOIDLFH = this_01;
            pTVar18 = this_01.GetComponent<TweenAlpha>();
            this.LLABGHCAHLL = pTVar18;
            pTVar19 = this.DLJPABNLDDM.GetComponent<TweenScale>();
            this.NGMBECMDHAB = pTVar19;
            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("Group_Once/GaugeAnchor");
            this.KIEEICGHPMF = pTVar1;
            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("Group_Ten/GaugeAnchor");
            this.CHEEDPNNFIK = pTVar1;
            pTVar1 = this.APOOILPOFIC.transform;
            if ((pTVar1) != (null))
            {
                pTVar1 = pTVar1.Find("Grid");
                if ((0) < (this.LOMCBACKCKN))
                {
                    uVar22 = 0;
                    do
                    {
                        pLVar17 = this.PMHIPKLOGCE;
                        uVar22 = (uVar22) + (1);
                        pSVar7 = UtilityClass.StrFormat("Item{0}", uVar22);
                        pTVar15 = pTVar1.Find(pSVar7);
                        pGVar2 = pTVar15.gameObject;
                        item = pGVar2.AddComponent<UI_Summon_Result_Slot>();
                        pLVar17.Add(item);
                    } while ((uVar22) < (this.LOMCBACKCKN));
                }
                pTVar1 = this.transform;
                pTVar1 = pTVar1.Find("Characters/Label");
                pUVar5 = pTVar1.GetComponent<UILabel>();
                pTVar6 = TableManager.Instance;
                pSVar7 = pTVar6.GetDescription("summon_0132");
                pUVar5.text = pSVar7;
                if ((this.APOOILPOFIC) != (null))
                {
                    this.APOOILPOFIC.SetActive(false);
                    this.PLCAAACILCN = false;
                    this.ANLDLLJHJIF = null;
                    this.GEPIKEPPINL = false;
                    return;
                }
            }
        }
    }


    public void Update()
    {
        bool bVar1;
        bool uVar2;
        ViewPawn pVVar3;
        ViewPawn y;

        this.CheckState();
        pVVar3 = this.ANLDLLJHJIF;
        bVar1 = pVVar3 != null;
        if (bVar1)
        {
            pVVar3 = this.ANLDLLJHJIF;
            y = this.NIJLCLJGDBC;
            bVar1 = pVVar3 == y;
            if ((bVar1) && ((this.GEPIKEPPINL) != (false)))
            {
                pVVar3 = this.NIJLCLJGDBC;
                uVar2 = pVVar3.IsEndPlayAnimation(GameDefine.EPAWN_ANIMATION_TYPE.IDLE_LOBBY);
                if (uVar2)
                {
                    this.GEPIKEPPINL = false;
                    this.ANLDLLJHJIF = null;
                    this.NIJLCLJGDBC.StartAnimation_Stand();
                    return;
                }
            }
        }
        return;
    }


    public void OnDestroy()
    {
        this.ANLDLLJHJIF = null;
        return;
    }

    public UI_Summon_Result()
    {
        WaitForSeconds pWVar1;

        pWVar1 = new(0.4f);
        this.ABCMJKIIJCN = pWVar1;
        pWVar1 = new(10.0f);
        this.FMIIAJDMFPK = pWVar1;
        this.LOMCBACKCKN = 3;
        return;
    }

    public void BackFunction()
    {
        bool bVar1;
        GameObject BGPFPBHEKJL;
        UI_Popup_Skill_Tooltip x;

        this.NIJLCLJGDBC.SetActive(false);
        this.NIJLCLJGDBC.StopAllPlayEffectData();
        bVar1 = this.KGHPHJOLNGL.activeSelf;
        if (bVar1)
        {
            this.CAGAMGOHHOE.ClickOKResult_Once();
        }
        else
        {
            bVar1 = this.CHOFEECAMFG.activeSelf;
            if (bVar1)
            {
                this.CAGAMGOHHOE.ClickOKResult_Ten();
            }
            else
            {
                LogClass.DebugLogError("ì??í?? ë?¤ë¡?ê°?ê¸° ì??ë?¬", null);
            }
        }
        x = this.MBBMIOKPGNM;
        bVar1 = x != null;
        if (bVar1)
        {
            BGPFPBHEKJL = this.MBBMIOKPGNM.gameObject;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
            return;
        }
        return;
    }

    public void CheckState()
    {
        CharacterObj pGVar1;
        bool bVar2;
        GameObject this_00;
        UI_Summon_Result_Slot this_01;
        bool uVar6;
        GameObject[] pGVar8;
        int uVar9;

        this_00 = this.OKANNJAGFLH.gameObject;
        bVar2 = this_00.activeInHierarchy;
        if (bVar2)
        {
            uVar9 = 0;
            pGVar1 = this.FNFGNLGLPEC;
            while (true)
            {
                pGVar8 = this.OKANNJAGFLH.Slots;
                if ((pGVar8.Length) <= (uVar9))
                {
                    break;
                }
                pGVar8 = this.OKANNJAGFLH.Slots;
                this_01 = pGVar8[uVar9].GetComponent<UI_Summon_Result_Slot>();
                uVar6 = pGVar1.Equals(new CharacterObj());
                if (!uVar6)
                {
                    var auStack_120 = this_01._HJFDJPOFPHH_k__BackingField;
                    uVar6 = pGVar1.Equals(auStack_120);
                    if (!uVar6)
                    {
                        bVar2 = false;
                    }
                    else
                    {
                        bVar2 = true;
                    }
                }
                else
                {
                    bVar2 = false;
                }
                this_01.SetSelecting(bVar2);
                uVar9 = (uVar9) + (1);
            }
        }
        return;
    }

    public void ClickOnceOK()
    {
        bool bVar1;
        GameObject BGPFPBHEKJL;
        UI_Summon this_00;
        UI_Popup_Skill_Tooltip x;

        this.NIJLCLJGDBC.SetActive(false);
        this.NIJLCLJGDBC.StopAllPlayEffectData();
        this_00 = this.CAGAMGOHHOE;
        if ((this_00) != (null))
        {
            if ((this_00._BBCOFHDGEGI_k__BackingField) == (false))
            {
                this_00.ClickOKResult_Once();
            }
            else
            {
                this_00.ClickOKResult_Tuto();
            }
            x = this.MBBMIOKPGNM;
            bVar1 = x != null;
            if (bVar1)
            {
                BGPFPBHEKJL = this.MBBMIOKPGNM.gameObject;
                UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
                return;
            }
            return;
        }
    }

    public void ClickResummon()
    {
        bool bVar1;

        bVar1 = this.CAGAMGOHHOE.NotEnoughGoodsCheck();
        if (bVar1)
        {
            return;
        }
        if ((this.PMKAFBJIKHL.mPriceType) != EGAME_GOODS_TYPE.ELYON)
        {
            this.ResummonSetting();
        }
        this.CAGAMGOHHOE.Resummon();
        return;
    }

    public void ClickTenOK()
    {
        bool bVar1;
        GameObject BGPFPBHEKJL;
        UI_Popup_Skill_Tooltip x;

        this.NIJLCLJGDBC.SetActive(false);
        this.NIJLCLJGDBC.StopAllPlayEffectData();
        this.CAGAMGOHHOE.ClickOKResult_Ten();
        x = this.MBBMIOKPGNM;
        bVar1 = x != null;
        if (bVar1)
        {
            BGPFPBHEKJL = this.MBBMIOKPGNM.gameObject;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
            return;
        }
        return;
    }

    public void ClickUser()
    {
        TableManager this_00;
        UIManager this_01;
        UI_Collection_Forum_Popup this_02;
        Action a;
        CharacterTableStr GStack_328;

        if ((this.PLCAAACILCN) == (false))
        {
            this.PLCAAACILCN = true;
            this_00 = TableManager.Instance;
            var GStack_1b8 = this_00.GetCharacterTable(this.FNFGNLGLPEC.mID);
            var auStack_100 = GStack_1b8;
            this_01 = UIManager.Instance;
            this_02 = this_01.CreateSubUI(UIManager.eSUB_UI.UI_Collection_Forum_Popup) as UI_Collection_Forum_Popup;
            var auStack_270 = auStack_100;
            GStack_328 = auStack_270;
            this_02.Set(GStack_328, () => PLCAAACILCN = false);
            a = this_02.DoCloser;
            this_02.DoCloser = (Action) Delegate.Combine(a, (Action)(() => PLCAAACILCN = false));
        }
        return;
    }

    public void InitSlot(GameObject KPABBBGBLAP, int FGNBLEPEEJI)
    {
        UI_Summon_Result_Slot this_00;
        List<CharacterObj> this_02;
        CharacterObj GStack_1c0;
        CharacterObj GStack_100;

        this_00 = KPABBBGBLAP.GetComponent<UI_Summon_Result_Slot>();
        this_02 = this.CAGAMGOHHOE.JPHHCOEDFDC;
        GStack_100 = this_02[FGNBLEPEEJI];
        GStack_1c0 = GStack_100;
        this_00.SetData(GStack_1c0, this.ClickChar);
        return;
    }

    public void ClickChar(CharacterObj EANLOPNHBIE)
    {
        CharacterObj GStack_120;
        CharInfoUI UStack_60;

        UStack_60 = this.IFNHHFJFEGC;
        GStack_120 = EANLOPNHBIE;
        this.SetCharInfo(UStack_60, GStack_120, true);
        return;
    }

    public void ResummonSetting()
    {
        bool bVar1;
        GameObject BGPFPBHEKJL;
        ViewPawn x;
        UI_Popup_Skill_Tooltip x_00;

        x = this.NIJLCLJGDBC;
        bVar1 = x != null;
        if (bVar1)
        {
            this.NIJLCLJGDBC.SetActive(false);
            this.NIJLCLJGDBC.StopAllPlayEffectData();
        }
        x_00 = this.MBBMIOKPGNM;
        bVar1 = x_00 != null;
        if (bVar1)
        {
            BGPFPBHEKJL = this.MBBMIOKPGNM.gameObject;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
            return;
        }
        return;
    }

    public void EndSummonResult(int DCLKGHADMFN, bool MKMHCNPMFOM)
    {
        int iVar1;
        bool bVar2;
        int iVar3;
        UserInfo pUVar4;
        object IPJKHGDPJFJ;
        string pSVar6;
        GameObject pGVar7;
        TableManager this_00;
        UIAtlas LNENGBAHBKI;
        CharInfoUI HKIGKIHHLGB;
        CharacterObj EANLOPNHBIE;
        List<CharacterObj> this_01;
        UILabel pUVar9;
        ViewPawn x;
        UISprite this_02;
        Color CVar14;
        Color LNENGBAHBKI_00;

        this_01 = this.CAGAMGOHHOE.JPHHCOEDFDC;
        if ((this.PMKAFBJIKHL.mSummonRetry) == (0))
        {
            pGVar7 = this.HGJMOCNIGEL.gameObject;
            pGVar7.SetActive(false);
            pGVar7 = this.DLFMDCMEJHJ;
            bVar2 = false;
        }
        else
        {
            pUVar9 = this.EHIEKNMPMIJ;
            pUVar4 = UserInfo.Instance;
            var iStack_84 = pUVar4.GetGoodsCount(this.PMKAFBJIKHL.mPriceType);
            IPJKHGDPJFJ = Inlined.FUN_024e61d4(iStack_84);
            pSVar6 = UtilityClass.StrFormat("{0}/{1}", IPJKHGDPJFJ, this.PMKAFBJIKHL.mPriceValue);
            pUVar9.text = pSVar6;
            pUVar4 = UserInfo.Instance;
            iVar3 = pUVar4.GetGoodsCount(this.PMKAFBJIKHL.mPriceType);
            pUVar9 = this.EHIEKNMPMIJ;
            if ((iVar3) < (this.PMKAFBJIKHL.mPriceValue))
            {
                CVar14 = new(1.0f, 0.15f, 0.15f, 1.0f);
            }
            else
            {
                CVar14 = Color.white;
            }
            pUVar9.color = CVar14;
            iVar1 = this.PMKAFBJIKHL.mGoldValue;
            if ((iVar1) < (1))
            {
                pGVar7 = this.ACPEKCAPFBB.gameObject;
                pGVar7.SetActive(false);
                pGVar7 = this.BBOPNEEHJEG.gameObject;
                pGVar7.SetActive(true);
            }
            else
            {
                pUVar9 = this.HLJMKALEHPK;
                pSVar6 = UtilityClass.StrFormat("x {0}", iVar1);
                pUVar9.text = pSVar6;
                pUVar4 = UserInfo.Instance;
                iVar3 = pUVar4.GetGoodsCount(GameDefine.EGAME_GOODS_TYPE.GOLD);
                pUVar9 = this.HLJMKALEHPK;
                if ((iVar3) < (this.PMKAFBJIKHL.mGoldValue))
                {
                    CVar14 = new(1.0f, 0.15f, 0.15f, 1.0f);
                }
                else
                {
                    CVar14 = Color.white;
                }
                LNENGBAHBKI_00 = CVar14;
                pUVar9.color = LNENGBAHBKI_00;
                pGVar7 = this.ACPEKCAPFBB.gameObject;
                pGVar7.SetActive(true);
                pGVar7 = this.BBOPNEEHJEG.gameObject;
                pGVar7.SetActive(false);
            }
            this_00 = TableManager.Instance;
            var auStack_180 = this_00.GetCommonRscInfoByKey(this.PMKAFBJIKHL.mResultRscTableIDStr);
            pSVar6 = auStack_180.mRsc1;
            this_02 = this.KJPIAIHKODM;
            LNENGBAHBKI = UIUtilityClass.LoadAtlas(pSVar6);
            this_02.atlas = LNENGBAHBKI;
            this.KJPIAIHKODM.spriteName = auStack_180.mRsc1_Sprite;
            pGVar7 = this.HGJMOCNIGEL.gameObject;
            pGVar7.SetActive(true);
            pGVar7 = this.DLFMDCMEJHJ;
            bVar2 = true;
        }
        pGVar7.SetActive(bVar2);
        if ((MKMHCNPMFOM) || (PMKAFBJIKHL.mButtonRepeatValue != 1 && PMKAFBJIKHL.mButtonRepeatValue < DCLKGHADMFN))
        {
            pGVar7 = this.KGHPHJOLNGL;
            UtilityClass.SetActiveSafe(pGVar7, false);
            UtilityClass.SetActiveSafe(this.CHOFEECAMFG, true);
            this.OKANNJAGFLH.UpdateSlotDatas(this.PMKAFBJIKHL.mButtonRepeatValue);
            x = this.NIJLCLJGDBC;
            bVar2 = x != null;
            if (bVar2)
            {
                this.NIJLCLJGDBC.SetActive(true);
            }
            if (MKMHCNPMFOM)
            {
                var pUStack_c0 = this.IFNHHFJFEGC;
                var auStack_180_1 = this_01[(DCLKGHADMFN) + (-(1))];
                var UStack_460 = pUStack_c0;
                var GStack_520 = auStack_180_1;
                HKIGKIHHLGB = UStack_460;
                EANLOPNHBIE = GStack_520;
            }
            else
            {
                var pUStack_c0 = this.IFNHHFJFEGC;
                var auStack_180_1 = this_01[(this.PMKAFBJIKHL.mButtonRepeatValue) + (-(1))];
                var UStack_360 = pUStack_c0;
                var GStack_420 = auStack_180_1;
                HKIGKIHHLGB = UStack_360;
                EANLOPNHBIE = GStack_420;
            }
            this.SetCharInfo(HKIGKIHHLGB, EANLOPNHBIE, false);
            if ((0) < (this.PMKAFBJIKHL.mPoint))
            {
                var GStack_5c0 = this.PMKAFBJIKHL;
                this.ShowSummonPointGauge(GStack_5c0, false);
                SoundHelper.Play("se_ui_smon_result", 0.0f);
                return;
            }
        }
        else
        {
            pGVar7 = this.KGHPHJOLNGL;
            UtilityClass.SetActiveSafe(pGVar7, true);
            UtilityClass.SetActiveSafe(this.CHOFEECAMFG, false);
            var pUStack_c0 = this.MCLPEDHHOBP;
            var auStack_180_1 = this_01[(DCLKGHADMFN) + (-(1))];
            var UStack_1c0 = pUStack_c0;
            var GStack_280 = auStack_180_1;
            this.SetCharInfo(UStack_1c0, GStack_280, false);
            if (((0) < (this.PMKAFBJIKHL.mPoint)) && ((this.PMKAFBJIKHL.mButtonRepeatValue) == (1)))
            {
                var GStack_320 = this.PMKAFBJIKHL;
                this.ShowSummonPointGauge(GStack_320, true);
                SoundHelper.Play("se_ui_smon_result", 0.0f);
                return;
            }
        }
        pGVar7 = this.FAEEHLGHCHL.gameObject;
        pGVar7.SetActive(false);
        SoundHelper.Play("se_ui_smon_result", 0.0f);
        return;
    }

    public void EndSummonTuto_Result(int DCLKGHADMFN, Action CLMJEMIFADL)
    {
        GameObject pGVar1;
        List<CharacterObj> this_00;
        CharacterObj GStack_240;
        CharInfoUI UStack_180;
        CharacterObj GStack_140;

        this_00 = this.CAGAMGOHHOE.JPHHCOEDFDC;
        pGVar1 = this.HGJMOCNIGEL.gameObject;
        pGVar1.SetActive(false);
        this.DLFMDCMEJHJ.SetActive(false);
        pGVar1 = this.KGHPHJOLNGL;
        UtilityClass.SetActiveSafe(pGVar1, true);
        UtilityClass.SetActiveSafe(this.CHOFEECAMFG, false);
        var pUStack_80 = this.MCLPEDHHOBP;
        GStack_140 = this_00[(DCLKGHADMFN) + (-(1))];
        UStack_180 = pUStack_80;
        GStack_240 = GStack_140;
        this.SetCharInfo(UStack_180, GStack_240, false);
        pGVar1 = this.FAEEHLGHCHL.gameObject;
        pGVar1.SetActive(false);
        SoundHelper.Play("se_ui_smon_result", 0.0f);
        if ((CLMJEMIFADL) != (null))
        {
            CLMJEMIFADL.Invoke();
        }
        return;
    }

    public void SetCharInfo(CharInfoUI HKIGKIHHLGB, CharacterObj EANLOPNHBIE, bool HPGGBLNDMAN)
    {
        bool bVar3;
        ECHAR_ATTACK_RANGE_TYPE OMFLOJFMKNO;
        int iVar4;
        int iVar5;
        int iVar6;
        TableManager pTVar7;
        string pSVar8;
        GameObject pOVar10;
        UPResourceManager this_00;
        IEnumerator pIVar11;
        GameObject pGVar14;
        UI_Summon_Result_Slot this_02;
        UI_Summon_Result_Slot pDVar15;
        Transform this_05;
        Transform value;
        string ppSVar17;
        int[] pIVar18;
        UI_Popup_Skill_Tooltip x;
        int uVar19;
        UILabel pUVar20;
        UISprite pUVar21;
        UIGrid pUVar22;
        UIPlayTween x_00;
        ViewPawn pVVar23;
        UISprite[] pUVar24;
        int uVar25;
        UI_CommonRolling KIKPINKHBOO;
        UI_Char_InfoSkill[] pUVar26;
        UI_Char_InfoSkill pUVar27;
        SkillInfoInCharacterTableStr GVar28;
        CharacterObj GStack_580;

        pTVar7 = TableManager.Instance;
        var auStack_400 = pTVar7.GetCharacterTable(EANLOPNHBIE.mID);
        var GStack_118 = auStack_400;
        if ((this.FNFGNLGLPEC.mUID) == (EANLOPNHBIE.mUID))
        {
        LAB_01c1aac8:
            this.FNFGNLGLPEC = EANLOPNHBIE;
            pTVar7 = TableManager.Instance;
            pSVar8 = pTVar7.GetDescription("battleready0021");
            pSVar8 = UtilityClass.StrFormat(pSVar8, EANLOPNHBIE.mLevel);
            pUVar20 = HKIGKIHHLGB.mLbName;
            pSVar8 = UtilityClass.StrFormat("{0} {1}", pSVar8, GStack_118.mCharNameStr);
            pUVar20.text = pSVar8;
            pUVar20 = HKIGKIHHLGB.mLbClass;
            pSVar8 = UIUtilityClass.GetCharStatType(GStack_118.mCharacterStatType);
            pUVar20.text = pSVar8;
            pTVar7 = TableManager.Instance;
            OMFLOJFMKNO = pTVar7.GetAttackRangeType(GStack_118.mAttackRangeTableID);
            pUVar21 = HKIGKIHHLGB.mSpRange;
            pSVar8 = UIUtilityClass.GetSpriteName_Pattern_2(OMFLOJFMKNO, GameDefine.EPARTY_TYPE.USER, false);
            pUVar21.spriteName = pSVar8;
            pSVar8 = HKIGKIHHLGB.mSpRange.spriteName;
            bVar3 = pSVar8 == String.Empty;
            pUVar21 = HKIGKIHHLGB.mSpRange;
            if (bVar3)
            {
                bVar3 = false;
            }
            else
            {
                bVar3 = true;
            }
            pUVar21.enabled = bVar3;
            if ((GStack_118.mLegendType) == (0))
            {
                pSVar8 = UIUtilityClass.GetSpriteName_Grade((GStack_118.mIsAwaken) != (false));
            }
            else
            {
                pSVar8 = UIUtilityClass.GetSpriteName_GradeLegend((GStack_118.mIsAwaken) != (false));
            }
            uVar25 = 0;
            while (true)
            {
                if ((HKIGKIHHLGB.mSpGrades.Length) <= (uVar25))
                {
                    break;
                }
                pUVar24 = HKIGKIHHLGB.mSpGrades;
                pUVar24[uVar25].spriteName = pSVar8;
                pUVar24 = HKIGKIHHLGB.mSpGrades;
                pGVar14 = pUVar24[uVar25].gameObject;
                UtilityClass.SetActiveSafe(pGVar14, (uVar25) < (GStack_118.mGrade));
                uVar25 = (uVar25) + (1);
            }
            pUVar22 = HKIGKIHHLGB.mGrid;
            pUVar22.Reposition();
            pUVar20 = HKIGKIHHLGB.mLbDesc;
            bVar3 = pUVar20 != null;
            if (bVar3)
            {
                HKIGKIHHLGB.mLbDesc.text = GStack_118.mCharInfoStr;
            }
            x_00 = HKIGKIHHLGB.mPt;
            bVar3 = x_00 != null;
            if (bVar3)
            {
                pIVar11 = this.CoroutinePlayPTTween(HKIGKIHHLGB.mGrid, HKIGKIHHLGB.mPt);
                this.StartCoroutine(pIVar11);
            }
            uVar25 = 0;
            while (true)
            {
                if ((this.IDBNGPNOMIO.Length) <= (uVar25))
                {
                    break;
                }
                pUVar26 = this.IDBNGPNOMIO;
                pGVar14 = pUVar26[uVar25].gameObject;
                UtilityClass.SetActiveSafe(pGVar14, false);
                uVar25 = (uVar25) + (1);
            }
            iVar5 = 0;
            while (true)
            {
                iVar4 = GStack_118.mSkillInfoList.Count;
                if ((iVar4) <= (iVar5))
                {
                    break;
                }
                GVar28 = GStack_118.mSkillInfoList[iVar5];
                if (GVar28.mNaturalTypeEnum == ESKILL_NATURAL_TYPE.LEADER_SKILL)
                {
                    pTVar7 = TableManager.Instance;
                    iVar4 = Inlined.FUN_01a257f8(GStack_118);
                    var auStack_400_1 = pTVar7.GetSkillTable(iVar4);
                    var auStack_180 = auStack_400_1;
                    pUVar26 = this.IDBNGPNOMIO;
                    pUVar27 = pUVar26[0];
                    var uStack_4c0 = auStack_180;
                    iVar4 = EANLOPNHBIE.mSkill_leader_level;
                    var GStack_280 = uStack_4c0;
                    pUVar27.SetData(GStack_280, iVar4, this.ShowSkillInfo, true, new(), false);
                    pUVar26 = this.IDBNGPNOMIO;
                    pGVar14 = pUVar26[0].gameObject;
                    UtilityClass.SetActiveSafe(pGVar14, true);
                }
                iVar5 = (iVar5) + (1);
            }
            iVar5 = Inlined.FUN_01a258dc(GStack_118);
            if ((0) < (iVar5))
            {
                uVar19 = 0;
                uVar25 = 1;
                do
                {
                    pIVar18 = EANLOPNHBIE.mSkillLevels;
                    iVar4 = pIVar18[uVar19];
                    pTVar7 = TableManager.Instance;
                    iVar5 = Inlined.FUN_01a259a0(GStack_118, uVar19, out var _);
                    var auStack_400_1 = pTVar7.GetSkillTable(iVar5);
                    bVar3 = auStack_400_1.mIsHideSkill;
                    if ((bVar3) == (false))
                    {
                        pUVar26 = this.IDBNGPNOMIO;
                        pUVar27 = pUVar26[uVar25];
                        pUVar27.SetData(auStack_400_1, iVar4, this.ShowSkillInfo, true, new(), false);
                        pUVar26 = this.IDBNGPNOMIO;
                        pGVar14 = pUVar26[uVar25].gameObject;
                        UtilityClass.SetActiveSafe(pGVar14, true);
                        uVar25 = (uVar25) + (1);
                    }
                    iVar6 = Inlined.FUN_01a258dc(GStack_118);
                    iVar5 = (uVar19) + (2);
                    uVar19 = (uVar19) + (1);
                } while ((iVar5) <= (iVar6));
            }
            if ((((GStack_118.mMaterial_type) == (0)) && ((3) < (GStack_118.mGrade))) && ((GStack_118.mLegendType) == (0)))
            {
                iVar6 = 0;
                iVar5 = 0;
                while (true)
                {
                    iVar4 = this.PMHIPKLOGCE.Count;
                    if ((iVar4) <= (iVar6))
                    {
                        break;
                    }
                    pTVar7 = TableManager.Instance;
                    iVar4 = GStack_118.mKeyCharList[iVar6];
                    auStack_400 = pTVar7.GetCharacterTable(iVar4);
                    if ((auStack_400.mID) == (0))
                    {
                        pSVar8 = string.Concat("4ì?±ì?´ì?? ì??í?¸ì??ê°? ì¶?ì²? ì??í?¸ì??ê°? ì??ì?? Not Exist Character (ID:", GStack_118.mKeyCharList[iVar6], ") in CharacterTable");
                        LogClass.DebugLogWarning(pSVar8, null);
                        pDVar15 = this.PMHIPKLOGCE[iVar6];
                        pGVar14 = pDVar15.gameObject;
                        pGVar14.SetActive(false);
                    }
                    else
                    {
                        iVar4 = GStack_118.mKeyCharList[iVar6];
                        var auStack_400_2 = UtilityClass.ChangeToInitCharObj(iVar4, 1);
                        this_02 = this.PMHIPKLOGCE[iVar5];
                        var uStack_4c0 = auStack_400_2;
                        GStack_580 = uStack_4c0;
                        // auStack_400_2
                        this_02.SetData(GStack_580, (OEPPFCIILBA) =>
                        {
                            CharacterObj GStack_1a0;

                            var auStack_e0 = auStack_400_2;
                            GStack_1a0 = auStack_e0;
                            this.ShowKeyCharInfoPopup(GStack_1a0);
                            return;
                        });
                        pDVar15 = this.PMHIPKLOGCE[iVar5];
                        pGVar14 = pDVar15.gameObject;
                        pGVar14.SetActive(true);
                        iVar5 = (iVar5) + (1);
                    }
                    iVar6 = (iVar6) + (1);
                }
                this.APOOILPOFIC.SetActive((iVar5) != (0));
            }
            else
            {
                this.APOOILPOFIC.SetActive(false);
            }
            pUVar22 = this.IIOLLOEBJGH;
            pUVar22.Reposition();
            x = this.MBBMIOKPGNM;
            bVar3 = x != null;
            if (bVar3)
            {
                pGVar14 = this.MBBMIOKPGNM.gameObject;
                UtilityClass.SetActiveSafe(pGVar14, false);
            }
            if ((GStack_118.mGrade) == (5))
            {
                Achievement.Clear(0xe);
            }
        }
        else
        {
            pVVar23 = this.NIJLCLJGDBC;
            bVar3 = pVVar23 != null;
            if (bVar3)
            {
                pOVar10 = this.NIJLCLJGDBC.gameObject;
                DestroyImmediate(pOVar10);
                this.StopAllCoroutines();
                this.NIJLCLJGDBC = null;
            }
            pTVar7 = TableManager.Instance;
            iVar4 = Inlined.FUN_01a25718(GStack_118);
            var auStack_400_3 = pTVar7.GetCharResourceTable(iVar4);
            bVar3 = string.IsNullOrEmpty(auStack_400_3.mPrefabNameStr);
            if (bVar3)
            {
                ppSVar17 = "UI_Summon_Result->SetCharInfo LoadResource mPrefabNameStr Null";
                LogClass.DebugLog(ppSVar17, LogClass.EDEBUG_CATEGORY.DEBUG_NONE, 0, null);
            }
            else
            {
                this_00 = UPResourceManager.Instance;
                pOVar10 = this_00.LoadResource<GameObject>(auStack_400_3.mPrefabNameStr, null, -(1), null, UPSoundManager.Type.None);
                bVar3 = pOVar10 == null;
                if (!(bVar3))
                {
                    pVVar23 = pOVar10.AddComponent<ViewPawn>();
                    this.NIJLCLJGDBC = pVVar23;
                    pVVar23.SetCharacterTable(GStack_118.mID, false);
                    pGVar14 = this.NIJLCLJGDBC.gameObject;
                    var this_04_1 = pGVar14.GetComponentInChildren<Animator>();
                    this_04_1.cullingMode = AnimatorCullingMode.AlwaysAnimate;
                    this_05 = this.NIJLCLJGDBC.transform;
                    value = this.HJNNPIKBPHB.transform;
                    this_05.parent = value;
                    this.NIJLCLJGDBC.SetCharacterTable(GStack_118.mID, false);
                    pVVar23 = this.NIJLCLJGDBC;
                    KIKPINKHBOO = this.HJNNPIKBPHB;
                    pIVar11 = UIUtilityClass.SetCharPosition(pVVar23, KIKPINKHBOO, false, true);
                    this.StartCoroutine(pIVar11);
                    if (HPGGBLNDMAN)
                    {
                        this.NIJLCLJGDBC.StartAnimation_Stand();
                    }
                    else
                    {
                        pVVar23 = this.NIJLCLJGDBC;
                        this.GEPIKEPPINL = true;
                        this.ANLDLLJHJIF = pVVar23;
                        pVVar23.StartAnimation_Idle();
                    }
                    this.FNFGNLGLPEC = EANLOPNHBIE;
                    pTVar7 = TableManager.Instance;
                    pSVar8 = pTVar7.GetDescription("battleready0021");
                    pSVar8 = UtilityClass.StrFormat(pSVar8, EANLOPNHBIE.mLevel);
                    pUVar20 = HKIGKIHHLGB.mLbName;
                    pSVar8 = UtilityClass.StrFormat("{0} {1}", pSVar8, GStack_118.mCharNameStr);
                    pUVar20.text = pSVar8;
                    pUVar20 = HKIGKIHHLGB.mLbClass;
                    pSVar8 = UIUtilityClass.GetCharStatType(GStack_118.mCharacterStatType);
                    pUVar20.text = pSVar8;
                    pTVar7 = TableManager.Instance;
                    OMFLOJFMKNO = pTVar7.GetAttackRangeType(GStack_118.mAttackRangeTableID);
                    pUVar21 = HKIGKIHHLGB.mSpRange;
                    pSVar8 = UIUtilityClass.GetSpriteName_Pattern_2(OMFLOJFMKNO, GameDefine.EPARTY_TYPE.USER, false);
                    pUVar21.spriteName = pSVar8;
                    pSVar8 = HKIGKIHHLGB.mSpRange.spriteName;
                    bVar3 = pSVar8 == String.Empty;
                    pUVar21 = HKIGKIHHLGB.mSpRange;
                    if (bVar3)
                    {
                        bVar3 = false;
                    }
                    else
                    {
                        bVar3 = true;
                    }
                    pUVar21.enabled = bVar3;
                    if ((GStack_118.mLegendType) == (0))
                    {
                        pSVar8 = UIUtilityClass.GetSpriteName_Grade((GStack_118.mIsAwaken) != (false));
                    }
                    else
                    {
                        pSVar8 = UIUtilityClass.GetSpriteName_GradeLegend((GStack_118.mIsAwaken) != (false));
                    }
                    uVar25 = 0;
                    while (true)
                    {
                        if ((HKIGKIHHLGB.mSpGrades.Length) <= (uVar25))
                        {
                            break;
                        }
                        pUVar24 = HKIGKIHHLGB.mSpGrades;
                        pUVar24[uVar25].spriteName = pSVar8;
                        pUVar24 = HKIGKIHHLGB.mSpGrades;
                        pGVar14 = pUVar24[uVar25].gameObject;
                        UtilityClass.SetActiveSafe(pGVar14, (uVar25) < (GStack_118.mGrade));
                        uVar25 = (uVar25) + (1);
                    }
                    pUVar22 = HKIGKIHHLGB.mGrid;
                    pUVar22.Reposition();
                    pUVar20 = HKIGKIHHLGB.mLbDesc;
                    bVar3 = pUVar20 != null;
                    if (bVar3)
                    {
                        HKIGKIHHLGB.mLbDesc.text = GStack_118.mCharInfoStr;
                    }
                    x_00 = HKIGKIHHLGB.mPt;
                    bVar3 = x_00 != null;
                    if (bVar3)
                    {
                        pIVar11 = this.CoroutinePlayPTTween(HKIGKIHHLGB.mGrid, HKIGKIHHLGB.mPt);
                        this.StartCoroutine(pIVar11);
                    }
                    uVar25 = 0;
                    while (true)
                    {
                        if ((this.IDBNGPNOMIO.Length) <= (uVar25))
                        {
                            break;
                        }
                        pUVar26 = this.IDBNGPNOMIO;
                        pGVar14 = pUVar26[uVar25].gameObject;
                        UtilityClass.SetActiveSafe(pGVar14, false);
                        uVar25 = (uVar25) + (1);
                    }
                    iVar5 = 0;
                    while (true)
                    {
                        iVar4 = GStack_118.mSkillInfoList.Count;
                        if ((iVar4) <= (iVar5))
                        {
                            break;
                        }
                        GVar28 = GStack_118.mSkillInfoList[iVar5];
                        if (GVar28.mNaturalTypeEnum == ESKILL_NATURAL_TYPE.LEADER_SKILL)
                        {
                            pTVar7 = TableManager.Instance;
                            iVar4 = Inlined.FUN_01a257f8(GStack_118);
                            var auStack_400_1 = pTVar7.GetSkillTable(iVar4);
                            var auStack_180 = auStack_400_1;
                            pUVar26 = this.IDBNGPNOMIO;
                            pUVar27 = pUVar26[0];
                            var uStack_4c0 = auStack_180;
                            iVar4 = EANLOPNHBIE.mSkill_leader_level;
                            var GStack_280 = uStack_4c0;
                            pUVar27.SetData(GStack_280, iVar4, this.ShowSkillInfo, true, new(), false);
                            pUVar26 = this.IDBNGPNOMIO;
                            pGVar14 = pUVar26[0].gameObject;
                            UtilityClass.SetActiveSafe(pGVar14, true);
                        }
                        iVar5 = (iVar5) + (1);
                    }
                    iVar5 = Inlined.FUN_01a258dc(GStack_118);
                    if ((0) < (iVar5))
                    {
                        uVar19 = 0;
                        uVar25 = 1;
                        do
                        {
                            pIVar18 = EANLOPNHBIE.mSkillLevels;
                            iVar4 = pIVar18[uVar19];
                            pTVar7 = TableManager.Instance;
                            iVar5 = Inlined.FUN_01a259a0(GStack_118, uVar19, out var _);
                            var auStack_400_1 = pTVar7.GetSkillTable(iVar5);
                            bVar3 = auStack_400_1.mIsHideSkill;
                            if ((bVar3) == (false))
                            {
                                pUVar26 = this.IDBNGPNOMIO;
                                pUVar27 = pUVar26[uVar25];
                                pUVar27.SetData(auStack_400_1, iVar4, this.ShowSkillInfo, true, new(), false);
                                pUVar26 = this.IDBNGPNOMIO;
                                pGVar14 = pUVar26[uVar25].gameObject;
                                UtilityClass.SetActiveSafe(pGVar14, true);
                                uVar25 = (uVar25) + (1);
                            }
                            iVar6 = Inlined.FUN_01a258dc(GStack_118);
                            iVar5 = (uVar19) + (2);
                            uVar19 = (uVar19) + (1);
                        } while ((iVar5) <= (iVar6));
                    }
                    if ((((GStack_118.mMaterial_type) == (0)) && ((3) < (GStack_118.mGrade))) && ((GStack_118.mLegendType) == (0)))
                    {
                        iVar6 = 0;
                        iVar5 = 0;
                        while (true)
                        {
                            iVar4 = this.PMHIPKLOGCE.Count;
                            if ((iVar4) <= (iVar6))
                            {
                                break;
                            }
                            pTVar7 = TableManager.Instance;
                            iVar4 = GStack_118.mKeyCharList[iVar6];
                            auStack_400 = pTVar7.GetCharacterTable(iVar4);
                            if ((auStack_400.mID) == (0))
                            {
                                pSVar8 = string.Concat("4ì?±ì?´ì?? ì??í?¸ì??ê°? ì¶?ì²? ì??í?¸ì??ê°? ì??ì?? Not Exist Character (ID:", GStack_118.mKeyCharList[iVar6], ") in CharacterTable");
                                LogClass.DebugLogWarning(pSVar8, null);
                                pDVar15 = this.PMHIPKLOGCE[iVar6];
                                pGVar14 = pDVar15.gameObject;
                                pGVar14.SetActive(false);
                            }
                            else
                            {
                                iVar4 = GStack_118.mKeyCharList[iVar6];
                                var auStack_400_2 = UtilityClass.ChangeToInitCharObj(iVar4, 1);
                                this_02 = this.PMHIPKLOGCE[iVar5];
                                var uStack_4c0 = auStack_400_2;
                                GStack_580 = uStack_4c0;
                                // auStack_400_2
                                this_02.SetData(GStack_580, (OEPPFCIILBA) =>
                                {
                                    CharacterObj GStack_1a0;

                                    var auStack_e0 = auStack_400_2;
                                    GStack_1a0 = auStack_e0;
                                    this.ShowKeyCharInfoPopup(GStack_1a0);
                                    return;
                                });
                                pDVar15 = this.PMHIPKLOGCE[iVar5];
                                pGVar14 = pDVar15.gameObject;
                                pGVar14.SetActive(true);
                                iVar5 = (iVar5) + (1);
                            }
                            iVar6 = (iVar6) + (1);
                        }
                        this.APOOILPOFIC.SetActive((iVar5) != (0));
                    }
                    else
                    {
                        this.APOOILPOFIC.SetActive(false);
                    }
                    pUVar22 = this.IIOLLOEBJGH;
                    pUVar22.Reposition();
                    x = this.MBBMIOKPGNM;
                    bVar3 = x != null;
                    if (bVar3)
                    {
                        pGVar14 = this.MBBMIOKPGNM.gameObject;
                        UtilityClass.SetActiveSafe(pGVar14, false);
                    }
                    if ((GStack_118.mGrade) == (5))
                    {
                        Achievement.Clear(0xe);
                    }
                }
                else
                {
                    ppSVar17 = "UI_Summon_Result->SetCharInfo LoadResource Null";
                    LogClass.DebugLog(ppSVar17, LogClass.EDEBUG_CATEGORY.DEBUG_NONE, 0, null);
                }
            }
        }
        return;
    }

    public IEnumerator CoroutinePlayPTTween(UIGrid grid, UIPlayTween pt)
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        bool bVar1;
        GameObject pGVar2;
        WaitForSeconds pWVar3;
        UIPlayTween pUVar4;
        UIGrid pUVar5;
        UI_Summon_Result pUVar6;

        while (true)
        {
            if ((DKPPOLODFOJ) == (1))
            {
                DKPPOLODFOJ = -(1);
                pUVar4 = pt;
                bVar1 = pUVar4 != null;
                if (bVar1)
                {
                    pGVar2 = pt.gameObject;
                    UtilityClass.SetActiveSafe(pGVar2, true);
                    pt.resetOnPlay = true;
                    pt.Play(true);
                }
                pUVar5 = grid;
                bVar1 = pUVar5 != null;
                if (bVar1)
                {
                    pUVar5 = grid;
                    pUVar5.Reposition();
                }
            }
            else if (DKPPOLODFOJ == 0)
            {
                DKPPOLODFOJ = -(1);
                pUVar4 = pt;
                pUVar6 = this;
                bVar1 = pUVar4 != null;
                if (bVar1)
                {
                    pGVar2 = pt.gameObject;
                    UtilityClass.SetActiveSafe(pGVar2, false);
                }
                if ((pUVar6) != (null))
                {
                    pWVar3 = pUVar6.ABCMJKIIJCN;
                    DKPPOLODFOJ = 1;
                    HNDLHAEMIJF = pWVar3;
                    yield return HNDLHAEMIJF; continue;
                }
            }
            yield break;
        }
    }

    public void PreLoadCreateViewPawn()
    {
        string HCHAAJELBLG;
        bool bVar1;
        int iVar2;
        TableManager pTVar3;
        UPResourceManager this_00;
        GameObject pOVar4;
        ViewPawn this_01;
        string ppSVar5;
        int index;
        List<CharacterObj> this_02;
        CharRscTableStr GStack_318;
        CharacterTableStr GStack_290;
        CharacterObj GStack_1d8;
        CharacterTableStr GStack_118;

        GStack_118 = new();
        this_02 = this.CAGAMGOHHOE.JPHHCOEDFDC;
        index = 0;
        while (true)
        {
            iVar2 = this_02.Count;
            if ((iVar2) <= (index))
            {
                return;
            }
            pTVar3 = TableManager.Instance;
            GStack_1d8 = this_02[index];
            GStack_290 = pTVar3.GetCharacterTable(GStack_1d8.mID);
            GStack_118 = GStack_290;
            pTVar3 = TableManager.Instance;
            iVar2 = Inlined.FUN_01a25718(GStack_118);
            GStack_318 = pTVar3.GetCharResourceTable(iVar2);
            HCHAAJELBLG = GStack_318.mPrefabNameStr;
            bVar1 = string.IsNullOrEmpty(GStack_318.mPrefabNameStr);
            if (bVar1)
            {
                break;
            }
            this_00 = UPResourceManager.Instance;
            pOVar4 = this_00.LoadResource<GameObject>(HCHAAJELBLG, null, -(1), null, UPSoundManager.Type.None);
            bVar1 = pOVar4 == null;
            if (bVar1)
            {
                ppSVar5 = "UI_Summon_Result->SetCharInfo LoadResource Null";
                LogClass.DebugLog(ppSVar5, LogClass.EDEBUG_CATEGORY.DEBUG_NONE, 0, null);
                return;
            }
            this_01 = pOVar4.AddComponent<ViewPawn>();
            pOVar4 = this_01.gameObject;
            DestroyImmediate(pOVar4);
            index = (index) + (1);
        }
        ppSVar5 = "UI_Summon_Result->SetCharInfo LoadResource mPrefabNameStr Null";
        LogClass.DebugLog(ppSVar5, LogClass.EDEBUG_CATEGORY.DEBUG_NONE, 0, null);
        return;
    }

    public void ShowSkillInfo()
    {
        bool bVar1;
        GameObject this_00;
        IEnumerator routine;

        this_00 = this.gameObject;
        bVar1 = this_00.activeSelf;
        if (bVar1)
        {
            routine = this.StartShowSKillInfo();
            this.StartCoroutine(routine);
            return;
        }
        return;
    }

    public void ShowSummonPointGauge(SummonInfoStr KDKDABOMHEC, bool GIHMCCPBFAG)
    {
        int iVar1;
        int GJFGDJHLAGM;
        int GJFGDJHLAGM_00;
        GameObject pGVar2;
        Transform pTVar3;
        TableManager this_00;
        UserInfo pPVar4;
        string pSVar5;
        bool value;
        TweenScale pTVar8;
        TweenPosition pTVar9;
        TweenAlpha pTVar10;
        Transform value_00;
        UIProgressBar this_01;
        UILabel pUVar11;
        int iVar12;
        float fVar13;
        Vector3 value_01;
        GameTableDataStr GVar14;
        int iStack_5c;
        int iStack_58;
        int iStack_54;

        pGVar2 = this.FAEEHLGHCHL.gameObject;
        pGVar2.SetActive(true);
        pTVar3 = this.FAEEHLGHCHL.transform;
        if (GIHMCCPBFAG)
        {
            value_00 = this.KIEEICGHPMF;
        }
        else
        {
            value_00 = this.CHEEDPNNFIK;
        }
        pTVar3.parent = value_00;
        pTVar3 = this.FAEEHLGHCHL.transform;
        value_01 = Vector3.zero;
        pTVar3.localPosition = value_01;
        this_00 = TableManager.Instance;
        GVar14 = this_00.GetGameInfo(0xc3564, 0);
        fVar13 = GVar14.mValue01;
        pPVar4 = UserInfo.Instance;
        iVar12 = pPVar4.mSummonPoint;
        this_01 = this.FAEEHLGHCHL;
        if ((fVar13) <= (iVar12))
        {
            this_01.value = 1.0f;
            pUVar11 = this.AEPCGLJFFNM;
            pPVar4 = UserInfo.Instance;
            GJFGDJHLAGM_00 = pPVar4.mSummonPoint;
            pSVar5 = UtilityClass.ChangeNumber(GJFGDJHLAGM_00);
            iStack_54 = (int)fVar13;
            pSVar5 = UtilityClass.StrFormat("{0}/{1}", pSVar5, iStack_54);
            pUVar11.text = pSVar5;
            pGVar2 = this.JAPNOIAKFPK;
            value = true;
        }
        else
        {
            pPVar4 = UserInfo.Instance;
            iVar1 = pPVar4.mSummonPoint;
            this_01.value = (iVar1) / (fVar13);
            pUVar11 = this.AEPCGLJFFNM;
            pPVar4 = UserInfo.Instance;
            GJFGDJHLAGM = pPVar4.mSummonPoint;
            pSVar5 = UtilityClass.ChangeNumber(GJFGDJHLAGM);
            iStack_58 = (int)fVar13;
            pSVar5 = UtilityClass.StrFormat("[FF2626]{0}/{1}[-]", pSVar5, iStack_58);
            pUVar11.text = pSVar5;
            pGVar2 = this.JAPNOIAKFPK;
            value = false;
        }
        pGVar2.SetActive(value);
        this.StartCoroutine("GaugePosition");
        pUVar11 = this.DLJPABNLDDM;
        iStack_5c = KDKDABOMHEC.mPoint;
        pSVar5 = UtilityClass.StrFormat("+{0}", iStack_5c);
        pUVar11.text = pSVar5;
        this.MCDIFOIDLFH.ResetToBeginning();
        pTVar9 = this.MCDIFOIDLFH;
        pTVar9.Play(true);
        this.LLABGHCAHLL.ResetToBeginning();
        pTVar10 = this.LLABGHCAHLL;
        pTVar10.Play(true);
        this.NGMBECMDHAB.ResetToBeginning();
        pTVar8 = this.NGMBECMDHAB;
        pTVar8.Play(true);
        return;
    }

    public void ShowKeyCharInfoPopup(CharacterObj EANLOPNHBIE)
    {
        int EEMBMICGNJJ;
        int OMAHPJCPLCM;
        UIManager this_00;
        UI_Popup_PlayerInfo this_01;
        CharacterObj GStack_1c0;

        this_00 = UIManager.Instance;
        this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Popup_PlayerInfo) as UI_Popup_PlayerInfo;
        EEMBMICGNJJ = EANLOPNHBIE.mID;
        OMAHPJCPLCM = EANLOPNHBIE.mLevel;
        var auStack_100 = EANLOPNHBIE;
        GStack_1c0 = auStack_100;
        this_01.Init(EEMBMICGNJJ, OMAHPJCPLCM, false, GStack_1c0);
        return;
    }

    public IEnumerator StartShowSKillInfo()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        byte bVar1;
        short sVar2;
        bool bVar3;
        int ABHFMFJJJKM;
        UIManager this_00;
        UI_Popup_Skill_Tooltip pUVar4;
        TableManager this_01;
        UI_Char_InfoSkill this_03;
        Transform pTVar6;
        Transform pTVar7;
        UI_Char_InfoSkill y;
        UI_Summon_Result pUVar9;
        Vector3 value;
        Vector3 VVar10;
        SkillTableStr GStack_2c0;
        CharacterTableStr GStack_258;
        SkillTableStr GStack_1a0;
        CharacterTableStr GStack_138;

        UI_Char_InfoSkill PBOMDDGEJFK = null;
        CharacterTableStr BJEBGCJOICA = new();

        while (true)
        {
            pUVar9 = this;
            if ((DKPPOLODFOJ) == (1))
            {
                DKPPOLODFOJ = -(1);
            }
            else
            {
                if ((DKPPOLODFOJ) != (0))
                {
                    yield break;
                }
                DKPPOLODFOJ = -(1);
                this_00 = UIManager.Instance;
                pUVar4 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Skill_Tooltip) as UI_Popup_Skill_Tooltip;
                pUVar9.MBBMIOKPGNM = pUVar4;
                pUVar4.Init();
                PBOMDDGEJFK = null;
                this_01 = TableManager.Instance;
                GStack_138 = this_01.GetCharacterTable(pUVar9.FNFGNLGLPEC.mID);
                BJEBGCJOICA = GStack_138;
                //Vector3.zero;
            }
            var this_02 = Inlined.FUN_0161ee04(UICamera.lastHit);
            this_03 = this_02.GetComponent<UI_Char_InfoSkill>();
            bVar3 = this_03 != null;
            if (bVar3)
            {
                y = PBOMDDGEJFK;
                bVar3 = this_03 != y;
                if (bVar3)
                {
                    pUVar4 = pUVar9.MBBMIOKPGNM;
                    GStack_138 = BJEBGCJOICA;
                    sVar2 = BJEBGCJOICA.mAttackRangeTableID;
                    GStack_1a0 = this_03.mTableSkill;
                    ABHFMFJJJKM = this_03.mSkillLevel;
                    GStack_258 = GStack_138;
                    GStack_2c0 = GStack_1a0;
                    pUVar4.SetData_1(GStack_258, sVar2, GStack_2c0, ABHFMFJJJKM);
                    pTVar6 = this_03.transform;
                    value = pTVar6.localScale;
                    pTVar6 = this_03.transform;
                    VVar10 = Vector3.one;
                    pTVar6.localScale = VVar10;
                    pTVar6 = pUVar9.MBBMIOKPGNM.transform;
                    pTVar7 = this_03.transform;
                    pTVar7 = pTVar7.Find("Tooltip_Position");
                    VVar10 = pTVar7.position;
                    pTVar6.position = VVar10;
                    pTVar6 = pUVar9.MBBMIOKPGNM.transform;
                    pTVar7 = this_03.transform;
                    pTVar7 = pTVar7.Find("Tooltip_Position");
                    VVar10 = pTVar7.localScale;
                    pTVar6.localScale = VVar10;
                    pTVar6 = this_03.transform;
                    pTVar6.localScale = value;
                    PBOMDDGEJFK = this_03;
                }
            }
            bVar3 = this_03 == null;
            if (!(bVar3))
            {
                bVar3 = UtilityClass.GetMouseButtonUp();
                if (!(bVar3))
                {
                    HNDLHAEMIJF = null;
                    DKPPOLODFOJ = 1;
                    yield return HNDLHAEMIJF; continue;
                }
            }
            if ((pUVar9.MBBMIOKPGNM) != (null))
            {
                pUVar9.MBBMIOKPGNM.FadeOut();
                yield break;
            }
        }
    }

    public IEnumerator GaugePosition()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        WaitForSeconds this_00;
        UIProgressBar pUVar1;
        UI_Summon_Result pUVar2;
        float fVar3;

        while (true)
        {
            if ((DKPPOLODFOJ) == (1))
            {
                pUVar2 = this;
                DKPPOLODFOJ = -(1);
                pUVar1 = pUVar2.FAEEHLGHCHL;
                fVar3 = pUVar1.value;
                pUVar1.value = (fVar3) + (-(1e-07f));
                pUVar1 = pUVar2.FAEEHLGHCHL;
                fVar3 = pUVar1.value;
                pUVar1.value = fVar3;
            }
            else if (DKPPOLODFOJ == 0)
            {
                DKPPOLODFOJ = -(1);
                this_00 = new(0.01f);
                HNDLHAEMIJF = this_00;
                DKPPOLODFOJ = 1;
                yield return HNDLHAEMIJF; continue;
            }
            yield break;
        }
    }
}