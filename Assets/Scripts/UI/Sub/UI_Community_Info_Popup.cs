using System;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;
using static Goto.ToMove;
using static UPSceneManager;

[CanBack]
public class UI_Community_Info_Popup : BaseSubUI
{
    private Transform JJMOAMBLDHO;
    private UILabel LJGPIBIDCMC;
    private UILabel EDPMJOLCNFH;
    private UILabel OOPONCOLPBM;
    private UISprite FEFJCKMMJMP;
    private UISprite ADPGKHJFOIO;
    private UIButton[] GOJJGIKDEPN;
    private GameObject[] BCOCFLGKEPN;
    private GameDefine.UserInfoObj APFKGJOCOCM;
    private Action FIODKKOBOBK;
    private OpenType GOGFHCMCHFB;
    private UILabel CPEHKBJNIEP;
    private UILabel DBFEOLNAMEC;

    public enum OpenType
    {
        None = 0,
        Chat = 1,
        Cronous = 2
    }

    public override void Awake()
    {
        int iVar1;
        Transform pTVar2;
        UILabel pUVar3;
        UISprite pUVar4;
        UIButton pUVar5;
        GameObject[] pGVar7;
        GameObject pGVar8;
        UIButton[] pUVar11;
        UIButton pUVar12;
        TableManager pTVar13;
        string pSVar14;
        RealTimePvPManager this_00;
        List<RealTimePvpOpenTimeInfo> this_01;
        List<EventDelegate> pLVar15;

        base.Awake();
        pTVar2 = this.transform;
        this.JJMOAMBLDHO = pTVar2;
        pTVar2 = pTVar2.Find("Background/Left_CharacterInfo/Label_Name");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        this.LJGPIBIDCMC = pUVar3;
        pTVar2 = this.JJMOAMBLDHO.Find("Background/Left_CharacterInfo/League/Label_Class");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        this.EDPMJOLCNFH = pUVar3;
        pTVar2 = this.JJMOAMBLDHO.Find("Background/Left_CharacterInfo/League/Icon_Rank");
        pUVar4 = pTVar2.GetComponent<UISprite>();
        this.FEFJCKMMJMP = pUVar4;
        pTVar2 = this.JJMOAMBLDHO.Find("Common_CharacterInfo/Portrait");
        pUVar4 = pTVar2.GetComponent<UISprite>();
        this.ADPGKHJFOIO = pUVar4;
        pTVar2 = this.JJMOAMBLDHO.Find("Background/Button1");
        pUVar5 = pTVar2.GetComponent<UIButton>();
        pLVar15 = pUVar5.onClick;
        EventDelegate.Set(pLVar15, this.ClickFriend);
        pTVar2 = this.JJMOAMBLDHO.Find("Background/Button2");
        pUVar5 = pTVar2.GetComponent<UIButton>();
        pLVar15 = pUVar5.onClick;
        EventDelegate.Set(pLVar15, this.ClickBlock);
        pTVar2 = this.JJMOAMBLDHO.Find("Background/Button3");
        pUVar5 = pTVar2.GetComponent<UIButton>();
        pLVar15 = pUVar5.onClick;
        EventDelegate.Set(pLVar15, this.ClickVisitAction);
        pTVar2 = this.JJMOAMBLDHO.Find("Background/Button4");
        pUVar5 = pTVar2.GetComponent<UIButton>();
        pLVar15 = pUVar5.onClick;
        EventDelegate.Set(pLVar15, this.ClickBattleAction);
        pTVar2 = this.JJMOAMBLDHO.Find("Btn_Exit");
        pUVar5 = pTVar2.GetComponent<UIButton>();
        pLVar15 = pUVar5.onClick;
        EventDelegate.Set(pLVar15, this.ClickBack);
        pGVar7 = new GameObject[2];
        pTVar2 = this.JJMOAMBLDHO.Find("Background/Button3/Dim");
        pGVar8 = pTVar2.gameObject;
        pGVar7[0] = pGVar8;
        pTVar2 = this.JJMOAMBLDHO.Find("Background/Button4/Dim");
        pGVar8 = pTVar2.gameObject;
        pGVar7[1] = pGVar8;
        this.BCOCFLGKEPN = pGVar7;
        pUVar11 = new UIButton[2];
        pTVar2 = this.JJMOAMBLDHO.Find("Background/Button3");
        pUVar12 = pTVar2.GetComponent<UIButton>();
        pUVar11[0] = pUVar12;
        pTVar2 = this.JJMOAMBLDHO.Find("Background/Button4");
        pUVar12 = pTVar2.GetComponent<UIButton>();
        pUVar11[1] = pUVar12;
        this.GOJJGIKDEPN = pUVar11;
        pTVar2 = this.JJMOAMBLDHO.Find("Background/Button2/Label_Block");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        this.OOPONCOLPBM = pUVar3;
        pTVar2 = this.JJMOAMBLDHO.Find("Background/Left_CharacterInfo/Label_Name/Label_GuildName_Empty");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        this.CPEHKBJNIEP = pUVar3;
        pTVar2 = this.JJMOAMBLDHO.Find("Background/Left_CharacterInfo/Label_Name/Label_GuildName");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        this.DBFEOLNAMEC = pUVar3;
        pTVar2 = this.JJMOAMBLDHO.Find("Background/Title/Label_Title");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        pTVar13 = TableManager.Instance;
        pSVar14 = pTVar13.GetDescription("chat_default_012");
        pUVar3.text = pSVar14;
        pTVar2 = this.JJMOAMBLDHO.Find("Background/Button1/Label_Friend");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        pTVar13 = TableManager.Instance;
        pSVar14 = pTVar13.GetDescription("chat_default_006");
        pUVar3.text = pSVar14;
        pUVar3 = this.OOPONCOLPBM;
        pTVar13 = TableManager.Instance;
        pSVar14 = pTVar13.GetDescription("chat_default_007");
        pUVar3.text = pSVar14;
        pTVar2 = this.JJMOAMBLDHO.Find("Background/Button3/Label_Visit");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        pTVar13 = TableManager.Instance;
        pSVar14 = pTVar13.GetDescription("chat_default_008");
        pUVar3.text = pSVar14;
        pTVar2 = this.JJMOAMBLDHO.Find("Background/Button4/Label_Battle");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        pTVar13 = TableManager.Instance;
        pSVar14 = pTVar13.GetDescription("stage_name_03500");
        pUVar3.text = pSVar14;
        this.CPEHKBJNIEP.text = string.Empty;
        this_00 = RealTimePvPManager.Instance;
        this_01 = this_00.GetListOpenTimeInfo();
        iVar1 = this_01.Count;
        if ((0) < (iVar1))
        {
            return;
        }
        pTVar2 = this.JJMOAMBLDHO.Find("Background/Button4");
        pGVar8 = pTVar2.gameObject;
        UtilityClass.SetActiveSafe(pGVar8, false);
        return;
    }

