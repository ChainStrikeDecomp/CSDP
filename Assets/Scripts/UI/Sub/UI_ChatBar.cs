using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static ChatManager;
using static EventDelegate;
using static GameDefine;
using static TCPDefine;
using static UI_Community_Chat;
using static UIRect;

public class UI_ChatBar : BaseSubUI
{
    private Transform JJMOAMBLDHO;
    private UI_Community_Chat.ChatLabel AFDAEOEMOCO;
    private TweenAlpha CJFHKOCHLFA;
    private GameObject JNBBENINIGL;
    private UIPanel DIPAEFNKOJG;
    private UISprite MHGONPEKLOG;
    private List<UI_Community_Chat.ChatLabel> JNBHFCANBHK;

    public void Init_1(Transform DMPCKJLPPBC, UI_ChatBar.eCHAT_TYPE MIKGDGFOFFE)
    {
        int iVar1;
        ChatLabel pDVar2;
        GameObject pGVar3;
        ChatLabel pUVar4;
        UISprite pUVar5;
        int index;
        Transform pTVar6;
        List<ChatLabel> this_00;
        Vector3 VVar7;

        this.JJMOAMBLDHO.parent = DMPCKJLPPBC;
        pTVar6 = this.JJMOAMBLDHO;
        VVar7 = Vector3.one;
        pTVar6.localScale = VVar7;
        pTVar6 = this.JJMOAMBLDHO;
        VVar7 = Vector3.one;
        pTVar6.localPosition = VVar7;
        index = 0;
        while (true)
        {
            iVar1 = this.JNBHFCANBHK.Count;
            this_00 = this.JNBHFCANBHK;
            if ((iVar1) <= (index))
            {
                break;
            }
            pDVar2 = this_00[index];
            pTVar6 = pDVar2.transform;
            pTVar6 = pTVar6.parent;
            pGVar3 = pTVar6.gameObject;
            pGVar3.SetActive(false);
            index = (index) + (1);
        }
        pDVar2 = this_00[(int)MIKGDGFOFFE];
        pTVar6 = pDVar2.transform;
        pTVar6 = pTVar6.parent;
        pGVar3 = pTVar6.gameObject;
        pGVar3.SetActive(true);
        pUVar4 = this.JNBHFCANBHK[(int)MIKGDGFOFFE];
        this.AFDAEOEMOCO = pUVar4;
        pDVar2 = this.JNBHFCANBHK[(int)MIKGDGFOFFE];
        pTVar6 = pDVar2.transform;
        pTVar6 = pTVar6.parent;
        pTVar6 = pTVar6.Find("Bg");
        pUVar5 = pTVar6.GetComponent<UISprite>();
        this.MHGONPEKLOG = pUVar5;
        this.JNBBENINIGL.SetActive(false);
        return;
    }

