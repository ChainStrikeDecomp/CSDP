using System;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;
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
        throw new NotImplementedException();
    }

    public void ClickBlock()
    {
        throw new NotImplementedException();
    }

    public void ClickVisitAction()
    {
        throw new NotImplementedException();
    }

    public void ClickBattleAction()
    {
        throw new NotImplementedException();
    }

    public void ClickBack()
    {
        throw new NotImplementedException();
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