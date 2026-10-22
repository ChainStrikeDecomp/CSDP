using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static EventDelegate;
using static GameDefine;
using static Goto.ToMove;

public class UI_CommunityFriendSlot : MonoBehaviour
{
    private Transform JJMOAMBLDHO;
    private GameObject GHHPEPIBDJO;
    private GameObject HFELHHHAFNI;
    private GameObject ACIGKDONFAA;
    private GameObject MBPHBCPFCAD;
    private GameObject NMKENJNFOME;
    private UIInput KGPHHEINDOJ;
    private UISprite PMMKEBLHHKF;
    private GameObject GPIMHELMBHM;
    private UILabel CCGHCMPMKIJ;
    private UILabel HEIFFHAIKFH;
    private UILabel GNIEMJKPAKG;
    private GameObject FODGJCCCPHP;
    private UILabel IIOEBIFEMOM;
    private UILabel HDMLELLKAMG;
    private UILabel BHEAJHLPMPA;
    private GameObject[] PPNHHHGBGOM;
    private UISprite[] FEFJCKMMJMP;
    private UILabel[] ECMEGLFJJDD;
    private UILabel[] LFDHHNFOIIA;
    private GameObject IGFEGLDEJHF;
    private GameObject IAJNHFMNHHI;
    private GameObject BGBBGEAPLNB;
    private GameObject KFFAOGONPDH;
    private GameObject MHMLKJGAJBK;
    private GameObject BAOLJIALAFD;
    private UIButton[] IKCFBNIFKIA;
    private UIButton NGGKPDOJPIP;
    private UIToggle BAPCFOGPCCI;
    private UIButton[] GOJHBIFNJGJ;
    private UIButton JCPPCIKAJKM;
    private UIToggle AKJMOMDEOFE;
    private UIButton[] HKPKMKNOBHP;
    private UIButton[] PEFCLJLBPBB;
    private GameObject APMGFJKCNNK;
    private GameObject AOFJHHNPNAL;
    private UILabel DCFJNKBFGNJ;
    private UILabel JCKLJHLONOH;
    private UILabel KGFFCMGMMFC;
    private UILabel KBLGGBLPGDG;
    private GameDefine.FriendObj _JEOICOLDJFO_k__BackingField;
    private bool HCECBNAGDAI;
    private UI_Community KPOHJPCKGGA;
    private int PBPGMLGEAFP;