    public override void Awake()
    {
        int iVar1;
        List<UI_Community_Chat.ChatLabel> pLVar2;
        Transform pTVar3;
        GameObject pGVar4;
        UI_Community_Chat.ChatLabel pDVar5;
        UI_Community_Chat.ChatLabel this_00;
        TweenAlpha pTVar6;
        UIPanel pUVar7;
        int index;
        List<EventDelegate> GKMEFHBPPKM;

        base.Awake();
        this.JJMOAMBLDHO = this.LOOBBJGDEEF;
        pLVar2 = new();
        this.JNBHFCANBHK = pLVar2;
        pTVar3 = this.JJMOAMBLDHO.Find("BarBg/TableItem");
        pGVar4 = pTVar3.gameObject;
        pDVar5 = pGVar4.AddComponent<UI_Community_Chat.ChatLabel>();
        pLVar2.Add(pDVar5);
        pLVar2 = this.JNBHFCANBHK;
        pTVar3 = this.JJMOAMBLDHO.Find("Atype/TableItem");
        pGVar4 = pTVar3.gameObject;
        pDVar5 = pGVar4.AddComponent<UI_Community_Chat.ChatLabel>();
        pLVar2.Add(pDVar5);
        pLVar2 = this.JNBHFCANBHK;
        pTVar3 = this.JJMOAMBLDHO.Find("Btype/TableItem");
        pGVar4 = pTVar3.gameObject;
        pDVar5 = pGVar4.AddComponent<UI_Community_Chat.ChatLabel>();
        pLVar2.Add(pDVar5);
        pLVar2 = this.JNBHFCANBHK;
        pTVar3 = this.JJMOAMBLDHO.Find("Ctype/TableItem");
        pGVar4 = pTVar3.gameObject;
        pDVar5 = pGVar4.AddComponent<UI_Community_Chat.ChatLabel>();
        pLVar2.Add(pDVar5);
        index = 0;
        while (true)
        {
            iVar1 = this.JNBHFCANBHK.Count;
            if ((iVar1) <= (index))
            {
                break;
            }
            this_00 = this.JNBHFCANBHK[index];
            this_00.Awake();
            index = (index) + (1);
        }
        pGVar4 = this.gameObject;
        this.JNBBENINIGL = pGVar4;
        pTVar6 = this.GetComponent<TweenAlpha>();
        this.CJFHKOCHLFA = pTVar6;
        pUVar7 = this.JJMOAMBLDHO.GetComponent<UIPanel>();
        this.DIPAEFNKOJG = pUVar7;
        GKMEFHBPPKM = this.CJFHKOCHLFA.onFinished;
        EventDelegate.Set(GKMEFHBPPKM, () =>
        {
            UtilityClass.SetActiveSafe(JNBBENINIGL, false);
            DIPAEFNKOJG.alpha = 1;
        });
        pGVar4 = this.JNBBENINIGL;
        UtilityClass.SetActiveSafe(pGVar4, false);
        return;
    }

    public enum eCHAT_TYPE
    {
        NONE = 0,
        TYPE_A = 1,
        TYPE_B = 2,
        TYPE_C = 3,
        MAX_COUNT = 4
    }

    public void Init(Transform DMPCKJLPPBC)
    {
        UI_Community_Chat.ChatLabel pUVar1;
        UI_Community_Chat.ChatLabel this_00;
        UISprite pUVar2;
        Transform pTVar3;
        Vector3 VVar4;

        this.JJMOAMBLDHO.parent = DMPCKJLPPBC;
        pTVar3 = this.JJMOAMBLDHO;
        VVar4 = Vector3.one;
        pTVar3.localScale = VVar4;
        pTVar3 = this.JJMOAMBLDHO;
        VVar4 = Vector3.one;
        pTVar3.localPosition = VVar4;
        this.JNBBENINIGL.SetActive(true);
        pUVar1 = this.JNBHFCANBHK[0];
        this.AFDAEOEMOCO = pUVar1;
        this_00 = this.JNBHFCANBHK[0];
        pTVar3 = this_00.transform;
        pTVar3 = pTVar3.parent;
        pTVar3 = pTVar3.Find("Bg");
        pUVar2 = pTVar3.GetComponent<UISprite>();
        this.MHGONPEKLOG = pUVar2;
        this.JNBBENINIGL.SetActive(false);
        return;
    }

    public void InitBattle(Transform DMPCKJLPPBC)
    {
        UI_Community_Chat.ChatLabel pUVar1;
        UI_Community_Chat.ChatLabel this_00;
        UISprite this_01;
        Transform pTVar2;
        Vector3 VVar3;

        this.JJMOAMBLDHO.parent = DMPCKJLPPBC;
        pTVar2 = this.JJMOAMBLDHO;
        VVar3 = Vector3.one;
        pTVar2.localScale = VVar3;
        pTVar2 = this.JJMOAMBLDHO;
        VVar3 = Vector3.one;
        pTVar2.localPosition = VVar3;
        pUVar1 = this.JNBHFCANBHK[0];
        this.AFDAEOEMOCO = pUVar1;
        this_00 = this.JNBHFCANBHK[0];
        pTVar2 = this_00.transform;
        pTVar2 = pTVar2.parent;
        pTVar2 = pTVar2.Find("Bg");
        this_01 = pTVar2.GetComponent<UISprite>();
        this.MHGONPEKLOG = this_01;
        this_01.width = 500;
        return;
    }