    public void Start()
    {
        Vector3 value;
        bool bVar1;
        TableManager this_00;
        ChatManager this_01;
        Transform pTVar2;
        Vector3 VStack_30;

        this_00 = TableManager.Instance;
        bVar1 = this_00.IsBlockedFunctionControl("chat_auto_close_disable");
        if (bVar1)
        {
            this_01 = ChatManager.Instance;
            bVar1 = this_01.IsActive();
            if (bVar1)
            {
                pTVar2 = this.transform;
                pTVar2 = pTVar2.Find("Dim");
                VStack_30 = new(0.0f, 0.0f, -(2.0f));
                value.z = VStack_30.z;
                value.x = VStack_30.x;
                value.y = VStack_30.y;
                pTVar2.localPosition = value;
            }
        }
        return;
    }

    public void Init(UserInfoObj BEAMACDHFHM, int EEMBMICGNJJ, int DMADOBKMJCC, string NJOIIICCHFM, UI_Community_Info_Popup.OpenType DNHPJJNEDOI, Action HAJDHAGNGOK)
    {
        string ppSVar1;
        bool bVar2;
        TableManager pTVar3;
        UserInfo this_00;
        string pSVar4;
        TableManager this_01;
        GameObject pGVar5;
        UILabel pUVar6;
        UISprite pUVar7;
        PvpGrade GStack_148;

        this.APFKGJOCOCM = BEAMACDHFHM;
        this.GOGFHCMCHFB = DNHPJJNEDOI;
        pUVar6 = this.OOPONCOLPBM;
        pTVar3 = TableManager.Instance;
        this_00 = UserInfo.Instance;
        bVar2 = this_00.IsChatBlockUser(this.APFKGJOCOCM.mUserId);
        ppSVar1 = "chat_default_018";
        if (!(bVar2))
        {
            ppSVar1 = "chat_default_007";
        }
        pSVar4 = pTVar3.GetDescription(ppSVar1);
        pUVar6.text = pSVar4;
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("battleready0021");
        var iStack_64 = this.APFKGJOCOCM.mLevel;
        pSVar4 = UtilityClass.StrFormat(pSVar4, iStack_64);
        pSVar4 = UtilityClass.StrFormat_1("{0} {1}", pSVar4, this.APFKGJOCOCM.mGameNickName);
        pTVar3 = TableManager.Instance;
        var auStack_120 = pTVar3.GetCharacterTable(EEMBMICGNJJ);
        this.LJGPIBIDCMC.text = pSVar4;
        pUVar6 = this.EDPMJOLCNFH;
        pTVar3 = TableManager.Instance;
        this_01 = TableManager.Instance;
        var auStack_120_00 = this_01.GetPvpGradeByScore(GameDefine.PVP_GRADE_TYPE.PVP, DMADOBKMJCC);
        pSVar4 = pTVar3.GetDescription(auStack_120_00.mDescription);
        pUVar6.text = pSVar4;
        pUVar7 = this.FEFJCKMMJMP;
        pTVar3 = TableManager.Instance;
        GStack_148 = pTVar3.GetPvpGradeByScore(GameDefine.PVP_GRADE_TYPE.PVP, DMADOBKMJCC);
        pSVar4 = UIUtilityClass.GetSpriteName_PvpGrade(GStack_148.mPvp_grade);
        pUVar7.spriteName = pSVar4;
        pUVar7 = this.ADPGKHJFOIO;
        UIUtilityClass.SetSprite_RepresentativeCharacter(EEMBMICGNJJ, pUVar7, BEAMACDHFHM.mRepresentativeCostumeID);
        this.FIODKKOBOBK = HAJDHAGNGOK;
        this.SetBattleButtonDim();
        pGVar5 = this.DBFEOLNAMEC.gameObject;
        pGVar5.SetActive(false);
        pGVar5 = this.CPEHKBJNIEP.gameObject;
        if ((pGVar5) != (null))
        {
            pGVar5.SetActive(false);
            bVar2 = string.IsNullOrEmpty(NJOIIICCHFM);
            if (bVar2)
            {
                pUVar6 = this.CPEHKBJNIEP;
            }
            else
            {
                this.DBFEOLNAMEC.text = NJOIIICCHFM;
                pUVar6 = this.DBFEOLNAMEC;
            }
            pGVar5 = pUVar6.gameObject;
            pGVar5.SetActive(true);
            return;
        }
    }