    public void Awake()
    {
        bool bVar2;
        int iVar3;
        Transform pTVar4;
        GameObject pGVar5;
        UIInput pUVar6;
        UISprite pUVar7;
        UILabel pUVar8;
        GameObject[] pGVar9;
        UISprite[] pUVar12;
        UILabel[] pUVar13;
        UIButton[] pUVar14;
        UIButton pUVar15;
        RealTimePvPManager this_00;
        List<RealTimePvpOpenTimeInfo> this_01;
        UIToggle pUVar16;
        UIManager this_02;
        UI_Community pUVar17;
        TableManager pTVar18;
        string pSVar19;

        pTVar4 = this.transform;
        this.JJMOAMBLDHO = pTVar4;
        pTVar4 = pTVar4.Find("Bar1");
        pGVar5 = pTVar4.gameObject;
        this.GHHPEPIBDJO = pGVar5;
        pTVar4 = this.JJMOAMBLDHO.Find("Search");
        pGVar5 = pTVar4.gameObject;
        this.HFELHHHAFNI = pGVar5;
        pTVar4 = this.JJMOAMBLDHO.Find("No_Request");
        pGVar5 = pTVar4.gameObject;
        this.ACIGKDONFAA = pGVar5;
        pTVar4 = this.JJMOAMBLDHO.Find("Recommend");
        pGVar5 = pTVar4.gameObject;
        this.MBPHBCPFCAD = pGVar5;
        pTVar4 = this.JJMOAMBLDHO.Find("Item");
        pGVar5 = pTVar4.gameObject;
        this.NMKENJNFOME = pGVar5;
        pTVar4 = this.JJMOAMBLDHO.Find("Search/Text_Box/Label");
        pUVar6 = pTVar4.GetComponent<UIInput>();
        this.KGPHHEINDOJ = pUVar6;
        pUVar6.selectAllTextOnFocus = false;
        this.HCECBNAGDAI = false;
        pTVar4 = this.JJMOAMBLDHO.Find("Item/Profile/Image");
        pUVar7 = pTVar4.GetComponent<UISprite>();
        this.PMMKEBLHHKF = pUVar7;
        pTVar4 = this.JJMOAMBLDHO.Find("Item/Lv_Friend");
        pGVar5 = pTVar4.gameObject;
        this.GPIMHELMBHM = pGVar5;
        pTVar4 = this.JJMOAMBLDHO.Find("Item/Lv_Friend/Label_Name");
        pUVar8 = pTVar4.GetComponent<UILabel>();
        this.CCGHCMPMKIJ = pUVar8;
        pTVar4 = this.JJMOAMBLDHO.Find("Item/Lv_Friend/Label_Online");
        pUVar8 = pTVar4.GetComponent<UILabel>();
        this.HEIFFHAIKFH = pUVar8;
        pTVar4 = this.JJMOAMBLDHO.Find("Item/Lv_Friend/Label_Last");
        pUVar8 = pTVar4.GetComponent<UILabel>();
        this.GNIEMJKPAKG = pUVar8;
        pTVar4 = this.JJMOAMBLDHO.Find("Item/Lv_Other");
        pGVar5 = pTVar4.gameObject;
        this.FODGJCCCPHP = pGVar5;
        pTVar4 = this.JJMOAMBLDHO.Find("Item/Lv_Other/Label_Name");
        pUVar8 = pTVar4.GetComponent<UILabel>();
        this.IIOEBIFEMOM = pUVar8;
        pTVar4 = this.JJMOAMBLDHO.Find("Item/Lv_Other/Label_Online");
        bVar2 = pTVar4 != null;
        if (bVar2)
        {
            pTVar4 = this.JJMOAMBLDHO.Find("Item/Lv_Other/Label_Online");
            pUVar8 = pTVar4.GetComponent<UILabel>();
            this.HDMLELLKAMG = pUVar8;
        }
        pTVar4 = this.JJMOAMBLDHO.Find("Item/Lv_Other/Label_Last");
        bVar2 = pTVar4 != null;
        if (bVar2)
        {
            pTVar4 = this.JJMOAMBLDHO.Find("Item/Lv_Other/Label_Last");
            pUVar8 = pTVar4.GetComponent<UILabel>();
            this.BHEAJHLPMPA = pUVar8;
        }
        pTVar4 = this.JJMOAMBLDHO.Find("Item/Lv_Friend/Label_GuildName_Empty");
        pUVar8 = pTVar4.GetComponent<UILabel>();
        this.DCFJNKBFGNJ = pUVar8;
        pTVar4 = this.JJMOAMBLDHO.Find("Item/Lv_Friend/Label_GuildName");
        pUVar8 = pTVar4.GetComponent<UILabel>();
        this.JCKLJHLONOH = pUVar8;
        pTVar4 = this.JJMOAMBLDHO.Find("Item/Lv_Other/Label_GuildName_Empty");
        pUVar8 = pTVar4.GetComponent<UILabel>();
        this.KGFFCMGMMFC = pUVar8;
        pTVar4 = this.JJMOAMBLDHO.Find("Item/Lv_Other/Label_GuildName");
        pUVar8 = pTVar4.GetComponent<UILabel>();
        this.KBLGGBLPGDG = pUVar8;
        pGVar9 = new GameObject[2];
        pTVar4 = this.JJMOAMBLDHO.Find("Item/LeagueLeft");
        pGVar5 = pTVar4.gameObject;
        pGVar9[0] = pGVar5;
        pTVar4 = this.JJMOAMBLDHO.Find("Item/LeagueRight");
        pGVar5 = pTVar4.gameObject;
        pGVar9[1] = pGVar5;
        this.PPNHHHGBGOM = pGVar9;
        pUVar12 = new UISprite[2];
        pTVar4 = this.JJMOAMBLDHO.Find("Item/LeagueLeft/Icon_Rank");
        pUVar7 = pTVar4.GetComponent<UISprite>();
        pUVar12[0] = pUVar7;
        pTVar4 = this.JJMOAMBLDHO.Find("Item/LeagueRight/Icon_Rank");
        pUVar7 = pTVar4.GetComponent<UISprite>();
        pUVar12[1] = pUVar7;
        this.FEFJCKMMJMP = pUVar12;
        pUVar13 = new UILabel[2];
        pTVar4 = this.JJMOAMBLDHO.Find("Item/LeagueLeft/Label_Class");
        pUVar8 = pTVar4.GetComponent<UILabel>();
        pUVar13[0] = pUVar8;
        pTVar4 = this.JJMOAMBLDHO.Find("Item/LeagueRight/Label_Class");
        pUVar8 = pTVar4.GetComponent<UILabel>();
        pUVar13[1] = pUVar8;
        this.ECMEGLFJJDD = pUVar13;
        pUVar13 = new UILabel[2];
        pTVar4 = this.JJMOAMBLDHO.Find("Item/LeagueLeft/Label_Num");
        pUVar8 = pTVar4.GetComponent<UILabel>();
        pUVar13[0] = pUVar8;
        pTVar4 = this.JJMOAMBLDHO.Find("Item/LeagueRight/Label_Num");
        pUVar8 = pTVar4.GetComponent<UILabel>();
        pUVar13[1] = pUVar8;
        this.LFDHHNFOIIA = pUVar13;
        pTVar4 = this.JJMOAMBLDHO.Find("Item/Btn_Friend");
        pGVar5 = pTVar4.gameObject;
        this.IGFEGLDEJHF = pGVar5;
        pTVar4 = this.JJMOAMBLDHO.Find("Item/Btn_Remove");
        pGVar5 = pTVar4.gameObject;
        this.IAJNHFMNHHI = pGVar5;
        pTVar4 = this.JJMOAMBLDHO.Find("Item/Btn_Request");
        pGVar5 = pTVar4.gameObject;
        this.BGBBGEAPLNB = pGVar5;
        pTVar4 = this.JJMOAMBLDHO.Find("Item/Btn_Refuse");
        pGVar5 = pTVar4.gameObject;
        this.KFFAOGONPDH = pGVar5;
        pTVar4 = this.JJMOAMBLDHO.Find("Item/Btn_Add");
        pGVar5 = pTVar4.gameObject;
        this.MHMLKJGAJBK = pGVar5;
        pTVar4 = this.JJMOAMBLDHO.Find("Item/Btn_Cancel");
        pGVar5 = pTVar4.gameObject;
        this.BAOLJIALAFD = pGVar5;
        pUVar14 = new UIButton[3];
        pTVar4 = this.JJMOAMBLDHO.Find("Item/Btn_Friend/Btn_Gift");
        pUVar15 = pTVar4.GetComponent<UIButton>();
        pUVar14[0] = pUVar15;
        pTVar4 = this.JJMOAMBLDHO.Find("Item/Btn_Friend/Btn_visit");
        pUVar15 = pTVar4.GetComponent<UIButton>();
        pUVar14[1] = pUVar15;
        pTVar4 = this.JJMOAMBLDHO.Find("Item/Btn_Friend/Btn_Battle");
        pUVar15 = pTVar4.GetComponent<UIButton>();
        pUVar14[2] = pUVar15;
        this.IKCFBNIFKIA = pUVar14;
        pTVar4 = this.JJMOAMBLDHO.Find("Item/Btn_Friend/Btn_Gift/Disable");
        pGVar5 = pTVar4.gameObject;
        this.APMGFJKCNNK = pGVar5;
        pTVar4 = this.JJMOAMBLDHO.Find("Item/Btn_Friend/Btn_Battle/Disable");
        pGVar5 = pTVar4.gameObject;
        this.AOFJHHNPNAL = pGVar5;
        this_00 = RealTimePvPManager.Instance;
        this_01 = this_00.GetListOpenTimeInfo();
        iVar3 = this_01.Count;
        if ((iVar3) < (1))
        {
            pUVar14 = this.IKCFBNIFKIA;
            pGVar5 = pUVar14[2].gameObject;
            UtilityClass.SetActiveSafe(pGVar5, false);
        }
        pTVar4 = this.JJMOAMBLDHO.Find("Item/Btn_Remove/Btn");
        pUVar15 = pTVar4.GetComponent<UIButton>();
        this.NGGKPDOJPIP = pUVar15;
        pTVar4 = this.JJMOAMBLDHO.Find("Item/Btn_Remove/Toggle_Check");
        pUVar16 = pTVar4.GetComponent<UIToggle>();
        this.BAPCFOGPCCI = pUVar16;
        pUVar14 = new UIButton[2];
        pTVar4 = this.JJMOAMBLDHO.Find("Item/Btn_Request/Btn_Ok");
        pUVar15 = pTVar4.GetComponent<UIButton>();
        pUVar14[0] = pUVar15;
        pTVar4 = this.JJMOAMBLDHO.Find("Item/Btn_Request/Btn_visit");
        pUVar15 = pTVar4.GetComponent<UIButton>();
        pUVar14[1] = pUVar15;
        this.GOJHBIFNJGJ = pUVar14;
        pTVar4 = this.JJMOAMBLDHO.Find("Item/Btn_Refuse/Btn");
        pUVar15 = pTVar4.GetComponent<UIButton>();
        this.JCPPCIKAJKM = pUVar15;
        pTVar4 = this.JJMOAMBLDHO.Find("Item/Btn_Refuse/Toggle_Check");
        pUVar16 = pTVar4.GetComponent<UIToggle>();
        this.AKJMOMDEOFE = pUVar16;
        pUVar14 = new UIButton[2];
        pTVar4 = this.JJMOAMBLDHO.Find("Item/Btn_Add/Btn_Gift");
        pUVar15 = pTVar4.GetComponent<UIButton>();
        pUVar14[0] = pUVar15;
        pTVar4 = this.JJMOAMBLDHO.Find("Item/Btn_Add/Btn_visit");
        pUVar15 = pTVar4.GetComponent<UIButton>();
        pUVar14[1] = pUVar15;
        this.HKPKMKNOBHP = pUVar14;
        pUVar14 = new UIButton[2];
        pTVar4 = this.JJMOAMBLDHO.Find("Item/Btn_Cancel/Btn_Gift");
        pUVar15 = pTVar4.GetComponent<UIButton>();
        pUVar14[0] = pUVar15;
        pTVar4 = this.JJMOAMBLDHO.Find("Item/Btn_Cancel/Btn_visit");
        pUVar15 = pTVar4.GetComponent<UIButton>();
        pUVar14[1] = pUVar15;
        this.PEFCLJLBPBB = pUVar14;
        this_02 = UIManager.Instance;
        pUVar17 = this_02.GetSubUI(UIManager.eSUB_UI.UI_Community) as UI_Community;
        this.KPOHJPCKGGA = pUVar17;
        pTVar4 = this.JJMOAMBLDHO.Find("Search/Title_bg/Icon/Label");
        pUVar8 = pTVar4.GetComponent<UILabel>();
        pTVar18 = TableManager.Instance;
        pSVar19 = pTVar18.GetDescription("chat_default_006");
        pUVar8.text = pSVar19;
        pTVar4 = this.JJMOAMBLDHO.Find("No_Request");
        pUVar8 = pTVar4.GetComponent<UILabel>();
        pTVar18 = TableManager.Instance;
        pSVar19 = pTVar18.GetDescription("friend_request_not_exist");
        pUVar8.text = pSVar19;
        pTVar4 = this.JJMOAMBLDHO.Find("Recommend/Title_bg/Icon/Label");
        pUVar8 = pTVar4.GetComponent<UILabel>();
        pTVar18 = TableManager.Instance;
        pSVar19 = pTVar18.GetDescription("friend_default_015");
        pUVar8.text = pSVar19;
        pTVar4 = this.JJMOAMBLDHO.Find("Item/Btn_Friend/Btn_visit/Background/Label");
        pUVar8 = pTVar4.GetComponent<UILabel>();
        pTVar18 = TableManager.Instance;
        pSVar19 = pTVar18.GetDescription("friend_default_007");
        pUVar8.text = pSVar19;
        pTVar4 = this.JJMOAMBLDHO.Find("Item/Btn_Friend/Btn_Gift/Background/Label");
        pUVar8 = pTVar4.GetComponent<UILabel>();
        pTVar18 = TableManager.Instance;
        pSVar19 = pTVar18.GetDescription("friend_default_006");
        pUVar8.text = pSVar19;
        pTVar4 = this.JJMOAMBLDHO.Find("Item/Btn_Friend/Btn_Battle/Background/Label");
        pUVar8 = pTVar4.GetComponent<UILabel>();
        pTVar18 = TableManager.Instance;
        pSVar19 = pTVar18.GetDescription("rankgame_0002");
        pUVar8.text = pSVar19;
        pTVar4 = this.JJMOAMBLDHO.Find("Item/Btn_Remove/Btn/Background/Label");
        pUVar8 = pTVar4.GetComponent<UILabel>();
        pTVar18 = TableManager.Instance;
        pSVar19 = pTVar18.GetDescription("friend_default_016");
        pUVar8.text = pSVar19;
        pTVar4 = this.JJMOAMBLDHO.Find("Item/Btn_Request/Btn_visit/Background/Label");
        pUVar8 = pTVar4.GetComponent<UILabel>();
        pTVar18 = TableManager.Instance;
        pSVar19 = pTVar18.GetDescription("friend_default_007");
        pUVar8.text = pSVar19;
        if ((this.JJMOAMBLDHO) != (null))
        {
            pTVar4 = this.JJMOAMBLDHO.Find("Item/Btn_Request/Btn_Ok/Background/Label");
            pUVar8 = pTVar4.GetComponent<UILabel>();
            pTVar18 = TableManager.Instance;
            pSVar19 = pTVar18.GetDescription("friend_default_014");
            pUVar8.text = pSVar19;
            pTVar4 = this.JJMOAMBLDHO.Find("Item/Btn_Refuse/Btn/Background/Label");
            pUVar8 = pTVar4.GetComponent<UILabel>();
            pTVar18 = TableManager.Instance;
            pSVar19 = pTVar18.GetDescription("friend_default_017");
            pUVar8.text = pSVar19;
            pTVar4 = this.JJMOAMBLDHO.Find("Item/Btn_Add/Btn_visit/Background/Label");
            pUVar8 = pTVar4.GetComponent<UILabel>();
            pTVar18 = TableManager.Instance;
            pSVar19 = pTVar18.GetDescription("friend_default_007");
            pUVar8.text = pSVar19;
            pTVar4 = this.JJMOAMBLDHO.Find("Item/Btn_Add/Btn_Gift/Background/Label");
            pUVar8 = pTVar4.GetComponent<UILabel>();
            pTVar18 = TableManager.Instance;
            pSVar19 = pTVar18.GetDescription("friend_default_008");
            pUVar8.text = pSVar19;
            if ((this.JJMOAMBLDHO) != (null))
            {
                pTVar4 = this.JJMOAMBLDHO.Find("Item/Btn_Cancel/Btn_visit/Background/Label");
                pUVar8 = pTVar4.GetComponent<UILabel>();
                pTVar18 = TableManager.Instance;
                pSVar19 = pTVar18.GetDescription("friend_default_007");
                pUVar8.text = pSVar19;
                pTVar4 = this.JJMOAMBLDHO.Find("Item/Btn_Cancel/Btn_Gift/Background/Label");
                pUVar8 = pTVar4.GetComponent<UILabel>();
                pTVar18 = TableManager.Instance;
                pSVar19 = pTVar18.GetDescription("friend_default_009");
                pUVar8.text = pSVar19;
                if ((this.DCFJNKBFGNJ) != (null))
                {
                    this.DCFJNKBFGNJ.text = string.Empty;
                    if ((this.KGFFCMGMMFC) != (null))
                    {
                        this.KGFFCMGMMFC.text = string.Empty;
                        return;
                    }
                }
            }
        }
    }

