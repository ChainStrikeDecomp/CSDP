using Goto;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;
using static EventDelegate;
using static GameDefine;
using static UI_TopInfo;
using static UPResourceManager;

public class UI_Cronous : BaseMainUI
{
    private readonly int CMBNCEGJFPD;
    private readonly Color[] BMJLIPIMOIG;
    private readonly Color PCCEDPMFEBA;
    private readonly Color ABGPDONHNFN;
    private readonly float[] LFJKANODBAP;
    private readonly float LCLFMHOMLFK;
    private readonly float NODOKDABLPB;
    private Transform JJMOAMBLDHO;
    private UIToggle[] HPLLEAHIAJK;
    private UILabel HMGMLAPEKHK;
    private UILabel EELKLOKEAOI;
    private UILabel DJKAFAGBDAE;
    private UIProgressBar FCEPKBDPGMM;
    private UILabel DGMOBEOLHIJ;
    private UIButton DNBAIBBHJAP;
    private UIButton LOPIEPLLKEK;
    private UIButton GONDNBIELLL;
    private Transform KBDKFJDIPLP;
    private Transform GNCNEHKLGIK;
    private UILabel HMNMJIBBJLN;
    private UIButton BKJPHJINGAN;
    private UI_UPScrollViewReuse GKOPGHOILOC;
    private UI_UPGridReuse OKANNJAGFLH;
    private bool AOLAGCODDJP;
    private List<GameDefine.StageStr> GLDIOJMJLAC;
    private List<GameDefine.StageStr> GHPAKFIDLFK;
    private Material ECBCHJCFJKF;
    private Transform[] MADKEMONNAN;
    private UISprite[] AJCNGFJKLAL;
    private Vector3[] JEGCFPIGOGP;
    private float KNKMJJFJMFO;
    private bool AGCGLHHNGCP;
    private bool HNKKLLAIMLE;
    private bool ENOHKIKLFBK;
    private bool CEAAPCEGMHB;
    private int EKOENGHJCOH;
    private readonly int CNLKLIFPHHP;
    private Dictionary<EANI_STATE, int> IOPNOHMAOJC;
    private Animator MGCOBAINGHL;
    private EANI_STATE GNFLDCBCGIJ;
    private bool KAALEOEEOAJ;
    private bool BNCIHCBPNJP;
    private bool LMEJHEKKEMH;
    private GameObject NELPNOHAGDB;
    private WaitForSeconds OGDDBFNNNHG;

    public GameDefine.CRONUS_GRADE CurrentGrade
    {
        get
        {
            if (HPLLEAHIAJK != null)
            {
                if (HPLLEAHIAJK[1] != null)
                {
                    if (HPLLEAHIAJK[1].value) return GameDefine.CRONUS_GRADE.HARD;
                }
            }
            return GameDefine.CRONUS_GRADE.NORMAL;
        }
    }

    public enum EANI_STATE
    {
        NORMAL = 0,
        HARD = 1,
        NORMALTOHARD = 2,
        HARDTONORMAL = 3
    }

