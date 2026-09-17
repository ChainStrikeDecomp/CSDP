using System;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

public class UI_GuildMainSlot : MonoBehaviour
{
    private Transform JJMOAMBLDHO;
    private GameObject OJOKCDGIKFB;
    private GameObject NMKENJNFOME;
    private UI_GuildEmblem CKEKBAFFBPM;
    private UIButton KCBGMDHGJMF;
    private UIButton HINJCFJKJKH;
    private UILabel HMGMLAPEKHK;
    private UILabel OKECODHKCIO;
    public GameObject HFELHHHAFNI;
    public UIInput DDFKGLOFGDF;
    public GameObject MBPHBCPFCAD;
    public GameObject BGBBGEAPLNB;
    public GameObject PBIGBMHAGOB;
    public bool HCECBNAGDAI;
    private GameDefine.GuildInfoObj AHFPNECPPKB;
    private Action BIHIAPIOELA;
    public UIButton OBHADIEIKHP;
    public UIButton GPPEDOBHFME;
    private GameObject AFHAMOADNCJ;

    public void Awake()
    {
        Transform pTVar1;
        GameObject pGVar2;
        UI_GuildEmblem pUVar3;
        UIButton pUVar4;
        UILabel pUVar5;
        UIInput pUVar7;
        TableManager pTVar8;
        string pSVar9;
        List<EventDelegate> pLVar10;

        pTVar1 = this.transform;
        this.JJMOAMBLDHO = pTVar1;
        pTVar1 = pTVar1.Find("Item");
        pGVar2 = pTVar1.gameObject;
        this.NMKENJNFOME = pGVar2;
        pTVar1 = this.JJMOAMBLDHO.Find("Bar1");
        pGVar2 = pTVar1.gameObject;
        this.OJOKCDGIKFB = pGVar2;
        pTVar1 = this.JJMOAMBLDHO.Find("Emblem");
        pGVar2 = pTVar1.gameObject;
        pUVar3 = pGVar2.AddComponent<UI_GuildEmblem>();
        this.CKEKBAFFBPM = pUVar3;
        pTVar1 = this.JJMOAMBLDHO.Find("Item/Btn_info");
        pUVar4 = pTVar1.GetComponent<UIButton>();
        this.KCBGMDHGJMF = pUVar4;
        pTVar1 = this.JJMOAMBLDHO.Find("Item/Btn_cancel");
        pUVar4 = pTVar1.GetComponent<UIButton>();
        this.HINJCFJKJKH = pUVar4;
        pTVar1 = this.JJMOAMBLDHO.Find("Item/Info_Light/Label_Name");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        this.HMGMLAPEKHK = pUVar5;
        pTVar1 = this.JJMOAMBLDHO.Find("Item/Info_Light/Label_Last");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        this.OKECODHKCIO = pUVar5;
        pTVar1 = this.JJMOAMBLDHO.Find("Recommend/UI_Community_Btn_Recommend_Refresh");
        pUVar4 = pTVar1.GetComponent<UIButton>();
        this.OBHADIEIKHP = pUVar4;
        pTVar1 = this.JJMOAMBLDHO.Find("Recommend/UI_Community_Btn_Recommend_Terms");
        pUVar4 = pTVar1.GetComponent<UIButton>();
        this.GPPEDOBHFME = pUVar4;
        pTVar1 = this.JJMOAMBLDHO.Find("Item/Info_Light/Label_Now");
        pGVar2 = pTVar1.gameObject;
        this.AFHAMOADNCJ = pGVar2;
        pLVar10 = this.KCBGMDHGJMF.onClick;
        EventDelegate.Set(pLVar10, this.ClickInfo);
        pLVar10 = this.HINJCFJKJKH.onClick;
        EventDelegate.Set(pLVar10, this.ClickCancel);
        pLVar10 = this.GPPEDOBHFME.onClick;
        EventDelegate.Set(pLVar10, this.ClickSearchCondition);
        pLVar10 = this.OBHADIEIKHP.onClick;
        EventDelegate.Set(pLVar10, this.ClickResearch);
        pTVar1 = this.JJMOAMBLDHO.Find("Search");
        pGVar2 = pTVar1.gameObject;
        this.HFELHHHAFNI = pGVar2;
        pTVar1 = this.JJMOAMBLDHO.Find("Search/Text_Box/Label");
        pUVar7 = pTVar1.GetComponent<UIInput>();
        this.DDFKGLOFGDF = pUVar7;
        pTVar1 = this.JJMOAMBLDHO.Find("Recommend");
        pGVar2 = pTVar1.gameObject;
        this.MBPHBCPFCAD = pGVar2;
        pTVar1 = this.JJMOAMBLDHO.Find("Join_Us");
        pGVar2 = pTVar1.gameObject;
        this.BGBBGEAPLNB = pGVar2;
        pTVar1 = this.JJMOAMBLDHO.Find("Join_No_Request");
        pGVar2 = pTVar1.gameObject;
        this.PBIGBMHAGOB = pGVar2;
        this.DDFKGLOFGDF.selectAllTextOnFocus = false;
        pLVar10 = this.DDFKGLOFGDF.onSubmit;
        EventDelegate.Set(pLVar10, this.SubmitSearch);
        pTVar1 = this.JJMOAMBLDHO.Find("Item/Btn_cancel/Background/Label");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        pTVar8 = TableManager.Instance;
        pSVar9 = pTVar8.GetDescription("common0008");
        pUVar5.text = pSVar9;
        pTVar1 = this.JJMOAMBLDHO.Find("Item/Btn_info/Background/Label");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        pTVar8 = TableManager.Instance;
        pSVar9 = pTVar8.GetDescription("guardianmanage_0005");
        pUVar5.text = pSVar9;
        pTVar1 = this.JJMOAMBLDHO.Find("Search/Title_bg/Icon/Label");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        pTVar8 = TableManager.Instance;
        pSVar9 = pTVar8.GetDescription("guild_search_01");
        pUVar5.text = pSVar9;
        pUVar7 = this.DDFKGLOFGDF;
        pTVar8 = TableManager.Instance;
        pSVar9 = pTVar8.GetDescription("guild_search_02");
        pUVar7.defaultText = pSVar9;
        pTVar1 = this.JJMOAMBLDHO.Find("Recommend/Title_bg/Icon/Label");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        pTVar8 = TableManager.Instance;
        pSVar9 = pTVar8.GetDescription("guild_search_05");
        pUVar5.text = pSVar9;
        pTVar1 = this.JJMOAMBLDHO.Find("Recommend/UI_Community_Btn_Recommend_Terms/Label");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        pTVar8 = TableManager.Instance;
        pSVar9 = pTVar8.GetDescription("guild_search_10");
        pUVar5.text = pSVar9;
        pTVar1 = this.JJMOAMBLDHO.Find("Recommend/UI_Community_Btn_Recommend_Refresh/Label");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        pTVar8 = TableManager.Instance;
        pSVar9 = pTVar8.GetDescription("guild_search_17");
        pUVar5.text = pSVar9;
        pTVar1 = this.JJMOAMBLDHO.Find("Join_Us/Title_bg/Icon/Label");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        pTVar8 = TableManager.Instance;
        pSVar9 = pTVar8.GetDescription("guild_search_03");
        pUVar5.text = pSVar9;
        pTVar1 = this.JJMOAMBLDHO.Find("Join_No_Request");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        pTVar8 = TableManager.Instance;
        pSVar9 = pTVar8.GetDescription("guild_search_04");
        pUVar5.text = pSVar9;
        pUVar5 = this.AFHAMOADNCJ.GetComponent<UILabel>();
        pTVar8 = TableManager.Instance;
        pSVar9 = pTVar8.GetDescription("guild_info_03_4");
        pUVar5.text = pSVar9;
        return;
    }

