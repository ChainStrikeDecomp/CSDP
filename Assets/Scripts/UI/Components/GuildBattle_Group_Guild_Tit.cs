using System;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;

public class GuildBattle_Group_Guild_Tit : MonoBehaviour
{
    private GuildNameInformation FLJMKINEOJP;
    private GuildNameInformation IFNEDBDNONH;
    private UIProgressBar KDHFFANHANK;
    private GameObject HPNOBAIFKII;
    private UIButton KCBGMDHGJMF;
    private GameObject EIHBECNPLHF;
    private GameObject NELPNOHAGDB;

    public class GuildNameInformation : MonoBehaviour
    {
        private UI_GuildEmblem CKEKBAFFBPM;
        private UILabel OECLEKLIFKP;
        private GameObject DAIKBHEPMOA;
        private GameObject CIMDNOBOHFA;
        private UILabel CEHKBGHDNOO;
        private UILabel AKAGCGEGFBP;
        private UILabel IJFMFHDPDNB;
    }

    public void Awake()
    {
        Transform pTVar2;
        GameObject pGVar3;
        GuildNameInformation pGVar4;
        UIButton pUVar5;
        UIButton this_00;
        UILabel pUVar6;
        TableManager pTVar7;
        string pSVar8;
        UIManager this_01;
        UI_ChatBar this_02;

        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Left");
        pGVar3 = pTVar2.gameObject;
        pGVar4 = pGVar3.AddComponent<GuildNameInformation>();
        this.FLJMKINEOJP = pGVar4;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Right");
        pGVar3 = pTVar2.gameObject;
        pGVar4 = pGVar3.AddComponent<GuildNameInformation>();
        this.IFNEDBDNONH = pGVar4;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Score_Guage/Progress_Color_blue");
        var pUVar5_pr = pTVar2.GetComponent<UIProgressBar>();
        this.KDHFFANHANK = pUVar5_pr;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Vs/Img_Vs");
        pGVar3 = pTVar2.gameObject;
        this.HPNOBAIFKII = pGVar3;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("UI_GuildBattle_Btn_Battle");
        this_00 = pTVar2.GetComponent<UIButton>();
        this.KCBGMDHGJMF = this_00;
        pTVar2 = this_00.transform;
        pTVar2 = pTVar2.Find("Background/Label");
        pUVar6 = pTVar2.GetComponent<UILabel>();
        pTVar7 = TableManager.Instance;
        pSVar8 = pTVar7.GetDescription("guild_default_44");
        pUVar6.text = pSVar8;
        pTVar2 = this.KCBGMDHGJMF.transform;
        pTVar2 = pTVar2.Find("Badge");
        pGVar3 = pTVar2.gameObject;
        this.EIHBECNPLHF = pGVar3;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("UI_GuildBattle_Btn_Practice");
        pUVar5 = pTVar2.GetComponent<UIButton>();
        pGVar3 = pUVar5.gameObject;
        pGVar3.SetActive(true);
        EventDelegate.Set(pUVar5.onClick, ClickPractice);
        pTVar2 = pUVar5.transform;
        pTVar2 = pTVar2.Find("Background/Label");
        pUVar6 = pTVar2.GetComponent<UILabel>();
        pTVar7 = TableManager.Instance;
        pSVar8 = pTVar7.GetDescription("guild_battle_15");
        pUVar6.text = pSVar8;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("UI_GuildBattle_Btn_Icon_Chat");
        pUVar5 = pTVar2.GetComponent<UIButton>();
        EventDelegate.Set(pUVar5.onClick, ClickChat);
        pTVar2 = pUVar5.transform;
        pTVar2 = pTVar2.Find("Background/Badge");
        pGVar3 = pTVar2.gameObject;
        this.NELPNOHAGDB = pGVar3;
        UtilityClass.SetActiveSafe(pGVar3, false);
        this_01 = UIManager.Instance;
        this_02 = this_01.CreateSubUI(UIManager.eSUB_UI.UI_ChatBar) as UI_ChatBar;
        pTVar2 = pUVar5.transform;
        this_02.Init_1(pTVar2, UI_ChatBar.eCHAT_TYPE.TYPE_A);
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("UI_GuildBattle_Btn_Icon_Help/Background");
        this_02.SetLeftAnchor(pTVar2, UI_ChatBar.eCHAT_TYPE.TYPE_A, 1);
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("UI_GuildBattle_Btn_Icon_Help");
        pUVar5 = pTVar2.GetComponent<UIButton>();
        EventDelegate.Set(pUVar5.onClick, ClickHelp);
        pTVar2 = this.KDHFFANHANK.transform;
        pTVar2 = pTVar2.parent;
        pGVar3 = pTVar2.gameObject;
        pGVar3.SetActive(false);
        pGVar3 = this.HPNOBAIFKII.gameObject;
        if ((pGVar3) != (null))
        {
            pGVar3.SetActive(false);
            return;
        }
    }

    public void Start()
    {
        Transform OHJPMCMDAFE;
        ChatManager this_00;

        OHJPMCMDAFE = this.HPNOBAIFKII.transform;
        UIUtilityClass.SetTextImageSprite(OHJPMCMDAFE);
        this_00 = ChatManager.Instance;
        this_00.SubscribeWhisper(this.NELPNOHAGDB);
        return;
    }

    internal void UnSubWhisperBadge()
    {
        throw new NotImplementedException();
    }

    internal void ClickChat()
    {
        throw new NotImplementedException();
    }

    internal void ClickHelp()
    {
        throw new NotImplementedException();
    }

    internal void ClickPractice()
    {
        throw new NotImplementedException();
    }
}