    public override void Awake()
    {
        bool bVar2;
        int iVar3;
        Transform pTVar4;
        UPResourceManager this_00;
        UILabel pUVar5;
        UIButton pUVar6;
        TableManager pTVar8;
        string pSVar9;
        UIToggle pUVar10;
        UIButton pUVar13;
        UI_UPScrollViewReuse pUVar14;
        Material pMVar15;
        Transform[] pTVar16;
        UISprite[] pUVar17;
        UISprite pUVar18;
        Dictionary<EANI_STATE, int> pDVar19;
        Vector3[] pVVar20;
        UIManager pUVar21;
        UI_TopInfo this_02;
        eGOODS[] MKIHBKGJBNC;
        GameObject pGVar22;
        UI_ChatBar this_03;
        SubscribeWhisperBadge this_04;
        List<EventDelegate> pLVar25;
        int uVar26;
        UIToggle[] pUVar27;
        Vector3 VVar28;

        pTVar4 = this.transform;
        this.JJMOAMBLDHO = pTVar4;
        base.Awake();
        this_00 = UPResourceManager.Instance;
        this_00.PreLoadBattlePawnResource_SaveData();
        pTVar4 = this.JJMOAMBLDHO.Find("Group_Top/Label_Title");
        pUVar5 = pTVar4.GetComponent<UILabel>();
        this.HMGMLAPEKHK = pUVar5;
        pTVar4 = this.JJMOAMBLDHO.Find("Group_Top/Btn_Back");
        pUVar6 = pTVar4.GetComponent<UIButton>();
        pLVar25 = pUVar6.onClick;
        EventDelegate.Add(pLVar25, this.ClickBack);
        pTVar4 = this.JJMOAMBLDHO.Find("Season_Panel/Group_Info/Label_Finish");
        pUVar5 = pTVar4.GetComponent<UILabel>();
        pTVar8 = TableManager.Instance;
        pSVar9 = pTVar8.GetDescription("arena_0021");
        pUVar5.text = pSVar9;
        pTVar4 = pTVar4.Find("Text");
        pUVar5 = pTVar4.GetComponent<UILabel>();
        pUVar27 = this.HPLLEAHIAJK;
        this.EELKLOKEAOI = pUVar5;
        pTVar4 = this.JJMOAMBLDHO.Find("Season_Panel/Group_Season/Btn_Tab1");
        pUVar10 = pTVar4.GetComponent<UIToggle>();
        pUVar27[0] = pUVar10;
        pUVar27 = this.HPLLEAHIAJK;
        pTVar4 = this.JJMOAMBLDHO.Find("Season_Panel/Group_Season/Btn_Tab2");
        pUVar10 = pTVar4.GetComponent<UIToggle>();
        pUVar27[1] = pUVar10;
        pTVar4 = this.JJMOAMBLDHO.Find("Season_Panel/Group_Info/Label_Last");
        pUVar5 = pTVar4.GetComponent<UILabel>();
        pTVar8 = TableManager.Instance;
        pSVar9 = pTVar8.GetDescription("arena_0020");
        pUVar5.text = pSVar9;
        pTVar4 = pTVar4.Find("Text");
        pUVar5 = pTVar4.GetComponent<UILabel>();
        this.DJKAFAGBDAE = pUVar5;
        pTVar4 = this.JJMOAMBLDHO.Find("Season_Panel/Group_Info/Progress Bar/Foreground");
        var pUVar6_00 = pTVar4.GetComponent<UIProgressBar>();
        this.FCEPKBDPGMM = pUVar6_00;
        pTVar4 = this.JJMOAMBLDHO.Find("Season_Panel/Group_Info/Progress Bar/Label_Time");
        pUVar5 = pTVar4.GetComponent<UILabel>();
        this.DGMOBEOLHIJ = pUVar5;
        pTVar4 = this.JJMOAMBLDHO.Find("Season_Panel/Group_Season/Group_Btn/Btn_Tactics");
        pUVar13 = pTVar4.GetComponent<UIButton>();
        this.DNBAIBBHJAP = pUVar13;
        pUVar5 = pUVar13.GetComponentInChildren<UILabel>();
        pTVar8 = TableManager.Instance;
        pSVar9 = pTVar8.GetDescription("cronous_tower_txt_05");
        pUVar5.text = pSVar9;
        pTVar4 = this.JJMOAMBLDHO.Find("Season_Panel/Group_Season/Group_Btn/Btn_Reward");
        pUVar13 = pTVar4.GetComponent<UIButton>();
        this.LOPIEPLLKEK = pUVar13;
        pUVar5 = pUVar13.GetComponentInChildren<UILabel>();
        pTVar8 = TableManager.Instance;
        pSVar9 = pTVar8.GetDescription("cronous_tower_txt_06");
        pUVar5.text = pSVar9;
        pTVar4 = this.JJMOAMBLDHO.Find("Season_Panel/Group_Season/Group_Btn/Btn_Risen/On");
        this.KBDKFJDIPLP = pTVar4;
        pUVar13 = pTVar4.GetComponent<UIButton>();
        this.GONDNBIELLL = pUVar13;
        pTVar4 = this.JJMOAMBLDHO.Find("Season_Panel/Group_Season/Group_Btn/Btn_Risen/Off");
        this.GNCNEHKLGIK = pTVar4;
        pTVar4 = pTVar4.Find("Label_num");
        pUVar5 = pTVar4.GetComponent<UILabel>();
        this.HMNMJIBBJLN = pUVar5;
        pTVar4 = this.JJMOAMBLDHO.Find("Season_Panel/Group_Season/Group_Btn/Btn_Shop");
        pUVar13 = pTVar4.GetComponent<UIButton>();
        this.BKJPHJINGAN = pUVar13;
        pTVar4 = this.JJMOAMBLDHO.Find("Back/Group_Floors/Scroll View");
        pUVar14 = pTVar4.GetComponent<UI_UPScrollViewReuse>();
        this.GKOPGHOILOC = pUVar14;
        pTVar4 = this.JJMOAMBLDHO.Find("Back/Group_Floors/Scroll View/Grid");
        var pUVar6_01 = pTVar4.GetComponent<UI_UPGridReuse>();
        this.OKANNJAGFLH = pUVar6_01;
        pUVar6_01.InitSlots<UI_CronousSlot>(this.InitSlot);
        pTVar4 = this.JJMOAMBLDHO.Find("Back/Animator/e_mh_plan_1");
        var pUVar6_02 = pTVar4.GetComponent<MeshRenderer>();
        pMVar15 = pUVar6_02.material;
        this.ECBCHJCFJKF = pMVar15;
        pTVar16 = new Transform[10];
        pTVar4 = this.JJMOAMBLDHO.Find("Back/Group_Floors/Bg/Cloud/Cloud_0");
        pTVar16[0] = pTVar4;
        pTVar4 = this.JJMOAMBLDHO.Find("Back/Group_Floors/Bg/Cloud/Cloud_1");
        pTVar16[1] = pTVar4;
        pTVar4 = this.JJMOAMBLDHO.Find("Back/Group_Floors/Bg/Cloud/Cloud_2");
        pTVar16[2] = pTVar4;
        pTVar4 = this.JJMOAMBLDHO.Find("Back/Group_Floors/Bg/Cloud/Cloud_3");
        pTVar16[3] = pTVar4;
        pTVar4 = this.JJMOAMBLDHO.Find("Back/Group_Floors/Bg/Wood_0");
        pTVar16[4] = pTVar4;
        pTVar4 = this.JJMOAMBLDHO.Find("Back/Group_Floors/Bg/Wood_1");
        pTVar16[5] = pTVar4;
        pTVar4 = this.JJMOAMBLDHO.Find("Back/Group_Floors/Bg/Wood_2");
        pTVar16[6] = pTVar4;
        pTVar4 = this.JJMOAMBLDHO.Find("Back/Group_Floors/Bg/Rock_0");
        pTVar16[7] = pTVar4;
        pTVar4 = this.JJMOAMBLDHO.Find("Back/Group_Floors/Bg/Rock_1");
        pTVar16[8] = pTVar4;
        pTVar4 = this.JJMOAMBLDHO.Find("Back/Group_Floors/Bg/Rock_2");
        pTVar16[9] = pTVar4;
        this.MADKEMONNAN = pTVar16;
        pUVar17 = new UISprite[10];
        pTVar16 = this.MADKEMONNAN;
        pUVar18 = pTVar16[0].GetComponent<UISprite>();
        pUVar17[0] = pUVar18;
        pTVar16 = this.MADKEMONNAN;
        pUVar18 = pTVar16[1].GetComponent<UISprite>();
        pUVar17[1] = pUVar18;
        pTVar16 = this.MADKEMONNAN;
        pUVar18 = pTVar16[2].GetComponent<UISprite>();
        pUVar17[2] = pUVar18;
        pTVar16 = this.MADKEMONNAN;
        pUVar18 = pTVar16[3].GetComponent<UISprite>();
        pUVar17[3] = pUVar18;
        pTVar16 = this.MADKEMONNAN;
        pUVar18 = pTVar16[4].GetComponent<UISprite>();
        pUVar17[4] = pUVar18;
        pTVar16 = this.MADKEMONNAN;
        pUVar18 = pTVar16[5].GetComponent<UISprite>();
        pUVar17[5] = pUVar18;
        pTVar16 = this.MADKEMONNAN;
        pUVar18 = pTVar16[6].GetComponent<UISprite>();
        pUVar17[6] = pUVar18;
        pTVar16 = this.MADKEMONNAN;
        pUVar18 = pTVar16[7].GetComponent<UISprite>();
        pUVar17[7] = pUVar18;
        pTVar16 = this.MADKEMONNAN;
        pUVar18 = pTVar16[8].GetComponent<UISprite>();
        pUVar17[8] = pUVar18;
        pTVar16 = this.MADKEMONNAN;
        pUVar18 = pTVar16[9].GetComponent<UISprite>();
        pUVar17[9] = pUVar18;
        this.AJCNGFJKLAL = pUVar17;
        pDVar19 = new();
        this.IOPNOHMAOJC = pDVar19;
        iVar3 = Animator.StringToHash("Base Layer.normal");
        pDVar19.Add(EANI_STATE.NORMAL, iVar3);
        pDVar19 = this.IOPNOHMAOJC;
        iVar3 = Animator.StringToHash("Base Layer.hard");
        pDVar19.Add(EANI_STATE.HARD, iVar3);
        pDVar19 = this.IOPNOHMAOJC;
        iVar3 = Animator.StringToHash("Base Layer.normal_hard");
        pDVar19.Add(EANI_STATE.NORMALTOHARD, iVar3);
        pDVar19 = this.IOPNOHMAOJC;
        iVar3 = Animator.StringToHash("Base Layer.hard_normal");
        pDVar19.Add(EANI_STATE.HARDTONORMAL, iVar3);
        pTVar4 = this.JJMOAMBLDHO.Find("Back/Animator");
        var pUVar6_03 = pTVar4.GetComponent<Animator>();
        this.MGCOBAINGHL = pUVar6_03;
        pVVar20 = new Vector3[this.MADKEMONNAN.Length];
        this.JEGCFPIGOGP = pVVar20;
        uVar26 = 0;
        while (true)
        {
            if ((this.MADKEMONNAN.Length) <= (uVar26))
            {
                break;
            }
            pTVar16 = this.MADKEMONNAN;
            pVVar20 = this.JEGCFPIGOGP;
            VVar28 = pTVar16[uVar26].localPosition;
            pVVar20[uVar26].x = VVar28.x;
            pVVar20[uVar26].y = VVar28.y;
            pVVar20[uVar26].z = VVar28.z;
            uVar26 = (uVar26) + (1);
        }
        pUVar21 = UIManager.Instance;
        this_02 = pUVar21.GetSubUI(UIManager.eSUB_UI.UI_TopInfo) as UI_TopInfo;
        bVar2 = this_02 == null;
        if (bVar2)
        {
            pUVar21 = UIManager.Instance;
            this_02 = pUVar21.CreateSubUI(UIManager.eSUB_UI.UI_TopInfo) as UI_TopInfo;
        }
        MKIHBKGJBNC = new UI_TopInfo.eGOODS[1];
        MKIHBKGJBNC[0] = UI_TopInfo.eGOODS.PVE;
        this_02.ShowOtherType(MKIHBKGJBNC);
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Group_Top/Btn_chat");
        pUVar6 = pTVar4.GetComponent<UIButton>();
        pLVar25 = pUVar6.onClick;
        EventDelegate.Set(pLVar25, () =>
        {
            ChatManager this_00;

            this_00 = ChatManager.Instance;
            this_00.OpenMainUI();
            return;
        });
        pTVar4 = pUVar6.transform;
        pTVar4 = pTVar4.Find("Background/Badge");
        pGVar22 = pTVar4.gameObject;
        this.NELPNOHAGDB = pGVar22;
        UtilityClass.SetActiveSafe(pGVar22, false);
        pUVar21 = UIManager.Instance;
        this_03 = pUVar21.CreateSubUI(UIManager.eSUB_UI.UI_ChatBar) as UI_ChatBar;
        pTVar4 = pUVar6.transform;
        this_03.Init_1(pTVar4, UI_ChatBar.eCHAT_TYPE.TYPE_C);
        pTVar4 = this.JJMOAMBLDHO.Find("Season_Panel/Group_Season/Bg");
        this_03.SetLeftAnchor(pTVar4, UI_ChatBar.eCHAT_TYPE.TYPE_C, 1);
        pTVar4 = this.JJMOAMBLDHO.Find("Season_Panel/Group_Season/Group_Btn/Btn_Risen/On/Label_Risen");
        pUVar5 = pTVar4.GetComponent<UILabel>();
        pTVar8 = TableManager.Instance;
        pSVar9 = pTVar8.GetDescription("cronous_tower_txt_04");
        pUVar5.text = pSVar9;
        pTVar4 = this.JJMOAMBLDHO.Find("Season_Panel/Group_Season/Group_Btn/Btn_Risen/On/Label_num");
        pUVar5 = pTVar4.GetComponent<UILabel>();
        pTVar8 = TableManager.Instance;
        pSVar9 = pTVar8.GetDescription("cronous_tower_txt_29");
        pUVar5.text = pSVar9;
        pTVar4 = this.JJMOAMBLDHO.Find("Season_Panel/Group_Season/Group_Btn/Btn_Risen/Off/Label_Risen");
        pUVar5 = pTVar4.GetComponent<UILabel>();
        pTVar8 = TableManager.Instance;
        pSVar9 = pTVar8.GetDescription("cronous_tower_txt_04");
        pUVar5.text = pSVar9;
        pTVar4 = this.JJMOAMBLDHO.Find("Season_Panel/Group_Info/Title");
        pUVar5 = pTVar4.GetComponent<UILabel>();
        pTVar8 = TableManager.Instance;
        pSVar9 = pTVar8.GetDescription("common0042");
        pUVar5.text = pSVar9;
        pTVar4 = this.JJMOAMBLDHO.Find("Season_Panel/Group_Season/Group_Btn/Btn_Shop/Label_No");
        pUVar5 = pTVar4.GetComponent<UILabel>();
        pTVar8 = TableManager.Instance;
        pSVar9 = pTVar8.GetDescription("shop0035");
        pUVar5.text = pSVar9;
        pTVar4 = this.JJMOAMBLDHO.Find("Season_Panel/Group_Season/Btn_Tab1/Background/Label");
        pUVar5 = pTVar4.GetComponent<UILabel>();
        pTVar8 = TableManager.Instance;
        pSVar9 = pTVar8.GetDescription("selectstage_0001");
        pUVar5.text = pSVar9;
        pTVar4 = this.JJMOAMBLDHO.Find("Season_Panel/Group_Season/Btn_Tab1/Checkmark/Label");
        pUVar5 = pTVar4.GetComponent<UILabel>();
        pTVar8 = TableManager.Instance;
        pSVar9 = pTVar8.GetDescription("selectstage_0001");
        pUVar5.text = pSVar9;
        pTVar4 = this.JJMOAMBLDHO.Find("Season_Panel/Group_Season/Btn_Tab2/Background/Label");
        pUVar5 = pTVar4.GetComponent<UILabel>();
        pTVar8 = TableManager.Instance;
        if ((pTVar8) != (null))
        {
            pSVar9 = pTVar8.GetDescription("selectstage_0002");
            pUVar5.text = pSVar9;
            pTVar4 = this.JJMOAMBLDHO.Find("Season_Panel/Group_Season/Btn_Tab2/Checkmark/Label");
            pUVar5 = pTVar4.GetComponent<UILabel>();
            pTVar8 = TableManager.Instance;
            pSVar9 = pTVar8.GetDescription("selectstage_0002");
            pUVar5.text = pSVar9;
            this.AGCGLHHNGCP = false;
            this.HNKKLLAIMLE = false;
            this.ENOHKIKLFBK = false;
            this.CEAAPCEGMHB = false;
            this.EKOENGHJCOH = 0;
            pTVar8 = TableManager.Instance;
            bVar2 = pTVar8.IsBlockedFunctionControl("CronousHardHide");
            if (bVar2)
            {
                pUVar27 = this.HPLLEAHIAJK;
                pUVar27[0].Set(true, false);
                pTVar4 = this.JJMOAMBLDHO.Find("Season_Panel/Group_Season/Btn_Tab2");
                pGVar22 = pTVar4.gameObject;
                UtilityClass.SetActiveSafe(pGVar22, false);
            }
            else
            {
                iVar3 = LocalPlayerData.GetInt(LocalPlayerData.Type.CRONUS_GRADE);
                pUVar27 = this.HPLLEAHIAJK;
                if ((iVar3) == (2))
                {
                    pUVar10 = pUVar27[1];
                }
                else
                {
                    pUVar10 = pUVar27[0];
                }
                pUVar10.Set(true, false);
            }
            pUVar27 = this.HPLLEAHIAJK;
            pLVar25 = pUVar27[1].onChange;
            EventDelegate.Set(pLVar25, this.ToggleHard);
            pUVar27 = this.HPLLEAHIAJK;
            if ((pUVar27) != (null))
            {
                if ((pUVar27[0]) != (null))
                {
                    pLVar25 = pUVar27[0].onChange;
                    EventDelegate.Set(pLVar25, this.ToggleNormal);
                    this.BNCIHCBPNJP = true;
                    this.LMEJHEKKEMH = true;
                    pGVar22 = this.NELPNOHAGDB;
                    this_04 = new(pGVar22);
                    this.mIWhisper = this_04;
                    return;
                }
            }
        }
        // this has ParserIgnore_NullPointerException right after it. maybe an assert artifact?
        //pUVar6.transform;
    }