    public void Update()
    {
        bool bVar1;

        if ((this.HCECBNAGDAI) != (false))
        {
            bVar1 = this.KGPHHEINDOJ.isSelected;
            if (bVar1)
            {
                this.HCECBNAGDAI = false;
                this.KGPHHEINDOJ.value = String.Empty;
                return;
            }
        }
        return;
    }

    public void SetItem(UI_Community.FriendTabType OMFLOJFMKNO, bool EPGDIIJDEPJ, FriendObj PHCIOFDAIAM, int PPKALMHACFN, int NPHNLACHIPH)
    {
        FriendObj pGVar1;
        int piVar2;
        int AKHHOHBLDIO;
        int uVar4;
        bool LNENGBAHBKI;
        bool LNENGBAHBKI_00;
        bool bVar5;
        int iVar8;
        int iVar9;
        string pSVar11;
        TableManager pTVar12;
        TableManager this_00;
        GameObject[] pGVar18;
        UILabel[] pUVar19;
        UISprite[] pUVar20;
        long iVar21;
        UI_Community x;
        List<bool> pLVar22;
        UIButton[] pUVar23;
        UIButton pUVar24;
        GameObject pGVar25;
        UIToggle pUVar26;
        List<EventDelegate> pLVar27;
        UISprite pUVar28;
        UILabel pUVar29;
        PvpGrade GStack_120;
        PvpGrade GStack_f8;
        TimeSpan TStack_d0;
        TimeSpan TStack_c8;

        bVar5 = this == null;
        if (bVar5)
        {
            return;
        }
        this.PBPGMLGEAFP = NPHNLACHIPH;
        pGVar25 = this.GHHPEPIBDJO;
        UtilityClass.SetActiveSafe(pGVar25, true);
        UtilityClass.SetActiveSafe(this.HFELHHHAFNI, false);
        UtilityClass.SetActiveSafe(this.ACIGKDONFAA, false);
        UtilityClass.SetActiveSafe(this.MBPHBCPFCAD, false);
        UtilityClass.SetActiveSafe(this.NMKENJNFOME, true);
        pGVar1 = PHCIOFDAIAM;
        this._JEOICOLDJFO_k__BackingField = pGVar1;
        iVar9 = this._JEOICOLDJFO_k__BackingField.mRepresentativeCharId;
        pUVar28 = this.PMMKEBLHHKF;
        AKHHOHBLDIO = this._JEOICOLDJFO_k__BackingField.mRepresentativeCostumeId;
        UIUtilityClass.SetSprite_RepresentativeCharacter(iVar9, pUVar28, AKHHOHBLDIO);
        LNENGBAHBKI_00 = (OMFLOJFMKNO) == (UI_Community.FriendTabType.FriendList);
        UtilityClass.SetActiveSafe(this.GPIMHELMBHM, LNENGBAHBKI_00);
        UtilityClass.SetActiveSafe(this.FODGJCCCPHP, !(LNENGBAHBKI_00));
        pGVar18 = this.PPNHHHGBGOM;
        bVar5 = OMFLOJFMKNO == UI_Community.FriendTabType.ReceiveRequest || OMFLOJFMKNO == UI_Community.FriendTabType.AddFriend;
        pGVar25 = pGVar18[0];
        LNENGBAHBKI = (bVar5) || ((LNENGBAHBKI_00) && (EPGDIIJDEPJ));
        uVar4 = LNENGBAHBKI ? 1 : 0;
        UtilityClass.SetActiveSafe(pGVar25, (!(bVar5)) && ((!(LNENGBAHBKI_00)) || (!(EPGDIIJDEPJ))));
        pGVar18 = this.PPNHHHGBGOM;
        UtilityClass.SetActiveSafe(pGVar18[1], LNENGBAHBKI);
        pUVar19 = this.LFDHHNFOIIA;
        pUVar29 = pUVar19[uVar4];
        piVar2 = PHCIOFDAIAM.mScore;
        pSVar11 = Inlined.FUN_024e6208(piVar2, "N0");
        pUVar29.text = pSVar11;
        pUVar19 = this.ECMEGLFJJDD;
        pUVar29 = pUVar19[uVar4];
        pTVar12 = TableManager.Instance;
        this_00 = TableManager.Instance;
        GStack_f8 = this_00.GetPvpGradeByScore(PVP_GRADE_TYPE.PVP, piVar2);
        pSVar11 = pTVar12.GetDescription(GStack_f8.mDescription);
        pUVar29.text = pSVar11;
        pUVar20 = this.FEFJCKMMJMP;
        pUVar28 = pUVar20[uVar4];
        pTVar12 = TableManager.Instance;
        GStack_120 = pTVar12.GetPvpGradeByScore(PVP_GRADE_TYPE.PVP, piVar2);
        pSVar11 = UIUtilityClass.GetSpriteName_PvpGrade(GStack_120.mPvp_grade);
        pUVar28.spriteName = pSVar11;
        bVar5 = this.GPIMHELMBHM.activeSelf;
        if (bVar5)
        {
            pTVar12 = TableManager.Instance;
            pSVar11 = pTVar12.GetDescription("battleready0021");
            pSVar11 = UtilityClass.StrFormat(pSVar11, this._JEOICOLDJFO_k__BackingField.mLevel);
            pUVar29 = this.CCGHCMPMKIJ;
            var auStack_c0 = this._JEOICOLDJFO_k__BackingField;
            var pOVar14 = Inlined.FUN_01a26d10(auStack_c0);
            pSVar11 = UtilityClass.StrFormat_1("{0} {1}", pSVar11, pOVar14);
            pUVar29.text = pSVar11;
            pGVar25 = this.HEIFFHAIKFH.gameObject;
            UtilityClass.SetActiveSafe(pGVar25, PPKALMHACFN >= 0);
            pGVar25 = this.GNIEMJKPAKG.gameObject;
            UtilityClass.SetActiveSafe(pGVar25, PPKALMHACFN < 0);
            var GStack_f8_00 = 0;
            if ((PPKALMHACFN) < (0))
            {
                iVar21 = this._JEOICOLDJFO_k__BackingField.mLastLoginTime;
                TStack_c8 = ServerTimeInfo.TempGetLastTimeSpan(iVar21);
                iVar8 = Inlined.FUN_00fafb4c(TStack_c8);
                pUVar29 = this.GNIEMJKPAKG;
                if ((iVar8) < (1))
                {
                    pTVar12 = TableManager.Instance;
                    pSVar11 = pTVar12.GetDescription("friend_default_010");
                    iVar8 = Inlined.FUN_00fafb78(TStack_c8);
                    if ((iVar8) < (1))
                    {
                        GStack_f8_00 = 1;
                    }
                    else
                    {
                        GStack_f8_00 = Inlined.FUN_00fafb78(TStack_c8);
                    }
                }
                else
                {
                    pTVar12 = TableManager.Instance;
                    pSVar11 = pTVar12.GetDescription("friend_default_011");
                    GStack_f8_00 = Inlined.FUN_00fafb4c(TStack_c8);
                }
            }
            else
            {
                pUVar29 = this.HEIFFHAIKFH;
                pTVar12 = TableManager.Instance;
                pSVar11 = pTVar12.GetDescription("friend_default_012");
                GStack_f8_00 = PPKALMHACFN;
            }
            pSVar11 = UtilityClass.StrFormat(pSVar11, GStack_f8_00);
            pUVar29.text = pSVar11;
        }
        else
        {
            pTVar12 = TableManager.Instance;
            pSVar11 = pTVar12.GetDescription("battleready0021");
            pSVar11 = UtilityClass.StrFormat(pSVar11, this._JEOICOLDJFO_k__BackingField.mLevel);
            pUVar29 = this.IIOEBIFEMOM;
            var auStack_c0 = this._JEOICOLDJFO_k__BackingField;
            var pOVar14 = Inlined.FUN_01a26d10(auStack_c0);
            pSVar11 = UtilityClass.StrFormat_1("{0} {1}", pSVar11, pOVar14);
            pUVar29.text = pSVar11;
            pUVar29 = this.HDMLELLKAMG;
            bVar5 = pUVar29 != null;
            if (bVar5)
            {
                pUVar29 = this.BHEAJHLPMPA;
                bVar5 = pUVar29 != null;
                if (bVar5)
                {
                    pGVar25 = this.HDMLELLKAMG.gameObject;
                    UtilityClass.SetActiveSafe(pGVar25, PPKALMHACFN >= 0);
                    pGVar25 = this.BHEAJHLPMPA.gameObject;
                    UtilityClass.SetActiveSafe(pGVar25, PPKALMHACFN < 0);
                    var GStack_f8_00 = 0;
                    if ((PPKALMHACFN) < (0))
                    {
                        iVar21 = this._JEOICOLDJFO_k__BackingField.mLastLoginTime;
                        TStack_d0 = ServerTimeInfo.TempGetLastTimeSpan(iVar21);
                        iVar8 = Inlined.FUN_00fafb4c(TStack_d0);
                        pUVar29 = this.BHEAJHLPMPA;
                        if ((iVar8) < (1))
                        {
                            pTVar12 = TableManager.Instance;
                            pSVar11 = pTVar12.GetDescription("friend_default_010");
                            iVar8 = Inlined.FUN_00fafb78(TStack_d0);
                            if ((iVar8) < (1))
                            {
                                GStack_f8_00 = 1;
                            }
                            else
                            {
                                GStack_f8_00 = Inlined.FUN_00fafb78(TStack_d0);
                            }
                        }
                        else
                        {
                            pTVar12 = TableManager.Instance;
                            pSVar11 = pTVar12.GetDescription("friend_default_011");
                            GStack_f8_00 = Inlined.FUN_00fafb4c(TStack_d0);
                        }
                    }
                    else
                    {
                        pUVar29 = this.HDMLELLKAMG;
                        pTVar12 = TableManager.Instance;
                        pSVar11 = pTVar12.GetDescription("friend_default_012");
                        GStack_f8_00 = PPKALMHACFN;
                    }
                    pSVar11 = UtilityClass.StrFormat(pSVar11, GStack_f8_00);
                    pUVar29.text = pSVar11;
                }
            }
        }
        x = this.KPOHJPCKGGA;
        bVar5 = x != null;
        if ((bVar5) && ((-(1)) < (this.PBPGMLGEAFP)))
        {
            pLVar22 = this.KPOHJPCKGGA.mFriendChoose;
            iVar9 = pLVar22.Count;
            if ((iVar9) <= (this.PBPGMLGEAFP))
            {
                this.BAPCFOGPCCI.Set(false, true);
                pUVar26 = this.AKJMOMDEOFE;
                bVar5 = false;
            }
            else
            {
                pUVar26 = this.BAPCFOGPCCI;
                pLVar22 = this.KPOHJPCKGGA.mFriendChoose;
                bVar5 = pLVar22[this.PBPGMLGEAFP];
                pUVar26.Set(bVar5, false);
                pLVar22 = this.KPOHJPCKGGA.mFriendChoose;
                bVar5 = pLVar22[this.PBPGMLGEAFP];
                this.SetToggleUserId(bVar5);
                pUVar26 = this.AKJMOMDEOFE;
                pLVar22 = this.KPOHJPCKGGA.mFriendChoose;
                bVar5 = pLVar22[this.PBPGMLGEAFP];
            }
        }
        else
        {
            this.BAPCFOGPCCI.Set(false, true);
            pUVar26 = this.AKJMOMDEOFE;
            bVar5 = false;
        }
        pUVar26.value = bVar5;
        pLVar27 = this.BAPCFOGPCCI.onChange;
        EventDelegate.Set(pLVar27, () =>
        {
            bool bVar1;
            int iVar2;
            CommonMessageBox this_00;
            TableManager this_01;
            string NIALLLEJJJA;
            UI_Community x;
            List<long> this_02;

            bVar1 = this.BAPCFOGPCCI.value;
            if (bVar1)
            {
                x = this.KPOHJPCKGGA;
                bVar1 = x != null;
                if (bVar1)
                {
                    this_02 = this.KPOHJPCKGGA.mFriendToggleUserIdList;
                    iVar2 = this_02.Count;
                    if ((9) < (iVar2))
                    {
                        this.BAPCFOGPCCI.Set(false, false);
                        this_00 = CommonMessageBox.Instance;
                        this_01 = TableManager.Instance;
                        NIALLLEJJJA = this_01.GetDescription("friend_delete_02");
                        this_00.ShowOk(NIALLLEJJJA, string.Empty, string.Empty, null);
                        return;
                    }
                }
            }
            bVar1 = this.BAPCFOGPCCI.value;
            this.SetToggleUserId(bVar1);
            return;
        });
        pLVar27 = this.AKJMOMDEOFE.onChange;
        EventDelegate.Set(pLVar27, () =>
        {
            bool AIDCGDBLBNG;

            AIDCGDBLBNG = this.AKJMOMDEOFE.value;
            this.SetToggleUserId(AIDCGDBLBNG);
            return;
        });
        pGVar25 = this.IGFEGLDEJHF;
        bVar5 = !(EPGDIIJDEPJ);
        UtilityClass.SetActiveSafe(pGVar25, ((OMFLOJFMKNO) == (UI_Community.FriendTabType.FriendList)) && (bVar5));
        pGVar25 = this.IAJNHFMNHHI;
        UtilityClass.SetActiveSafe(pGVar25, ((OMFLOJFMKNO) == (UI_Community.FriendTabType.FriendList)) && (EPGDIIJDEPJ));
        pGVar25 = this.BGBBGEAPLNB;
        UtilityClass.SetActiveSafe(pGVar25, ((OMFLOJFMKNO) == (UI_Community.FriendTabType.ReceiveRequest)) && (bVar5));
        pGVar25 = this.KFFAOGONPDH;
        UtilityClass.SetActiveSafe(pGVar25, ((OMFLOJFMKNO) == (UI_Community.FriendTabType.ReceiveRequest)) && (EPGDIIJDEPJ));
        pGVar25 = this.MHMLKJGAJBK;
        UtilityClass.SetActiveSafe(pGVar25, ((OMFLOJFMKNO) == (UI_Community.FriendTabType.AddFriend)) && (bVar5));
        var this_01 = this.BAOLJIALAFD;
        UtilityClass.SetActiveSafe(this_01, ((OMFLOJFMKNO) == (UI_Community.FriendTabType.AddFriend)) && (EPGDIIJDEPJ));
        if ((OMFLOJFMKNO) == (UI_Community.FriendTabType.AddFriend))
        {
            if (EPGDIIJDEPJ)
            {
                pUVar23 = this.PEFCLJLBPBB;
                pLVar27 = pUVar23[0].onClick;
                EventDelegate.Set(pLVar27, this.CancelAction);
                pUVar23 = this.PEFCLJLBPBB;
            }
            else
            {
                pUVar23 = this.HKPKMKNOBHP;
                pLVar27 = pUVar23[0].onClick;
                EventDelegate.Set(pLVar27, this.AddAction);
                pUVar23 = this.HKPKMKNOBHP;
            }
            pLVar27 = pUVar23[1].onClick;
            EventDelegate.Set(pLVar27, this.VisitAction);
        }
        else
        {
            if ((OMFLOJFMKNO) != (UI_Community.FriendTabType.ReceiveRequest))
            {
                if ((OMFLOJFMKNO) != (UI_Community.FriendTabType.FriendList))
                {
                    return;
                }
                if (EPGDIIJDEPJ)
                {
                    pLVar27 = this.NGGKPDOJPIP.onClick;
                    EventDelegate.Set(pLVar27, this.RemoveAction);
                }
                else
                {
                    bVar5 = this.IsAbleToSendFriendPoint(this._JEOICOLDJFO_k__BackingField.mLastGiftTime);
                    pUVar23 = this.IKCFBNIFKIA;
                    pUVar24 = pUVar23[0];
                    if (bVar5)
                    {
                        pUVar24.enabled = true;
                        pUVar23 = this.IKCFBNIFKIA;
                        pLVar27 = pUVar23[0].onClick;
                        EventDelegate.Set(pLVar27, this.GiftAction);
                    }
                    else
                    {
                        pUVar24.enabled = false;
                    }
                    pUVar23 = this.IKCFBNIFKIA;
                    pGVar25 = this.APMGFJKCNNK;
                    pUVar24 = pUVar23[0];
                    var bVar6 = pUVar24.isEnabled;
                    UtilityClass.SetActiveSafe(pGVar25, !bVar6);
                    pUVar23 = this.IKCFBNIFKIA;
                    pLVar27 = pUVar23[1].onClick;
                    EventDelegate.Set(pLVar27, this.VisitAction);
                    pUVar23 = this.IKCFBNIFKIA;
                    pUVar23[2].enabled = PPKALMHACFN >= 0;
                    pUVar23 = this.IKCFBNIFKIA;
                    pGVar25 = this.AOFJHHNPNAL;
                    pUVar24 = pUVar23[2];
                    var bVar7 = pUVar24.isEnabled;
                    UtilityClass.SetActiveSafe(pGVar25, !bVar7);
                    if ((-(1)) < (PPKALMHACFN))
                    {
                        pUVar23 = this.IKCFBNIFKIA;
                        pLVar27 = pUVar23[2].onClick;
                        EventDelegate.Set(pLVar27, this.BattleAction);
                    }
                }
                pGVar25 = this.JCKLJHLONOH.gameObject;
                pGVar25.SetActive(false);
                pGVar25 = this.DCFJNKBFGNJ.gameObject;
                pGVar25.SetActive(false);
                bVar5 = string.IsNullOrEmpty(this._JEOICOLDJFO_k__BackingField.mGuild_name);
                if (bVar5)
                {
                    pUVar29 = this.DCFJNKBFGNJ;
                }
                else
                {
                    this.JCKLJHLONOH.text = this._JEOICOLDJFO_k__BackingField.mGuild_name;
                    pUVar29 = this.JCKLJHLONOH;
                }
                pGVar25 = pUVar29.gameObject;
                pGVar25.SetActive(true);
                return;
            }
            if (!(EPGDIIJDEPJ))
            {
                pUVar23 = this.GOJHBIFNJGJ;
                pLVar27 = pUVar23[0].onClick;
                EventDelegate.Set(pLVar27, this.AcceptAction);
                pUVar23 = this.GOJHBIFNJGJ;
                pLVar27 = pUVar23[1].onClick;
                EventDelegate.Set(pLVar27, this.AcceptAction);
            }
            else
            {
                pLVar27 = this.JCPPCIKAJKM.onClick;
                EventDelegate.Set(pLVar27, this.RefuseAction);
            }
        }
        pGVar25 = this.KBLGGBLPGDG.gameObject;
        pGVar25.SetActive(false);
        pGVar25 = this.KGFFCMGMMFC.gameObject;
        pGVar25.SetActive(false);
        bVar5 = string.IsNullOrEmpty(this._JEOICOLDJFO_k__BackingField.mGuild_name);
        if (bVar5)
        {
            pUVar29 = this.KGFFCMGMMFC;
        }
        else
        {
            this.KBLGGBLPGDG.text = this._JEOICOLDJFO_k__BackingField.mGuild_name;
            pUVar29 = this.KBLGGBLPGDG;
        }
        pGVar25 = pUVar29.gameObject;
        pGVar25.SetActive(true);
        return;
    }