    public void ClickFriend()
    {
        UserInfo this_00;
        CommonMessageBox this_01;
        TableManager this_02;
        string pSVar1;
        long lVar2;
        string IPJKHGDPJFJ;
        UserInfoObj GStack_108;

        lVar2 = this.APFKGJOCOCM.mUserId;
        this_00 = UserInfo.Instance;
        GStack_108 = this_00.UserInfoObj;
        if ((lVar2) != (GStack_108.mUserId))
        {
            this_01 = CommonMessageBox.Instance;
            this_02 = TableManager.Instance;
            pSVar1 = this_02.GetDescription("friend_invite_02");
            IPJKHGDPJFJ = this.APFKGJOCOCM.mGameNickName;
            pSVar1 = UtilityClass.StrFormat(pSVar1, IPJKHGDPJFJ);
            this_01.ShowYesNo(pSVar1, string.Empty, string.Empty, (UI_MessageBox.Action LNENGBAHBKI) =>
            {
                NetworkManager this_00;
                HttpData_FriendRequestSend this_01;
                long BOGMMLKOHFN;
                string CMBOGGHNNOH;

                if ((LNENGBAHBKI) != (UI_MessageBox.Action.Yes))
                {
                    return;
                }
                this_00 = NetworkManager.Instance;
                BOGMMLKOHFN = this.APFKGJOCOCM.mUserId;
                CMBOGGHNNOH = this.APFKGJOCOCM.mGameNickName;
                this_01 = new(BOGMMLKOHFN, CMBOGGHNNOH);
                this_00.SendPacket<HttpData_FriendRequestSend>(this_01, (Dictionary<string, object> HGHKHGHPLOG) =>
                {
                    CommonMessageBox this_00;
                    TableManager this_01;
                    string NIALLLEJJJA;

                    this_00 = CommonMessageBox.Instance;
                    this_01 = TableManager.Instance;
                    NIALLLEJJJA = this_01.GetDescription("friend_invite_done");
                    this_00.ShowOk(NIALLLEJJJA, string.Empty, string.Empty, null);
                    Achievement.Clear(6);
                    return;
                }, true);
                return;
            });
        }
        return;
    }