    public void OnDestroy()
    {
        this.AOLAGCODDJP = false;
        return;
    }


    public void Update()
    {
        this.UpdateBackground();
        this.UpdateAnimation();
        return;
    }

    public void UpdateAnimation()
    {
        bool bVar1;
        CRONUS_GRADE GVar2;
        UI_CronousSlot pUVar4;
        GameObject[] pGVar5;
        int uVar6;

        GVar2 = this.CurrentGrade;
        if ((GVar2) == (CRONUS_GRADE.HARD))
        {
            bVar1 = this.IsEndPlayAnimation(UI_Cronous.EANI_STATE.NORMALTOHARD);
            if (bVar1)
            {
                this.PlayAnimation(UI_Cronous.EANI_STATE.HARD);
            }
            uVar6 = 0;
            while (true)
            {
                pGVar5 = this.OKANNJAGFLH.Slots;
                if ((pGVar5.Length) <= (uVar6))
                {
                    break;
                }
                pGVar5 = this.OKANNJAGFLH.Slots;
                pUVar4 = pGVar5[uVar6].GetComponent<UI_CronousSlot>();
                bVar1 = pUVar4.IsEndPlayAnimation(UI_CronousSlot.EANI_STATE.NORMALTOHARD);
                if (bVar1)
                {
                    pUVar4.PlayAnimation(UI_CronousSlot.EANI_STATE.HARD);
                }
                uVar6 = (uVar6) + (1);
            }
        }
        else if (GVar2 == CRONUS_GRADE.NORMAL)
        {
            bVar1 = this.IsEndPlayAnimation(UI_Cronous.EANI_STATE.HARDTONORMAL);
            if (bVar1)
            {
                this.PlayAnimation(UI_Cronous.EANI_STATE.NORMAL);
            }
            uVar6 = 0;
            while (true)
            {
                pGVar5 = this.OKANNJAGFLH.Slots;
                if ((pGVar5.Length) <= (uVar6))
                {
                    break;
                }
                pGVar5 = this.OKANNJAGFLH.Slots;
                pUVar4 = pGVar5[uVar6].GetComponent<UI_CronousSlot>();
                bVar1 = pUVar4.IsEndPlayAnimation(UI_CronousSlot.EANI_STATE.HARDTONORMAL);
                if (bVar1)
                {
                    pUVar4.PlayAnimation(UI_CronousSlot.EANI_STATE.NORMAL);
                }
                uVar6 = (uVar6) + (1);
            }
        }
        return;
    }