    public void SetRecommend()
    {
        GameObject BGPFPBHEKJL;

        BGPFPBHEKJL = this.GHHPEPIBDJO;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
        UtilityClass.SetActiveSafe(this.HFELHHHAFNI, false);
        UtilityClass.SetActiveSafe(this.ACIGKDONFAA, false);
        UtilityClass.SetActiveSafe(this.MBPHBCPFCAD, true);
        UtilityClass.SetActiveSafe(this.NMKENJNFOME, false);
        this._JEOICOLDJFO_k__BackingField = new();
        return;
    }

    public void SetSearch(Action<string> FLLECGFAEAH)
    {
        bool bVar1;
        string pSVar2;
        TableManager this_01;
        List<EventDelegate> GKMEFHBPPKM;
        GameObject BGPFPBHEKJL;
        UIInput pUVar3;

        var searchAction = FLLECGFAEAH;
        BGPFPBHEKJL = this.GHHPEPIBDJO;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
        UtilityClass.SetActiveSafe(this.HFELHHHAFNI, true);
        UtilityClass.SetActiveSafe(this.ACIGKDONFAA, false);
        UtilityClass.SetActiveSafe(this.MBPHBCPFCAD, false);
        UtilityClass.SetActiveSafe(this.NMKENJNFOME, false);
        this._JEOICOLDJFO_k__BackingField = new();
        pUVar3 = this.KGPHHEINDOJ;
        bVar1 = pUVar3 != null;
        if (bVar1)
        {
            pUVar3 = this.KGPHHEINDOJ;
            pSVar2 = pUVar3.defaultText;
            pUVar3.value = pSVar2;
        }
        this.HCECBNAGDAI = true;
        pUVar3 = this.KGPHHEINDOJ;
        bVar1 = pUVar3 != null;
        if (bVar1)
        {
            pUVar3 = this.KGPHHEINDOJ;
            this_01 = TableManager.Instance;
            pSVar2 = this_01.GetDescription("friend_invite_01");
            pUVar3.defaultText = pSVar2;
        }
        GKMEFHBPPKM = this.KGPHHEINDOJ.onSubmit;
        EventDelegate.Set(GKMEFHBPPKM, () =>
        {
            bool bVar1;
            string pSVar2;
            string pSVar3;
            UserInfo this_00;
            CommonMessageBox this_01;
            TableManager this_02;
            UIInput pUVar4;
            UserInfoObj GStack_108;

            pUVar4 = this.KGPHHEINDOJ;
            pSVar2 = pUVar4.value;
            pSVar2 = pSVar2.Trim();
            pSVar3 = Environment.NewLine;
            pSVar2 = pSVar2.Replace(pSVar3, string.Empty);
            pSVar2 = pSVar2.Replace("\n", string.Empty);
            pSVar2 = pSVar2.Replace(" ", string.Empty);
            pSVar2 = pSVar2.ToLower();
            this_00 = UserInfo.Instance;
            GStack_108 = this_00.UserInfoObj;
            pSVar3 = GStack_108.mGameNickName.ToLower();
            bVar1 = pSVar2.Equals(pSVar3);
            if (bVar1)
            {
                this_01 = CommonMessageBox.Instance;
                this_02 = TableManager.Instance;
                pSVar2 = this_02.GetDescription("friend_invite_error_05");
                this_01.ShowOk(pSVar2, string.Empty, string.Empty, null);
            }
            else
            {
                bVar1 = pSVar2.Equals(string.Empty);
                if (!(bVar1))
                {
                    bVar1 = pSVar2.Equals(String.Empty);
                    if ((!(bVar1)) && ((searchAction) != (null)))
                    {
                        searchAction.Invoke(pSVar2);
                    }
                }
            }
            this.HCECBNAGDAI = true;
            pUVar4 = this.KGPHHEINDOJ;
            pSVar2 = this.KGPHHEINDOJ.defaultText;
            pUVar4.value = pSVar2;
            pUVar4 = this.KGPHHEINDOJ;
            pUVar4.RemoveFocus();
            return;
        });
        return;
    }