    public void Update()
    {
        bool bVar1;

        if ((this.HCECBNAGDAI) != (false))
        {
            bVar1 = this.DDFKGLOFGDF.isSelected;
            if (bVar1)
            {
                this.HCECBNAGDAI = false;
                this.DDFKGLOFGDF.Set(String.Empty, true);
                return;
            }
        }
        return;
    }

    public void ClickInfo()
    {
        throw new NotImplementedException();
    }

    public void ClickCancel()
    {
        throw new NotImplementedException();
    }

    public void ClickSearchCondition()
    {
        throw new NotImplementedException();
    }

    public void ClickResearch()
    {
        throw new NotImplementedException();
    }

    public void SubmitSearch()
    {
        throw new NotImplementedException();
    }

    public void Set(GuildInfoObj DFEDDGLAIMB, bool HDJHKMJPJKA, Action DJGAFAIEFOB)
    {
        GameObject pGVar2;
        UILabel this_00;
        string pSVar4;
        int iStack_58;
        int iStack_54;

        this.AHFPNECPPKB = DFEDDGLAIMB;
        this.TurnOffAllGameObject();
        pGVar2 = this.OJOKCDGIKFB;
        UtilityClass.SetActiveSafe(pGVar2, true);
        UtilityClass.SetActiveSafe(this.NMKENJNFOME, true);
        this_00 = this.HMGMLAPEKHK;
        pSVar4 = DFEDDGLAIMB.mName;
        iStack_54 = DFEDDGLAIMB.mMemberCount;
        iStack_58 = DFEDDGLAIMB.mMaxMember;
        pSVar4 = UtilityClass.StrFormat_2("{0} ({1}/{2})", pSVar4, iStack_54, iStack_58);
        this_00.text = pSVar4;
        this.OKECODHKCIO.text = DFEDDGLAIMB.mIntro;
        this.AFHAMOADNCJ.SetActive((DFEDDGLAIMB.mJoinType) == (UI_Community.eGUILD_JOIN_TYPE.DIRECTLY));
        pGVar2 = this.KCBGMDHGJMF.gameObject;
        UtilityClass.SetActiveSafe(pGVar2, !HDJHKMJPJKA);
        pGVar2 = this.HINJCFJKJKH.gameObject;
        UtilityClass.SetActiveSafe(pGVar2, HDJHKMJPJKA);
        var uVar1 = DFEDDGLAIMB.mEmblem;
        this.CKEKBAFFBPM.Set_1(uVar1.mSymbol, uVar1.mSymbolColor, uVar1.mFrame, uVar1.mFrameColor);
        this.BIHIAPIOELA = DJGAFAIEFOB;
        return;
    }

    public void TurnOffAllGameObject()
    {
        GameObject pGVar1;

        pGVar1 = this.NMKENJNFOME;
        UtilityClass.SetActiveSafe(pGVar1, false);
        UtilityClass.SetActiveSafe(this.OJOKCDGIKFB, false);
        UtilityClass.SetActiveSafe(this.MBPHBCPFCAD, false);
        UtilityClass.SetActiveSafe(this.BGBBGEAPLNB, false);
        UtilityClass.SetActiveSafe(this.HFELHHHAFNI, false);
        UtilityClass.SetActiveSafe(this.PBIGBMHAGOB, false);
        pGVar1 = this.CKEKBAFFBPM.gameObject;
        UtilityClass.SetActiveSafe(pGVar1, false);
        return;
    }

}