    public void UpdateBackground()
    {
        int iVar1;
        Vector3 b;
        int iVar2;
        CRONUS_GRADE GVar3;
        float[] pSVar5;
        Transform[] pTVar6;
        Transform this_00;
        UISprite[] pUVar7;
        UISprite pUVar8;
        int uVar9;
        Material this_01;
        Color[] pCVar10;
        Color[] pCVar11;
        Vector3[] pVVar12;
        float value;
        float fVar17;
        float fVar18;
        float fVar19;
        float fVar20;
        float fVar21;
        Color CVar22;
        Vector3 VVar23;
        Color LNENGBAHBKI;
        Color a;
        Color LNENGBAHBKI_00;
        Color b_00;
        Vector3 VStack_90;

        if (((this.GLDIOJMJLAC) != (null)) && 0 < GLDIOJMJLAC.Count)
        {
            GVar3 = this.CurrentGrade;
            value = this.GKOPGHOILOC.GetScrollNormalizedValue();
            iVar2 = this.GLDIOJMJLAC.Count;
            this.ECBCHJCFJKF.SetFloat("_ScrollPositionY", value);
            pCVar10 = this.BMJLIPIMOIG;
            fVar21 = ((1.0f) - (value)) / (this.KNKMJJFJMFO);
            uVar9 = Mathf.FloorToInt(fVar21);
            pCVar11 = this.BMJLIPIMOIG;
            CVar22 = Color.Lerp(pCVar10[uVar9], pCVar11[(uVar9) + (1)], (fVar21) - (uVar9));
            this.ECBCHJCFJKF.SetColor("_TintColor", CVar22);
            if ((this.EKOENGHJCOH) < (this.CNLKLIFPHHP))
            {
                iVar1 = (this.EKOENGHJCOH) + (1);
                this.EKOENGHJCOH = iVar1;
                this_01 = this.ECBCHJCFJKF;
                fVar21 = (iVar1) / (this.CNLKLIFPHHP);
                if ((GVar3) == (CRONUS_GRADE.HARD))
                {
                    fVar19 = this.LCLFMHOMLFK;
                    fVar20 = this.NODOKDABLPB;
                    fVar19 = Mathf.Lerp(fVar20, fVar19, fVar21);
                    this_01.SetFloat("_DissolveVal", fVar19);
                    uVar9 = 0;
                    while (true)
                    {
                        if ((this.AJCNGFJKLAL.Length) <= (uVar9))
                        {
                            break;
                        }
                        pUVar7 = this.AJCNGFJKLAL;
                        pUVar8 = pUVar7[uVar9];
                        CVar22 = Color.white;
                        if ((uVar9) < (4))
                        {
                            fVar19 = this.ABGPDONHNFN.r;
                            fVar20 = this.ABGPDONHNFN.g;
                            fVar17 = this.ABGPDONHNFN.b;
                            fVar18 = this.ABGPDONHNFN.a;
                        }
                        else
                        {
                            fVar19 = this.PCCEDPMFEBA.r;
                            fVar20 = this.PCCEDPMFEBA.g;
                            fVar17 = this.PCCEDPMFEBA.b;
                            fVar18 = this.PCCEDPMFEBA.a;
                        }
                        b_00.g = fVar20;
                        b_00.r = fVar19;
                        b_00.a = fVar18;
                        b_00.b = fVar17;
                        CVar22 = Color.Lerp(CVar22, b_00, fVar21);
                        LNENGBAHBKI = CVar22;
                        pUVar8.color = LNENGBAHBKI;
                        uVar9 = (uVar9) + (1);
                    }
                }
                else
                {
                    fVar20 = this.LCLFMHOMLFK;
                    fVar19 = this.NODOKDABLPB;
                    fVar19 = Mathf.Lerp(fVar20, fVar19, fVar21);
                    this_01.SetFloat("_DissolveVal", fVar19);
                    uVar9 = 0;
                    while (true)
                    {
                        if ((this.AJCNGFJKLAL.Length) <= (uVar9))
                        {
                            break;
                        }
                        pUVar7 = this.AJCNGFJKLAL;
                        pUVar8 = pUVar7[uVar9];
                        if ((uVar9) < (4))
                        {
                            fVar19 = this.ABGPDONHNFN.r;
                            fVar20 = this.ABGPDONHNFN.g;
                            fVar17 = this.ABGPDONHNFN.b;
                            fVar18 = this.ABGPDONHNFN.a;
                        }
                        else
                        {
                            fVar19 = this.PCCEDPMFEBA.r;
                            fVar20 = this.PCCEDPMFEBA.g;
                            fVar17 = this.PCCEDPMFEBA.b;
                            fVar18 = this.PCCEDPMFEBA.a;
                        }
                        CVar22 = Color.white;
                        a.g = fVar20;
                        a.r = fVar19;
                        a.a = fVar18;
                        a.b = fVar17;
                        CVar22 = Color.Lerp(a, CVar22, fVar21);
                        LNENGBAHBKI_00 = CVar22;
                        pUVar8.color = LNENGBAHBKI_00;
                        uVar9 = (uVar9) + (1);
                    }
                }
            }
            uVar9 = 0;
            while (true)
            {
                if ((this.MADKEMONNAN.Length) <= (uVar9))
                {
                    break;
                }
                pSVar5 = this.LFJKANODBAP;
                VStack_90 = new(0.0f, ((1.0f) - (value)) * ((iVar2) * (pSVar5[uVar9])), 0.0f);
                pTVar6 = this.MADKEMONNAN;
                pVVar12 = this.JEGCFPIGOGP;
                this_00 = pTVar6[uVar9];
                VVar23 = pVVar12[uVar9];
                b.z = VStack_90.z;
                b.x = VStack_90.x;
                b.y = VStack_90.y;
                VVar23 = VVar23 + b;
                this_00.localPosition = VVar23;
                uVar9 = (uVar9) + (1);
            }
        }
        return;
    }

    public UI_Cronous()
    {
        Color[] pCVar1;
        float[] array;
        UIToggle[] pUVar3;
        WaitForSeconds this_00;
        Color CStack_130;
        Color CStack_120;
        Color CStack_110;
        Color CStack_100;
        Color CStack_f0;
        Color CStack_e0;
        Color CStack_d0;
        Color CStack_c0;
        Color CStack_b0;
        Color CStack_a0;
        Color CStack_90;
        Color CStack_80;
        Color CStack_70;

        this.CMBNCEGJFPD = 7;
        pCVar1 = new Color[11];
        CStack_70 = new(0.43f, 0.77f, 0.96f);
        pCVar1[0] = CStack_70;
        CStack_80 = new(0.11f, 0.57f, 0.82f);
        pCVar1[1] = CStack_80;
        CStack_90 = new(0.24f, 0.4f, 0.7f);
        pCVar1[2] = CStack_90;
        CStack_a0 = new(0.0f, 0.09f, 0.38f);
        pCVar1[3] = CStack_a0;
        CStack_b0 = new(0.29f, 0.27f, 0.53f);
        pCVar1[4] = CStack_b0;
        CStack_c0 = new(0.26f, 0.09f, 0.49f);
        pCVar1[5] = CStack_c0;
        CStack_d0 = new(0.32f, 0.09f, 0.34f);
        pCVar1[6] = CStack_d0;
        CStack_e0 = new(0.4f, 0.08f, 0.22f);
        pCVar1[7] = CStack_e0;
        CStack_f0 = new(0.52f, 0.08f, 0.15f);
        pCVar1[8] = CStack_f0;
        CStack_100 = new(0.69f, 0.08f, 0.1f);
        pCVar1[9] = CStack_100;
        CStack_110 = new(0.69f, 0.19f, 0.08f);
        pCVar1[10] = CStack_110;
        this.BMJLIPIMOIG = pCVar1;
        CStack_120 = new(0.3f, 0.3f, 0.3f);
        this.PCCEDPMFEBA = CStack_120;
        CStack_130 = new(0.3f, 0.3f, 0.3f, 0.0f);
        this.ABGPDONHNFN = CStack_130;
        array = new float[10] { -3, -5, -7, -6, -30, -20, -21, -10, -9, -8 };
        this.LFJKANODBAP = array;
        this.LCLFMHOMLFK = 0.3f;
        this.NODOKDABLPB = 1.2f;
        pUVar3 = new UIToggle[2];
        this.HPLLEAHIAJK = pUVar3;
        this.CNLKLIFPHHP = 0xf;
        this_00 = new(1.0f);
        this.OGDDBFNNNHG = this_00;
    }

    public void SetParticleObjects(bool HMJKFJGNEOP)
    {
        UI_CronousSlot this_00;
        GameObject[] pGVar2;
        int uVar3;

        uVar3 = 0;
        while (true)
        {
            pGVar2 = this.OKANNJAGFLH.Slots;
            if ((pGVar2.Length) <= (uVar3))
            {
                return;
            }
            pGVar2 = this.OKANNJAGFLH.Slots;
            this_00 = pGVar2[uVar3].GetComponent<UI_CronousSlot>();
            if ((this_00) == (null))
            {
                break;
            }
            this_00.SetAniActive(HMJKFJGNEOP);
            uVar3 = (uVar3) + (1);
        }
    }

    public void ClickBack()
    {
        ChatManager this_00;
        UIManager this_01;

        this_00 = ChatManager.Instance;
        this_00.UnSubscribeWhisper(this.NELPNOHAGDB);
        this_01 = UIManager.Instance;
        this_01.GoPrevMainUI();
        return;
    }