    public void AcceptAction()
    {
        CommonMessageBox this_00;
        TableManager this_01;
        string pSVar1;
        object IPJKHGDPJFJ;
        FriendObj GStack_90;

        GStack_90 = new();
        this_00 = CommonMessageBox.Instance;
        this_01 = TableManager.Instance;
        pSVar1 = this_01.GetDescription("friend_offer_01");
        GStack_90 = this._JEOICOLDJFO_k__BackingField;
        IPJKHGDPJFJ = Inlined.FUN_01a26d10(GStack_90);
        pSVar1 = UtilityClass.StrFormat(pSVar1, IPJKHGDPJFJ);
        this_00.ShowYesNo(pSVar1, string.Empty, string.Empty, (JPJMAICOPIE) =>
        {
            NetworkManager this_00;
            string OGMGIPMNILF;
            HttpData_FriendRequestAccept this_01;
            long BOGMMLKOHFN;
            FriendObj GStack_a0;

            GStack_a0 = new();
            if ((JPJMAICOPIE) == (UI_MessageBox.Action.Yes))
            {
                this_00 = NetworkManager.Instance;
                BOGMMLKOHFN = this._JEOICOLDJFO_k__BackingField.mUserId;
                GStack_a0 = this._JEOICOLDJFO_k__BackingField;
                OGMGIPMNILF = Inlined.FUN_01a26d10(GStack_a0);
                this_01 = new(BOGMMLKOHFN, OGMGIPMNILF);
                this_00.SendPacket<HttpData_FriendRequestAccept>(this_01, (HGHKHGHPLOG) =>
                {
                    bool bVar1;
                    UI_Community this_00;

                    this_00 = FindObjectOfType<UI_Community>();
                    bVar1 = this_00 != null;
                    if (bVar1)
                    {
                        this_00.RefreshServerFriendList();
                        return;
                    }
                    return;
                }, true);
            }
            return;
        });
        return;
    }