    public void ClickBlock()
    {
        string ppSVar1;
        bool bVar3;
        UserInfo pUVar4;
        CommonMessageBox pCVar5;
        TableManager pTVar6;
        string pSVar7;
        UILabel this_00;
        long lVar8;
        string IPJKHGDPJFJ;
        UserInfoObj GStack_108;

        lVar8 = this.APFKGJOCOCM.mUserId;
        pUVar4 = UserInfo.Instance;
        GStack_108 = pUVar4.UserInfoObj;
        if ((lVar8) != (GStack_108.mUserId))
        {
            pUVar4 = UserInfo.Instance;
            bVar3 = pUVar4.IsChatBlockUser(this.APFKGJOCOCM.mUserId);
            if (bVar3)
            {
                pUVar4 = UserInfo.Instance;
                pUVar4.RemoveChatBlockUser(this.APFKGJOCOCM.mUserId);
            }
            else
            {
                pUVar4 = UserInfo.Instance;
                pUVar4.AddChatBlockUser(this.APFKGJOCOCM.mUserId);
                pCVar5 = CommonMessageBox.Instance;
                pTVar6 = TableManager.Instance;
                pSVar7 = pTVar6.GetDescription("friend_block");
                IPJKHGDPJFJ = this.APFKGJOCOCM.mGameNickName;
                pSVar7 = UtilityClass.StrFormat(pSVar7, IPJKHGDPJFJ);
                pCVar5 = pCVar5.ShowOk(pSVar7, string.Empty, string.Empty, null);
                pCVar5 = pCVar5.SetDepthOnce(CommonMessageBox.DepthDefine.Top);
                pCVar5.SetPopupID(CommonMessageBox.MessageBoxID.Battle_001);
            }
            this_00 = this.OOPONCOLPBM;
            pTVar6 = TableManager.Instance;
            ppSVar1 = "chat_default_007";
            if (!(bVar3))
            {
                ppSVar1 = "chat_default_018";
            }
            pSVar7 = pTVar6.GetDescription(ppSVar1);
            this_00.text = pSVar7;
        }
        return;
    }