    public void InitSlot(GameObject KPABBBGBLAP, int FGNBLEPEEJI)
    {
        bool bVar1;
        int uVar2;
        CRONUS_GRADE IHPAGGKEFLD;
        int iVar3;
        int iVar4;
        UI_CronousSlot this_00;
        GameInfo this_01;
        UI_CronousSlot.EANI_STATE DJGCFHHJPLL;
        StageStr NHAEODCLFJH;
        int iVar7;
        Material this_02;
        UISprite[] pUVar8;
        UISprite this_03;
        int uVar9;
        List<StageStr> pLVar10;
        float fVar11;
        float fVar12;
        float fVar13;
        float fVar14;
        Color CVar15;
        StageStr GStack_368;
        StageStr GStack_270;
        StageStr GStack_178;

        IHPAGGKEFLD = this.CurrentGrade;
        this_00 = KPABBBGBLAP.GetComponent<UI_CronousSlot>();
        iVar7 = this.CMBNCEGJFPD;
        if ((FGNBLEPEEJI) < (iVar7))
        {
            this_00.SetEmpty();
            return;
        }
        iVar3 = this.GLDIOJMJLAC.Count;
        uVar9 = (FGNBLEPEEJI) - (iVar7);
        this_01 = GameInfo.Instance;
        var GStack_178_00 = this_01.GetCronusRecordData((int)IHPAGGKEFLD);
        uVar2 = ((iVar3) - (GStack_178_00.mCurrentFloor)) - (1);
        var pMVar6 = CRONUS_STAGE_STATE.LOCK;
        if ((uVar2) == (uVar9))
        {
            iVar3 = this.GLDIOJMJLAC.Count;
            pLVar10 = this.GLDIOJMJLAC;
            iVar4 = pLVar10.Count;
            GStack_178 = pLVar10[(iVar4) + ~uVar9];
            pLVar10 = this.GHPAKFIDLFK;
            iVar7 = (iVar3) - (uVar9);
            GStack_270 = GStack_178;
            NHAEODCLFJH = GStack_270;
            pMVar6 = CRONUS_STAGE_STATE.OPEN;
        }
        else
        {
            iVar3 = this.GLDIOJMJLAC.Count;
            pLVar10 = this.GLDIOJMJLAC;
            iVar4 = pLVar10.Count;
            if ((uVar2) < (uVar9))
            {
                GStack_178 = pLVar10[(iVar4) + ~uVar9];
                pLVar10 = this.GHPAKFIDLFK;
                iVar7 = (iVar3) - (uVar9);
                GStack_368 = GStack_178;
                NHAEODCLFJH = GStack_368;
                pMVar6 = CRONUS_STAGE_STATE.CLEAR;
            }
            else
            {
                GStack_178 = pLVar10[(iVar4) + ~uVar9];
                pLVar10 = this.GHPAKFIDLFK;
                iVar7 = (iVar3) - (uVar9);
                NHAEODCLFJH = GStack_178;
                pMVar6 = CRONUS_STAGE_STATE.LOCK;
            }
        }
        this_00.SetData(iVar7, pMVar6, NHAEODCLFJH, pLVar10, (int)IHPAGGKEFLD);
        if ((this.CEAAPCEGMHB) != (false))
        {
            this.EKOENGHJCOH = 0;
            this.CEAAPCEGMHB = false;
            if ((this.BNCIHCBPNJP) != (false))
            {
                this_02 = this.ECBCHJCFJKF;
                if ((IHPAGGKEFLD) == (CRONUS_GRADE.HARD))
                {
                    this_02.SetFloat("_DissolveVal", this.LCLFMHOMLFK);
                    uVar9 = 0;
                    while (true)
                    {
                        if ((this.AJCNGFJKLAL.Length) <= (uVar9))
                        {
                            break;
                        }
                        pUVar8 = this.AJCNGFJKLAL;
                        if ((uVar9) < (4))
                        {
                            fVar11 = this.ABGPDONHNFN.r;
                            fVar12 = this.ABGPDONHNFN.g;
                            fVar13 = this.ABGPDONHNFN.b;
                            fVar14 = this.ABGPDONHNFN.a;
                        }
                        else
                        {
                            fVar11 = this.PCCEDPMFEBA.r;
                            fVar12 = this.PCCEDPMFEBA.g;
                            fVar13 = this.PCCEDPMFEBA.b;
                            fVar14 = this.PCCEDPMFEBA.a;
                        }
                        CVar15.g = fVar12;
                        CVar15.r = fVar11;
                        CVar15.a = fVar14;
                        CVar15.b = fVar13;
                        pUVar8[uVar9].color = CVar15;
                        uVar9 = (uVar9) + (1);
                    }
                }
                else
                {
                    this_02.SetFloat("_DissolveVal", this.NODOKDABLPB);
                    uVar9 = 0;
                    while (true)
                    {
                        if ((this.AJCNGFJKLAL.Length) <= (uVar9))
                        {
                            break;
                        }
                        pUVar8 = this.AJCNGFJKLAL;
                        this_03 = pUVar8[uVar9];
                        CVar15 = Color.white;
                        this_03.color = CVar15;
                        uVar9 = (uVar9) + (1);
                    }
                }
                this.BNCIHCBPNJP = false;
                this.EKOENGHJCOH = this.CNLKLIFPHHP;
            }
        }
        bVar1 = this.LMEJHEKKEMH;
        if ((IHPAGGKEFLD) != (CRONUS_GRADE.HARD))
        {
            if ((this.KAALEOEEOAJ) == (false))
            {
                if ((bVar1) != (false))
                {
                    this.PlayAnimation(EANI_STATE.NORMAL);
                }
            }
            else
            {
                if ((bVar1) == (false))
                {
                    this.PlayAnimation(EANI_STATE.HARDTONORMAL);
                    DJGCFHHJPLL = UI_CronousSlot.EANI_STATE.HARDTONORMAL;
                    this_00.PlayAnimation(DJGCFHHJPLL);
                    return;
                }
                this.PlayAnimation(EANI_STATE.NORMAL);
            }
            DJGCFHHJPLL = UI_CronousSlot.EANI_STATE.NORMAL;
            this_00.PlayAnimation(DJGCFHHJPLL);
            return;
        }
        if ((this.KAALEOEEOAJ) == (false))
        {
            if ((bVar1) != (false))
            {
                this.PlayAnimation(EANI_STATE.HARD);
            }
        }
        else
        {
            if ((bVar1) == (false))
            {
                this.PlayAnimation(EANI_STATE.NORMALTOHARD);
                DJGCFHHJPLL = UI_CronousSlot.EANI_STATE.NORMALTOHARD;
                this_00.PlayAnimation(DJGCFHHJPLL);
                return;
            }
            this.PlayAnimation(EANI_STATE.HARD);
        }
        DJGCFHHJPLL = UI_CronousSlot.EANI_STATE.HARD;
        this_00.PlayAnimation(DJGCFHHJPLL);
        return;
    }

    public bool IsEndPlayAnimation(UI_Cronous.EANI_STATE DJGCFHHJPLL)
    {
        bool bVar1;
        int iVar2;
        int iVar3;
        float fVar4;
        AnimatorStateInfo AStack_88;
        AnimatorStateInfo AStack_60;

        var x = this.MGCOBAINGHL;
        bVar1 = x != null;
        if ((bVar1) && ((this.IOPNOHMAOJC) != (null)))
        {
            AStack_88 = this.MGCOBAINGHL.GetCurrentAnimatorStateInfo(0);
            AStack_60 = AStack_88;
            iVar2 = Inlined.FUN_0160dca8(AStack_60);
            iVar3 = this.IOPNOHMAOJC[DJGCFHHJPLL];
            if ((iVar2) == (iVar3))
            {
                AStack_88 = this.MGCOBAINGHL.GetCurrentAnimatorStateInfo(0);
                AStack_60 = AStack_88;
                fVar4 = Inlined.FUN_0160dcb0(AStack_60);
                if ((1.0) <= (fVar4))
                {
                    return true;
                }
            }
        }
        return false;
    }

    public void PlayAnimation(UI_Cronous.EANI_STATE DJGCFHHJPLL)
    {
        int iVar1;
        int iVar2;
        Animator this_00;
        AnimatorStateInfo AStack_98;
        AnimatorStateInfo AStack_70;

        AStack_98 = this.MGCOBAINGHL.GetCurrentAnimatorStateInfo(0);
        AStack_70 = AStack_98;
        iVar1 = Inlined.FUN_0160dca8(AStack_70);
        iVar2 = this.IOPNOHMAOJC[DJGCFHHJPLL];
        if ((iVar1) != (iVar2))
        {
            this_00 = this.MGCOBAINGHL;
            iVar2 = this.IOPNOHMAOJC[DJGCFHHJPLL];
            this_00.Play(iVar2);
        }
        return;
    }

    public void ToggleHard()
    {
        bool bVar1;
        UIToggle[] pUVar3;
        float fVar4;

        pUVar3 = this.HPLLEAHIAJK;
        bVar1 = pUVar3[1].value;
        if (!(bVar1))
        {
            return;
        }
        fVar4 = this.ECBCHJCFJKF.GetFloat("_DissolveVal");
        if ((this.LCLFMHOMLFK) < (fVar4))
        {
            this.CEAAPCEGMHB = true;
        }
        this.SendInfoPkt();
        return;
    }

    public void ToggleNormal()
    {
        bool bVar1;
        UIToggle[] pUVar3;
        float fVar4;

        pUVar3 = this.HPLLEAHIAJK;
        bVar1 = pUVar3[0].value;
        if (!(bVar1))
        {
            return;
        }
        fVar4 = this.ECBCHJCFJKF.GetFloat("_DissolveVal");
        if ((fVar4) < (this.NODOKDABLPB))
        {
            this.CEAAPCEGMHB = true;
        }
        this.SendInfoPkt();
        return;
    }