    public void AddAction()
    {
        CommonMessageBox this_00;
        TableManager this_01;
        string pSVar1;
        object IPJKHGDPJFJ;
        FriendObj GStack_90;

        GStack_90 = new();
        this_00 = CommonMessageBox.Instance;
        this_01 = TableManager.Instance;
        pSVar1 = this_01.GetDescription("friend_invite_02");
        GStack_90 = this._JEOICOLDJFO_k__BackingField;
        IPJKHGDPJFJ = Inlined.FUN_01a26d10(GStack_90);
        pSVar1 = UtilityClass.StrFormat(pSVar1, IPJKHGDPJFJ);
        this_00.ShowYesNo(pSVar1, string.Empty, string.Empty, (JPJMAICOPIE) =>
        {
            NetworkManager this_00;
            string CMBOGGHNNOH;
            HttpData_FriendRequestSend this_01;
            long BOGMMLKOHFN;
            FriendObj GStack_a0;

            GStack_a0 = new();
            if ((JPJMAICOPIE) == (UI_MessageBox.Action.Yes))
            {
                this_00 = NetworkManager.Instance;
                BOGMMLKOHFN = this._JEOICOLDJFO_k__BackingField.mUserId;
                GStack_a0 = this._JEOICOLDJFO_k__BackingField;
                CMBOGGHNNOH = Inlined.FUN_01a26d10(GStack_a0);
                this_01 = new(BOGMMLKOHFN, CMBOGGHNNOH);
                this_00.SendPacket<HttpData_FriendRequestSend>(this_01, (HGHKHGHPLOG) =>
                {
                    bool bVar2;
                    UIManager this_00;
                    UI_Community this_01;

                    this_00 = UIManager.Instance;
                    this_01 = this_00.GetSubUI(UIManager.eSUB_UI.UI_Community) as UI_Community;
                    bVar2 = this_01 != null;
                    if (bVar2)
                    {
                        this_01.RemoveFriendRecommend(this._JEOICOLDJFO_k__BackingField.mUserId);
                    }
                    this.RefreshParentScroll();
                    Achievement.Clear(6);
                    return;
                }, true);
            }
            return;
        });
        return;
    }