    public void SetLeftAnchor(Transform MAEPMFDOBHG, UI_ChatBar.eCHAT_TYPE OMFLOJFMKNO, int MJHECMLALEI)
    {
        bool bVar1;
        Transform x;
        UIRect this_00;

        x = this.GetAnchorTransform(OMFLOJFMKNO);
        bVar1 = x != null;
        if (!(bVar1))
        {
            return;
        }
        this_00 = x.GetComponent<UIWidget>();
        this_00.leftAnchor.Set(MAEPMFDOBHG, MJHECMLALEI, 5.0f);
        this_00.ResetAnchors();
        return;
    }

    public Transform GetAnchorTransform(UI_ChatBar.eCHAT_TYPE OMFLOJFMKNO)
    {
        Transform pTVar1;
        string ppSVar2;

        if ((OMFLOJFMKNO) == (eCHAT_TYPE.TYPE_C))
        {
            pTVar1 = this.JJMOAMBLDHO;
            ppSVar2 = "Ctype/Bg";
        }
        else if (OMFLOJFMKNO == eCHAT_TYPE.TYPE_B)
        {
            pTVar1 = this.JJMOAMBLDHO;
            ppSVar2 = "Btype/Bg";
        }
        else
        {
            if ((OMFLOJFMKNO) != (eCHAT_TYPE.TYPE_A))
            {
                return null;
            }
            pTVar1 = this.JJMOAMBLDHO;
            ppSVar2 = "Atype/Bg";
        }
        pTVar1 = pTVar1.Find(ppSVar2);
        return pTVar1;
    }

    public void SetMessage(HistoryStr PGHADIBGBJC)
    {
        bool bVar1;
        UPTutorialManager this_00;
        ChatManager pAVar2;
        HistoryStr CStack_3c0;
        HistoryStr CStack_1f8;

        this_00 = UPTutorialManager.Instance;
        bVar1 = this_00.IsRunning;
        if (!(bVar1))
        {
            pAVar2 = ChatManager.Instance;
            if ((pAVar2.mChatTabType) == TCPDefine.CHAT_TYPE.GUILD)
            {
                CStack_1f8 = PGHADIBGBJC;
                this.SetGuildMessage(CStack_1f8);
            }
            else
            {
                CStack_3c0 = PGHADIBGBJC;
                this.SetNormalMessage(CStack_3c0);
            }
        }
        return;
    }

    public void SetGuildMessage(HistoryStr PGHADIBGBJC)
    {
        CHAT_TYPE uVar1;
        ELEGEND_CHAR_TYPE INNLCCEGGAC;
        bool OAMAPIBMELE;
        UserInfo pUVar2;
        bool uVar3;
        ChatManager this_00;
        string NCBKBOGDOJO;
        Action PLMNBDPBEGC;
        string CGNEHDAOPEB;
        long NCBKBOGDOJO_00;
        CHAT_TYPE OMFLOJFMKNO;
        GameObject BGPFPBHEKJL;
        ChatLabel this_01;
        GuildUserObj GStack_d8;

        uVar1 = PGHADIBGBJC.type;
        if ((uVar1) <= CHAT_TYPE.ALARM)
        {
            if ((uVar1) == CHAT_TYPE.GUILD_ALARM_NOTICE)
            {
                PGHADIBGBJC.nickname = string.Empty;
            }
        }
        else if (uVar1 == CHAT_TYPE.ACQUIRE || uVar1 == CHAT_TYPE.ACQUIRE_GUILD)
        {
            if ((PGHADIBGBJC.guildUID) < (1))
            {
                return;
            }
            pUVar2 = UserInfo.Instance;
            GStack_d8 = pUVar2.mGuildUserInfo;
            uVar3 = Inlined.FUN_024e6cac(PGHADIBGBJC.guildUID, GStack_d8.mGuildUID);
            if (!uVar3)
            {
                return;
            }
        }
        BGPFPBHEKJL = this.JNBBENINIGL;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
        OMFLOJFMKNO = PGHADIBGBJC.type;
        if (OMFLOJFMKNO == CHAT_TYPE.ACQUIRE || OMFLOJFMKNO == CHAT_TYPE.ACQUIRE_GUILD)
        {
            pUVar2 = UserInfo.Instance;
            GStack_d8 = pUVar2.mGuildUserInfo;
            OMFLOJFMKNO = PGHADIBGBJC.type;
            OAMAPIBMELE = (GStack_d8.mGuildUID) == (PGHADIBGBJC.guildUID);
        }
        else
        {
            OAMAPIBMELE = false;
        }
        this_01 = this.AFDAEOEMOCO;
        NCBKBOGDOJO_00 = PGHADIBGBJC.userID;
        CGNEHDAOPEB = PGHADIBGBJC.nickname;
        INNLCCEGGAC = PGHADIBGBJC.legendType;
        this_00 = ChatManager.Instance;
        NCBKBOGDOJO = Inlined.FUN_024e6cc8(PGHADIBGBJC.userID);
        PLMNBDPBEGC = this_00.SetNameAction(NCBKBOGDOJO);
        this_01.Set(OMFLOJFMKNO, CGNEHDAOPEB, NCBKBOGDOJO_00, INNLCCEGGAC, PLMNBDPBEGC, PGHADIBGBJC.label1, PGHADIBGBJC.label2, PGHADIBGBJC.itemName, PGHADIBGBJC.objectAction, PGHADIBGBJC.charName, (PGHADIBGBJC.isObjectAwaken) != (false), PGHADIBGBJC.objectGrade, OAMAPIBMELE, true);
        if ((this.CJFHKOCHLFA) != (null))
        {
            this.CJFHKOCHLFA.ResetToBeginning();
            this.CJFHKOCHLFA.delay = 3.0f;
            if ((this.CJFHKOCHLFA) != (null))
            {
                this.CJFHKOCHLFA.PlayForward();
                return;
            }
        }
    }