    public void SendInfoPkt()
    {
        CRONUS_GRADE IHPAGGKEFLD;
        NetworkManager this_00;
        HttpData_CronusInfo BMNGCPCMGPJ;

        if ((this.ENOHKIKLFBK) != (false))
        {
            return;
        }
        this.ENOHKIKLFBK = true;
        this_00 = NetworkManager.Instance;
        IHPAGGKEFLD = this.CurrentGrade;
        BMNGCPCMGPJ = new((int)IHPAGGKEFLD);
        this_00.SendPacket<HttpData_CronusInfo>(BMNGCPCMGPJ, (Dictionary<string, object> KPKFOPLHEJN) =>
        {
            bool bVar2;
            object value;
            UIManager this_00;
            UI_Shop_Honor this_01;
            TableManager pTVar3;
            string NNAHIDHNOAG;
            string AHFAENKFOJE;
            UPSceneManager this_02;

            this.SetTitle();
            this.ReceiveResult_Info(KPKFOPLHEJN);
            this.HNKKLLAIMLE = true;
            this.ENOHKIKLFBK = false;
            bVar2 = KPKFOPLHEJN.ContainsKey("is_new_season");
            if (bVar2)
            {
                value = KPKFOPLHEJN["is_new_season"];
                bVar2 = Convert.ToBoolean(value);
                if (bVar2)
                {
                    this_00 = UIManager.Instance;
                    this_01 = this_00.GetSubUI(UIManager.eSUB_UI.UI_Shop_Honor) as UI_Shop_Honor;
                    bVar2 = this_01 != null;
                    if (bVar2)
                    {
                        this_01.ClickBack();
                    }
                    pTVar3 = TableManager.Instance;
                    NNAHIDHNOAG = pTVar3.GetDescription("cronous_tower_txt_20");
                    pTVar3 = TableManager.Instance;
                    AHFAENKFOJE = pTVar3.GetDescription("cronous_tower_txt_00");
                    this.ShowCommonMsgOk(NNAHIDHNOAG, null, AHFAENKFOJE);
                    bVar2 = ToMove.IsOpenCronousShop;
                    if (bVar2)
                    {
                        ToMove.IsOpenCronousShop = false;
                        this.ClickCronousShop();
                    }
                    this_02 = UPSceneManager.Instance;
                    this_02.EndFade(null, 0.5f);
                    return;
                }
            }
            if ((this.AGCGLHHNGCP) != (false))
            {
                this.ShowReadyUI();
            }
            bVar2 = ToMove.IsOpenCronousShop;
            if (bVar2)
            {
                ToMove.IsOpenCronousShop = false;
                this.ClickCronousShop();
            }
            this_02 = UPSceneManager.Instance;
            this_02.EndFade(null, 0.5f);
            return;
        }, true);
        return;
    }

    public void ReceiveResult_Info(Dictionary<string, object> GDCDAPAAKAG)
    {
        bool bVar2;
        CRONUS_GRADE GVar3;
        GameInfo pGVar4;
        Dictionary<string, object> pDVar5;
        List<object> pLVar6;
        UserInfo this_00;
        TableManager pTVar8;
        List<StageStr> pLVar9;
        CronusSeasonObj GStack_70;
        CronusSeasonObj GStack_58;

        bVar2 = GDCDAPAAKAG.ContainsKey("cronus_season");
        if (bVar2)
        {
            pGVar4 = GameInfo.Instance;
            pDVar5 = GDCDAPAAKAG["cronus_season"] as Dictionary<string, object>;
            pGVar4.SetCronusSeasonData(pDVar5);
        }
        bVar2 = GDCDAPAAKAG.ContainsKey("cronus_record");
        if (bVar2)
        {
            pGVar4 = GameInfo.Instance;
            pDVar5 = GDCDAPAAKAG["cronus_record"] as Dictionary<string, object>;
            pGVar4.SetCronusRecordData(pDVar5);
        }
        bVar2 = GDCDAPAAKAG.ContainsKey("cronus_hidden_stage_list");
        if (bVar2)
        {
            pGVar4 = GameInfo.Instance;
            pLVar6 = GDCDAPAAKAG["cronus_hidden_stage_list"] as List<object>;
            pGVar4.SetCronusHiddenStageList(pLVar6);
        }
        bVar2 = GDCDAPAAKAG.ContainsKey("friend_cronus_info_list");
        if (bVar2)
        {
            pGVar4 = GameInfo.Instance;
            pLVar6 = GDCDAPAAKAG["friend_cronus_info_list"] as List<object>;
            pGVar4.SetFriendCronusList(pLVar6);
        }
        bVar2 = GDCDAPAAKAG.ContainsKey("char_list");
        if (bVar2 && GDCDAPAAKAG["char_list"] != null)
        {
            this_00 = UserInfo.Instance;
            pLVar6 = GDCDAPAAKAG["char_list"] as List<object>;
            this_00.ReviveCharacterList(pLVar6);
        }
        pTVar8 = TableManager.Instance;
        pGVar4 = GameInfo.Instance;
        GStack_58 = pGVar4.mCronusSeasonInfo;
        GVar3 = this.CurrentGrade;
        pLVar9 = pTVar8.GetCronousNormalStageList(GStack_58.mSeason, (int)GVar3);
        this.GLDIOJMJLAC = pLVar9;
        pTVar8 = TableManager.Instance;
        pGVar4 = GameInfo.Instance;
        if ((pGVar4) != (null))
        {
            GStack_70 = pGVar4.mCronusSeasonInfo;
            GVar3 = this.CurrentGrade;
            if ((pTVar8) != (null))
            {
                pLVar9 = pTVar8.GetCronousHiddenStageList(GStack_70.mSeason, (int)GVar3);
                this.GHPAKFIDLFK = pLVar9;
                this.SetSeason();
                this.SetStage();
                return;
            }
        }
    }

    public void SetTitle()
    {
        CRONUS_GRADE GVar2;
        TableManager pTVar3;
        string pSVar4;
        string IBCMBJBAJOD;
        string ppSVar5;
        UILabel this_00;

        GVar2 = this.CurrentGrade;
        this_00 = this.HMGMLAPEKHK;
        if ((GVar2) == (CRONUS_GRADE.HARD))
        {
            pTVar3 = TableManager.Instance;
            pSVar4 = pTVar3.GetDescription("cronous_tower_txt_00");
            pTVar3 = TableManager.Instance;
            ppSVar5 = "selectstage_0002";
        }
        else
        {
            pTVar3 = TableManager.Instance;
            pSVar4 = pTVar3.GetDescription("cronous_tower_txt_00");
            pTVar3 = TableManager.Instance;
            ppSVar5 = "selectstage_0001";
        }
        IBCMBJBAJOD = pTVar3.GetDescription(ppSVar5);
        pSVar4 = UtilityClass.StrFormat_1("{0}({1})", pSVar4, IBCMBJBAJOD);
        this_00.text = pSVar4;
        return;
    }

    public void ShowCommonMsgOk(string NNAHIDHNOAG, Action HPKAGJKGDMC, string AHFAENKFOJE)
    {
        CommonMessageBox this_01;

        var action = HPKAGJKGDMC;
        this.SetParticleObjects(false);
        this_01 = CommonMessageBox.Instance;
        this_01.ShowOk(NNAHIDHNOAG, string.Empty, AHFAENKFOJE, (UI_MessageBox.Action JPJMAICOPIE) =>
        {
            this.SetParticleObjects(true);
            if (((JPJMAICOPIE) == (UI_MessageBox.Action.OKorNO)) && ((action) != (null)))
            {
                action.Invoke();
                return;
            }
            return;
        });
        return;
    }