    public void BattleAction()
    {
        RealTimePvPManager this_00;

        this_00 = RealTimePvPManager.Instance;
        this_00.RequestFriendShipBattle(this._JEOICOLDJFO_k__BackingField.mUserId, this._JEOICOLDJFO_k__BackingField.mUserGlobalId, FRIENDLY_PVP_TYPE.FRIEND);
        return;
    }

    public void CancelAction()
    {
        CommonMessageBox this_00;
        TableManager this_01;
        string pSVar1;
        object IPJKHGDPJFJ;
        FriendObj GStack_90;

        GStack_90 = new();
        this_00 = CommonMessageBox.Instance;
        this_01 = TableManager.Instance;
        pSVar1 = this_01.GetDescription("friend_invite_cancel_01");
        GStack_90 = this._JEOICOLDJFO_k__BackingField;
        IPJKHGDPJFJ = Inlined.FUN_01a26d10(GStack_90);
        pSVar1 = UtilityClass.StrFormat(pSVar1, IPJKHGDPJFJ);
        this_00.ShowYesNo(pSVar1, string.Empty, string.Empty, (JPJMAICOPIE) =>
        {
            List<long> this_00;
            NetworkManager this_01;
            HttpData_FriendDelete this_02;

            if ((JPJMAICOPIE) != (UI_MessageBox.Action.Yes))
            {
                return;
            }
            this_00 = new();
            this_00.Add(this._JEOICOLDJFO_k__BackingField.mUserId);
            this_01 = NetworkManager.Instance;
            this_02 = new(this_00, 3);
            this_01.SendPacket<HttpData_FriendDelete>(this_02, (HGHKHGHPLOG) =>
            {
                bool bVar1;
                UI_Community this_00;

                this_00 = FindObjectOfType<UI_Community>();
                bVar1 = this_00 != null;
                if (bVar1)
                {
                    this_00.RefreshServerFriendList();
                    return;
                }
                return;
            }, true);
            return;
        });
        return;
    }