    public void ClickVisitAction()
    {
        SceneType UVar1;
        UserInfo this_00;
        UPSceneManager this_01;
        GameInfo this_02;
        string MALGFADEIPN;
        long HBKDNMBEJPE;
        long lVar5;
        ActionPack LNENGBAHBKI;
        Goto.Type uVar2;
        int uVar3;
        ActionPack auStack_f8_00 = new();

        lVar5 = this.APFKGJOCOCM.mUserId;
        this_00 = UserInfo.Instance;
        var auStack_f8 = this_00.UserInfoObj;
        if ((lVar5) == (auStack_f8.mUserId))
        {
            return;
        }
        this_01 = UPSceneManager.Instance;
        UVar1 = this_01.CurrentSceneType;
        if ((UVar1) == (UPSceneManager.SceneType.Battle))
        {
            return;
        }
        if ((this.GOGFHCMCHFB) == OpenType.Cronous)
        {
            this_02 = GameInfo.Instance;
            uVar2 = Goto.Type.StageNotReady;
            uVar3 = 0x2b02;
        }
        else
        {
            if ((this.GOGFHCMCHFB) != OpenType.None)
            {
                this_02 = GameInfo.Instance;
                LNENGBAHBKI = auStack_f8_00;
                this_02.VisitFromWhere = LNENGBAHBKI;
                HBKDNMBEJPE = this.APFKGJOCOCM.mUserId;
                MALGFADEIPN = this.APFKGJOCOCM.mGameNickName;
                UIUtilityClass.VisitAction(HBKDNMBEJPE, MALGFADEIPN, true);
                return;
            }
            this_02 = GameInfo.Instance;
            uVar2 = Goto.Type.UI_LOBBYCHAT;
            uVar3 = 0;
        }
        Inlined.FUN_01c238e4(ref auStack_f8_00, uVar2, uVar3, 0);
        LNENGBAHBKI = auStack_f8_00;
        this_02.VisitFromWhere = LNENGBAHBKI;
        HBKDNMBEJPE = this.APFKGJOCOCM.mUserId;
        MALGFADEIPN = this.APFKGJOCOCM.mGameNickName;
        UIUtilityClass.VisitAction(HBKDNMBEJPE, MALGFADEIPN, true);
        return;
    }

    public void ClickBattleAction()
    {
        SceneType UVar1;
        UserInfo this_00;
        UPSceneManager this_01;
        RealTimePvPManager this_02;
        long lVar2;
        UserInfoObj GStack_f8;

        lVar2 = this.APFKGJOCOCM.mUserId;
        this_00 = UserInfo.Instance;
        GStack_f8 = this_00.UserInfoObj;
        if ((lVar2) != (GStack_f8.mUserId))
        {
            this_01 = UPSceneManager.Instance;
            UVar1 = this_01.CurrentSceneType;
            if ((UVar1) != (UPSceneManager.SceneType.Battle))
            {
                this_02 = RealTimePvPManager.Instance;
                this_02.RequestFriendShipBattle(this.APFKGJOCOCM.mUserId, this.APFKGJOCOCM.mUserGlobalId, FRIENDLY_PVP_TYPE.NORMAL);
            }
        }
        return;
    }

    public void ClickBack()
    {
        UIManager this_00;
        if ((this.FIODKKOBOBK) != (null))
        {
            this.FIODKKOBOBK.Invoke();
        }
        this_00 = UIManager.Instance;
        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Community_Info_Popup);
        return;
    }

    public void SetBattleButtonDim()
    {
        SceneType UVar1;
        UPSceneManager this_00;
        GameObject[] pGVar3;
        GameObject BGPFPBHEKJL;
        UIButton[] pUVar4;
        UIButton pUVar5;
        int uVar6;

        this_00 = UPSceneManager.Instance;
        UVar1 = this_00.CurrentSceneType;
        uVar6 = 0;
        while (true)
        {
            if ((this.BCOCFLGKEPN.Length) <= (uVar6))
            {
                return;
            }
            pGVar3 = this.BCOCFLGKEPN;
            if ((pGVar3.Length) <= (uVar6))
            {
                break;
            }
            BGPFPBHEKJL = pGVar3[uVar6];
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, (UVar1) == (UPSceneManager.SceneType.Battle));
            pUVar4 = this.GOJJGIKDEPN;
            pUVar5 = pUVar4[uVar6];
            pUVar5.isEnabled = (UVar1) != (UPSceneManager.SceneType.Battle);
            uVar6 = (uVar6) + (1);
        }
    }
}