    public void ShowReadyUI()
    {
        UIManager this_00;
        UI_Ready_Cronous this_01;

        this.AGCGLHHNGCP = false;
        this_00 = UIManager.Instance;
        this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Ready_Cronous) as UI_Ready_Cronous;
        this_01.Init();
        this.SetParticleObjects(false);
        return;
    }

    public void ClickCronousShop()
    {
        bool bVar2;
        TableManager pTVar3;
        CommonMessageBox this_00;
        string NIALLLEJJJA;
        UIManager this_01;
        UI_Shop_Honor this_02;

        pTVar3 = TableManager.Instance;
        bVar2 = pTVar3.IsBlockedFunctionControlIntString("CronousDetail", "Shop");
        if (bVar2)
        {
            this_00 = CommonMessageBox.Instance;
            pTVar3 = TableManager.Instance;
            if ((pTVar3) != (null))
            {
                NIALLLEJJJA = pTVar3.GetDescription("common_msg0052");
                if ((this_00) != (null))
                {
                    this_00.ShowOk(NIALLLEJJJA, string.Empty, string.Empty, null);
                    return;
                }
            }
        }
        if ((this.ENOHKIKLFBK) != (false))
        {
            return;
        }
        this.ENOHKIKLFBK = true;
        this.SetParticleObjects(false);
        this_01 = UIManager.Instance;
        this_02 = this_01.CreateSubUI(UIManager.eSUB_UI.UI_Shop_Honor) as UI_Shop_Honor;
        this_02.Set(UI_Shop_Honor.eTYPE.CRONOUS, () =>
        {
            this.ENOHKIKLFBK = false;
            return;
        });
        return;
    }

    public void SetSeason()
    {
        CRONUS_GRADE IHPAGGKEFLD;
        GameInfo this_00;
        TableManager pTVar1;
        string pSVar2;
        UILabel pUVar5;
        List<EventDelegate> pLVar6;
        int iStack_78;
        int iStack_74;
        CronusRecordObj GStack_70;

        this_00 = GameInfo.Instance;
        IHPAGGKEFLD = this.CurrentGrade;
        GStack_70 = this_00.GetCronusRecordData((int)IHPAGGKEFLD);
        pUVar5 = this.EELKLOKEAOI;
        pTVar1 = TableManager.Instance;
        pSVar2 = pTVar1.GetDescription("cronous_tower_txt_03");
        iStack_74 = GStack_70.mBestFloor;
        pSVar2 = UtilityClass.StrFormat(pSVar2, iStack_74);
        pUVar5.text = pSVar2;
        pUVar5 = this.DJKAFAGBDAE;
        pTVar1 = TableManager.Instance;
        pSVar2 = pTVar1.GetDescription("cronous_tower_txt_03");
        iStack_78 = GStack_70.mLastFloor;
        pSVar2 = UtilityClass.StrFormat(pSVar2, iStack_78);
        pUVar5.text = pSVar2;
        pLVar6 = this.DNBAIBBHJAP.onClick;
        EventDelegate.Set(pLVar6, this.OnTacticsAction);
        pLVar6 = this.LOPIEPLLKEK.onClick;
        EventDelegate.Set(pLVar6, this.OnRewardAction);
        pLVar6 = this.GONDNBIELLL.onClick;
        EventDelegate.Set(pLVar6, this.OnRisenAction);
        pLVar6 = this.BKJPHJINGAN.onClick;
        EventDelegate.Set(pLVar6, this.ClickCronousShop);
        if ((this.AOLAGCODDJP) == (false))
        {
            this.AOLAGCODDJP = true;
            this.StartCoroutine("TimeRoutine");
        }
        else
        {
            this.SetTimeCheckUI();
        }
        return;
    }

    public void SetStage()
    {
        int iVar1;
        CRONUS_GRADE IHPAGGKEFLD;
        int iVar2;
        Transform this_00;
        Transform this_01;
        GameInfo this_02;
        UI_UPGridReuse this_03;
        UI_UPScrollViewReuse pUVar3;
        float uVar4;
        Vector3 VVar5;
        CronusRecordObj GStack_70;
        Vector3 VStack_50;

        this_03 = this.OKANNJAGFLH;
        this.KAALEOEEOAJ = true;
        iVar1 = this.GLDIOJMJLAC.Count;
        this_03.UpdateSlotDatas((this.CMBNCEGJFPD) + (iVar1));
        this.LMEJHEKKEMH = false;
        this.KAALEOEEOAJ = false;
        this_00 = this.OKANNJAGFLH.transform;
        this_01 = this.OKANNJAGFLH.transform;
        VVar5 = this_01.localPosition;
        VStack_50 = new(0.0f, (VVar5.y) + (320.0f), 0.0f);
        VVar5.z = VStack_50.z;
        VVar5.x = VStack_50.x;
        VVar5.y = VStack_50.y;
        this_00.localPosition = VVar5;
        iVar1 = this.GLDIOJMJLAC.Count;
        this.KNKMJJFJMFO = (1.0f) / ((iVar1) * (0.1f));
        iVar1 = this.GLDIOJMJLAC.Count;
        this_02 = GameInfo.Instance;
        IHPAGGKEFLD = this.CurrentGrade;
        GStack_70 = this_02.GetCronusRecordData((int)IHPAGGKEFLD);
        iVar2 = this.GLDIOJMJLAC.Count;
        pUVar3 = this.GKOPGHOILOC;
        uVar4 = Mathf.Min(((1.057f) / (iVar2)) * ((iVar1) - (GStack_70.mCurrentFloor)), 1.0f);
        pUVar3.SetDragAmount(0, uVar4, false, true);
        this.OKANNJAGFLH.UpdateListVertical(false, true);
        return;
    }

    public void OnTacticsAction()
    {
        bool bVar1;
        TableManager pTVar2;
        CommonMessageBox this_00;
        string NIALLLEJJJA;

        pTVar2 = TableManager.Instance;
        bVar1 = pTVar2.IsBlockedFunctionControlIntString("CronousDetail", "Tactics");
        if (!(bVar1))
        {
            if ((this.ENOHKIKLFBK) != (false))
            {
                return;
            }
            this.SendClearInfoPkt();
            return;
        }
        this_00 = CommonMessageBox.Instance;
        pTVar2 = TableManager.Instance;
        NIALLLEJJJA = pTVar2.GetDescription("common_msg0052");
        this_00.ShowOk(NIALLLEJJJA, string.Empty, string.Empty, null);
        return;
    }

    public void SetTimeCheckUI()
    {
        int iVar2;
        CRONUS_GRADE IHPAGGKEFLD;
        GameInfo pGVar3;
        TableManager pTVar4;
        string pSVar5;
        string KJBEPNIOLDN;
        string ELOCFOGNIBA;
        string BCAGOMIEDPN;
        long iVar9;
        GameObject pGVar10;
        UILabel pUVar12;
        double dVar13;
        CronusSeasonObj GStack_b8;
        CronusSeasonObj GStack_a0;
        CronusSeasonObj GStack_88;
        TimeSpan TStack_70;
        TimeSpan TStack_68;

        pGVar3 = GameInfo.Instance;
        var auStack_d8 = pGVar3.mCronusSeasonInfo;
        iVar9 = auStack_d8.mEndTime;
        TStack_68 = ServerTimeInfo.TempGetRemainTimeSpan(iVar9);
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("common0043");
        pTVar4 = TableManager.Instance;
        KJBEPNIOLDN = pTVar4.GetDescription("common0044");
        pTVar4 = TableManager.Instance;
        ELOCFOGNIBA = pTVar4.GetDescription("common0045");
        pTVar4 = TableManager.Instance;
        BCAGOMIEDPN = pTVar4.GetDescription("common0046");
        dVar13 = TStack_68.Ticks;
        if ((dVar13) <= (0.0f))
        {
            this.SendInfoPkt();
        }
        else
        {
            iVar2 = Inlined.FUN_00fafb4c(TStack_68);
            pUVar12 = this.DGMOBEOLHIJ;
            if ((iVar2) < (1))
            {
                var t1 = Inlined.FUN_00fafb78(TStack_68);
                var t2 = Inlined.FUN_00fafbc0(TStack_68);
                var t3 = Inlined.FUN_00fafc08(TStack_68);
                pSVar5 = UtilityClass.StrFormat_5("{0}{3}{1}{4}{2}{5}", t1, t2, t3, KJBEPNIOLDN, ELOCFOGNIBA, BCAGOMIEDPN);
                pUVar12.text = pSVar5;
            }
            else
            {
                var t1 = Inlined.FUN_00fafb4c(TStack_68);
                var t2 = Inlined.FUN_00fafb78(TStack_68);
                var t3 = Inlined.FUN_00fafbc0(TStack_68);
                pSVar5 = UtilityClass.StrFormat_5("{0}{3}{1}{4}{2}{5}", t1, t2, t3, pSVar5, KJBEPNIOLDN, ELOCFOGNIBA);
                pUVar12.text = pSVar5;
            }
            pGVar3 = GameInfo.Instance;
            GStack_88 = pGVar3.mCronusSeasonInfo;
            pGVar3 = GameInfo.Instance;
            GStack_a0 = pGVar3.mCronusSeasonInfo;
            iVar9 = ServerTimeInfo.TempGetUnixTimeStamp();
            pGVar3 = GameInfo.Instance;
            GStack_b8 = pGVar3.mCronusSeasonInfo;
            this.FCEPKBDPGMM.Set(((iVar9) - (GStack_b8.mStartTime)) / (float)((GStack_88.mEndTime) - (GStack_a0.mStartTime)), true);
            pGVar3 = GameInfo.Instance;
            IHPAGGKEFLD = this.CurrentGrade;
            var auStack_d8_00 = pGVar3.GetCronusRecordData((int)IHPAGGKEFLD);
            pGVar10 = this.KBDKFJDIPLP.gameObject;
            if ((auStack_d8_00.mReviveCount) < (1))
            {
                UtilityClass.SetActiveSafe(pGVar10, false);
                pGVar10 = this.GNCNEHKLGIK.gameObject;
                UtilityClass.SetActiveSafe(pGVar10, true);
                TStack_70 = ServerTimeInfo.TempGetRemainTimeSpan(auStack_d8_00.mReviveChargeTime);
                pUVar12 = this.HMNMJIBBJLN;
                var t1 = Inlined.FUN_00fafb78(TStack_70);
                var t2 = Inlined.FUN_00fafbc0(TStack_70);
                var t3 = Inlined.FUN_00fafc08(TStack_70);
                pSVar5 = UtilityClass.StrFormat_5("{0}{3}{1}{4}{2}{5}", t1, t2, t3, KJBEPNIOLDN, ELOCFOGNIBA, BCAGOMIEDPN);
                pUVar12.text = pSVar5;
            }
            else
            {
                UtilityClass.SetActiveSafe(pGVar10, true);
                pGVar10 = this.GNCNEHKLGIK.gameObject;
                UtilityClass.SetActiveSafe(pGVar10, false);
            }
        }
        return;
    }

    public void OnRewardAction()
    {
        bool bVar1;
        TableManager pTVar2;
        CommonMessageBox this_00;
        string NIALLLEJJJA;
        UIManager this_01;

        pTVar2 = TableManager.Instance;
        bVar1 = pTVar2.IsBlockedFunctionControlIntString("CronousDetail", "Reward");
        if (bVar1)
        {
            this_00 = CommonMessageBox.Instance;
            pTVar2 = TableManager.Instance;
            NIALLLEJJJA = pTVar2.GetDescription("common_msg0052");
            this_00.ShowOk(NIALLLEJJJA, string.Empty, string.Empty, null);
            return;
        }
        if ((this.ENOHKIKLFBK) != (false))
        {
            return;
        }
        this.SetParticleObjects(false);
        this_01 = UIManager.Instance;
        this_01.CreateSubUI(UIManager.eSUB_UI.UI_Cronous_RewardPopup);
        return;
    }

    public void OnRisenAction()
    {
        bool bVar1;
        TableManager pTVar2;
        CommonMessageBox this_00;
        string pSVar3;

        pTVar2 = TableManager.Instance;
        bVar1 = pTVar2.IsBlockedFunctionControlIntString("CronousDetail", "Risen");
        if (bVar1)
        {
            this_00 = CommonMessageBox.Instance;
            pTVar2 = TableManager.Instance;
            pSVar3 = pTVar2.GetDescription("common_msg0052");
            this_00.ShowOk(pSVar3, string.Empty, string.Empty, null);
            return;
        }
        if ((this.ENOHKIKLFBK) != (false))
        {
            return;
        }
        pTVar2 = TableManager.Instance;
        pSVar3 = pTVar2.GetDescription("cronous_tower_txt_26");
        this.ShowCommonMsgYes(pSVar3, () =>
        {
            bool bVar1;
            CRONUS_GRADE IHPAGGKEFLD;
            UserInfo this_00;
            TableManager this_01;
            string NNAHIDHNOAG;

            this_00 = UserInfo.Instance;
            IHPAGGKEFLD = this.CurrentGrade;
            bVar1 = this_00.IsExistCronousDie(IHPAGGKEFLD);
            if (bVar1)
            {
                this.SendRevivePkt();
                return;
            }
            this_01 = TableManager.Instance;
            NNAHIDHNOAG = this_01.GetDescription("cronous_tower_txt_22");
            this.ShowCommonMsgOk(NNAHIDHNOAG, null, string.Empty);
            return;
        });
        return;
    }

    public void ShowCommonMsgYes(string NNAHIDHNOAG, Action HPKAGJKGDMC)
    {
        CommonMessageBox this_01;
        
        var action = HPKAGJKGDMC;
        this.SetParticleObjects(false);
        this_01 = CommonMessageBox.Instance;
        this_01.ShowYesNo(NNAHIDHNOAG, string.Empty, string.Empty, (UI_MessageBox.Action JPJMAICOPIE) =>
        {
            this.SetParticleObjects(true);
            if (((JPJMAICOPIE) == (UI_MessageBox.Action.Yes)) && ((action) != (null)))
            {
                action.Invoke();
                return;
            }
            return;
        });
        return;
    }

    public void SendClearInfoPkt()
    {
        CRONUS_GRADE IHPAGGKEFLD;
        int iVar1;
        GameInfo this_00;
        NetworkManager this_01;
        HttpData_CronusClearInfo this_02;
        StageStr GStack_158;
        CronusRecordObj GStack_60;

        this_00 = GameInfo.Instance;
        IHPAGGKEFLD = this.CurrentGrade;
        GStack_60 = this_00.GetCronusRecordData((int)IHPAGGKEFLD);
        iVar1 = this.GLDIOJMJLAC.Count;
        iVar1 = Mathf.Min(GStack_60.mCurrentFloor, (iVar1) + (-(1)));
        this_01 = NetworkManager.Instance;
        GStack_158 = this.GLDIOJMJLAC[iVar1];
        this_02 = new(GStack_158.mID);
        this_01.SendPacket<HttpData_CronusClearInfo>(this_02, this.ReceiveResult_ClearInfo, true);
        return;
    }

    public void ReceiveResult_ClearInfo(Dictionary<string, object> GDCDAPAAKAG)
    {
        bool bVar2;
        GameInfo pGVar3;
        List<object> pLVar4;
        UIManager this_00;

        bVar2 = GDCDAPAAKAG.ContainsKey("character_rank_list");
        if (bVar2)
        {
            pGVar3 = GameInfo.Instance;
            pLVar4 = GDCDAPAAKAG["character_rank_list"] as List<object>;
            pGVar3.SetCharacterRankList(pLVar4);
        }
        bVar2 = GDCDAPAAKAG.ContainsKey("cronus_season_hidden_list");
        if (bVar2)
        {
            pGVar3 = GameInfo.Instance;
            pLVar4 = GDCDAPAAKAG["cronus_season_hidden_list"] as List<object>;
            pGVar3.SetCronusSeasonHiddenList(pLVar4);
        }
        this.SetParticleObjects(false);
        this_00 = UIManager.Instance;
        if ((this_00) != (null))
        {
            this_00.CreateSubUI(UIManager.eSUB_UI.UI_Cronous_TacticsInfoPopup);
            return;
        }
    }

    public void SendRevivePkt()
    {
        CRONUS_GRADE IHPAGGKEFLD;
        NetworkManager this_00;
        HttpData_CronusRevive BMNGCPCMGPJ;

        this_00 = NetworkManager.Instance;
        IHPAGGKEFLD = this.CurrentGrade;
        BMNGCPCMGPJ = new((int)IHPAGGKEFLD);
        this_00.SendPacket<HttpData_CronusRevive>(BMNGCPCMGPJ, this.ReceiveResult_Revive, true);
        return;
    }

    public void ReceiveResult_Revive(Dictionary<string, object> GDCDAPAAKAG)
    {
        GameInfo this_00;
        Dictionary<string, object> HHHAAPFAKPI;
        UserInfo this_01;
        TableManager this_02;
        string NNAHIDHNOAG;

        this_00 = GameInfo.Instance;
        HHHAAPFAKPI = GDCDAPAAKAG["cronus_record"] as Dictionary<string, object>;
        this_00.SetCronusRecordData(HHHAAPFAKPI);
        this_01 = UserInfo.Instance;
        var method_00 = GDCDAPAAKAG["char_list"] as List<object>;
        this_01.ReviveCharacterList(method_00);
        this.SetSeason();
        this_02 = TableManager.Instance;
        if ((this_02) != (null))
        {
            NNAHIDHNOAG = this_02.GetDescription("cronous_tower_txt_21");
            this.ShowCommonMsgOk(NNAHIDHNOAG, null, string.Empty);
            return;
        }
    }

    public void SetReady()
    {
        this.AGCGLHHNGCP = true;
        if ((this.HNKKLLAIMLE) != (false))
        {
            this.ShowReadyUI();
            return;
        }
        return;
    }

    public IEnumerator TimeRoutine()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        int iVar1;
        bool bVar2;
        WaitForSeconds pWVar3;
        UI_Cronous this_00;

        while (true)
        {
            iVar1 = -(1);
            if ((DKPPOLODFOJ) < (2))
            {
                this_00 = this;
                DKPPOLODFOJ = -(1);
                if ((this_00.AOLAGCODDJP) == (false))
                {
                    pWVar3 = null;
                    iVar1 = 2;
                }
                else
                {
                    this_00.SetTimeCheckUI();
                    pWVar3 = this_00.OGDDBFNNNHG;
                    iVar1 = 1;
                }
                HNDLHAEMIJF = pWVar3;
                bVar2 = true;
            }
            else
            {
                bVar2 = false;
                if ((DKPPOLODFOJ) != (2))
                {
                    yield break;
                }
            }
            DKPPOLODFOJ = iVar1;
            if (bVar2) { yield return HNDLHAEMIJF; continue; } else { yield break; }
        }
    }

    public void SettingChatBar()
    {
        bool bVar2;
        UIManager pUVar3;
        UI_ChatBar this_00;
        Transform pTVar4;

        pUVar3 = UIManager.Instance;
        this_00 = pUVar3.GetSubUI(UIManager.eSUB_UI.UI_ChatBar) as UI_ChatBar;
        bVar2 = this_00 == null;
        if (bVar2)
        {
            pUVar3 = UIManager.Instance;
            this_00 = pUVar3.CreateSubUI(UIManager.eSUB_UI.UI_ChatBar) as UI_ChatBar;
        }
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Group_Top/Btn_chat");
        if ((this_00) != (null))
        {
            this_00.Init_1(pTVar4, UI_ChatBar.eCHAT_TYPE.TYPE_C);
            return;
        }
    }
}