    public void GiftAction()
    {
        bool bVar1;
        List<long> pLVar2;
        NetworkManager this_02;
        HttpData_FriendshipPointSend this_03;
        CommonMessageBox this_05;
        TableManager this_06;
        string NIALLLEJJJA;

        bVar1 = this.IsAbleToSendFriendPoint(this._JEOICOLDJFO_k__BackingField.mLastGiftTime);
        if (bVar1)
        {
            pLVar2 = new();
            var idList = pLVar2;
            pLVar2.Add(this._JEOICOLDJFO_k__BackingField.mUserId);
            this_02 = NetworkManager.Instance;
            pLVar2 = idList;
            this_03 = new(pLVar2);
            this_02.SendPacket<HttpData_FriendshipPointSend>(this_03, (HGHKHGHPLOG) =>
            {
                RuntimePlatform RVar1;
                int LNENGBAHBKI;
                
                this.RefreshParentScroll();
                RVar1 = Application.platform;
                if ((RVar1) == (RuntimePlatform.IPhonePlayer))
                {
                    Achievement.Clear(7);
                    return;
                }
                if ((RVar1) == (RuntimePlatform.Android))
                {
                    LNENGBAHBKI = idList.Count;
                    Achievement.Increment(7, LNENGBAHBKI);
                    return;
                }
                return;
            }, true);
            return;
        }
        this_05 = CommonMessageBox.Instance;
        this_06 = TableManager.Instance;
        NIALLLEJJJA = this_06.GetDescription("friend_present_01");
        this_05.ShowOk(NIALLLEJJJA, string.Empty, string.Empty, null);
        return;
    }

    public void RefuseAction()
    {
        CommonMessageBox this_00;
        TableManager this_01;
        string pSVar1;
        object IPJKHGDPJFJ;
        FriendObj GStack_90;

        GStack_90 = new();
        this_00 = CommonMessageBox.Instance;
        this_01 = TableManager.Instance;
        pSVar1 = this_01.GetDescription("friend_offer_cancel_01");
        GStack_90 = this._JEOICOLDJFO_k__BackingField;
        IPJKHGDPJFJ = Inlined.FUN_01a26d10(GStack_90);
        pSVar1 = UtilityClass.StrFormat(pSVar1, IPJKHGDPJFJ);
        this_00.ShowYesNo(pSVar1, string.Empty, string.Empty, (JPJMAICOPIE) =>
        {
            List<long> this_00;
            NetworkManager this_01;
            HttpData_FriendDelete this_02;

            if ((JPJMAICOPIE) != (UI_MessageBox.Action.Yes))
            {
                return;
            }
            this_00 = new();
            this_00.Add(this._JEOICOLDJFO_k__BackingField.mUserId);
            this_01 = NetworkManager.Instance;
            this_02 = new(this_00, 2);
            this_01.SendPacket<HttpData_FriendDelete>(this_02, (HGHKHGHPLOG) =>
            {
                bool bVar1;
                UI_Community this_00;

                this_00 = FindObjectOfType<UI_Community>();
                bVar1 = this_00 != null;
                if (bVar1)
                {
                    this_00.RefreshServerFriendList();
                    return;
                }
                return;
            }, true);
            return;
        });
        return;
    }

    public void RemoveAction()
    {
        CommonMessageBox this_00;
        TableManager this_01;
        string pSVar1;
        object IPJKHGDPJFJ;
        FriendObj GStack_90;

        GStack_90 = new();
        this_00 = CommonMessageBox.Instance;
        this_01 = TableManager.Instance;
        pSVar1 = this_01.GetDescription("friend_delete_01");
        GStack_90 = this._JEOICOLDJFO_k__BackingField;
        IPJKHGDPJFJ = Inlined.FUN_01a26d10(GStack_90);
        pSVar1 = UtilityClass.StrFormat(pSVar1, IPJKHGDPJFJ);
        this_00.ShowYesNo(pSVar1, string.Empty, string.Empty, (JPJMAICOPIE) =>
        {
            List<long> this_00;
            NetworkManager this_01;
            HttpData_FriendDelete this_02;

            if ((JPJMAICOPIE) != (UI_MessageBox.Action.Yes))
            {
                return;
            }
            this_00 = new();
            this_00.Add(this._JEOICOLDJFO_k__BackingField.mUserId);
            this_01 = NetworkManager.Instance;
            this_02 = new(this_00, 1);
            this_01.SendPacket<HttpData_FriendDelete>(this_02, (HGHKHGHPLOG) =>
            {
                bool bVar1;
                UI_Community this_00;

                this_00 = FindObjectOfType<UI_Community>();
                bVar1 = this_00 != null;
                if (bVar1)
                {
                    this_00.RefreshServerFriendList();
                    return;
                }
                return;
            }, true);
            return;
        });
        return;
    }

    public void SetToggleUserId(bool AIDCGDBLBNG)
    {
        bool bVar1;
        int iVar2;
        UI_Community this_00;

        this_00 = FindObjectOfType<UI_Community>();
        bVar1 = this_00 != null;
        if (bVar1)
        {
            this_00.SetFriendToggleUserId(this._JEOICOLDJFO_k__BackingField.mUserId, AIDCGDBLBNG);
            if ((-(1)) < (this.PBPGMLGEAFP))
            {
                iVar2 = this_00.mFriendChoose.Count;
                if ((this.PBPGMLGEAFP) < (iVar2))
                {
                    this_00.mFriendChoose[this.PBPGMLGEAFP] = AIDCGDBLBNG;
                    return;
                }
            }
        }
        return;
    }

    public void VisitAction()
    {
        ActionPack LNENGBAHBKI;
        GameInfo this_00;
        string MALGFADEIPN;
        long HBKDNMBEJPE;

        this_00 = GameInfo.Instance;
        ActionPack uStack_30 = new();
        Inlined.FUN_01c238e4(ref uStack_30, Goto.Type.Community, 0, 2);
        LNENGBAHBKI = uStack_30;
        this_00.VisitFromWhere = LNENGBAHBKI;
        HBKDNMBEJPE = this._JEOICOLDJFO_k__BackingField.mUserId;
        MALGFADEIPN = this._JEOICOLDJFO_k__BackingField.mNickname;
        UIUtilityClass.VisitAction(HBKDNMBEJPE, MALGFADEIPN, true);
        return;
    }

    public bool IsAbleToSendFriendPoint(long LHLPINGHNKO)
    {
        bool bVar1;
        int iVar2;
        int iVar3;
        DateTime DStack_30;
        DateTime DStack_28;

        bVar1 = true;
        DStack_28 = ServerTimeInfo.GetTimeStamp(LHLPINGHNKO, true);
        DStack_30 = ServerTimeInfo.GetServerCurrentTime(true);
        iVar2 = DStack_28.Year;
        iVar3 = DStack_30.Year;
        if ((iVar2) == (iVar3))
        {
            iVar2 = DStack_28.Month;
            iVar3 = DStack_30.Month;
            if ((iVar2) == (iVar3))
            {
                iVar2 = Inlined.FUN_013a57f8(DStack_28);
                iVar3 = Inlined.FUN_013a57f8(DStack_30);
                bVar1 = (iVar2) != (iVar3);
            }
            else
            {
                bVar1 = true;
            }
        }
        return bVar1;
    }

    public void RefreshParentScroll()
    {
        bool bVar1;
        UI_Community this_00;

        this_00 = FindObjectOfType<UI_Community>();
        bVar1 = this_00 != null;
        if (bVar1)
        {
            this_00.RefreshServerFriendList();
            return;
        }
        return;
    }
}