    public void SetHide()
    {
        bool bVar1;
        UIPanel pUVar2;
        GameObject BGPFPBHEKJL;

        bVar1 = this.JNBBENINIGL.activeSelf;
        if (!(bVar1))
        {
            return;
        }
        BGPFPBHEKJL = this.JNBBENINIGL;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
        pUVar2 = this.DIPAEFNKOJG;
        pUVar2.alpha = 1;
        return;
    }

    public void SetNormalMessage(HistoryStr PGHADIBGBJC)
    {
        CHAT_TYPE uVar1;
        CHAT_TYPE OMFLOJFMKNO;
        ELEGEND_CHAR_TYPE INNLCCEGGAC;
        UserInfo this_00;
        Transform pTVar2;
        UIWidget pUVar3;
        ChatManager this_01;
        string NCBKBOGDOJO;
        Action PLMNBDPBEGC;
        UILabel.Overflow LNENGBAHBKI;
        string CGNEHDAOPEB;
        long NCBKBOGDOJO_00;
        ChatLabel pUVar4;
        GameObject BGPFPBHEKJL;
        AnchorPoint pUVar5;
        UILabel this_02;
        long lVar6;
        UserInfoObj local_128;

        uVar1 = PGHADIBGBJC.type;
        if ((uVar1) <= CHAT_TYPE.GUILD_ALARM_SUBMASTER)
        {
            if ((CHAT_TYPE.GUILD_ALARM_SUBMASTER) < (uVar1))
            {
                return;
            }
            if (uVar1 != CHAT_TYPE.MINE && uVar1 != CHAT_TYPE.WHISPHER && uVar1 != CHAT_TYPE.GUILD && uVar1 != CHAT_TYPE.GUILD_ALARM_JOIN && uVar1 != CHAT_TYPE.GUILD_ALARM_WITHDRAW && uVar1 != CHAT_TYPE.GUILD_ALARM_MASTER && uVar1 != CHAT_TYPE.GUILD_ALARM_SUBMASTER)
            {
                if ((uVar1) != CHAT_TYPE.GUILD_ALARM_NOTICE)
                {
                    return;
                }
                PGHADIBGBJC.nickname = string.Empty;
            }
        }
        else if (uVar1 == CHAT_TYPE.ACQUIRE || uVar1 == CHAT_TYPE.ACQUIRE_GUILD)
        {
            if ((4) < (PGHADIBGBJC.objectGrade))
            {
                lVar6 = PGHADIBGBJC.userID;
                this_00 = UserInfo.Instance;
                local_128 = this_00.UserInfoObj;
                if ((lVar6) == (local_128.mUserId))
                {
                    return;
                }
            }
        }
        else if ((uVar1 != CHAT_TYPE.ALARM) && (uVar1 > CHAT_TYPE.GUILD_BATTLE_GUARDIAN_END || uVar1 < CHAT_TYPE.GUILD_BATTLE_DAY_START))
        {
            return;
        }
        BGPFPBHEKJL = this.JNBBENINIGL;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
        pUVar4 = this.AFDAEOEMOCO;
        if (PGHADIBGBJC.type == CHAT_TYPE.GUILD_BATTLE_DAY_START || PGHADIBGBJC.type == CHAT_TYPE.GUILD_BATTLE_DAT_WIN || PGHADIBGBJC.type == CHAT_TYPE.GUILD_BATTLE_DAY_LOSE || PGHADIBGBJC.type == CHAT_TYPE.GUILD_BATTLE_GUARDSTONE_START ||
            PGHADIBGBJC.type == CHAT_TYPE.GUILD_BATTLE_GUARDSTONE_WIN || PGHADIBGBJC.type == CHAT_TYPE.GUILD_BATTLE_GUARDSTONE_LOSE || PGHADIBGBJC.type == CHAT_TYPE.GUILD_BATTLE_GUARDIAN_START || PGHADIBGBJC.type == CHAT_TYPE.GUILD_BATTLE_GUARDIAN_END)
        {
            pTVar2 = pUVar4.mLbNormal.transform;
            pUVar3 = pTVar2.GetComponent<UIWidget>();
            pUVar5 = pUVar3.rightAnchor;
            pTVar2 = this.transform;
            pTVar2 = pTVar2.parent;
            pUVar5.Set(pTVar2, 0.0f, -(30.0f));
            this_02 = this.AFDAEOEMOCO.mLbNormal;
            LNENGBAHBKI = UILabel.Overflow.ClampContent;
        }
        else
        {
            pTVar2 = pUVar4.mLbNormal.transform;
            pUVar3 = pTVar2.GetComponent<UIWidget>();
            pUVar5 = pUVar3.rightAnchor;
            pUVar5.Set(null, 0.0f, 0.0f);
            this_02 = this.AFDAEOEMOCO.mLbNormal;
            LNENGBAHBKI = UILabel.Overflow.ResizeFreely;
        }
        this_02.overflowMethod = LNENGBAHBKI;
        OMFLOJFMKNO = PGHADIBGBJC.type;
        pUVar4 = this.AFDAEOEMOCO;
        CGNEHDAOPEB = PGHADIBGBJC.nickname;
        NCBKBOGDOJO_00 = PGHADIBGBJC.userID;
        INNLCCEGGAC = PGHADIBGBJC.legendType;
        this_01 = ChatManager.Instance;
        NCBKBOGDOJO = Inlined.FUN_024e6cc8(PGHADIBGBJC.userID);
        PLMNBDPBEGC = this_01.SetNameAction(NCBKBOGDOJO);
        pUVar4.Set(OMFLOJFMKNO, CGNEHDAOPEB, NCBKBOGDOJO_00, INNLCCEGGAC, PLMNBDPBEGC, PGHADIBGBJC.label1, PGHADIBGBJC.label2, PGHADIBGBJC.itemName, PGHADIBGBJC.objectAction, PGHADIBGBJC.charName, (PGHADIBGBJC.isObjectAwaken) != (false), PGHADIBGBJC.objectGrade, false, true);
        if ((this.CJFHKOCHLFA) != (null))
        {
            this.CJFHKOCHLFA.ResetToBeginning();
            this.CJFHKOCHLFA.delay = 3.0f;
            if ((this.CJFHKOCHLFA) != (null))
            {
                this.CJFHKOCHLFA.PlayForward();
                return;
            }
        }
    }

    public void SetPanelDepth(int NEHLMGJCGGH)
    {
        UIPanel this_00;

        this_00 = this.GetComponent<UIPanel>();
        this_00.depth = NEHLMGJCGGH;
        return;
    }
}