using Goto;
using hive;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Tutorial;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SocialPlatforms;
using static EventDelegate;
using static GameDefine;
using static Goto.ToMove;
using static hive.ResultAPI;
using static UIManager;
using static UPResourceManager;

public class UI_Lobby : BaseMainUI
{
    private GameObject CEPKIDGLBCN;
    private GameObject OINJGHEAODC;
    private GameObject LBDOLOKLPEP;
    private GameObject BLLCOELDBFO;
    private GameObject COHHJIILCON;
    private GameObject FGEDFOMJJGD;
    private GameObject NELPNOHAGDB;
    private GameObject JNCMMLHICOF;
    private GameObject LIJBKGEJJBP;
    private GameObject KOOELBAHECK;
    private GameObject MBMBFCEJKDK;
    private GameObject NPKIGFILGFK;
    private Transform[] AJFKKECBIFJ;
    private UIButton[] KNFNMJPEEAH;
    private List<ViewPawn> GIGPELOBEEF;
    private List<UITweener> JBADLGFEKCK;
    private float EDNNNNDNCPC;
    private UIPanel LPGKDMNBDCJ;
    private UIPanel HKNEEFLJMGL;
    private Camera HCKFIMDOPAG;
    private Camera LOGCCNHEFNH;
    private Camera EOIEBFKAKAN;
    private Camera FBDEAEPEIBF;
    private List<ButtonPositionInfo> AKNMGFOLEBK;
    private List<UISprite> KBINOMBIPDF;
    private UI_Lobby_BackGroundCameraScroll GBFBPPKBNHO;
    private UIScrollView FDHDKFEKNLE;
    private UI_Lobby_Chapter MOHEOPJHGLC;
    private UI_Lobby_BackGround FANEEJGAMAC;
    private UI_Lobby_Object OOJLADBJHOL;
    private UIButton NHFHOFODOOA;
    private UIButton EELPIMNJPJB;
    private UIButton ANMOAOKEKKJ;
    private UI_TopInfo HEFEKHLDEBK;
    private UIButton HGGJCNDIKMC;
    private UIButton EFDMIDFMKML;
    private UILabel BKKNDGGBGLK;
    private UILabel NNBKMHPLKLA;
    private bool NGNHHMKFMBI;
    private Vector3 KEIAEFOPMNP;
    private float GPPDCAOMAPI;
    private bool CHPNBBJJFCF;
    private Animator JILFADICGGE;
    private Dictionary<ECAMERA_STATE, int> EHDOPGELKAO;
    private static ECAMERA_STATE JNHHAHGGEHA;
    private static float GEDCALLKAAJ;
    private WaitForSeconds DGKACMPJOCH;
    private WaitForSeconds FGNOIKNKPHH;
    private UILabel KHHIHBKEFNE;
    private UILabel EGGJLJCHEFA;
    private UILabel AENODMPMPAD;
    private UILabel CPAAIEJBGDK;
    private UILabel HMMFDCHJLIL;
    private UILabel FJGNJODCDNL;
    private UILabel HEGEJIOPIMN;
    private UILabel IPJLNCMHJJN;
    private UILabel ODGJHANDDDG;
    private List<UIButton> JGGOHPAKBPG;
    private List<UILabel> KJGGKGDFGDE;
    private List<GameObject> HNIJCMLNLMD;
    private List<GameObject> MNKHPMGADML;
    private List<UIButton> FLILEHHCOHP;
    private List<UILabel> IHDBONANKKN;
    private GameObject DNHPACCCNNI;
    private GameObject MGDNOMHOLCH;
    private TweenAlpha ODHBHHFPJMN;
    private TweenScale PNMBMFKJLHJ;
    private TweenScale ELHKDNDFILL;
    private bool ADIINOANBGL;
    private bool ODHILFPAKHP;
    private TweenAlpha NHLELAAKFOD;
    private TweenRotation GGMFMJAMDHB;
    private TweenScale LGKNACCPMJE;
    private TweenAlpha NOHOOHHOBFC;
    private TweenRotation DMBEPADLCOC;
    private TweenScale CCABBIAPPNA;
    private UIButton DLKMIHAPBFA;
    private UIButton IJCPEGGIHBN;
    private UI_Lobby_QuestBar NKILEHJBEDI;
    private GameObject GDOECNAGGFK;
    private UI_Lobby_RightButtons GMEIIKOGMFO;
    private bool FEEMAHMHBHB;
    private bool PEBLNNGJNIM;
    private GameObject FEGDKBDAPII;
    private GameObject DDHDLMNLHIJ;
    private GameObject HGKOFICMBNI;
    private BoxCollider LJBMMAPGGNA;
    private readonly int NPCIEIPAICK;
    private bool NGFBMKINGCE;
    private GameObject IKPJPBIMPLO;
    private GameObject KBDNFGHPPHO;
    private Dictionary<MENU_TYPE, bool> OKCIHCHMAPN;
    public int nTempsss;
    private UIButton[] GMFAJJAPHBJ;
    private UIGrid GDMNEIDDGOF;
    private UIButton JJDIPEAOGPL;
    private UILabel BDHOJFNGJJA;
    private GameObject PLCFNBKIIJN;
    private WaitForSeconds MGKEPHIOJBG;

    public struct ButtonPositionInfo
    {
        public Transform mTfButton;
        public Transform mTfPostion;
        public BoxCollider mBoxCollider;
    }

    public enum ECAMERA_STATE
    {
        MAIN = 0,
        MAIN_TO_CONTENTS = 1,
        CONTENTS = 2,
        CONTENTS_TO_MAIN = 3
    }

    public enum MENU_TYPE
    {
        LOBBY_BATCH = 0,
        REFINERY = 1,
        COMBINATION = 2,
        SPECIAL_MISSION = 3,
        CHALLENGE = 4,
        COMMUNITY = 5,
        EQUIPMENT = 6,
        COLLECTION = 7,
        QUEST = 8,
        NEXUS = 9,
        GUILD_WAR = 10,
        DIMENSION_SHIFT = 11,
        UNIQUE_SHOP = 12,
        COSTUME_SHOP = 13,
        EXPEDITION = 14,
        ENUM_COUNT = 15
    }

    public enum NOTICE_TYPE
    {
        NOTICE = 0,
        EVENT = 1,
        OFFICIAL_CAFE = 2,
        TWITTER_CAFE = 3,
        ENUM_COUNT = 3
    }

    public int PageIndex
    {
        get
        {
            int iVar1;

            if ((UI_Lobby.JNHHAHGGEHA) == ECAMERA_STATE.MAIN)
            {
                iVar1 = 1;
            }
            else
            {
                iVar1 = (UI_Lobby.JNHHAHGGEHA == ECAMERA_STATE.CONTENTS) ? 2 : 0;
            }
            return iVar1;
        }
    }

    public float CurrentViewPositionRateToContentsPage
    {
        get
        {
            bool bVar1;
            int iVar2;
            UI_Lobby_BackGroundCameraScroll x;
            float fVar3;

            iVar2 = PageIndex;
            if ((iVar2) == (2))
            {
                x = this.GBFBPPKBNHO;
                bVar1 = x != null;
                if (bVar1)
                {
                    fVar3 = this.GBFBPPKBNHO.CurrentViewPositionRate;
                    return fVar3;
                }
            }
            return -(1.0f);
        }
    }

    public void OnEnable()
    {
        HiveV4Info.SetEngagementReady(true);
        return;
    }

    public void Start()
    {
        bool bVar2;
        int PLMGPGEFEIJ;
        LoadingTimeProfiler pLVar3;
        Camera this_00;
        UserInfo pUVar4;
        UserInfo pUVar5;
        UPTutorialManager this_01;
        IWhisperBadge this_02;
        UI_Lobby.ECAMERA_STATE DJGCFHHJPLL;
        UI_Lobby.ECAMERA_STATE iVar8;
        IWhisperBadge pIVar13;
        GameObject DFHNONAEDNG;
        GameObject FJPKOIIGKJP;
        GameDefine.UserInfoObj GStack_128;

        pLVar3 = LoadingTimeProfiler.Instance;
        pLVar3.ProfilingLoad("UI_Lobby Start");
        iVar8 = UI_Lobby.JNHHAHGGEHA;
        if ((iVar8) != ECAMERA_STATE.MAIN)
        {
            if ((iVar8) != ECAMERA_STATE.CONTENTS_TO_MAIN)
            {
                this_00 = this.LOGCCNHEFNH.GetComponent<Camera>();
                this_00.fieldOfView = 65.0f;
                DJGCFHHJPLL = UI_Lobby.ECAMERA_STATE.CONTENTS;
            } else
            {
                DJGCFHHJPLL = UI_Lobby.ECAMERA_STATE.MAIN;
            }
        } else
        {
            DJGCFHHJPLL = UI_Lobby.ECAMERA_STATE.MAIN;
        }
        this.PlayCameraAnimation(DJGCFHHJPLL);
        pUVar4 = UserInfo.Instance;
        bVar2 = pUVar4.IsDoingVisit();
        if (bVar2)
        {
            pUVar4 = UserInfo.Instance;
            pUVar5 = UserInfo.Instance;
            GStack_128 = pUVar5.VisitUserInfoObj;
        }
        else
        {
            pUVar4 = UserInfo.Instance;
            pUVar5 = UserInfo.Instance;
            GStack_128 = pUVar5.UserInfoObj;
        }
        PLMGPGEFEIJ = pUVar4.GetRepresentativeCharResourceTableID_ByCharUID(GStack_128.mRepresentative);
        this.UpdateProfileImage(PLMGPGEFEIJ);
        this_01 = UPTutorialManager.Instance;
        this_01.Check();
        this.RefreshLobbyInfo();
        this.RefreshArenaInfo();
        this.RequestOneShotItems();
        bVar2 = Flag.IsOpenning;
        if (!(bVar2))
        {
            HiveV4Info.CheckAndRunPurchaseInAppStoreForiOS();
        }
        pIVar13 = this.mIWhisper;
        if (pIVar13 != null)
        {
            pIVar13.Unsubscribe();
            this.mIWhisper = null;
        }
        pUVar4 = UserInfo.Instance;
        bVar2 = pUVar4.IsDoingVisit();
        DFHNONAEDNG = this.NELPNOHAGDB;
        if (bVar2)
        {
            this_02 = new SubscribeWhisperBadge(DFHNONAEDNG);
        }
        else
        {
            FJPKOIIGKJP = this.JNCMMLHICOF;
            this_02 = new SubscribeWhisperBadgeTypeSec(DFHNONAEDNG, FJPKOIIGKJP);
        }
        this.mIWhisper = this_02;
        pLVar3 = LoadingTimeProfiler.Instance;
        pLVar3.ProfilingLoad("UI_Lobby Start");
        return;
    }

    public void UpdateProfileImage(int PLMGPGEFEIJ)
    {
        TableManager this_00;
        Transform pTVar1;
        UISprite AFGHGGHIJIN;
        CharRscTableStr GStack_b8;

        if ((0) < (PLMGPGEFEIJ))
        {
            this_00 = TableManager.Instance;
            GStack_b8 = this_00.GetCharResourceTable(PLMGPGEFEIJ);
            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("Group_Main/UI_Top/UI_Profile/Frame/Portrait");
            AFGHGGHIJIN = pTVar1.GetComponent<UISprite>();
            UIUtilityClass.SetSprite(GStack_b8.mPortraitSprite, AFGHGGHIJIN);
        }
        return;
    }

    public void RequestOneShotItems()
    {
        bool bVar1;
        UPTutorialManager this_00;
        TableManager this_01;
        GameInfo pGVar3;
        UIManager this_02;
        BaseSubUI x;
        RealTimePvPManager this_03;
        UserInfo this_04;
        GameObject this_05;
        GameTableDataStr GVar4;

        this_00 = UPTutorialManager.Instance;
        bVar1 = this_00.IsRunning;
        if (!(bVar1))
        {
            bVar1 = ToMove.HasGotoInfo;
            if ((!(bVar1)) && PageIndex == 1)
            {
                this_01 = TableManager.Instance;
                GVar4 = this_01.GetGameInfo(0x186a5, 0);
                bVar1 = EditorGameOption.IsValidTutorial;
                if (bVar1)
                {
                    pGVar3 = GameInfo.Instance;
                    bVar1 = pGVar3.IsClearedStage(GVar4.mValue01, true);
                    if (!(bVar1))
                    {
                        return;
                    }
                }
                this_05 = this.FEGDKBDAPII;
                pGVar3 = GameInfo.Instance;
                bVar1 = pGVar3.IsClearedStage(this.NPCIEIPAICK, true);
                this_05.SetActive(!bVar1);
                this_02 = UIManager.Instance;
                x = this_02.GetSubUI(UIManager.eSUB_UI.UI_Goodwill_Battle_Request_Popup);
                bVar1 = x != null;
                if (!(bVar1))
                {
                    this_03 = RealTimePvPManager.Instance;
                    bVar1 = this_03.GetFriendShipBattle();
                    if (!(bVar1))
                    {
                        this_04 = UserInfo.Instance;
                        bVar1 = this_04.IsDoingVisit();
                        if (!(bVar1))
                        {
                            NetworkManager.Instance.SendPacket<HttpData_AttendanceReward>(new(), (IHDIMAPMCNH) =>
                            {
                                bool bVar2;
                                int KMJIGEAELGD;
                                UPTutorialManager this_00;
                                object pUVar3;
                                UIManager pUVar4;
                                UI_Login_Reward_Popup this_01;
                                TableManager pTVar5;
                                UI_Popup_Update this_02;
                                GameInfo this_03;
                                string pSVar6;
                                int iStack_34;

                                this_00 = UPTutorialManager.Instance;
                                bVar2 = this_00.IsRunning;
                                if (bVar2)
                                {
                                    return;
                                }
                                bVar2 = EditorGameOption.IsValid_HiveModule;
                                if (bVar2)
                                {
                                    HiveV4Info.TryInappRestore((PGCBADOMOKE) =>
                                    {
                                        CommonMessageBox this_00;
                                        TableManager pTVar1;
                                        string NIALLLEJJJA;
                                        string AHFAENKFOJE;
                                        string AACDGMKJPIM;

                                        if (!(PGCBADOMOKE))
                                        {
                                            return;
                                        }
                                        this_00 = CommonMessageBox.Instance;
                                        pTVar1 = TableManager.Instance;
                                        NIALLLEJJJA = pTVar1.GetDescription("server_msg0036");
                                        AACDGMKJPIM = String.Empty;
                                        pTVar1 = TableManager.Instance;
                                        AHFAENKFOJE = pTVar1.GetDescription("common0003");
                                        this_00.ShowOk(NIALLLEJJJA, AACDGMKJPIM, AHFAENKFOJE, null);
                                        return;
                                    }, false);
                                }
                                pUVar3 = IHDIMAPMCNH["popup"];
                                bVar2 = Convert.ToBoolean(pUVar3);
                                if (!(bVar2))
                                {
                                    pTVar5 = TableManager.Instance;
                                    bVar2 = pTVar5.IsNewApp();
                                    if (!(bVar2))
                                    {
                                        this.FEEMAHMHBHB = true;
                                        if ((this.PEBLNNGJNIM) == (false))
                                        {
                                            return;
                                        }
                                        this.FEEMAHMHBHB = false;
                                        this_03 = GameInfo.Instance;
                                        this_03.CheckLobbyShopPopup(() =>
                                        {
                                            bool bVar1;
                                            int iVar2;
                                            UPTutorialManager this_00;
                                            GameInfo this_01;
                                            bVar1 = EditorGameOption.IsValid_HiveModule;
                                            if (bVar1)
                                            {
                                                bVar1 = LocalPlayerData.GetBool(LocalPlayerData.Type.ENABLED_REVIEW);
                                                if (bVar1)
                                                {
                                                    this_00 = UPTutorialManager.Instance;
                                                    bVar1 = this_00.IsCleared(0x3fc);
                                                    if (bVar1)
                                                    {
                                                        this_01 = GameInfo.Instance;
                                                        iVar2 = this_01.ContentsSceneChangedCount;
                                                        if ((0) < (iVar2))
                                                        {
                                                            Promotion.showNativeReview();
                                                            LocalPlayerData.SetData_1(LocalPlayerData.Type.ENABLED_REVIEW, false);
                                                            return;
                                                        }
                                                    }
                                                }
                                            }
                                            return;
                                        });
                                        return;
                                    }
                                    pUVar4 = UIManager.Instance;
                                    this_02 = pUVar4.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Update) as UI_Popup_Update;
                                    pTVar5 = TableManager.Instance;
                                    pSVar6 = pTVar5.GetFindNewPatchDesId();
                                    this_02.Init(pSVar6, () =>
                                    {
                                        bool bVar1;
                                        int iVar2;
                                        UPTutorialManager this_00;
                                        GameInfo this_01;
                                        bVar1 = EditorGameOption.IsValid_HiveModule;
                                        if (bVar1)
                                        {
                                            bVar1 = LocalPlayerData.GetBool(LocalPlayerData.Type.ENABLED_REVIEW);
                                            if (bVar1)
                                            {
                                                this_00 = UPTutorialManager.Instance;
                                                bVar1 = this_00.IsCleared(0x3fc);
                                                if (bVar1)
                                                {
                                                    this_01 = GameInfo.Instance;
                                                    iVar2 = this_01.ContentsSceneChangedCount;
                                                    if ((0) < (iVar2))
                                                    {
                                                        Promotion.showNativeReview();
                                                        LocalPlayerData.SetData_1(LocalPlayerData.Type.ENABLED_REVIEW, false);
                                                        return;
                                                    }
                                                }
                                            }
                                        }
                                        return;
                                    });
                                }
                                pUVar3 = IHDIMAPMCNH["day"];
                                KMJIGEAELGD = Convert.ToInt32(pUVar3);
                                pUVar4 = UIManager.Instance;
                                this_01 = pUVar4.CreateSubUI(UIManager.eSUB_UI.UI_Login_Reward_Popup) as UI_Login_Reward_Popup;
                                bVar2 = this_01 != null;
                                if (bVar2)
                                {
                                    if (KMJIGEAELGD < 29 && KMJIGEAELGD != 0)
                                    {
                                        this_01.Show(KMJIGEAELGD, true);
                                        return;
                                    }
                                    iStack_34 = KMJIGEAELGD;
                                    pSVar6 = UtilityClass.StrFormat("ì??ë²?ì??ì?? ì£¼ë?? ì?¼ì?¼ ë³´ì?? ì ?ë³´ê°? ì??ëª»ë??ì??ì?µë??ë?¤. acquired_id:{0}", iStack_34);
                                    UtilityClass.DeviceTestLogger(pSVar6, string.Empty);
                                }
                                return;
                            }, false);
                            return;
                        }
                    }
                }
            }
        }
        return;
    }

    public void RefreshArenaInfo()
    {
        bool bVar2;
        GameObject pGVar3;
        TableManager pTVar4;
        RealTimePvPManager this_00;
        Transform pTVar5;
        UILabel pUVar6;
        string pSVar7;
        string ppSVar8;
        UI_Lobby_Chapter this_02;
        List<EventDelegate> GKMEFHBPPKM;
        ChapterStr GStack_1e8;
        ChapterStr GStack_d8;

        if ((this.NGNHHMKFMBI) != (false))
        {
            pGVar3 = this.EFDMIDFMKML.gameObject;
            UtilityClass.SetActiveSafe(pGVar3, false);
            return;
        }
        pTVar4 = TableManager.Instance;
        GStack_d8 = pTVar4.GetChapter(GameDefine.ChapterType.RealTime_PVP, GameDefine.ChapterIndex.None, GameDefine.ComplexType.NONE);
        this_02 = this.MOHEOPJHGLC;
        var auStack_160 = GStack_d8;
        GStack_1e8 = auStack_160;
        bVar2 = this_02.IsOpen_Contents(GStack_1e8);
        if (bVar2)
        {
            this_00 = RealTimePvPManager.Instance;
            bVar2 = this_00.IsArenaOpen();
            pGVar3 = this.EFDMIDFMKML.gameObject;
            if (bVar2)
            {
                UtilityClass.SetActiveSafe(pGVar3, true);
                GKMEFHBPPKM = this.EFDMIDFMKML.onClick;
                EventDelegate.Set(GKMEFHBPPKM, () =>
                {
                    this.ClickChapter(GameDefine.ChapterType.RealTime_PVP, false, true);
                    return;
                });
                pTVar5 = this.EFDMIDFMKML.transform;
                pTVar5 = pTVar5.Find("Label");
                pUVar6 = pTVar5.GetComponent<UILabel>();
                pTVar4 = TableManager.Instance;
                pSVar7 = pTVar4.GetDescription_Chapter(GameDefine.ChapterType.RealTime_PVP, GameDefine.ChapterIndex.None, GameDefine.ComplexType.NONE);
                pUVar6.text = pSVar7;
                pTVar5 = this.HGGJCNDIKMC.transform;
                pTVar5 = pTVar5.Find("Remain/Label_Text");
                pUVar6 = pTVar5.GetComponent<UILabel>();
                pTVar4 = TableManager.Instance;
                ppSVar8 = "common2022";
            }
            else
            {
                UtilityClass.SetActiveSafe(pGVar3, false);
                pTVar5 = this.HGGJCNDIKMC.transform;
                pTVar5 = pTVar5.Find("Remain/Label_Text");
                pUVar6 = pTVar5.GetComponent<UILabel>();
                pTVar4 = TableManager.Instance;
                ppSVar8 = "common2021";
            }
            pSVar7 = pTVar4.GetDescription(ppSVar8);
            pUVar6.text = pSVar7;
        }
        else
        {
            pGVar3 = this.EFDMIDFMKML.gameObject;
            UtilityClass.SetActiveSafe(pGVar3, false);
        }
        return;
    }

    public void RefreshLobbyInfo()
    {
        bool bVar2;
        UserInfo this_00;
        UIManager this_01;
        UI_TopInfo this_02;
        NetworkManager pNVar4;
        HttpData pHVar5;

        this_00 = UserInfo.Instance;
        bVar2 = this_00.IsDoingVisit();
        if (!(bVar2))
        {
            this_01 = UIManager.Instance;
            this_02 = this_01.CreateSubUI(UIManager.eSUB_UI.UI_TopInfo) as UI_TopInfo;
            this.HEFEKHLDEBK = this_02;
            this_02.ShowLobbyType();
            pNVar4 = NetworkManager.Instance;
            pHVar5 = new HttpData_SetRefreshLobbyInfo();
            pNVar4.SendPacket(pHVar5, (KPKFOPLHEJN) =>
            {
                bool bVar3;
                int iVar4;
                int HJCIPBFJJEP;
                eMAIN_UI UVar5;
                UserInfo pUVar6;
                object pUVar7;
                UserInfo pPVar8;
                GameInfo this_00;
                PvPManager this_01;
                List<BattleDeckObj> this_02;
                GameObject this_03;
                GameObject this_04;
                bool uVar10;
                WorldBossAttackManager this_05;
                Dictionary<string, object> KPKFOPLHEJN_00;
                UIManager pUVar11;
                UI_Lobby x;
                DateTime DStack_58;

                bVar3 = KPKFOPLHEJN.ContainsKey("mail_count");
                if (bVar3)
                {
                    pUVar6 = UserInfo.Instance;
                    pUVar7 = KPKFOPLHEJN["mail_count"];
                    iVar4 = Convert.ToInt32(pUVar7);
                    pUVar6.SetNewMail(iVar4);
                }
                bVar3 = KPKFOPLHEJN.ContainsKey("friend_request_receive_count");
                if (bVar3)
                {
                    pPVar8 = UserInfo.Instance;
                    pUVar7 = KPKFOPLHEJN["friend_request_receive_count"];
                    iVar4 = Convert.ToInt32(pUVar7);
                    pPVar8.FriendReceiveCount = iVar4;
                }
                bVar3 = KPKFOPLHEJN.ContainsKey("guild_request_receive_count");
                if (bVar3)
                {
                    pPVar8 = UserInfo.Instance;
                    pUVar7 = KPKFOPLHEJN["guild_request_receive_count"];
                    iVar4 = Convert.ToInt32(pUVar7);
                    pPVar8.GuildRequestCount = iVar4;
                }
                bVar3 = KPKFOPLHEJN.ContainsKey("guild_user");
                if (bVar3)
                {
                    pUVar7 = KPKFOPLHEJN["guild_user"];
                    if ((pUVar7) != (null))
                    {
                        pUVar6 = UserInfo.Instance;
                        pUVar6.SetGuildInfo(KPKFOPLHEJN);
                    }
                }
                bVar3 = KPKFOPLHEJN.ContainsKey("guild_attendance");
                if (bVar3)
                {
                    pPVar8 = UserInfo.Instance;
                    pUVar7 = KPKFOPLHEJN["guild_attendance"];
                    iVar4 = Convert.ToInt32(pUVar7);
                    pPVar8.GuildAttend = iVar4;
                }
                bVar3 = KPKFOPLHEJN.ContainsKey("special_attendance_list");
                if (bVar3)
                {
                    pUVar6 = UserInfo.Instance;
                    pUVar6.SetSpecialAttandanceObj(KPKFOPLHEJN);
                }
                bVar3 = KPKFOPLHEJN.ContainsKey("blue_sword");
                if (bVar3)
                {
                    bVar3 = KPKFOPLHEJN.ContainsKey("red_sword");
                    if (bVar3)
                    {
                        pUVar6 = UserInfo.Instance;
                        pUVar7 = KPKFOPLHEJN["blue_sword"];
                        iVar4 = Convert.ToInt32(pUVar7);
                        pUVar7 = KPKFOPLHEJN["red_sword"];
                        HJCIPBFJJEP = Convert.ToInt32(pUVar7);
                        pUVar6.SetGuildWarSword(iVar4, HJCIPBFJJEP);
                    }
                }
                bVar3 = KPKFOPLHEJN.ContainsKey("expedition_reward_cnt");
                if (bVar3)
                {
                    pPVar8 = UserInfo.Instance;
                    pUVar7 = KPKFOPLHEJN["expedition_reward_cnt"];
                    iVar4 = Convert.ToInt32(pUVar7);
                    pPVar8.mExpeditionRewardCount = iVar4;
                }
                this.GMEIIKOGMFO.CheckSpecialLoginReward();
                pUVar6 = UserInfo.Instance;
                pUVar6.SetLevelupPackageList(KPKFOPLHEJN);
                pUVar6 = UserInfo.Instance;
                pUVar6.SetMagicShopObj(KPKFOPLHEJN);
                pUVar6 = UserInfo.Instance;
                pUVar6.SetShopObjList(KPKFOPLHEJN);
                pUVar6 = UserInfo.Instance;
                pUVar6.SetGmsHotTimeEvent(KPKFOPLHEJN);
                this.PEBLNNGJNIM = true;
                this.LimitedgoodsSetting();
                if ((this.FEEMAHMHBHB) != (false))
                {
                    this.FEEMAHMHBHB = false;
                    this_00 = GameInfo.Instance;
                    this_00.CheckLobbyShopPopup(null);
                }
                this.SetShopBadge();
                if ((this.MNKHPMGADML) != (null))
                {
                    this_01 = PvPManager.Instance;
                    this_02 = this_01.GetBattleDeckObjs();
                    iVar4 = this_02.Count;
                    this_03 = this.MNKHPMGADML[9];
                    this_04 = this_03.gameObject;
                    this_04.SetActive((iVar4) == (0));
                    this.GuildLockSetting();
                }
                pUVar6 = UserInfo.Instance;
                pUVar6.SetUserBoosterObj(KPKFOPLHEJN);
                bVar3 = KPKFOPLHEJN.ContainsKey("world_boss_attack_info");
                if (!(bVar3))
                {
                    bVar3 = KPKFOPLHEJN.ContainsKey("event_goods_type");
                    if (bVar3)
                    {
                        pPVar8 = UserInfo.Instance;
                        pUVar7 = KPKFOPLHEJN["event_goods_type"];
                        iVar4 = Convert.ToInt32(pUVar7);
                    }
                    else
                    {
                        pPVar8 = UserInfo.Instance;
                        DStack_58 = ServerTimeInfo.GetServerCurrentTime(true);
                        iVar4 = DStack_58.Month;
                    }
                    pPVar8.mEventGoodsType = iVar4;
                    return;
                }
                pUVar7 = KPKFOPLHEJN["world_boss_attack_info"];
                uVar10 = pUVar7.Equals(null);
                if (uVar10)
                {
                    bVar3 = KPKFOPLHEJN.ContainsKey("event_goods_type");
                    if (bVar3)
                    {
                        pPVar8 = UserInfo.Instance;
                        pUVar7 = KPKFOPLHEJN["event_goods_type"];
                        iVar4 = Convert.ToInt32(pUVar7);
                    }
                    else
                    {
                        pPVar8 = UserInfo.Instance;
                        DStack_58 = ServerTimeInfo.GetServerCurrentTime(true);
                        iVar4 = DStack_58.Month;
                    }
                    pPVar8.mEventGoodsType = iVar4;
                    return;
                }
                this_05 = WorldBossAttackManager.Instance;
                KPKFOPLHEJN_00 = KPKFOPLHEJN["world_boss_attack_info"] as Dictionary<string, object>;
                var uStack_a8 = this_05.ParseWorldBossAttackSeasonObj(KPKFOPLHEJN_00);
                pUVar11 = UIManager.Instance;
                UVar5 = pUVar11.GetCurrentMainUiType();
                if ((UVar5) != (UIManager.eMAIN_UI.UI_Lobby))
                {
                    bVar3 = KPKFOPLHEJN.ContainsKey("event_goods_type");
                    if (bVar3)
                    {
                        pPVar8 = UserInfo.Instance;
                        pUVar7 = KPKFOPLHEJN["event_goods_type"];
                        iVar4 = Convert.ToInt32(pUVar7);
                    }
                    else
                    {
                        pPVar8 = UserInfo.Instance;
                        DStack_58 = ServerTimeInfo.GetServerCurrentTime(true);
                        iVar4 = DStack_58.Month;
                    }
                    pPVar8.mEventGoodsType = iVar4;
                    return;
                }
                pUVar11 = UIManager.Instance;
                x = pUVar11.GetCurrentMainUI() as UI_Lobby;
                bVar3 = x != null;
                if (bVar3)
                {
                    x.GMEIIKOGMFO.OpenWorldBossAttack();
                }
                bVar3 = KPKFOPLHEJN.ContainsKey("event_goods_type");
                if (bVar3)
                {
                    pPVar8 = UserInfo.Instance;
                    pUVar7 = KPKFOPLHEJN["event_goods_type"];
                    iVar4 = Convert.ToInt32(pUVar7);
                }
                else
                {
                    pPVar8 = UserInfo.Instance;
                    DStack_58 = ServerTimeInfo.GetServerCurrentTime(true);
                    iVar4 = DStack_58.Month;
                }
                pPVar8.mEventGoodsType = iVar4;
                return;
            }, false);
            pNVar4 = NetworkManager.Instance;
            pHVar5 = new HttpData_SetRefreshSpecialMissionInfo();
            pNVar4.SendPacket(pHVar5, (KPKFOPLHEJN) =>
            {
                UserInfo this_00;
                this_00 = UserInfo.Instance;
                this_00.SetSpecialMissionObj(KPKFOPLHEJN);
                return;
            }, false);
            this.RefreshRightButtons();
        }
        return;
    }

    public void PlayCameraAnimation(UI_Lobby.ECAMERA_STATE DJGCFHHJPLL)
    {
        bool bVar2;
        int iVar3;
        EDevicePerformanceType GVar4;
        UIManager pUVar7;
        BaseSubUI pBVar8;
        GameObject pGVar9;
        UPTutorialManager pUVar10;
        ViewPawn this_00;
        UserInfo this_01;
        UITweener pDVar11;
        UITweener pUVar12;
        string pSVar14;
        BaseSubUI value;
        UPResourceManager this_02;
        int iVar17;
        Animator this_03;
        UI_Lobby_QuestBar this_04;
        UI_Lobby_BackGroundCameraScroll x;
        Dictionary<eSUB_UI, BaseSubUI> pDVar19;

        pUVar7 = UIManager.Instance;
        pBVar8 = pUVar7.GetSubUI(UIManager.eSUB_UI.UI_ChatBar) as UI_ChatBar;
        bVar2 = pBVar8 != null;
        if (bVar2)
        {
            pGVar9 = pBVar8.gameObject;
            UtilityClass.SetActiveSafe(pGVar9, false);
        }
        this.CHPNBBJJFCF = true;
        UI_Lobby.JNHHAHGGEHA = DJGCFHHJPLL;
        this_03 = this.JILFADICGGE;
        iVar3 = this.EHDOPGELKAO[DJGCFHHJPLL];
        this_03.Play(iVar3);
        this.JILFADICGGE.Update(0.0f);
        this_04 = this.NKILEHJBEDI;
        var iVar17_1 = UI_Lobby.JNHHAHGGEHA;
        if ((iVar17_1) == ECAMERA_STATE.CONTENTS)
        {
            bVar2 = true;
        }
        else
        {
            bVar2 = (iVar17_1) == ECAMERA_STATE.MAIN_TO_CONTENTS;
        }
        this_04.SetAlpha(bVar2);
        x = this.GBFBPPKBNHO;
        bVar2 = x != null;
        if (bVar2)
        {
            this.GBFBPPKBNHO.OnPlayCameraAnimation(DJGCFHHJPLL);
            pUVar10 = UPTutorialManager.Instance;
            bVar2 = pUVar10.IsRunning;
            if (bVar2)
            {
                pUVar10 = UPTutorialManager.Instance;
                iVar3 = pUVar10.CurrentID;
                if ((iVar3) == (0x514))
                {
                    this.GBFBPPKBNHO.SetPositionTopAndBottom(0.0f);
                }
                var pOVar18 = this.IKPJPBIMPLO;
                bVar2 = pOVar18 != null;
                if (bVar2)
                {
                    this.IKPJPBIMPLO.SetActive(false);
                }
            }
        }
        switch (DJGCFHHJPLL)
        {
            case ECAMERA_STATE.MAIN:
                this.LPGKDMNBDCJ.enabled = true;
                this.HKNEEFLJMGL.enabled = true;
                pGVar9 = this.KOOELBAHECK;
                UtilityClass.SetActiveSafe(pGVar9, false);
                UtilityClass.SetActiveSafe(this.MBMBFCEJKDK, true);
                UtilityClass.SetActiveSafe(this.NPKIGFILGFK, false);
                this.RepositionLeftButton();
                iVar17 = 0;
                while (true)
                {
                    iVar3 = this.GIGPELOBEEF.Count;
                    if ((iVar3) <= (iVar17))
                    {
                        break;
                    }
                    this_00 = this.GIGPELOBEEF[iVar17];
                    this_00.StartAnimation_Stand();
                    iVar17 = (iVar17) + (1);
                }
                iVar17 = 0;
                while (true)
                {
                    iVar3 = this.JBADLGFEKCK.Count;
                    if ((iVar3) <= (iVar17))
                    {
                        pUVar7 = UIManager.Instance;
                        pUVar7.DeleteSubUI(UIManager.eSUB_UI.UI_Block);
                        pGVar9 = this.DDHDLMNLHIJ.gameObject;
                        this_01 = UserInfo.Instance;
                        bVar2 = this_01.IsDoingVisit();
                        pGVar9.SetActive(!bVar2);
                        return;
                    }
                    pDVar11 = this.JBADLGFEKCK[iVar17];
                    pDVar11.duration = 0.001f;
                    pUVar12 = this.JBADLGFEKCK[iVar17];
                    if ((pUVar12) == (null))
                    {
                        break;
                    }
                    pUVar12.PlayReverse();
                    iVar17 = (iVar17) + (1);
                }
                break;
            case ECAMERA_STATE.MAIN_TO_CONTENTS:
                pGVar9 = this.DDHDLMNLHIJ.gameObject;
                pGVar9.SetActive(false);
                this.ShowObejctChangeContent(true);
                this.HKNEEFLJMGL.enabled = false;
                this.ClickBackground();
                this.GMEIIKOGMFO.ClickGpgs();
                pGVar9 = this.MBMBFCEJKDK;
                UtilityClass.SetActiveSafe(pGVar9, true);
                UtilityClass.SetActiveSafe(this.NPKIGFILGFK, true);
                this.SetContentsLockAll();
                iVar17 = 0;
                while (true)
                {
                    iVar3 = this.JBADLGFEKCK.Count;
                    if ((iVar3) <= (iVar17))
                    {
                        break;
                    }
                    pDVar11 = this.JBADLGFEKCK[iVar17];
                    pDVar11.duration = this.EDNNNNDNCPC;
                    pUVar12 = this.JBADLGFEKCK[iVar17];
                    pUVar12.PlayForward();
                    iVar17 = (iVar17) + (1);
                }
                break;
            case ECAMERA_STATE.CONTENTS:
                this.LPGKDMNBDCJ.enabled = true;
                this.HKNEEFLJMGL.enabled = true;
                pGVar9 = this.LIJBKGEJJBP;
                UtilityClass.SetActiveSafe(pGVar9, false);
                UtilityClass.SetActiveSafe(this.KOOELBAHECK, true);
                UtilityClass.SetActiveSafe(this.MBMBFCEJKDK, false);
                UtilityClass.SetActiveSafe(this.NPKIGFILGFK, true);
                this.ShowObejctChangeContent(false);
                this.SetContentsLockAll();
                iVar17 = 0;
                while (true)
                {
                    iVar3 = this.JBADLGFEKCK.Count;
                    if ((iVar3) <= (iVar17))
                    {
                        this.NKILEHJBEDI.SetState(UI_Lobby_QuestBar.eSTATE.DISABLE);
                        pUVar7 = UIManager.Instance;
                        pBVar8 = pUVar7.GetSubUI(UIManager.eSUB_UI.UI_Block);
                        bVar2 = pBVar8 != null;
                        if (bVar2)
                        {
                            var pOVar18 = pBVar8.gameObject;
                            Destroy(pOVar18);
                            pUVar7.DOHCFJEIABM.Remove(eSUB_UI.UI_Block);
                        }
                        pDVar19 = pUVar7.DOHCFJEIABM;
                        bVar2 = pDVar19.ContainsKey(eSUB_UI.UI_Block);
                        if (bVar2)
                        {
                            pDVar19 = pUVar7.DOHCFJEIABM;
                            pDVar19.Remove(eSUB_UI.UI_Block);
                        }
                        GVar4 = DeviceInfo.GetDeviceMemoryType();
                        if ((GVar4) != (GameDefine.EDevicePerformanceType.Lowest))
                        {
                            return;
                        }
                        this_02 = UPResourceManager.Instance;
                        this_02.ClearMemoryAndResource();
                        return;
                    }
                    pDVar11 = this.JBADLGFEKCK[iVar17];
                    pDVar11.duration = 0.001f;
                    pUVar12 = this.JBADLGFEKCK[iVar17];
                    if ((pUVar12) == (null))
                    {
                        break;
                    }
                    pUVar12.PlayForward();
                    iVar17 = (iVar17) + (1);
                }
                break;
            case ECAMERA_STATE.CONTENTS_TO_MAIN:
                this.ShowObejctChangeContent(true);
                this.HKNEEFLJMGL.enabled = false;
                pGVar9 = this.LIJBKGEJJBP;
                UtilityClass.SetActiveSafe(pGVar9, true);
                UtilityClass.SetActiveSafe(this.MBMBFCEJKDK, true);
                UtilityClass.SetActiveSafe(this.NPKIGFILGFK, true);
                this.RepositionLeftButton();
                this.GMEIIKOGMFO.Refresh();
                this.GMEIIKOGMFO.RePositionProgressBar();
                iVar17 = 0;
                while (true)
                {
                    iVar3 = this.JBADLGFEKCK.Count;
                    if ((iVar3) <= (iVar17))
                    {
                        break;
                    }
                    pDVar11 = this.JBADLGFEKCK[iVar17];
                    pDVar11.duration = this.EDNNNNDNCPC;
                    pUVar12 = this.JBADLGFEKCK[iVar17];
                    pUVar12.PlayReverse();
                    iVar17 = (iVar17) + (1);
                }
                this.NKILEHJBEDI.UpdateContents();
                break;
            default:
                return;
        }
        // the switch falls through into UIManager_CreateSubUI, which i suspect is a mistake.
        /*
        pUVar7 = UIManager.Instance;
        pUVar7.DeleteSubUI(UIManager.eSUB_UI.UI_Block);
        pEVar13 = Generic_BoxObject(UIManager_eSUB_UI__Enum__TypeInfo, stack0xffffffffffffffcc);
        pSVar14 = pEVar13.ToString();
        pIVar15 = Generic_UnboxObject(pEVar13);
        key = pIVar15;
        var pOVar18_1 = pUVar7.CreateUI(pSVar14, false);
        bVar2 = pOVar18_1 == null;
        if (bVar2)
        {
            pEVar13 = Generic_BoxObject(UIManager_eSUB_UI__Enum__TypeInfo, stack0xffffffffffffffcc);
            pSVar14 = pEVar13.ToString();
            pIVar15 = Generic_UnboxObject(pEVar13);
            key = pIVar15;
            UtilityClass.DeviceTestLogger("ì??ë¸? UI ì??ì?± ì?¤í?¨", pSVar14);
        }
        value = pOVar18_1.GetComponent<BaseSubUI>();
        pUVar7.DOHCFJEIABM.Add(key, value);
        return;
        */
    }

    public void OnDestroy()
    {
        IWhisperBadge pIVar6;

        this.StopAllCoroutines();
        pIVar6 = this.mIWhisper;
        this.KBDNFGHPPHO = null;
        if ((pIVar6) != (null))
        {
            pIVar6.Unsubscribe();
            this.mIWhisper = null;
        }
        return;
    }

    public void Update()
    {
        Transform this_00;
        Vector3 VVar1;

        this_00 = this.FDHDKFEKNLE.transform;
        VVar1 = this_00.localPosition;
        UI_Lobby.GEDCALLKAAJ = VVar1.x;
        this.UpdateFlick();
        this.UpdateCameraAnimation();
        return;
    }

    public void UpdateCameraAnimation()
    {
        int iVar1;
        int iVar2;
        UITweener this_00;
        Dictionary<ECAMERA_STATE, int> this_01;
        float fVar3;
        AnimatorStateInfo AStack_98;
        AnimatorStateInfo AStack_70;

        if ((this.CHPNBBJJFCF) != (false))
        {
            AStack_98 = this.JILFADICGGE.GetCurrentAnimatorStateInfo(0);
            AStack_70 = AStack_98;
            iVar1 = Inlined.FUN_0160dca8(AStack_70);
            this_01 = this.EHDOPGELKAO;
            iVar2 = this_01[UI_Lobby.JNHHAHGGEHA];
            if ((iVar1) == (iVar2))
            {
                AStack_98 = this.JILFADICGGE.GetCurrentAnimatorStateInfo(0);
                AStack_70 = AStack_98;
                fVar3 = Inlined.FUN_0160dcb0(AStack_70);
                if ((1.0f) <= (fVar3))
                {
                    var iVar1_1 = UI_Lobby.JNHHAHGGEHA;
                    if ((iVar1_1) == ECAMERA_STATE.MAIN_TO_CONTENTS)
                    {
                        this.PlayCameraAnimation(UI_Lobby.ECAMERA_STATE.CONTENTS);
                    }
                    else
                    {
                        if ((iVar1_1) == ECAMERA_STATE.CONTENTS_TO_MAIN)
                        {
                            this.PlayCameraAnimation(UI_Lobby.ECAMERA_STATE.MAIN);
                            iVar1 = 0;
                            while (true)
                            {
                                iVar2 = this.JBADLGFEKCK.Count;
                                if ((iVar2) <= (iVar1))
                                {
                                    break;
                                }
                                this_00 = this.JBADLGFEKCK[iVar1];
                                this_00.PlayReverse();
                                iVar1 = (iVar1) + (1);
                            }
                        }
                    }
                    this.CHPNBBJJFCF = false;
                }
            }
        }
        return;
    }

    public void UpdateFlick()
    {
        bool bVar1;
        float fVar2;
        Vector3 VVar3;
        Vector3 AOBHAHKJLNJ;

        bVar1 = UtilityClass.GetMouseButtonDown();
        if ((bVar1) && this.CheckFlick())
        {
            VVar3 = UtilityClass.GetMousePosition();
            this.KEIAEFOPMNP.x = VVar3.x;
            this.KEIAEFOPMNP.y = VVar3.y;
            this.KEIAEFOPMNP.z = 0.0f;
            fVar2 = Time.realtimeSinceStartup;
            this.GPPDCAOMAPI = fVar2;
        }
        bVar1 = UtilityClass.GetMouseButton();
        if ((bVar1) && this.CheckFlick())
        {
            VVar3 = UtilityClass.GetMousePosition();
            AOBHAHKJLNJ.z = 0.0f;
            AOBHAHKJLNJ.x = VVar3.x;
            AOBHAHKJLNJ.y = (VVar3.y);
            this.OnLeftMouse(AOBHAHKJLNJ);
            return;
        }
        return;
    }

    public void LateUpdate()
    {
        BoxCollider pBVar1;
        int iVar2;
        UIManager pUVar3;
        UIWidget pUVar4;
        int iVar5;
        Camera this_00;
        Camera this_01;
        Vector3 VVar12;
        Vector3 value;
        Vector2 VStack_f0;
        ButtonPositionInfo UStack_e8;
        Vector2 VStack_d0;
        ButtonPositionInfo UStack_c8;
        ButtonPositionInfo UStack_b0;
        ButtonPositionInfo UStack_98;

        pUVar3 = UIManager.Instance;
        pUVar3.SetFovForMoreRatio(this.LOGCCNHEFNH);
        pUVar3 = UIManager.Instance;
        pUVar3.SetFovForMoreRatio(this.EOIEBFKAKAN);
        pUVar3 = UIManager.Instance;
        pUVar3.SetFovForMoreRatio(this.FBDEAEPEIBF);
        iVar5 = 0;
        while (true)
        {
            iVar2 = this.AKNMGFOLEBK.Count;
            if ((iVar2) <= (iVar5))
            {
                iVar5 = 0;
                while (true)
                {
                    iVar2 = this.KBINOMBIPDF.Count;
                    if ((iVar2) <= (iVar5))
                    {
                        return;
                    }
                    pUVar4 = this.KBINOMBIPDF[iVar5];
                    if ((pUVar4) == (null))
                    {
                        break;
                    }
                    iVar2 = pUVar4.width;
                    if ((iVar2) < (0x8c))
                    {
                        pUVar4 = this.KBINOMBIPDF[iVar5];
                        pUVar4.width = 0x8c;
                    }
                    iVar5 = (iVar5) + (1);
                }
            }
            this_00 = this.HCKFIMDOPAG;
            this_01 = this.LOGCCNHEFNH;
            UStack_98 = this.AKNMGFOLEBK[iVar5];
            VVar12 = UStack_98.mTfPostion.position;
            VVar12 = this_01.WorldToViewportPoint(VVar12);
            if ((this_00) == (null))
            {
                break;
            }
            VVar12 = this_00.ViewportToWorldPoint(VVar12);
            UStack_b0 = this.AKNMGFOLEBK[iVar5];
            value = new(VVar12.x, VVar12.y, 0);
            UStack_b0.mTfButton.position = value;
            UStack_c8 = this.AKNMGFOLEBK[iVar5];
            pBVar1 = UStack_c8.mBoxCollider;
            VStack_d0 = new(140.0f, 190.0f);
            VVar12 = VStack_d0;
            pBVar1.size = VVar12;
            UStack_e8 = this.AKNMGFOLEBK[iVar5];
            pBVar1 = UStack_e8.mBoxCollider;
            VStack_f0 = new(0.0f, 75.0f);
            VVar12 = VStack_f0;
            pBVar1.center = VVar12;
            iVar5 = (iVar5) + (1);
        }
    }

    public UI_Lobby()
    {
        Transform[] pTVar1;
        UIButton[] pUVar2;
        List<ViewPawn> this_00;
        List<UITweener> this_01;
        List<ButtonPositionInfo> this_02;
        List<UISprite> this_03;
        WaitForSeconds pWVar3;
        Dictionary<MENU_TYPE, bool> this_04;
        Vector3 VVar4;

        pTVar1 = new Transform[5];
        this.AJFKKECBIFJ = pTVar1;
        pUVar2 = new UIButton[5];
        this.KNFNMJPEEAH = pUVar2;
        this_00 = new();
        this.GIGPELOBEEF = this_00;
        this_01 = new();
        this.JBADLGFEKCK = this_01;
        this.EDNNNNDNCPC = 0.28f;
        this_02 = new();
        this.AKNMGFOLEBK = this_02;
        this_03 = new();
        this.KBINOMBIPDF = this_03;
        VVar4 = Vector3.zero;
        this.KEIAEFOPMNP.x = VVar4.x;
        this.KEIAEFOPMNP.y = VVar4.y;
        this.KEIAEFOPMNP.z = VVar4.z;
        pWVar3 = new(0.3f);
        this.DGKACMPJOCH = pWVar3;
        pWVar3 = new(10.0f);
        this.FGNOIKNKPHH = pWVar3;
        this.NPCIEIPAICK = 0x77;
        this_04 = new();
        this.OKCIHCHMAPN = this_04;
        pUVar2 = new UIButton[5];
        this.GMFAJJAPHBJ = pUVar2;
        pWVar3 = new(1.0f);
        this.MGKEPHIOJBG = pWVar3;
    }

    public override void Awake()
    {
        bool bVar6;
        EDevicePerformanceType GVar7;
        EGAME_SERVER GVar9;
        int iVar8;
        LoadingTimeProfiler pLVar10;
        UPResourceManager pUVar11;
        RealTimePvPManager pRVar12;
        List<RealTimePvpOpenTimeInfo> this_00;
        Transform pTVar13;
        UIPanel pUVar14;
        UI_Lobby_Chapter pUVar15;
        UIScrollView pUVar16;
        StringBuilder this_01;
        UserInfo pUVar17;
        string pSVar18;
        GameObject pMVar19;
        GameObject pGVar20;
        Transform pTVar21;
        UI_Lobby_BackGround pUVar22;
        UILabel pUVar23;
        TableManager pTVar24;
        object pOVar25;
        UIProgressBar pUVar26;
        UIButton pUVar27;
        TweenAlpha pUVar28_TweenAlpha;
        Camera pUVar28_Camera;
        UILabel pUVar28_Label;
        UISprite pUVar28_Sprite;
        UIEventTrigger pUVar28_Trigger;
        UIGrid pUVar28_Grid;
        UIButton pUVar28_Button;
        BoxCollider pUVar28_BoxCollider;
        UIButton pUVar29;
        UIManager pUVar30;
        UI_ChatBar this_02;
        UIScrollView.OnDragNotification pUVar32;
        UISprite pUVar33;
        UnityEngine.Object x;
        UserGoodsObj pGVar34;
        List<UIButton> pLVar35;
        List<UILabel> pLVar36;
        List<GameObject> pLVar37;
        TweenAlpha pTVar38;
        TweenScale pTVar39;
        UI_Lobby_Object pTVar39_LobbyObject;
        UIButton pDVar40_Button;
        GameObject pDVar40_GameObject;
        NetworkManager this_04;
        GameInfo pGVar43;
        GameDefine.ELANGUAGE_TYPE piVar44;
        UICamera this_07;
        UI_Lobby_BackGroundCameraScroll this_08;
        Animator pUVar45;
        Dictionary<ECAMERA_STATE, int> pDVar46;
        TweenRotation pTVar47;
        UI_Lobby_QuestBar this_09;
        UI_Lobby_RightButtons this_10;
        UILabel CAEALONCJBN;
        long plVar48;
        string pSVar49;
        UI_TopInfo this_12;
        UserInfo pPVar51;
        IEnumerator pMVar52;
        string ppSVar54;
        List<EventDelegate> pLVar57;
        UIButton[] pUVar58;
        int uVar59;
        Dictionary<MENU_TYPE, bool> this_13;
        UIScrollView.OnDragNotification pUVar60;
        List<UISprite> pLVar61;
        List<UITweener> pLVar62;
        Collider this_14;
        Transform[] pTVar63;
        int iVar65;
        float fVar66;
        int uVar4;
        Quaternion value_02;
        GameTableDataStr GVar70;
        Vector3 VVar71;
        ChapterStr GStack_fb8;
        ChapterStr GStack_f30;
        ChapterStr GStack_ea8;
        ChapterStr GStack_e20;
        ChapterStr GStack_d98;
        ChapterStr GStack_d10;
        ChapterStr GStack_c88;
        ChapterStr GStack_c00;
        ChapterStr auStack_b78;
        ChapterStr GStack_af0;
        ChapterStr auStack_a68;
        ButtonPositionInfo auStack_9e0;
        ChapterStr auStack_9e0_Chapter;
        ChapterStr GStack_958;
        ChapterStr aVStack_8d0;
        ChapterStr GStack_848;
        ChapterStr GStack_7c0;
        ButtonPositionInfo auStack_738;
        ChapterStr auStack_738_Chapter;
        ChapterStr GStack_6b0;
        ChapterStr aGStack_628;
        ChapterStr auStack_5a0;
        UserInfoObj auStack_5a0_UserInfo;
        UserExpStr auStack_5a0_UserExp;
        CharacterTableStr auStack_5a0_Character;
        ChapterStr auStack_4d0;
        ChapterStr auStack_448;
        ChapterStr auStack_3c0;
        ChapterStr auStack_338;
        ChapterStr auStack_2b0;
        ChapterStr auStack_228;
        ChapterStr auStack_1a0;
        ChapterStr auStack_118;
        Vector3 VStack_90;
        int iVar1;
        int iVar5;
        Vector3 value;

        VStack_90 = new();
        auStack_118 = new();
        auStack_1a0 = new();
        auStack_228 = new();
        auStack_2b0 = new();
        auStack_338 = new();
        auStack_3c0 = new();
        auStack_448 = new();
        auStack_4d0 = new();
        pLVar10 = LoadingTimeProfiler.Instance;
        pLVar10.ProfilingLoad("UI_Lobby Awake");
        SoundHelper.Play("bg_main", 0.0f);
        pUVar11 = UPResourceManager.Instance;
        pUVar11.ResetResourceChildObject();
        GVar7 = DeviceInfo.GetDeviceMemoryType();
        if ((GVar7) < (GameDefine.EDevicePerformanceType.Normal))
        {
            pUVar11 = UPResourceManager.Instance;
            pUVar11.ClearMemoryAndResource();
        }
        base.Awake();
        pRVar12 = RealTimePvPManager.Instance;
        this_00 = pRVar12.GetListOpenTimeInfo();
        iVar8 = this_00.Count;
        this.NGNHHMKFMBI = (iVar8) < (1);
        pTVar13 = this.transform;
        pUVar14 = pTVar13.GetComponent<UIPanel>();
        this.LPGKDMNBDCJ = pUVar14;
        pTVar13 = this.transform;
        pTVar13 = pTVar13.Find("Group_Contents/Scroll_Contents");
        pUVar14 = pTVar13.GetComponent<UIPanel>();
        this.HKNEEFLJMGL = pUVar14;
        pUVar15 = new();
        this.MOHEOPJHGLC = pUVar15;
        pTVar13 = this.transform;
        pTVar13 = pTVar13.Find("Group_Contents/Scroll_Contents");
        pUVar16 = pTVar13.GetComponent<UIScrollView>();
        this.FDHDKFEKNLE = pUVar16;
        this_01 = new();
        pUVar17 = UserInfo.Instance;
        pSVar18 = pUVar17.mBG_SkinPatternStr;
        bVar6 = string.IsNullOrEmpty(pSVar18);
        if (bVar6)
        {
            this_01.Append("BG/Prefab/bg_lobby/bg_lobby");
        }
        else
        {
            pUVar17 = UserInfo.Instance;
            pSVar18 = pUVar17.mBG_SkinPatternStr;
            iVar8 = pSVar18.Length;
            if ((iVar8) < (2))
            {
                this_01.Append("BG/Prefab/bg_lobby/bg_lobby");
            }
            else
            {
                pUVar17 = UserInfo.Instance;
                pSVar18 = pUVar17.mBG_SkinPatternStr;
                this_01.AppendFormat("{0}_{1}", "BG/Prefab/bg_lobby/bg_lobby", pSVar18);
            }
        }
        pUVar11 = UPResourceManager.Instance;
        pSVar18 = this_01.ToString();
        pMVar19 = pUVar11.LoadResource<GameObject>(pSVar18, null, -(1), null, UPSoundManager.Type.None);
        this.KBDNFGHPPHO = pMVar19;
        pTVar13 = pMVar19.transform;
        pGVar20 = this.gameObject;
        pTVar21 = pGVar20.transform;
        pTVar13.parent = pTVar21;
        pTVar13 = this.KBDNFGHPPHO.transform;
        VVar71 = Vector3.one;
        VVar71 *= 640.0f;
        pTVar13.localScale = VVar71;
        pTVar13 = this.KBDNFGHPPHO.transform;
        VVar71 = Vector3.zero;
        pTVar13.localPosition = VVar71;
        pUVar22 = this.KBDNFGHPPHO.GetComponent<UI_Lobby_BackGround>();
        this.FANEEJGAMAC = pUVar22;
        pTVar13 = this.FDHDKFEKNLE.transform;
        pUVar22.Init(pTVar13);
        pTVar13 = this.transform;
        pTVar13 = pTVar13.Find("Group_Main");
        pGVar20 = pTVar13.gameObject;
        this.LIJBKGEJJBP = pGVar20;
        pTVar13 = this.transform;
        pTVar13 = pTVar13.Find("Group_Contents");
        pGVar20 = pTVar13.gameObject;
        this.KOOELBAHECK = pGVar20;
        pTVar13 = this.KBDNFGHPPHO.transform;
        pTVar13 = pTVar13.Find("lobby_3d_main");
        pGVar20 = pTVar13.gameObject;
        this.MBMBFCEJKDK = pGVar20;
        pTVar13 = this.KBDNFGHPPHO.transform;
        pTVar13 = pTVar13.Find("lobby_3d_contents");
        pGVar20 = pTVar13.gameObject;
        this.NPKIGFILGFK = pGVar20;
        pTVar13 = this.transform;
        pTVar13 = pTVar13.Find("Tutorial");
        pGVar20 = pTVar13.gameObject;
        this.GDOECNAGGFK = pGVar20;
        UtilityClass.SetActiveSafe(pGVar20, false);
        pUVar17 = UserInfo.Instance;
        auStack_5a0_UserInfo = pUVar17.UserInfoObj;
        iVar8 = auStack_5a0_UserInfo.mLevel;
        pSVar18 = auStack_5a0_UserInfo.mGameNickName;
        iVar65 = auStack_5a0_UserInfo.mExp;
        pUVar17 = UserInfo.Instance;
        bVar6 = pUVar17.IsDoingVisit();
        if (bVar6)
        {
            pUVar17 = UserInfo.Instance;
            auStack_5a0_UserInfo = pUVar17.VisitUserInfoObj;
            pSVar18 = auStack_5a0_UserInfo.mGameNickName;
            iVar65 = auStack_5a0_UserInfo.mExp;
            iVar8 = auStack_5a0_UserInfo.mLevel;
        }
        pTVar13 = this.transform;
        pTVar13 = pTVar13.Find("Group_Main/UI_Top/UI_Profile/Label_Name");
        pUVar23 = pTVar13.GetComponent<UILabel>();
        pUVar23.text = pSVar18;
        pTVar13 = this.transform;
        pTVar13 = pTVar13.Find("Group_Main/UI_Top/UI_Profile/Label_Name/Label_Level");
        pUVar23 = pTVar13.GetComponent<UILabel>();
        pTVar24 = TableManager.Instance;
        auStack_5a0_UserExp = pTVar24.GetUserLevel(iVar8);
        iVar5 = auStack_5a0_UserExp.mLevel;
        pTVar24 = TableManager.Instance;
        pSVar18 = pTVar24.GetDescription("common0027");
        pOVar25 = iVar5.ToString();
        pSVar18 = UtilityClass.StrFormat(pSVar18, pOVar25);
        pUVar23.text = pSVar18;
        pTVar13 = this.transform;
        pTVar13 = pTVar13.Find("Group_Main/UI_Top/UI_Profile/Levelbar/Gauge");
        pUVar26 = pTVar13.GetComponent<UIProgressBar>();
        fVar66 = UIUtilityClass.CalcUserLevelPercent(iVar65, auStack_5a0_UserExp.mExp, true);
        pUVar26.value = fVar66;
        pTVar13 = this.transform;
        pTVar13 = pTVar13.Find("Group_Main/UI_Top/UI_Profile/Levelbar/Label_Exp");
        pUVar23 = pTVar13.GetComponent<UILabel>();
        if ((iVar8) < (auStack_5a0_UserExp.mMax_level))
        {
            fVar66 = pUVar26.value;
            fVar66 = Mathf.Max(((fVar66) * (100.0f)) + (-(0.05f)), 0.0f);
            pOVar25 = fVar66.ToString();
            pSVar18 = UtilityClass.StrFormat("{0}%", pOVar25);
            pUVar23.text = pSVar18;
        }
        else
        {
            pTVar24 = TableManager.Instance;
            pSVar18 = pTVar24.GetDescription("common0024");
            pUVar23.text = pSVar18;
            pUVar26.value = 1.0f;
        }
        pTVar13 = this.transform;
        pTVar13 = pTVar13.Find("Group_Main/UI_Top/UI_Profile/Frame");
        pUVar27 = pTVar13.GetComponent<UIButton>();
        pLVar57 = pUVar27.onClick;
        EventDelegate.Set(pLVar57, ClickProfile);
        pTVar13 = this.transform;
        pTVar13 = pTVar13.Find("Group_Main/UI_Top/UI_Profile/Frame");
        pUVar28_BoxCollider = pTVar13.GetComponent<BoxCollider>();
        this.LJBMMAPGGNA = pUVar28_BoxCollider;
        pTVar13 = this.transform;
        pTVar13 = pTVar13.Find("Group_Main/UI_Top/UI_Profile/Frame/Setting");
        pGVar20 = pTVar13.gameObject;
        pUVar17 = UserInfo.Instance;
        bVar6 = pUVar17.IsDoingVisit();
        UtilityClass.SetActiveSafe(pGVar20, !bVar6);
        pTVar13 = this.transform;
        pTVar13 = pTVar13.Find("Group_Main/UI_Top/DBReset/Btn_DBReset");
        pUVar28_Button = pTVar13.GetComponent<UIButton>();
        pGVar20 = pUVar28_Button.gameObject;
        UtilityClass.SetActiveSafe(pGVar20, false);
        pTVar13 = this.transform;
        pTVar13 = pTVar13.Find("Group_Main/UI_Top/Group_Btn_System/Btn_Chat");
        pUVar29 = pTVar13.GetComponent<UIButton>();
        this.NHFHOFODOOA = pUVar29;
        pLVar57 = pUVar29.onClick;
        EventDelegate.Set(pLVar57, () =>
        {
            ChatManager.Instance.OpenMainUI();
            ClickBackground();
        });
        pTVar13 = this.NHFHOFODOOA.transform;
        pTVar13 = pTVar13.Find("Label");
        pUVar23 = pTVar13.GetComponent<UILabel>();
        this.EGGJLJCHEFA = pUVar23;
        pGVar20 = pUVar23.gameObject;
        pGVar20.SetActive(false);
        pTVar13 = this.NHFHOFODOOA.transform;
        pTVar13 = pTVar13.Find("Badge");
        pGVar20 = pTVar13.gameObject;
        this.NELPNOHAGDB = pGVar20;
        UtilityClass.SetActiveSafe(pGVar20, false);
        pUVar30 = UIManager.Instance;
        this_02 = pUVar30.CreateSubUI(UIManager.eSUB_UI.UI_ChatBar) as UI_ChatBar;
        pTVar13 = this.transform;
        pTVar13 = pTVar13.Find("Group_Btn_Chat");
        this_02.Init_1(pTVar13, UI_ChatBar.eCHAT_TYPE.TYPE_A);
        pGVar20 = this.NHFHOFODOOA.gameObject;
        UtilityClass.SetActiveSafe(pGVar20, true);
        this.InitLeftButton();
        pTVar13 = this.transform;
        pTVar13 = pTVar13.Find("Group_Main/UI_Top/Group_Btn_System/Btn_Notice");
        pUVar28_Button = pTVar13.GetComponent<UIButton>();
        pLVar57 = pUVar28_Button.onClick;
        EventDelegate.Set(pLVar57, ClickNotice);
        pTVar13 = pUVar28_Button.transform;
        pTVar13 = pTVar13.Find("Label");
        pUVar23 = pTVar13.GetComponent<UILabel>();
        this.KHHIHBKEFNE = pUVar23;
        pGVar20 = pUVar23.gameObject;
        pGVar20.SetActive(false);
        pTVar13 = pUVar28_Button.transform;
        pTVar13 = pTVar13.Find("Badge");
        pGVar20 = pTVar13.gameObject;
        this.CEPKIDGLBCN = pGVar20;
        pTVar13 = this.transform;
        pTVar13 = pTVar13.Find("Group_Main/UI_Top/Group_Btn_System/Btn_Post");
        pUVar28_Button = pTVar13.GetComponent<UIButton>();
        pLVar57 = pUVar28_Button.onClick;
        EventDelegate.Set(pLVar57, ClickPost);
        pTVar13 = pUVar28_Button.transform;
        pTVar13 = pTVar13.Find("Label");
        pUVar23 = pTVar13.GetComponent<UILabel>();
        this.AENODMPMPAD = pUVar23;
        pGVar20 = pUVar23.gameObject;
        pGVar20.SetActive(false);
        pTVar13 = pUVar28_Button.transform;
        pTVar13 = pTVar13.Find("Badge");
        pGVar20 = pTVar13.gameObject;
        this.OINJGHEAODC = pGVar20;
        pTVar13 = this.transform;
        pTVar13 = pTVar13.Find("Group_Main/UI_Top/Group_Btn_System/Btn_Profiler");
        pUVar28_Button = pTVar13.GetComponent<UIButton>();
        pLVar57 = pUVar28_Button.onClick;
        EventDelegate.Set(pLVar57, ClickProfiler);
        pTVar13 = this.transform;
        pTVar13 = pTVar13.Find("Group_Main/Group_Btn_Right/Scrollview/Grid/Btn_Arena");
        pUVar29 = pTVar13.GetComponent<UIButton>();
        this.EFDMIDFMKML = pUVar29;
        pTVar13 = this.transform;
        pTVar13 = pTVar13.Find("Group_Main/Group_Btn_Right/Scrollview/Grid/Btn_Arena/Remain/Label_Time");
        pUVar23 = pTVar13.GetComponent<UILabel>();
        this.NNBKMHPLKLA = pUVar23;
        pTVar13 = this.transform;
        pTVar13 = pTVar13.Find("Group_Main/Group_Btn_Right/Scrollview/Grid/Btn_Arena/Label_Beta");
        pUVar23 = pTVar13.GetComponent<UILabel>();
        pTVar24 = TableManager.Instance;
        pSVar18 = pTVar24.GetDescription("arena_0200");
        pUVar23.text = pSVar18;
        pTVar13 = this.transform;
        pTVar13 = pTVar13.Find("Group_Contents/Scroll_Contents/Grid/Group_Page0/Btn_Arena/Remain/Label_Time");
        pUVar23 = pTVar13.GetComponent<UILabel>();
        this.BKKNDGGBGLK = pUVar23;
        pTVar24 = TableManager.Instance;
        auStack_5a0 = pTVar24.GetChapter(GameDefine.ChapterType.RealTime_PVP, GameDefine.ChapterIndex.None, GameDefine.ComplexType.NONE);
        if ((this.NGNHHMKFMBI) == (false))
        {
            pRVar12 = RealTimePvPManager.Instance;
            bVar6 = pRVar12.IsArenaOpen();
            pGVar20 = this.NNBKMHPLKLA.gameObject;
            bVar6 = true;
        }
        else
        {
            pGVar20 = this.NNBKMHPLKLA.gameObject;
            bVar6 = false;
        }
        UtilityClass.SetActiveSafe(pGVar20, bVar6);
        pTVar13 = this.transform;
        pTVar13 = pTVar13.Find("Group_Main/Group_Btn_Right/Scrollview/Grid");
        pUVar28_Grid = pTVar13.GetComponent<UIGrid>();
        pUVar28_Grid.Reposition();
        pTVar13 = this.transform;
        pTVar13 = pTVar13.Find("Group_Main/UI_Bottom/Btn_Menu");
        pUVar28_Button = pTVar13.GetComponent<UIButton>();
        pLVar57 = pUVar28_Button.onClick;
        EventDelegate.Set(pLVar57, ClickMenu);
        pTVar13 = pUVar28_Button.transform;
        pTVar13 = pTVar13.Find("Label");
        pUVar23 = pTVar13.GetComponent<UILabel>();
        this.CPAAIEJBGDK = pUVar23;
        pTVar13 = pUVar28_Button.transform;
        pTVar13 = pTVar13.Find("Badge");
        pGVar20 = pTVar13.gameObject;
        this.LBDOLOKLPEP = pGVar20;
        pTVar13 = this.transform;
        pTVar13 = pTVar13.Find("Group_Main/UI_Bottom/Btn_Menu/Panel/Box");
        pUVar28_Trigger = pTVar13.GetComponent<UIEventTrigger>();
        pLVar57 = pUVar28_Trigger.onClick;
        EventDelegate.Set(pLVar57, () =>
        {
            bool bVar1;
            if ((this.ADIINOANBGL) != (false))
            {
                this.ODHBHHFPJMN.PlayReverse();
                this.PNMBMFKJLHJ.PlayReverse();
                this.NHLELAAKFOD.PlayReverse();
                this.GGMFMJAMDHB.PlayReverse();
                this.LGKNACCPMJE.PlayReverse();
                this.NOHOOHHOBFC.PlayReverse();
                this.DMBEPADLCOC.PlayReverse();
                this.CCABBIAPPNA.PlayReverse();
            }
            if ((this.ODHILFPAKHP) != (false))
            {
                this.ELHKDNDFILL.PlayReverse();
            }
            bVar1 = this.GMEIIKOGMFO.IsOpenedHot_Exp();
            if (bVar1)
            {
                this.GMEIIKOGMFO.ClickHot_Exp();
            }
            bVar1 = this.GMEIIKOGMFO.IsOpenedHot_Gold();
            if (bVar1)
            {
                this.GMEIIKOGMFO.ClickHot_Gold();
            }
            bVar1 = this.GMEIIKOGMFO.IsOpenedHot_Shoe();
            if (bVar1)
            {
                this.GMEIIKOGMFO.ClickHot_Shoe();
            }
            if ((this.GMEIIKOGMFO) != (null))
            {
                bVar1 = this.GMEIIKOGMFO.IsOpenBoost_Exp();
                if (bVar1)
                {
                    this.GMEIIKOGMFO.ClickBoost_Exp();
                }
                if ((this.GMEIIKOGMFO) != (null))
                {
                    bVar1 = this.GMEIIKOGMFO.IsOpenedHot_Equip();
                    if (bVar1)
                    {
                        this.GMEIIKOGMFO.ClickHot_Equip();
                    }
                    return;
                }
            }
        });
        pTVar13 = this.transform;
        pTVar13 = pTVar13.Find("Group_Main/UI_Bottom/Btn_Character");
        pUVar28_Button = pTVar13.GetComponent<UIButton>();
        pLVar57 = pUVar28_Button.onClick;
        EventDelegate.Set(pLVar57, ClickGotoCharacter);
        pTVar13 = pUVar28_Button.transform;
        pTVar13 = pTVar13.Find("Label");
        pUVar23 = pTVar13.GetComponent<UILabel>();
        this.HMMFDCHJLIL = pUVar23;
        pTVar13 = this.transform;
        pTVar13 = pTVar13.Find("Group_Main/UI_Bottom/Btn_Summon");
        pUVar28_Button = pTVar13.GetComponent<UIButton>();
        pLVar57 = pUVar28_Button.onClick;
        EventDelegate.Set(pLVar57, ClickSummon);
        pTVar13 = pUVar28_Button.transform;
        pTVar13 = pTVar13.Find("Label");
        pUVar23 = pTVar13.GetComponent<UILabel>();
        this.FJGNJODCDNL = pUVar23;
        pTVar13 = this.transform;
        pTVar13 = pTVar13.Find("Group_Main/UI_Bottom/Btn_Summon/Badge");
        pGVar20 = pTVar13.gameObject;
        this.BLLCOELDBFO = pGVar20;
        pTVar13 = this.transform;
        pTVar13 = pTVar13.Find("Group_Main/UI_Bottom/Btn_Shop");
        pUVar28_Button = pTVar13.GetComponent<UIButton>();
        pLVar57 = pUVar28_Button.onClick;
        EventDelegate.Set(pLVar57, () => ClickShop(UI_Cheat.eTAB.TAB0, false, true));
        pTVar13 = pUVar28_Button.transform;
        pTVar13 = pTVar13.Find("Label");
        pUVar23 = pTVar13.GetComponent<UILabel>();
        this.HEGEJIOPIMN = pUVar23;
        pTVar13 = this.transform;
        pTVar13 = pTVar13.Find("Group_Main/UI_Bottom/Btn_Shop/Badge");
        pGVar20 = pTVar13.gameObject;
        this.COHHJIILCON = pGVar20;
        pTVar13 = this.transform;
        pTVar13 = pTVar13.Find("Group_Main/Group_Btn_Goods/Btn_Goods4/Badge");
        pGVar20 = pTVar13.gameObject;
        this.FGEDFOMJJGD = pGVar20;
        pTVar13 = this.transform;
        pTVar13 = pTVar13.Find("Group_Main/UI_Bottom/Btn_Adventure");
        pUVar28_Button = pTVar13.GetComponent<UIButton>();
        pLVar57 = pUVar28_Button.onClick;
        EventDelegate.Set(pLVar57, () => PlayCameraAnimation(ECAMERA_STATE.MAIN_TO_CONTENTS));
        pTVar13 = pUVar28_Button.transform;
        pTVar13 = pTVar13.Find("Label");
        pUVar23 = pTVar13.GetComponent<UILabel>();
        pUVar58 = this.KNFNMJPEEAH;
        this.IPJLNCMHJJN = pUVar23;
        pTVar13 = this.transform;
        pTVar13 = pTVar13.Find("Group_Main/UI_Center/Group_Character/Btn_Character0");
        pUVar29 = pTVar13.GetComponent<UIButton>();
        pUVar58[0] = pUVar29;
        pUVar58 = this.KNFNMJPEEAH;
        pLVar57 = pUVar58[0].onClick;
        EventDelegate.Set(pLVar57, () =>
        {
            PlayCharacterAnimation(0);
            ClickBackground();
        });
        pUVar58 = this.KNFNMJPEEAH;
        pTVar13 = this.transform;
        pTVar13 = pTVar13.Find("Group_Main/UI_Center/Group_Character/Btn_Character1");
        pUVar29 = pTVar13.GetComponent<UIButton>();
        pUVar58[1] = pUVar29;
        pUVar58 = this.KNFNMJPEEAH;
        pLVar57 = pUVar58[1].onClick;
        EventDelegate.Set(pLVar57, () =>
        {
            CheckDeletePawn1st();
            ClickBackground();
        });
        pUVar58 = this.KNFNMJPEEAH;
        pTVar13 = this.transform;
        pTVar13 = pTVar13.Find("Group_Main/UI_Center/Group_Character/Btn_Character2");
        pUVar29 = pTVar13.GetComponent<UIButton>();
        pUVar58[2] = pUVar29;
        pUVar58 = this.KNFNMJPEEAH;
        pLVar57 = pUVar58[2].onClick;
        EventDelegate.Set(pLVar57, () =>
        {
            PlayCharacterAnimation(2);
            ClickBackground();
        });
        pUVar58 = this.KNFNMJPEEAH;
        pTVar13 = this.transform;
        pTVar13 = pTVar13.Find("Group_Main/UI_Center/Group_Character/Btn_Character3");
        pUVar29 = pTVar13.GetComponent<UIButton>();
        pUVar58[3] = pUVar29;
        pUVar58 = this.KNFNMJPEEAH;
        pLVar57 = pUVar58[3].onClick;
        EventDelegate.Set(pLVar57, () =>
        {
            PlayCharacterAnimation(0);
            ClickBackground();
        });
        pUVar58 = this.KNFNMJPEEAH;
        pTVar13 = this.transform;
        pTVar13 = pTVar13.Find("Group_Main/UI_Center/Group_Character/Btn_Character4");
        pUVar29 = pTVar13.GetComponent<UIButton>();
        pUVar58[4] = pUVar29;
        pUVar58 = this.KNFNMJPEEAH;
        pLVar57 = pUVar58[4].onClick;
        EventDelegate.Set(pLVar57, () =>
        {
            PlayCharacterAnimation(1);
            ClickBackground();
        });
        uVar59 = 0;
        do
        {
            pTVar63 = this.AJFKKECBIFJ;
            pTVar13 = this.KBDNFGHPPHO.transform;
            pOVar25 = uVar59.ToString();
            pSVar18 = UtilityClass.StrFormat("lobby_3d_main/main_position{0}", pOVar25);
            pTVar13 = pTVar13.Find(pSVar18);
            uVar4 = (uVar59) + (1);
            pTVar63[uVar59] = pTVar13;
            uVar59 = uVar4;
        } while ((uVar4) != (5));
        pUVar16 = this.FDHDKFEKNLE;
        pUVar60 = pUVar16.onDragStarted;
        pUVar16.onDragStarted += () => { };
        pUVar16 = this.FDHDKFEKNLE;
        pUVar60 = pUVar16.onStoppedMoving;
        pUVar16.onStoppedMoving += () => { };
        VStack_90 = new(UI_Lobby.GEDCALLKAAJ, 0, 0);
        pTVar13 = this.FDHDKFEKNLE.transform;
        value.y = VStack_90.y;
        value.x = VStack_90.x;
        value.z = VStack_90.z;
        pTVar13.localPosition = value;
        pUVar14 = this.FDHDKFEKNLE.GetComponent<UIPanel>();
        pUVar14.clipOffset = new(-(VStack_90.x), VStack_90.y);
        pTVar13 = this.transform;
        pTVar13 = pTVar13.Find("Group_Contents/Scroll_Contents/Grid/Group_Page0/Btn_Arena");
        pUVar29 = pTVar13.GetComponent<UIButton>();
        pLVar61 = this.KBINOMBIPDF;
        this.HGGJCNDIKMC = pUVar29;
        pUVar28_Sprite = pUVar29.GetComponent<UISprite>();
        pLVar61.Add(pUVar28_Sprite);
        pLVar57 = this.HGGJCNDIKMC.onClick;
        EventDelegate.Set(pLVar57, () => ClickChapter(GameDefine.ChapterType.RealTime_PVP, false, true));
        pTVar13 = this.HGGJCNDIKMC.transform;
        pTVar13 = pTVar13.Find("Label");
        pUVar23 = pTVar13.GetComponent<UILabel>();
        pTVar24 = TableManager.Instance;
        pSVar18 = pTVar24.GetDescription_Chapter(GameDefine.ChapterType.RealTime_PVP, GameDefine.ChapterIndex.None, GameDefine.ComplexType.NONE);
        pUVar23.text = pSVar18;
        pTVar24 = TableManager.Instance;
        auStack_5a0 = pTVar24.GetChapter(GameDefine.ChapterType.RealTime_PVP, GameDefine.ChapterIndex.None, GameDefine.ComplexType.NONE);
        auStack_118 = auStack_5a0;
        pTVar13 = this.HGGJCNDIKMC.transform;
        pTVar13 = pTVar13.Find("Locked");
        pGVar20 = pTVar13.gameObject;
        pUVar15 = this.MOHEOPJHGLC;
        aGStack_628 = auStack_118;
        GStack_6b0 = aGStack_628;
        bVar6 = pUVar15.IsOpen_Contents(GStack_6b0);
        UtilityClass.SetActiveSafe(pGVar20, !bVar6);
        pTVar13 = this.HGGJCNDIKMC.transform;
        pTVar21 = this.KBDNFGHPPHO.transform;
        pTVar21 = pTVar21.Find("lobby_3d_contents/group_3d_contents/Btn_Arena_Position");
        auStack_738.mBoxCollider = this.HGGJCNDIKMC.GetComponent<BoxCollider>();
        auStack_738.mTfButton = pTVar13;
        auStack_738.mTfPostion = pTVar21;
        this.AKNMGFOLEBK.Add(auStack_738);
        pUVar15 = this.MOHEOPJHGLC;
        auStack_738_Chapter = auStack_118;
        GStack_7c0 = auStack_738_Chapter;
        bVar6 = pUVar15.IsOpen_Contents(GStack_7c0);
        pTVar13 = this.HGGJCNDIKMC.transform;
        pTVar13 = pTVar13.Find("Badge");
        pGVar20 = pTVar13.gameObject;
        if (bVar6)
        {
            bVar6 = true;
        }
        else
        {
            bVar6 = false;
        }
        UtilityClass.SetActiveSafe(pGVar20, bVar6);
        if ((this.NGNHHMKFMBI) != (false))
        {
            pGVar20 = this.HGGJCNDIKMC.gameObject;
            UtilityClass.SetActiveSafe(pGVar20, false);
        }
        pTVar13 = this.transform;
        pTVar13 = pTVar13.Find("Group_Contents/Scroll_Contents/Grid/Group_Page0/Btn_Equipment");
        pUVar28_Button = pTVar13.GetComponent<UIButton>();
        pLVar61 = this.KBINOMBIPDF;
        pUVar33 = pUVar28_Button.GetComponent<UISprite>();
        pLVar61.Add(pUVar33);
        pLVar57 = pUVar28_Button.onClick;
        EventDelegate.Set(pLVar57, () => ClickChapter(GameDefine.ChapterType.Equipment, false, true));
        pTVar13 = pUVar28_Button.transform;
        pTVar13 = pTVar13.Find("Label");
        pUVar23 = pTVar13.GetComponent<UILabel>();
        pTVar24 = TableManager.Instance;
        pSVar18 = pTVar24.GetDescription_Chapter(GameDefine.ChapterType.Equipment, GameDefine.ChapterIndex.Chapter1, GameDefine.ComplexType.NONE);
        pUVar23.text = pSVar18;
        pTVar24 = TableManager.Instance;
        auStack_5a0 = pTVar24.GetChapter(GameDefine.ChapterType.Equipment, GameDefine.ChapterIndex.Chapter1, GameDefine.ComplexType.NONE);
        auStack_1a0 = auStack_5a0;
        pTVar13 = pUVar28_Button.transform;
        pTVar13 = pTVar13.Find("Locked");
        pGVar20 = pTVar13.gameObject;
        pUVar15 = this.MOHEOPJHGLC;
        aGStack_628 = auStack_1a0;
        GStack_848 = aGStack_628;
        bVar6 = pUVar15.IsOpen_Contents(GStack_848);
        UtilityClass.SetActiveSafe(pGVar20, !bVar6);
        pTVar13 = pUVar28_Button.transform;
        pTVar21 = this.KBDNFGHPPHO.transform;
        pTVar21 = pTVar21.Find("lobby_3d_contents/group_3d_contents/Btn_Equipment_Position");
        pUVar28_BoxCollider = pUVar28_Button.GetComponent<BoxCollider>();
        auStack_738.mTfButton = pTVar13;
        auStack_738.mTfPostion = pTVar21;
        auStack_738.mBoxCollider = pUVar28_BoxCollider;
        this.AKNMGFOLEBK.Add(auStack_738);
        pTVar13 = this.transform;
        pTVar13 = pTVar13.Find("Group_Contents/Scroll_Contents/Grid/Group_Page0/Btn_Pvp");
        pUVar28_Button = pTVar13.GetComponent<UIButton>();
        pLVar61 = this.KBINOMBIPDF;
        pUVar33 = pUVar28_Button.GetComponent<UISprite>();
        pLVar61.Add(pUVar33);
        pLVar57 = pUVar28_Button.onClick;
        EventDelegate.Set(pLVar57, () => ClickChapter(GameDefine.ChapterType.PVP, false, true));
        pTVar13 = pUVar28_Button.transform;
        pTVar13 = pTVar13.Find("Label");
        pUVar23 = pTVar13.GetComponent<UILabel>();
        pTVar24 = TableManager.Instance;
        pSVar18 = pTVar24.GetDescription_Chapter(GameDefine.ChapterType.PVP, GameDefine.ChapterIndex.None, GameDefine.ComplexType.NONE);
        pUVar23.text = pSVar18;
        pTVar24 = TableManager.Instance;
        auStack_738_Chapter = pTVar24.GetChapter(GameDefine.ChapterType.PVP, GameDefine.ChapterIndex.None, GameDefine.ComplexType.NONE);
        auStack_228 = auStack_738_Chapter;
        pTVar13 = pUVar28_Button.transform;
        pTVar13 = pTVar13.Find("Locked");
        pGVar20 = pTVar13.gameObject;
        pUVar15 = this.MOHEOPJHGLC;
        aVStack_8d0 = auStack_228;
        GStack_958 = aVStack_8d0;
        bVar6 = pUVar15.IsOpen_Contents(GStack_958);
        UtilityClass.SetActiveSafe(pGVar20, !bVar6);
        pTVar13 = pUVar28_Button.transform;
        pTVar21 = this.KBDNFGHPPHO.transform;
        pTVar21 = pTVar21.Find("lobby_3d_contents/group_3d_contents/Btn_Pvp_Position");
        auStack_9e0.mBoxCollider = pUVar28_Button.GetComponent<BoxCollider>();
        auStack_9e0.mTfButton = pTVar13;
        auStack_9e0.mTfPostion = pTVar21;
        this.AKNMGFOLEBK.Add(auStack_9e0);
        pTVar13 = pUVar28_Button.transform;
        pTVar13 = pTVar13.Find("Badge");
        pGVar20 = pTVar13.gameObject;
        UIUtilityClass.SetPlayableRival(pGVar20);
        pTVar13 = this.transform;
        pTVar13 = pTVar13.Find("Group_Contents/Scroll_Contents/Grid/Group_Page0/Btn_Evolution");
        pUVar28_Button = pTVar13.GetComponent<UIButton>();
        pLVar61 = this.KBINOMBIPDF;
        pUVar33 = pUVar28_Button.GetComponent<UISprite>();
        pLVar61.Add(pUVar33);
        pLVar57 = pUVar28_Button.onClick;
        EventDelegate.Set(pLVar57, () => ClickChapter(GameDefine.ChapterType.Evolution_Material, false, true));
        pTVar13 = pUVar28_Button.transform;
        pTVar13 = pTVar13.Find("Label");
        pUVar23 = pTVar13.GetComponent<UILabel>();
        pTVar24 = TableManager.Instance;
        pSVar18 = pTVar24.GetDescription_Chapter(GameDefine.ChapterType.Evolution_Material, GameDefine.ChapterIndex.None, GameDefine.ComplexType.NONE);
        pUVar23.text = pSVar18;
        pTVar24 = TableManager.Instance;
        auStack_9e0_Chapter = pTVar24.GetChapter(GameDefine.ChapterType.Evolution_Material, GameDefine.ChapterIndex.None, GameDefine.ComplexType.NONE);
        auStack_2b0 = auStack_9e0_Chapter;
        pTVar13 = pUVar28_Button.transform;
        pTVar13 = pTVar13.Find("Locked");
        pGVar20 = pTVar13.gameObject;
        pUVar15 = this.MOHEOPJHGLC;
        auStack_a68 = auStack_2b0;
        GStack_af0 = auStack_a68;
        bVar6 = pUVar15.IsOpen_Contents(GStack_af0);
        UtilityClass.SetActiveSafe(pGVar20, !bVar6);
        pTVar13 = pUVar28_Button.transform;
        pTVar13 = pTVar13.Find("Badge");
        pGVar20 = pTVar13.gameObject;
        pUVar15 = this.MOHEOPJHGLC;
        auStack_b78 = auStack_2b0;
        GStack_c00 = auStack_b78;
        bVar6 = pUVar15.IsOpen_Contents(GStack_c00);
        if (bVar6)
        {
            pUVar17 = UserInfo.Instance;
            bVar6 = pUVar17.IsAbleToJoinUltimateEvolution();
        }
        else
        {
            bVar6 = false;
        }
        UtilityClass.SetActiveSafe(pGVar20, bVar6);
        pTVar13 = pUVar28_Button.transform;
        pTVar21 = this.KBDNFGHPPHO.transform;
        pTVar21 = pTVar21.Find("lobby_3d_contents/group_3d_contents/Btn_Evolution_Position");
        auStack_9e0 = new();
        auStack_9e0.mBoxCollider = pUVar28_Button.GetComponent<BoxCollider>();
        auStack_9e0.mTfButton = pTVar13;
        auStack_9e0.mTfPostion = pTVar21;
        this.AKNMGFOLEBK.Add(auStack_9e0);
        pTVar13 = this.transform;
        pTVar13 = pTVar13.Find("Group_Contents/Scroll_Contents/Grid/Group_Page0/Btn_NormalBattle");
        pUVar28_Button = pTVar13.GetComponent<UIButton>();
        pLVar61 = this.KBINOMBIPDF;
        pUVar33 = pUVar28_Button.GetComponent<UISprite>();
        pLVar61.Add(pUVar33);
        pLVar57 = pUVar28_Button.onClick;
        EventDelegate.Set(pLVar57, () =>
        {
            if (LocalPlayerData.mSeason2)
            {
                SelectSeason();
                return;
            }
            ClickChapter(GameDefine.ChapterType.NormalBattle, false, true);
        });
        pTVar13 = pUVar28_Button.transform;
        pTVar13 = pTVar13.Find("Label");
        pUVar23 = pTVar13.GetComponent<UILabel>();
        pTVar24 = TableManager.Instance;
        pSVar18 = pTVar24.GetDescription("lobby_0006");
        pUVar23.text = pSVar18;
        pTVar13 = pUVar28_Button.transform;
        pTVar21 = this.KBDNFGHPPHO.transform;
        pTVar21 = pTVar21.Find("lobby_3d_contents/group_3d_contents/Btn_NormalBattle_Position");
        pUVar28_BoxCollider = pUVar28_Button.GetComponent<BoxCollider>();
        auStack_9e0.mTfButton = pTVar13;
        auStack_9e0.mTfPostion = pTVar21;
        auStack_9e0.mBoxCollider = pUVar28_BoxCollider;
        this.AKNMGFOLEBK.Add(auStack_9e0);
        pTVar13 = this.transform;
        pTVar13 = pTVar13.Find("Group_Contents/Scroll_Contents/Grid/Group_Page0/Btn_Cronous");
        pUVar28_Button = pTVar13.GetComponent<UIButton>();
        pLVar61 = this.KBINOMBIPDF;
        pUVar33 = pUVar28_Button.GetComponent<UISprite>();
        pLVar61.Add(pUVar33);
        pLVar57 = pUVar28_Button.onClick;
        EventDelegate.Set(pLVar57, () => ClickChapter(GameDefine.ChapterType.Cronous, false, true));
        pTVar13 = pUVar28_Button.transform;
        pTVar13 = pTVar13.Find("Label");
        pUVar23 = pTVar13.GetComponent<UILabel>();
        pTVar24 = TableManager.Instance;
        pSVar18 = pTVar24.GetDescription_Chapter(GameDefine.ChapterType.Cronous, GameDefine.ChapterIndex.None, GameDefine.ComplexType.NORMAL);
        pUVar23.text = pSVar18;
        pTVar24 = TableManager.Instance;
        auStack_5a0 = pTVar24.GetChapter(GameDefine.ChapterType.Cronous, GameDefine.ChapterIndex.None, GameDefine.ComplexType.NORMAL);
        auStack_338 = auStack_5a0;
        pTVar13 = pUVar28_Button.transform;
        pTVar13 = pTVar13.Find("Locked");
        pGVar20 = pTVar13.gameObject;
        pUVar15 = this.MOHEOPJHGLC;
        aGStack_628 = auStack_338;
        GStack_c88 = aGStack_628;
        bVar6 = pUVar15.IsOpen_Contents(GStack_c88);
        UtilityClass.SetActiveSafe(pGVar20, !bVar6);
        pTVar13 = pUVar28_Button.transform;
        pTVar21 = this.KBDNFGHPPHO.transform;
        pTVar21 = pTVar21.Find("lobby_3d_contents/group_3d_contents/Btn_Cronous_Position");
        pUVar28_BoxCollider = pUVar28_Button.GetComponent<BoxCollider>();
        auStack_738.mTfButton = pTVar13;
        auStack_738.mTfPostion = pTVar21;
        auStack_738.mBoxCollider = pUVar28_BoxCollider;
        this.AKNMGFOLEBK.Add(auStack_738);
        pTVar13 = this.transform;
        pTVar13 = pTVar13.Find("Group_Contents/Scroll_Contents/Grid/Group_Page0/Btn_Awaken");
        pUVar28_Button = pTVar13.GetComponent<UIButton>();
        pLVar61 = this.KBINOMBIPDF;
        pUVar33 = pUVar28_Button.GetComponent<UISprite>();
        pLVar61.Add(pUVar33);
        pLVar57 = pUVar28_Button.onClick;
        EventDelegate.Set(pLVar57, () => ClickChapter(GameDefine.ChapterType.Awaken_Material, false, true));
        pTVar13 = pUVar28_Button.transform;
        pTVar13 = pTVar13.Find("Label");
        pUVar23 = pTVar13.GetComponent<UILabel>();
        pTVar24 = TableManager.Instance;
        pSVar18 = pTVar24.GetDescription_Chapter(GameDefine.ChapterType.Awaken_Material, GameDefine.ChapterIndex.None, GameDefine.ComplexType.NONE);
        pUVar23.text = pSVar18;
        pTVar24 = TableManager.Instance;
        auStack_738_Chapter = pTVar24.GetChapter(GameDefine.ChapterType.Awaken_Material, GameDefine.ChapterIndex.None, GameDefine.ComplexType.NONE);
        auStack_3c0 = auStack_738_Chapter;
        pTVar13 = pUVar28_Button.transform;
        pTVar13 = pTVar13.Find("Locked");
        pGVar20 = pTVar13.gameObject;
        pUVar15 = this.MOHEOPJHGLC;
        aVStack_8d0 = auStack_3c0;
        GStack_d10 = aVStack_8d0;
        bVar6 = pUVar15.IsOpen_Contents(GStack_d10);
        UtilityClass.SetActiveSafe(pGVar20, !bVar6);
        pTVar13 = this.transform;
        pTVar13 = pTVar13.Find("Group_Contents/Scroll_Contents/Grid/Group_Page0/Btn_Awaken/Badge");
        pGVar20 = pTVar13.gameObject;
        iVar8 = UtilityClass.GetCountAbleToEnterLimitedDungeon(GameDefine.ChapterType.Awaken_Material);
        if ((iVar8) < (1))
        {
            bVar6 = false;
        }
        else
        {
            pUVar15 = this.MOHEOPJHGLC;
            auStack_5a0 = auStack_3c0;
            GStack_d98 = auStack_5a0;
            bVar6 = pUVar15.IsOpen_Contents(GStack_d98);
        }
        UtilityClass.SetActiveSafe(pGVar20, bVar6);
        pTVar13 = pUVar28_Button.transform;
        pTVar21 = this.KBDNFGHPPHO.transform;
        pTVar21 = pTVar21.Find("lobby_3d_contents/group_3d_contents/Btn_Awaken_Position");
        pUVar28_BoxCollider = pUVar28_Button.GetComponent<BoxCollider>();
        auStack_9e0.mTfButton = pTVar13;
        auStack_9e0.mTfPostion = pTVar21;
        auStack_9e0.mBoxCollider = pUVar28_BoxCollider;
        this.AKNMGFOLEBK.Add(auStack_9e0);
        pTVar13 = this.transform;
        pTVar13 = pTVar13.Find("Group_Contents/Scroll_Contents/Grid/Group_Page0/Btn_Guild");
        pUVar28_Button = pTVar13.GetComponent<UIButton>();
        pLVar61 = this.KBINOMBIPDF;
        pUVar33 = pUVar28_Button.GetComponent<UISprite>();
        pLVar61.Add(pUVar33);
        pLVar57 = pUVar28_Button.onClick;
        EventDelegate.Set(pLVar57, ClickGuildWar);
        pTVar13 = pUVar28_Button.transform;
        pTVar13 = pTVar13.Find("Label");
        pUVar23 = pTVar13.GetComponent<UILabel>();
        pTVar24 = TableManager.Instance;
        pSVar18 = pTVar24.GetDescription_Chapter(GameDefine.ChapterType.GuildWarStone, GameDefine.ChapterIndex.None, GameDefine.ComplexType.NONE);
        pUVar23.text = pSVar18;
        pTVar13 = pUVar28_Button.transform;
        pTVar13 = pTVar13.Find("Badge");
        pGVar20 = pTVar13.gameObject;
        pUVar17 = UserInfo.Instance;
        bVar6 = pUVar17.IsAbleToAttack();
        UtilityClass.SetActiveSafe(pGVar20, bVar6);
        pGVar20 = pUVar28_Button.gameObject;
        pGVar20.SetActive(true);
        x = GameObject.Find("bg_Guild_icon");
        bVar6 = x != null;
        if (bVar6)
        {
            pGVar20 = GameObject.Find("bg_Guild_icon");
            pGVar20.SetActive(true);
        }
        pTVar13 = pUVar28_Button.transform;
        pTVar21 = this.KBDNFGHPPHO.transform;
        pTVar21 = pTVar21.Find("lobby_3d_contents/group_3d_contents/Btn_Guild_Position");
        pUVar28_BoxCollider = pUVar28_Button.GetComponent<BoxCollider>();
        auStack_9e0.mTfButton = pTVar13;
        auStack_9e0.mTfPostion = pTVar21;
        auStack_9e0.mBoxCollider = pUVar28_BoxCollider;
        this.AKNMGFOLEBK.Add(auStack_9e0);
        pTVar13 = this.transform;
        pTVar13 = pTVar13.Find("Group_Contents/Scroll_Contents/Grid/Group_Page0/Btn_Chronicle");
        pUVar28_Button = pTVar13.GetComponent<UIButton>();
        pLVar61 = this.KBINOMBIPDF;
        pUVar33 = pUVar28_Button.GetComponent<UISprite>();
        pLVar61.Add(pUVar33);
        pLVar57 = pUVar28_Button.onClick;
        EventDelegate.Set(pLVar57, () => ClickChapter(GameDefine.ChapterType.None, false, true));
        pTVar13 = pUVar28_Button.transform;
        pTVar13 = pTVar13.Find("Label");
        pUVar23 = pTVar13.GetComponent<UILabel>();
        pTVar24 = TableManager.Instance;
        pSVar18 = pTVar24.GetDescription_Chapter(GameDefine.ChapterType.None, GameDefine.ChapterIndex.None, GameDefine.ComplexType.NONE);
        pUVar23.text = pSVar18;
        pTVar13 = pUVar28_Button.transform;
        pTVar21 = this.KBDNFGHPPHO.transform;
        pTVar21 = pTVar21.Find("lobby_3d_contents/group_3d_contents/Btn_Chronicle_Position");
        pUVar28_BoxCollider = pUVar28_Button.GetComponent<BoxCollider>();
        auStack_9e0.mTfButton = pTVar13;
        auStack_9e0.mTfPostion = pTVar21;
        auStack_9e0.mBoxCollider = pUVar28_BoxCollider;
        this.AKNMGFOLEBK.Add(auStack_9e0);
        pTVar13 = this.transform;
        pTVar13 = pTVar13.Find("Group_Contents/Scroll_Contents/Grid/Group_Page0/Btn_Weekly");
        pUVar28_Button = pTVar13.GetComponent<UIButton>();
        pLVar61 = this.KBINOMBIPDF;
        pUVar33 = pUVar28_Button.GetComponent<UISprite>();
        pLVar61.Add(pUVar33);
        pLVar57 = pUVar28_Button.onClick;
        EventDelegate.Set(pLVar57, () =>
        {
            bool bVar1;
            TableManager pTVar2;
            CommonMessageBox this_00;
            string NIALLLEJJJA;

            pTVar2 = TableManager.Instance;
            bVar1 = pTVar2.IsBlockedFunctionControl("Week_Dungeon_Hide");
            if (bVar1)
            {
                return;
            }
            pTVar2 = TableManager.Instance;
            bVar1 = pTVar2.IsBlockedFunctionControl("Week_Dungeon");
            if (!(bVar1))
            {
                this.ClickChapter(GameDefine.ChapterType.Week, false, true);
                return;
            }
            this_00 = CommonMessageBox.Instance;
            pTVar2 = TableManager.Instance;
            NIALLLEJJJA = pTVar2.GetDescription("server_msg0029");
            this_00.ShowOk(NIALLLEJJJA, "", "", null);
            return;
        });
        pTVar13 = pUVar28_Button.transform;
        pTVar13 = pTVar13.Find("Label");
        pUVar23 = pTVar13.GetComponent<UILabel>();
        pTVar24 = TableManager.Instance;
        pSVar18 = pTVar24.GetDescription_Chapter(GameDefine.ChapterType.Week, GameDefine.ChapterIndex.None, GameDefine.ComplexType.NONE);
        pUVar23.text = pSVar18;
        pTVar24 = TableManager.Instance;
        bVar6 = pTVar24.IsBlockedFunctionControl("Week_Dungeon_Hide");
        if (bVar6)
        {
            pGVar20 = pUVar28_Button.gameObject;
            UtilityClass.SetActiveSafe(pGVar20, false);
        }
        pTVar24 = TableManager.Instance;
        auStack_5a0 = pTVar24.GetChapter(GameDefine.ChapterType.Week, GameDefine.ChapterIndex.None, GameDefine.ComplexType.NONE);
        auStack_448 = auStack_5a0;
        pTVar13 = pUVar28_Button.transform;
        pTVar13 = pTVar13.Find("Locked");
        pGVar20 = pTVar13.gameObject;
        pUVar15 = this.MOHEOPJHGLC;
        aGStack_628 = auStack_448;
        GStack_e20 = aGStack_628;
        bVar6 = pUVar15.IsOpen_Contents(GStack_e20);
        UtilityClass.SetActiveSafe(pGVar20, !bVar6);
        pTVar13 = this.transform;
        pTVar13 = pTVar13.Find("Group_Contents/Scroll_Contents/Grid/Group_Page0/Btn_Weekly/Badge");
        pGVar20 = pTVar13.gameObject;
        iVar8 = UtilityClass.GetCountAbleToEnterLimitedDungeon(GameDefine.ChapterType.Week);
        if ((iVar8) < (1))
        {
            bVar6 = false;
        }
        else
        {
            pUVar15 = this.MOHEOPJHGLC;
            auStack_5a0 = auStack_448;
            GStack_ea8 = auStack_5a0;
            bVar6 = pUVar15.IsOpen_Contents(GStack_ea8);
        }
        UtilityClass.SetActiveSafe(pGVar20, bVar6);
        pTVar13 = pUVar28_Button.transform;
        pTVar21 = this.KBDNFGHPPHO.transform;
        pTVar21 = pTVar21.Find("lobby_3d_contents/group_3d_contents/Btn_Weekly_Position");
        pUVar28_BoxCollider = pUVar28_Button.GetComponent<BoxCollider>();
        auStack_9e0.mTfButton = pTVar13;
        auStack_9e0.mTfPostion = pTVar21;
        auStack_9e0.mBoxCollider = pUVar28_BoxCollider;
        this.AKNMGFOLEBK.Add(auStack_9e0);
        pTVar13 = this.transform;
        pTVar13 = pTVar13.Find("Group_Contents/Scroll_Contents/Grid/Group_Page0/Btn_WorldBoss");
        pUVar28_Button = pTVar13.GetComponent<UIButton>();
        pLVar61 = this.KBINOMBIPDF;
        pUVar33 = pUVar28_Button.GetComponent<UISprite>();
        pLVar61.Add(pUVar33);
        pLVar57 = pUVar28_Button.onClick;
        EventDelegate.Set(pLVar57, () =>
        {
            NetworkManager this_00;
            HttpData_GetWorldBossMain BMNGCPCMGPJ;

            this_00 = NetworkManager.Instance;
            BMNGCPCMGPJ = new();
            this_00.SendPacket<HttpData_GetWorldBossMain>(BMNGCPCMGPJ, (KPKFOPLHEJN) =>
            {
                WorldBossManager.Instance.mDicWorldBossMainRecv = KPKFOPLHEJN;
                WorldBossManager.Instance.mVisit = false;
                ClickChapter(ChapterType.World_Boss, false, true);
            }, true);
            return;
        });
        pTVar13 = pUVar28_Button.transform;
        pTVar13 = pTVar13.Find("Label");
        pUVar23 = pTVar13.GetComponent<UILabel>();
        pTVar24 = TableManager.Instance;
        pSVar18 = pTVar24.GetDescription_Chapter(GameDefine.ChapterType.World_Boss, GameDefine.ChapterIndex.None, GameDefine.ComplexType.NONE);
        pUVar23.text = pSVar18;
        pTVar24 = TableManager.Instance;
        auStack_5a0 = pTVar24.GetChapter(GameDefine.ChapterType.World_Boss, GameDefine.ChapterIndex.None, GameDefine.ComplexType.NONE);
        auStack_4d0 = auStack_5a0;
        pTVar13 = pUVar28_Button.transform;
        pTVar13 = pTVar13.Find("Locked");
        pGVar20 = pTVar13.gameObject;
        pUVar15 = this.MOHEOPJHGLC;
        aGStack_628 = auStack_4d0;
        GStack_f30 = aGStack_628;
        bVar6 = pUVar15.IsOpen_Contents(GStack_f30);
        UtilityClass.SetActiveSafe(pGVar20, !bVar6);
        pTVar13 = pUVar28_Button.transform;
        pTVar13 = pTVar13.Find("Badge");
        pGVar20 = pTVar13.gameObject;
        pUVar15 = this.MOHEOPJHGLC;
        auStack_738_Chapter = auStack_4d0;
        GStack_fb8 = auStack_738_Chapter;
        bVar6 = pUVar15.IsOpen_Contents(GStack_fb8);
        if (bVar6)
        {
            pUVar17 = UserInfo.Instance;
            pGVar34 = pUVar17.Goods;
            bVar6 = (0) < (pGVar34.mEnergyOfDimensionTotal);
        }
        else
        {
            bVar6 = false;
        }
        pGVar20.SetActive(bVar6);
        pTVar13 = pUVar28_Button.transform;
        pTVar21 = this.KBDNFGHPPHO.transform;
        pTVar21 = pTVar21.Find("lobby_3d_contents/group_3d_contents/Btn_WorldBoss_Position");
        pUVar28_BoxCollider = pUVar28_Button.GetComponent<BoxCollider>();
        auStack_9e0.mTfButton = pTVar13;
        auStack_9e0.mTfPostion = pTVar21;
        auStack_9e0.mBoxCollider = pUVar28_BoxCollider;
        this.AKNMGFOLEBK.Add(auStack_9e0);
        pLVar35 = new();
        this.JGGOHPAKBPG = pLVar35;
        pLVar36 = new();
        this.KJGGKGDFGDE = pLVar36;
        pLVar37 = new();
        this.HNIJCMLNLMD = pLVar37;
        pLVar37 = new();
        this.MNKHPMGADML = pLVar37;
        pTVar13 = this.transform;
        pTVar13 = pTVar13.Find("Group_Main/UI_Bottom/Btn_Menu/Panel");
        pGVar20 = pTVar13.gameObject;
        this.MGDNOMHOLCH = pGVar20;
        pTVar13 = pGVar20.transform;
        pTVar13 = pTVar13.Find("Box");
        pTVar38 = pTVar13.GetComponent<TweenAlpha>();
        this.ODHBHHFPJMN = pTVar38;
        pTVar39 = pTVar38.GetComponent<TweenScale>();
        this.PNMBMFKJLHJ = pTVar39;
        pLVar57 = pTVar39.onFinished;
        EventDelegate.Set(pLVar57, BottomMenuTweenEndFunc);
        pTVar13 = this.MGDNOMHOLCH.transform;
        pTVar13 = pTVar13.Find("Box/Grid");
        pTVar13 = pTVar13.transform;
        iVar65 = 0;
        while (true)
        {
            iVar8 = pTVar13.childCount;
            if ((iVar8) <= (iVar65))
            {
                break;
            }
            pLVar35 = this.JGGOHPAKBPG;
            pOVar25 = (iVar65) + (1);
            pSVar18 = UtilityClass.StrFormat("Btn_{0}", pOVar25);
            pTVar21 = pTVar13.Find(pSVar18);
            pUVar28_Button = pTVar21.GetComponent<UIButton>();
            pLVar35.Add(pUVar28_Button);
            pDVar40_Button = this.JGGOHPAKBPG[iVar65];
            pLVar57 = pDVar40_Button.onClick;
            var item = (MENU_TYPE)iVar65;
            EventDelegate.Set(pLVar57, () => ClickMenuList(item));
            pLVar36 = this.KJGGKGDFGDE;
            pDVar40_Button = this.JGGOHPAKBPG[iVar65];
            pTVar21 = pDVar40_Button.transform;
            pTVar21 = pTVar21.Find("Label");
            pUVar28_Label = pTVar21.GetComponent<UILabel>();
            pLVar36.Add(pUVar28_Label);
            pLVar37 = this.HNIJCMLNLMD;
            pDVar40_Button = this.JGGOHPAKBPG[iVar65];
            pTVar21 = pDVar40_Button.transform;
            pTVar21 = pTVar21.Find("Badge");
            pDVar40_GameObject = pTVar21.gameObject;
            pLVar37.Add(pDVar40_GameObject);
            pLVar37 = this.MNKHPMGADML;
            pDVar40_Button = this.JGGOHPAKBPG[iVar65];
            pTVar21 = pDVar40_Button.transform;
            pTVar21 = pTVar21.Find("Locked");
            pDVar40_GameObject = pTVar21.gameObject;
            pLVar37.Add(pDVar40_GameObject);
            iVar65 = (iVar65) + (1);
        }
        this.MGDNOMHOLCH.SetActive(false);
        pDVar40_GameObject = this.MNKHPMGADML[0xb];
        bVar6 = this.GetDimensionShiftLock(false);
        pDVar40_GameObject.gameObject.SetActive(bVar6);
        pLVar35 = new();
        this.FLILEHHCOHP = pLVar35;
        pLVar36 = new();
        this.IHDBONANKKN = pLVar36;
        pTVar13 = this.transform;
        pTVar13 = pTVar13.Find("Group_Main/UI_Top/Group_Btn_System/Btn_Notice/Panel");
        pGVar20 = pTVar13.gameObject;
        this.DNHPACCCNNI = pGVar20;
        this_04 = NetworkManager.Instance;
        GVar9 = this_04.GameServerType;
        if (GVar9 == EGAME_SERVER.JAPAN)
        {
            pUVar17 = UserInfo.Instance;
            auStack_5a0_UserInfo = pUVar17.UserInfoObj;
            bVar6 = auStack_5a0_UserInfo.mLanguage.Equals("JP");
            if (bVar6)
            {
                pGVar43 = GameInfo.Instance;
                pSVar18 = pGVar43.CurrentLanguage;
                pOVar25 = System.Enum.Parse(typeof(GameDefine.ELANGUAGE_TYPE), pSVar18);
                piVar44 = (GameDefine.ELANGUAGE_TYPE) pOVar25;
                if ((piVar44) == GameDefine.ELANGUAGE_TYPE.Japanese)
                {
                    this.NGFBMKINGCE = true;
                }
            }
        }
        bVar6 = this.NGFBMKINGCE;
        pTVar13 = this.transform;
        pTVar13 = pTVar13.Find("Group_Main/UI_Top/Group_Btn_System/Btn_Notice/Panel/Box");
        pGVar20 = pTVar13.gameObject;
        if ((bVar6) == (false))
        {
            pGVar20.SetActive(true);
            pTVar13 = this.transform;
            pTVar13 = pTVar13.Find("Group_Main/UI_Top/Group_Btn_System/Btn_Notice/Panel/Box_Jpn");
            pGVar20 = pTVar13.gameObject;
            pGVar20.SetActive(false);
            pTVar13 = this.DNHPACCCNNI.transform;
            pTVar13 = pTVar13.Find("Box");
            pTVar13 = pTVar13.transform;
            pTVar39 = pTVar13.GetComponent<TweenScale>();
            this.ELHKDNDFILL = pTVar39;
            pLVar57 = pTVar39.onFinished;
            EventDelegate.Set(pLVar57, TopNoticeEndFunc);
            iVar65 = 0;
            do
            {
                pLVar35 = this.FLILEHHCOHP;
                pOVar25 = (iVar65) + (1);
                pSVar18 = UtilityClass.StrFormat("Btn_{0}", pOVar25);
                pTVar21 = pTVar13.Find(pSVar18);
                pUVar28_Button = pTVar21.GetComponent<UIButton>();
                pLVar35.Add(pUVar28_Button);
                pDVar40_Button = this.FLILEHHCOHP[iVar65];
                pLVar57 = pDVar40_Button.onClick;
                var item = (NOTICE_TYPE)iVar65;
                EventDelegate.Set(pLVar57, () => ClickNoticeList(item));
                pLVar36 = this.IHDBONANKKN;
                pDVar40_Button = this.FLILEHHCOHP[iVar65];
                pTVar21 = pDVar40_Button.transform;
                pTVar21 = pTVar21.Find("Label");
                pUVar28_Label = pTVar21.GetComponent<UILabel>();
                pLVar36.Add(pUVar28_Label);
                iVar65 = (iVar65) + (1);
            } while ((iVar65) != (3));
            pGVar43 = GameInfo.Instance;
            pSVar18 = pGVar43.CurrentLanguage;
            pOVar25 = System.Enum.Parse(typeof(GameDefine.ELANGUAGE_TYPE), pSVar18);
            piVar44 = (GameDefine.ELANGUAGE_TYPE) pOVar25;
            iVar65 = (int)piVar44;
            if (((piVar44) != GameDefine.ELANGUAGE_TYPE.Korean) && ((piVar44) != GameDefine.ELANGUAGE_TYPE.Russian))
            {
                if ((piVar44) == GameDefine.ELANGUAGE_TYPE.Japanese)
                {
                    pUVar29 = this.FLILEHHCOHP[2];
                    ppSVar54 = "ui_btn_main_notice_5";
                }
                else
                {
                    pUVar29 = this.FLILEHHCOHP[2];
                    ppSVar54 = "ui_btn_main_notice_4";
                }
                pUVar29.normalSprite = ppSVar54;
            }
            pDVar40_Button = this.FLILEHHCOHP[2];
            pTVar13 = pDVar40_Button.transform;
            pTVar13 = pTVar13.Find("Background");
            pUVar28_Sprite = pTVar13.GetComponent<UISprite>();
            pUVar28_Sprite.MakePixelPerfect();
        }
        else
        {
            pGVar20.SetActive(false);
            pTVar13 = this.transform;
            pTVar13 = pTVar13.Find("Group_Main/UI_Top/Group_Btn_System/Btn_Notice/Panel/Box_Jpn");
            pGVar20 = pTVar13.gameObject;
            pGVar20.SetActive(true);
            pTVar13 = this.DNHPACCCNNI.transform;
            pTVar13 = pTVar13.Find("Box_Jpn");
            pTVar13 = pTVar13.transform;
            pTVar39 = pTVar13.GetComponent<TweenScale>();
            this.ELHKDNDFILL = pTVar39;
            pLVar57 = pTVar39.onFinished;
            EventDelegate.Set(pLVar57, TopNoticeEndFunc);
            iVar65 = 0;
            do
            {
                pLVar35 = this.FLILEHHCOHP;
                iVar1 = (iVar65) + (1);
                pOVar25 = iVar1;
                pSVar18 = UtilityClass.StrFormat("Box_Jpn_Btn_{0}", pOVar25);
                pTVar21 = pTVar13.Find(pSVar18);
                pUVar28_Button = pTVar21.GetComponent<UIButton>();
                pLVar35.Add(pUVar28_Button);
                pDVar40_Button = this.FLILEHHCOHP[iVar65];
                pLVar57 = pDVar40_Button.onClick;
                EventDelegate.Set(pLVar57, () =>
                {
                    if (iVar65 > 0)
                        ClickNoticeList((NOTICE_TYPE) (iVar65 + 1));
                    else
                        ClickNoticeList((NOTICE_TYPE)iVar65);
                });
                pLVar36 = this.IHDBONANKKN;
                pDVar40_Button = this.FLILEHHCOHP[iVar65];
                pTVar21 = pDVar40_Button.transform;
                pTVar21 = pTVar21.Find("Label");
                pUVar28_Label = pTVar21.GetComponent<UILabel>();
                pLVar36.Add(pUVar28_Label);
                iVar65 = iVar1;
            } while ((iVar1) != (3));
            pTVar13 = this.transform;
            pTVar13 = pTVar13.Find("Group_Main/UI_Top/Group_Btn_System/Btn_Event_Jpn");
            pUVar28_Button = pTVar13.GetComponent<UIButton>();
            pLVar57 = pUVar28_Button.onClick;
            EventDelegate.Set(pLVar57, () => ClickNoticeList(NOTICE_TYPE.EVENT));
            pGVar20 = pUVar28_Button.gameObject;
            pGVar20.SetActive(true);
        }
        this.DNHPACCCNNI.SetActive(false);
        iVar65 = 0;
        while (true)
        {
            iVar8 = this.AKNMGFOLEBK.Count;
            if ((iVar8) <= (iVar65))
            {
                break;
            }
            auStack_738 = this.AKNMGFOLEBK[iVar65];
            pGVar20 = auStack_738.mTfPostion.gameObject;
            UtilityClass.SetActiveSafe(pGVar20, false);
            iVar65 = (iVar65) + (1);
        }
        pLVar62 = this.JBADLGFEKCK;
        pTVar13 = this.transform;
        pTVar13 = pTVar13.Find("Group_Main/Group_Btn_Goods");
        pUVar28_TweenAlpha = pTVar13.GetComponent<TweenAlpha>();
        pLVar62.Add(pUVar28_TweenAlpha);
        pLVar62 = this.JBADLGFEKCK;
        pTVar13 = this.transform;
        pTVar13 = pTVar13.Find("Group_Main/Group_Btn_Right");
        pUVar28_TweenAlpha = pTVar13.GetComponent<TweenAlpha>();
        pLVar62.Add(pUVar28_TweenAlpha);
        pLVar62 = this.JBADLGFEKCK;
        pTVar13 = this.transform;
        pTVar13 = pTVar13.Find("Group_Main/UI_Top");
        pUVar28_TweenAlpha = pTVar13.GetComponent<TweenAlpha>();
        pLVar62.Add(pUVar28_TweenAlpha);
        pLVar62 = this.JBADLGFEKCK;
        pTVar13 = this.transform;
        pTVar13 = pTVar13.Find("Group_Main/UI_Bottom");
        pUVar28_TweenAlpha = pTVar13.GetComponent<TweenAlpha>();
        pLVar62.Add(pUVar28_TweenAlpha);
        pUVar30 = UIManager.Instance;
        this_07 = pUVar30.mUiCamera;
        pUVar28_Camera = this_07.GetComponent<Camera>();
        this.HCKFIMDOPAG = pUVar28_Camera;
        pTVar13 = this.KBDNFGHPPHO.transform;
        pTVar13 = pTVar13.Find("CameraLobbyBackGround/CameraBackGround");
        pUVar28_Camera = pTVar13.GetComponent<Camera>();
        this.LOGCCNHEFNH = pUVar28_Camera;
        pTVar13 = pUVar28_Camera.transform;
        pTVar13 = pTVar13.Find("IgnoreBlurCamera");
        pUVar28_Camera = pTVar13.GetComponent<Camera>();
        this.EOIEBFKAKAN = pUVar28_Camera;
        pTVar13 = pUVar28_Camera.transform;
        pTVar13 = pTVar13.Find("RenderTextureCamera");
        pUVar28_Camera = pTVar13.GetComponent<Camera>();
        this.FBDEAEPEIBF = pUVar28_Camera;
        pGVar20 = this.LOGCCNHEFNH.gameObject;
        this_08 = pGVar20.AddComponent<UI_Lobby_BackGroundCameraScroll>();
        this.GBFBPPKBNHO = this_08;
        this_08.Init(this);
        pUVar45 = this.KBDNFGHPPHO.GetComponent<Animator>();
        this.JILFADICGGE = pUVar45;
        pDVar46 = new();
        this.EHDOPGELKAO = pDVar46;
        iVar8 = Animator.StringToHash("Base Layer.main");
        pDVar46.Add(ECAMERA_STATE.MAIN, iVar8);
        pDVar46 = this.EHDOPGELKAO;
        iVar8 = Animator.StringToHash("Base Layer.main_to_contents");
        pDVar46.Add(ECAMERA_STATE.MAIN_TO_CONTENTS, iVar8);
        pDVar46 = this.EHDOPGELKAO;
        iVar8 = Animator.StringToHash("Base Layer.contents");
        pDVar46.Add(ECAMERA_STATE.CONTENTS, iVar8);
        pDVar46 = this.EHDOPGELKAO;
        iVar8 = Animator.StringToHash("Base Layer.contents_to_main");
        pDVar46.Add(ECAMERA_STATE.CONTENTS_TO_MAIN, iVar8);
        pTVar13 = this.transform;
        pTVar39_LobbyObject = pTVar13.GetComponentInChildren<UI_Lobby_Object>();
        this.OOJLADBJHOL = pTVar39_LobbyObject;
        pTVar13 = this.transform;
        pTVar13 = pTVar13.Find("Group_Main/UI_Visit/Btn_Visit_Exit");
        pUVar28_Button = pTVar13.GetComponent<UIButton>();
        pLVar57 = pUVar28_Button.onClick;
        EventDelegate.Set(pLVar57, ClickVisitExit);
        pTVar13 = pUVar28_Button.transform;
        pTVar13 = pTVar13.Find("Label");
        pUVar23 = pTVar13.GetComponent<UILabel>();
        pTVar24 = TableManager.Instance;
        pSVar18 = pTVar24.GetDescription("battleresult_0033");
        pUVar23.text = pSVar18;
        pTVar13 = this.transform;
        pTVar13 = pTVar13.Find("Group_Main/UI_Visit/Btn_Visit_Character");
        pUVar28_Button = pTVar13.GetComponent<UIButton>();
        pLVar57 = pUVar28_Button.onClick;
        EventDelegate.Set(pLVar57, ClickGotoCharacter);
        pTVar13 = pUVar28_Button.transform;
        pTVar13 = pTVar13.Find("Label");
        pUVar23 = pTVar13.GetComponent<UILabel>();
        pTVar24 = TableManager.Instance;
        pSVar18 = pTVar24.GetDescription("common0018");
        pUVar23.text = pSVar18;
        pUVar17 = UserInfo.Instance;
        bVar6 = pUVar17.IsDoingVisit();
        if (bVar6)
        {
            this.OOJLADBJHOL.DoVisit();
        }
        this_14 = this.LJBMMAPGGNA;
        pUVar17 = UserInfo.Instance;
        bVar6 = pUVar17.IsDoingVisit();
        this_14.enabled = !bVar6;
        pSVar18 = "Object/Prefab/bg_mainlobby_nexus01";
        pTVar24 = TableManager.Instance;
        pUVar17 = UserInfo.Instance;
        auStack_5a0_Character = pTVar24.GetCharacterTable(pUVar17.mNexusObj.mId);
        switch (auStack_5a0_Character.mGrade)
        {
            case 2:
                ppSVar54 = "Object/Prefab/bg_mainlobby_nexus02";
                pSVar49 = ppSVar54;
                break;
            case 3:
                ppSVar54 = "Object/Prefab/bg_mainlobby_nexus03";
                pSVar49 = ppSVar54;
                break;
            case 4:
                ppSVar54 = "Object/Prefab/bg_mainlobby_nexus04";
                pSVar49 = ppSVar54;
                break;
            case 5:
                ppSVar54 = "Object/Prefab/bg_mainlobby_nexus05";
                pSVar49 = ppSVar54;
                break;
            default:
                pSVar49 = "Object/Prefab/bg_mainlobby_nexus06";
                if (auStack_5a0_Character.mGrade != 6)
                {
                    pSVar49 = pSVar18;
                }
                break;
        }

        pUVar11 = UPResourceManager.Instance;
        pMVar19 = pUVar11.LoadResource<GameObject>(pSVar49, null, -(1), null, UPSoundManager.Type.None);
        pTVar13 = pMVar19.transform;
        pTVar21 = this.KBDNFGHPPHO.transform;
        pTVar21 = pTVar21.Find("bg_island/nexus_position");
        pTVar13.parent = pTVar21;
        pTVar13 = pMVar19.transform;
        VVar71 = Vector3.zero;
        pTVar13.localPosition = VVar71;
        pTVar13 = pMVar19.transform;
        VVar71 = Vector3.zero;
        value_02 = Quaternion.Euler(VVar71);
        pTVar13.localRotation = value_02;
        pTVar13 = pMVar19.transform;
        VVar71 = Vector3.one;
        pTVar13.localScale = VVar71;
        pTVar13 = this.transform;
        pTVar13 = pTVar13.Find("Panel/Btn_Background");
        pUVar29 = pTVar13.GetComponent<UIButton>();
        this.DLKMIHAPBFA = pUVar29;
        EventDelegate.Set(pUVar29.onClick, () => ClickBackground());
        pTVar13 = this.transform;
        pTVar13 = pTVar13.Find("Btn_Home");
        pUVar29 = pTVar13.GetComponent<UIButton>();
        this.IJCPEGGIHBN = pUVar29;
        pLVar57 = pUVar29.onClick;
        EventDelegate.Set(pLVar57, () => PlayCameraAnimation(ECAMERA_STATE.CONTENTS_TO_MAIN));
        pTVar13 = this.IJCPEGGIHBN.transform;
        pTVar13 = pTVar13.Find("Label");
        pUVar23 = pTVar13.GetComponent<UILabel>();
        this.ODGJHANDDDG = pUVar23;
        pTVar13 = this.transform;
        pTVar13 = pTVar13.Find("Group_Main/UI_Bottom/Btn_Menu/Background");
        pTVar21 = pTVar13.Find("hamburger");
        pTVar38 = pTVar21.GetComponent<TweenAlpha>();
        this.NHLELAAKFOD = pTVar38;
        pTVar21 = pTVar13.Find("hamburger");
        pTVar47 = pTVar21.GetComponent<TweenRotation>();
        this.GGMFMJAMDHB = pTVar47;
        pTVar21 = pTVar13.Find("hamburger");
        pTVar39 = pTVar21.GetComponent<TweenScale>();
        this.LGKNACCPMJE = pTVar39;
        pTVar21 = pTVar13.Find("X");
        pTVar38 = pTVar21.GetComponent<TweenAlpha>();
        this.NOHOOHHOBFC = pTVar38;
        pTVar21 = pTVar13.Find("X");
        pTVar47 = pTVar21.GetComponent<TweenRotation>();
        this.DMBEPADLCOC = pTVar47;
        pTVar13 = pTVar13.Find("X");
        pTVar39 = pTVar13.GetComponent<TweenScale>();
        this.CCABBIAPPNA = pTVar39;
        this.NHLELAAKFOD.PlayReverse();
        this.GGMFMJAMDHB.PlayReverse();
        this.LGKNACCPMJE.PlayReverse();
        this.NOHOOHHOBFC.PlayReverse();
        this.DMBEPADLCOC.PlayReverse();
        this.CCABBIAPPNA.PlayReverse();
        pTVar13 = this.transform;
        pTVar13 = pTVar13.Find("Group_Questbar");
        pGVar20 = pTVar13.gameObject;
        this_09 = pGVar20.AddComponent<UI_Lobby_QuestBar>();
        this.NKILEHJBEDI = this_09;
        pTVar13 = this.transform;
        this_09.Init(pTVar13);
        pUVar17 = UserInfo.Instance;
        bVar6 = pUVar17.IsDoingVisit();
        if (bVar6)
        {
            this.NKILEHJBEDI.SetState(UI_Lobby_QuestBar.eSTATE.DISABLE);
        }
        pTVar13 = this.transform;
        pTVar13 = pTVar13.Find("Group_Main/Group_Btn_Right");
        pGVar20 = pTVar13.gameObject;
        this_10 = pGVar20.AddComponent<UI_Lobby_RightButtons>();
        this.GMEIIKOGMFO = this_10;
        this_10.Init(() => ClickBackground());
        pTVar13 = this.transform;
        pTVar13 = pTVar13.Find("Group_Indicator");
        pGVar20 = pTVar13.gameObject;
        this.FEGDKBDAPII = pGVar20;
        pTVar13 = pGVar20.transform;
        pTVar13 = pTVar13.Find("To_Battle");
        pGVar20 = pTVar13.gameObject;
        this.DDHDLMNLHIJ = pGVar20;
        pTVar13 = this.FEGDKBDAPII.transform;
        pTVar13 = pTVar13.Find("To_Lobby");
        pGVar20 = pTVar13.gameObject;
        this.HGKOFICMBNI = pGVar20;
        this.FEGDKBDAPII.SetActive(false);
        pGVar20 = this.DDHDLMNLHIJ.gameObject;
        pGVar20.SetActive(false);
        pGVar20 = this.HGKOFICMBNI.gameObject;
        pMVar52 = null;
        pGVar20.SetActive(false);
        this.SetMainLabel();
        pTVar24 = TableManager.Instance;
        GVar70 = pTVar24.GetGameInfo(0xc3501, 0);
        pUVar17 = UserInfo.Instance;
        auStack_5a0_UserInfo = pUVar17.UserInfoObj;
        if ((auStack_5a0_UserInfo.mLevel) < (GVar70.mValue01))
        {
            pDVar40_GameObject = this.MNKHPMGADML[2];
            pGVar20 = pDVar40_GameObject.gameObject;
            pGVar20.SetActive(true);
        }
        pTVar13 = this.transform;
        pTVar13 = pTVar13.Find("Group_Font_Test/Label_Bold");
        if ((pTVar13) != (null))
        {
            pGVar20 = pTVar13.gameObject;
            pUVar23 = pGVar20.GetComponent<UILabel>();
            pTVar13 = this.transform;
            pTVar13 = pTVar13.Find("Group_Font_Test/Label_Medium");
            pGVar20 = pTVar13.gameObject;
            CAEALONCJBN = pGVar20.GetComponent<UILabel>();
            pUVar11 = UPResourceManager.Instance;
            pUVar11.AddRebuildFont(pUVar23);
            pUVar11 = UPResourceManager.Instance;
            pUVar11.ResetRebuildFont(pUVar23);
            pGVar43 = GameInfo.Instance;
            pSVar18 = pGVar43.CurrentLanguage;
            pSVar49 = GameDefine.ELANGUAGE_TYPE.Japanese.ToString();
            bVar6 = pSVar18 != pSVar49;
            if (bVar6)
            {
                pUVar11 = UPResourceManager.Instance;
                pUVar11.ResetRebuildFont(CAEALONCJBN);
                pUVar11 = UPResourceManager.Instance;
                pUVar11.AddRebuildFont(CAEALONCJBN);
            }
            pUVar17 = UserInfo.Instance;
            bVar6 = pUVar17.IsDoingVisit();
            if (!(bVar6))
            {
                pUVar30 = UIManager.Instance;
                this_12 = pUVar30.CreateSubUI(UIManager.eSUB_UI.UI_TopInfo) as UI_TopInfo;
                this.HEFEKHLDEBK = this_12;
                this_12.ShowLobbyType();
            }
            this.FEEMAHMHBHB = false;
            this.PEBLNNGJNIM = false;
            pTVar13 = this.transform;
            pTVar13 = pTVar13.Find("Btn_chat");
            pUVar29 = pTVar13.GetComponent<UIButton>();
            this.EELPIMNJPJB = pUVar29;
            pTVar13 = this.transform;
            pTVar13 = pTVar13.Find("Btn_chat");
            pGVar20 = pTVar13.gameObject;
            pGVar20.SetActive(false);
            pLVar57 = this.EELPIMNJPJB.onClick;
            EventDelegate.Set(pLVar57, () =>
            {
                ChatManager.Instance.OpenMainUI();
            });
            pTVar13 = this.EELPIMNJPJB.transform;
            pTVar13 = pTVar13.Find("Background/Badge");
            pGVar20 = pTVar13.gameObject;
            this.JNCMMLHICOF = pGVar20;
            UtilityClass.SetActiveSafe(pGVar20, false);
            pTVar13 = this.transform;
            pTVar13 = pTVar13.Find("Btn_Chat_Goodwill");
            pUVar29 = pTVar13.GetComponent<UIButton>();
            this.ANMOAOKEKKJ = pUVar29;
            pLVar57 = pUVar29.onClick;
            EventDelegate.Set(pLVar57, () =>
            {
                ChatManager.Instance.OpenMainUI();
            });
            pUVar17 = UserInfo.Instance;
            bVar6 = pUVar17.IsDoingVisit();
            if (bVar6)
            {
                pGVar20 = this.EELPIMNJPJB.gameObject;
                pGVar20.SetActive(false);
                pTVar13 = this.ANMOAOKEKKJ.transform;
                this_02.Init_1(pTVar13, UI_ChatBar.eCHAT_TYPE.TYPE_A);
                pTVar13 = this.ANMOAOKEKKJ.transform;
                pTVar13 = pTVar13.Find("Badge");
                pGVar20 = pTVar13.gameObject;
                this.NELPNOHAGDB = pGVar20;
                UtilityClass.SetActiveSafe(pGVar20, false);
            }
            else
            {
                pGVar20 = this.ANMOAOKEKKJ.gameObject;
                pGVar20.SetActive(false);
            }
            pTVar13 = this.transform;
            pTVar13 = pTVar13.Find("Group_Contents/Scroll_Contents/Grid/Group_Page0/Btn_Guild/Locked");
            pGVar20 = pTVar13.gameObject;
            this.IKPJPBIMPLO = pGVar20;
            pTVar13 = this.transform;
            pTVar13 = pTVar13.Find("Group_Main/UI_Banner");
            pLVar62 = this.JBADLGFEKCK;
            if ((pTVar13) != (null))
            {
                pTVar21 = pTVar13.Find("Group_EventBanner");
                pUVar28_TweenAlpha = pTVar21.GetComponent<TweenAlpha>();
                pLVar62.Add(pUVar28_TweenAlpha);
                pGVar20 = pTVar13.gameObject;
                pGVar20.SetActive(false);
                pTVar24 = TableManager.Instance;
                bVar6 = pTVar24.IsBlockedFunctionControl("LobbyEventBanner");
                if (bVar6)
                {
                    pGVar43 = GameInfo.Instance;
                    bVar6 = pGVar43.IsClearedStage(0x70, true);
                    if (bVar6)
                    {
                        this.StartCoroutine("GroupBtnGoodsPosition");
                        pTVar21 = pTVar13.Find("Group_EventBanner");
                        pGVar20 = pTVar21.gameObject;
                        pGVar20.AddComponent<UI_Lobby_Event_Banner>();
                        pTVar13.gameObject.SetActive(true);
                    }
                }
                pMVar52 = this.RefreshNexus(pMVar19);
                this.StartCoroutine(pMVar52);
                this.RefreshPawns();
                pMVar52 = this.PlayCharacterAnimation_1();
                this.StartCoroutine(pMVar52);
                this.UpdateLocalUIBadges();
                this_13 = this.OKCIHCHMAPN;
                pPVar51 = UserInfo.Instance;
                this_13[UI_Lobby.MENU_TYPE.EXPEDITION] = (0) < (pPVar51.mExpeditionRewardCount);
                pDVar40_GameObject = this.HNIJCMLNLMD[0xe];
                bVar6 = this.OKCIHCHMAPN[UI_Lobby.MENU_TYPE.EXPEDITION];
                UtilityClass.SetActiveSafe(pDVar40_GameObject, bVar6);
                pTVar13 = this.transform;
                pTVar13 = pTVar13.Find("Group_Contents/Scroll_Contents/Grid/Group_Page0/Btn_Equipment/Btn_Help");
                UIUtilityClass.SetHelpButton(pTVar13, 0x290a4);
                pTVar13 = this.transform;
                pTVar13 = pTVar13.Find("Group_Contents/Scroll_Contents/Grid/Group_Page0/Btn_Evolution/Btn_Help");
                UIUtilityClass.SetHelpButton(pTVar13, 0x29108);
                pTVar13 = this.transform;
                pTVar13 = pTVar13.Find("Group_Contents/Scroll_Contents/Grid/Group_Page0/Btn_Cronous/Btn_Help");
                UIUtilityClass.SetHelpButton(pTVar13, 0x291d0);
                pTVar13 = this.transform;
                if ((pTVar13) != (null))
                {
                    pTVar13 = pTVar13.Find("Group_Contents/Scroll_Contents/Grid/Group_Page0/Btn_Awaken/Btn_Help");
                    UIUtilityClass.SetHelpButton(pTVar13, 0x2916c);
                    pTVar13 = this.transform;
                    pTVar13 = pTVar13.Find("Group_Contents/Scroll_Contents/Grid/Group_Page0/Btn_Weekly/Btn_Help");
                    UIUtilityClass.SetHelpButton(pTVar13, 0x29234);
                    pTVar13 = this.transform;
                    if ((pTVar13) != (null))
                    {
                        pTVar13 = pTVar13.Find("Group_Contents/Scroll_Contents/Grid/Group_Page0/Btn_Arena/Btn_Help");
                        UIUtilityClass.SetHelpButton(pTVar13, 0x29874);
                        pLVar10 = LoadingTimeProfiler.Instance;
                        if ((pLVar10) != (null))
                        {
#if CSDP_LUCK_SYSTEM
                            this.ConfigureLuckButton();
#endif
                            pLVar10.ProfilingLoad("UI_Lobby Awake");
                            return;
                        }
                    }
                }
            }
        }
    }

    private void ConfigureLuckButton()
    {
        var button = this.transform.Find("Group_Main/UI_Top/CheckLuck/Btn_CheckLuck").GetComponent<UIButton>();
        UtilityClass.SetActiveSafe(button.transform.parent.gameObject, true);
        EventDelegate.Set(button.onClick, () =>
        {
            UIManager.Instance.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Luck);
        });
    }

    public void SelectSeason()
    {
        CommonMessageBox this_00;
        string AACDGMKJPIM;

        this_00 = CommonMessageBox.Instance;
        AACDGMKJPIM = String.Empty;
        this_00.TempShowYesNo("ëª¨í?? ì??ì¦?ì?? ì? í??í?´ ì£¼ì?¸ì??.", AACDGMKJPIM, "ëª¨í?? ì??ì¦? ì? í??", "ì??ì¦? 2", "ì??ì¦? 1", (HAIGDEJKPGC) =>
        {
            GameInfo this_00;
            GameDefine.ChapterGroup LNENGBAHBKI;

            if ((HAIGDEJKPGC) == (UI_MessageBox.Action.Yes))
            {
                this_00 = GameInfo.Instance;
                LNENGBAHBKI = GameDefine.ChapterGroup.ChapterGroup2;
            }
            else
            {
                this_00 = GameInfo.Instance;
                LNENGBAHBKI = GameDefine.ChapterGroup.ChapterGroup1;
            }
            this_00.CurrentChapterGroup = LNENGBAHBKI;
            this.ClickChapter(GameDefine.ChapterType.NormalBattle, false, true);
            return;
        });
        return;
    }

    public void PlayCharacterAnimation(int FGNBLEPEEJI)
    {
        bool bVar1;
        int iVar2;
        ViewPawn pVVar3;
        ViewPawn this_00;
        IEnumerator routine;

        iVar2 = this.GIGPELOBEEF.Count;
        if ((FGNBLEPEEJI) < (iVar2))
        {
            pVVar3 = this.GIGPELOBEEF[FGNBLEPEEJI];
            bVar1 = pVVar3.IsAnimationTransition();
            if (!(bVar1))
            {
                pVVar3 = this.GIGPELOBEEF[FGNBLEPEEJI];
                pVVar3.StartAnimation_Idle();
                this_00 = this.GIGPELOBEEF[FGNBLEPEEJI];
                routine = this.EndCharacterAnimation(this_00);
                this.StartCoroutine(routine);
                return;
            }
        }
        return;
    }

    public void SetMainLabel()
    {
        int iVar1;
        bool bVar2;
        TableManager pTVar4;
        string pSVar5;
        GameInfo this_00;
        object pOVar6;
        GameDefine.ELANGUAGE_TYPE piVar7;
        string ppSVar8 = string.Empty;
        UILabel pUVar9;

        pUVar9 = this.KHHIHBKEFNE;
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("lobby_0009");
        pUVar9.text = pSVar5;
        pUVar9 = this.IHDBONANKKN[0];
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("lobby_0009");
        pUVar9.text = pSVar5;
        bVar2 = this.NGFBMKINGCE;
        pUVar9 = this.IHDBONANKKN[1];
        if ((bVar2) == (false))
        {
            pTVar4 = TableManager.Instance;
            pSVar5 = pTVar4.GetDescription("lobby_0010");
            pUVar9.text = pSVar5;
            this_00 = GameInfo.Instance;
            pSVar5 = this_00.CurrentLanguage;
            pOVar6 = System.Enum.Parse(typeof(GameDefine.ELANGUAGE_TYPE), pSVar5);
            piVar7 = (GameDefine.ELANGUAGE_TYPE)pOVar6;
            if ((piVar7) != ELANGUAGE_TYPE.Russian)
            {
                if ((piVar7) == ELANGUAGE_TYPE.Japanese)
                {
                    pUVar9 = this.IHDBONANKKN[2];
                    pTVar4 = TableManager.Instance;
                    ppSVar8 = "lobby_0029";
                }
                else
                {
                    if ((piVar7) != ELANGUAGE_TYPE.Korean)
                    {
                        pUVar9 = this.IHDBONANKKN[2];
                        pTVar4 = TableManager.Instance;
                        ppSVar8 = "title0009";
                    }
                }
            } 
            else
            {
                pUVar9 = this.IHDBONANKKN[2];
                pTVar4 = TableManager.Instance;
                ppSVar8 = "lobby_0023";
            }
        }
        else
        {
            pTVar4 = TableManager.Instance;
            pSVar5 = pTVar4.GetDescription("lobby_0028");
            pUVar9.text = pSVar5;
            pUVar9 = this.IHDBONANKKN[2];
            pTVar4 = TableManager.Instance;
            ppSVar8 = "lobby_0029";
        }
        pSVar5 = pTVar4.GetDescription(ppSVar8);
        pUVar9.text = pSVar5;
        pUVar9 = this.EGGJLJCHEFA;
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("lobby_0024");
        pUVar9.text = pSVar5;
        pUVar9 = this.AENODMPMPAD;
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("lobby_0011");
        pUVar9.text = pSVar5;
        pUVar9 = this.KJGGKGDFGDE[0];
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("lobby_0012");
        pUVar9.text = pSVar5;
        pUVar9 = this.KJGGKGDFGDE[1];
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("lobby_0013");
        pUVar9.text = pSVar5;
        pUVar9 = this.KJGGKGDFGDE[2];
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("combination_002");
        pUVar9.text = pSVar5;
        pUVar9 = this.KJGGKGDFGDE[3];
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("special_mission_001");
        pUVar9.text = pSVar5;
        pUVar9 = this.KJGGKGDFGDE[4];
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("lobby_0007");
        pUVar9.text = pSVar5;
        pUVar9 = this.KJGGKGDFGDE[5];
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("lobby_0008");
        pUVar9.text = pSVar5;
        pUVar9 = this.KJGGKGDFGDE[6];
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("equipment00");
        pUVar9.text = pSVar5;
        pUVar9 = this.KJGGKGDFGDE[7];
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("lobby_0014");
        pUVar9.text = pSVar5;
        pUVar9 = this.KJGGKGDFGDE[8];
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("quest_txt_0001");
        if ((pUVar9) != (null))
        {
            pUVar9.text = pSVar5;
            pUVar9 = this.KJGGKGDFGDE[9];
            pTVar4 = TableManager.Instance;
            pSVar5 = pTVar4.GetDescription("battle0028");
            pUVar9.text = pSVar5;
            pUVar9 = this.KJGGKGDFGDE[10];
            pTVar4 = TableManager.Instance;
            pSVar5 = pTVar4.GetDescription("guild_main_01");
            pUVar9.text = pSVar5;
            pUVar9 = this.KJGGKGDFGDE[0xb];
            pTVar4 = TableManager.Instance;
            pSVar5 = pTVar4.GetDescription("dimensionshift_0001");
            pUVar9.text = pSVar5;
            pUVar9 = this.KJGGKGDFGDE[0xc];
            pTVar4 = TableManager.Instance;
            pSVar5 = pTVar4.GetDescription("shop0075");
            pUVar9.text = pSVar5;
            pUVar9 = this.KJGGKGDFGDE[0xd];
            pTVar4 = TableManager.Instance;
            pSVar5 = pTVar4.GetDescription("shop0067");
            pUVar9.text = pSVar5;
            if ((this.KJGGKGDFGDE) != (null))
            {
                pUVar9 = this.KJGGKGDFGDE[0xe];
                pTVar4 = TableManager.Instance;
                pSVar5 = pTVar4.GetDescription("lobby_0035");
                pUVar9.text = pSVar5;
                pUVar9 = this.CPAAIEJBGDK;
                pTVar4 = TableManager.Instance;
                pSVar5 = pTVar4.GetDescription("lobby_0025");
                pUVar9.text = pSVar5;
                pUVar9 = this.HMMFDCHJLIL;
                pTVar4 = TableManager.Instance;
                pSVar5 = pTVar4.GetDescription("lobby_0001");
                pUVar9.text = pSVar5;
                pUVar9 = this.FJGNJODCDNL;
                pTVar4 = TableManager.Instance;
                pSVar5 = pTVar4.GetDescription("lobby_0002");
                if ((pUVar9) != (null))
                {
                    pUVar9.text = pSVar5;
                    pUVar9 = this.HEGEJIOPIMN;
                    pTVar4 = TableManager.Instance;
                    pSVar5 = pTVar4.GetDescription("lobby_0004");
                    pUVar9.text = pSVar5;
                    pUVar9 = this.IPJLNCMHJJN;
                    pTVar4 = TableManager.Instance;
                    pSVar5 = pTVar4.GetDescription("rankgame_battle");
                    if ((pUVar9) != (null))
                    {
                        pUVar9.text = pSVar5;
                        pUVar9 = this.ODGJHANDDDG;
                        pTVar4 = TableManager.Instance;
                        pSVar5 = pTVar4.GetDescription("lobby_0027");
                        if ((pUVar9) != (null))
                        {
                            pUVar9.text = pSVar5;
                            return;
                        }
                    }
                }
            }
        }
    }

    public void UpdateLocalUIBadges()
    {
        bool bVar1;
        GameObject BGPFPBHEKJL;
        Dictionary<MENU_TYPE, bool> this_00;

        this_00 = this.OKCIHCHMAPN;
        bVar1 = this.GetNewBadgeDimensionShiftDataSettingAndNewFlag();
        this_00.Add(MENU_TYPE.DIMENSION_SHIFT, bVar1);
        BGPFPBHEKJL = this.HNIJCMLNLMD[0xb];
        bVar1 = this.OKCIHCHMAPN[MENU_TYPE.DIMENSION_SHIFT];
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, bVar1);
        return;
    }


    public void RefreshPawns()
    {
        string HCHAAJELBLG;
        int BPFMJAGIOGM;
        bool bVar1;
        int iVar2;
        UnityEngine.Object obj;
        UserInfo pUVar3;
        UPResourceManager this_00;
        GameObject this_01;
        ViewPawn this_02;
        GameObject pGVar5;
        ViewPawn pDVar6;
        Transform pTVar7;
        int iVar8;
        UIButton[] pUVar9;
        Transform[] pTVar10;
        Transform pTVar11;
        List<ViewPawn> this_03;
        int uVar12;
        long lVar13;
        Vector3 VVar14;
        Quaternion QVar15;

        iVar8 = 0;
        while (true)
        {
            iVar2 = this.GIGPELOBEEF.Count;
            this_03 = this.GIGPELOBEEF;
            if ((iVar2) <= (iVar8))
            {
                break;
            }
            pDVar6 = this_03[iVar8];
            bVar1 = pDVar6 != null;
            if (bVar1)
            {
                pDVar6 = this.GIGPELOBEEF[iVar8];
                obj = pDVar6.gameObject;
                DestroyImmediate(obj);
            }
            iVar8 = (iVar8) + (1);
        }
        this_03.Clear();
        iVar8 = 1;
        do
        {
            pUVar3 = UserInfo.Instance;
            iVar2 = pUVar3.GetLobbyCharNumGID(iVar8);
            if ((iVar2) != (0))
            {
                pUVar3 = UserInfo.Instance;
                bVar1 = pUVar3.HasChar(iVar2);
                if (bVar1)
                {
                    pUVar3 = UserInfo.Instance;
                    var GStack_230 = pUVar3.GetCharObj(iVar2);
                    var GStack_140 = GStack_230;
                    var local_258 = Inlined.FUN_01a25344(GStack_140);
                    BPFMJAGIOGM = GStack_140.mID;
                    var local_170 = local_258;
                    var local_310 = local_258;
                    var GStack_2e0 = Helper.GetCharRscTable(GStack_140.mID, local_310);
                    HCHAAJELBLG = GStack_2e0.mPrefabNameStr;
                    this_00 = UPResourceManager.Instance;
                    this_01 = this_00.LoadResource<GameObject>(HCHAAJELBLG, null, -(1), null, UPSoundManager.Type.None);
                    this_02 = this_01.AddComponent<ViewPawn>();
                    this_02.DisableCanUseCloth();
                    this_02.SetUID(iVar2);
                    var local_370 = local_170;
                    this_02.SetCostume(local_370);
                    this_02.SetCharacterTable(BPFMJAGIOGM, false);
                    this_02.StartAnimation_Stand();
                    this.GIGPELOBEEF.Add(this_02);
                }
            }
            iVar8 = (iVar8) + (1);
        } while ((iVar8) != (4));
        iVar2 = this.GIGPELOBEEF.Count;
        if ((iVar2) == (1))
        {
            uVar12 = 0;
            while (true)
            {
                pUVar9 = this.KNFNMJPEEAH;
                if ((4) < (uVar12))
                {
                    break;
                }
                pGVar5 = pUVar9[uVar12].gameObject;
                UtilityClass.SetActiveSafe(pGVar5, false);
                pTVar10 = this.AJFKKECBIFJ;
                pGVar5 = pTVar10[uVar12].gameObject;
                UtilityClass.SetActiveSafe(pGVar5, false);
                uVar12 = (uVar12) + (1);
            }
            pGVar5 = pUVar9[1].gameObject;
            UtilityClass.SetActiveSafe(pGVar5, true);
            pTVar10 = this.AJFKKECBIFJ;
            pGVar5 = pTVar10[1].gameObject;
            UtilityClass.SetActiveSafe(pGVar5, true);
            pTVar10 = this.AJFKKECBIFJ;
            pTVar11 = pTVar10[1];
            pDVar6 = this.GIGPELOBEEF[0];
            pTVar7 = pDVar6.transform;
            pTVar7.parent = pTVar11;
            pDVar6 = this.GIGPELOBEEF[0];
            pTVar11 = pDVar6.transform;
            VVar14 = Vector3.zero;
            pTVar11.localPosition = VVar14;
            pDVar6 = this.GIGPELOBEEF[0];
            pTVar11 = pDVar6.transform;
            VVar14 = Vector3.zero;
            QVar15 = Quaternion.Euler(VVar14);
            pTVar11.localRotation = QVar15;
        }
        else
        {
            iVar2 = this.GIGPELOBEEF.Count;
            if ((iVar2) == (2))
            {
                lVar13 = 4;
                do
                {
                    pUVar9 = this.KNFNMJPEEAH;
                    pGVar5 = pUVar9[(lVar13) + (-(4))].gameObject;
                    UtilityClass.SetActiveSafe(pGVar5, false);
                    pTVar10 = this.AJFKKECBIFJ;
                    pGVar5 = pTVar10[(lVar13) + (-(4))].gameObject;
                    UtilityClass.SetActiveSafe(pGVar5, false);
                    lVar13 = (lVar13) + (1);
                } while ((lVar13) != (7));
                do
                {
                    pUVar9 = this.KNFNMJPEEAH;
                    pGVar5 = pUVar9[(lVar13) + (-(4))].gameObject;
                    UtilityClass.SetActiveSafe(pGVar5, true);
                    pTVar10 = this.AJFKKECBIFJ;
                    pGVar5 = pTVar10[(lVar13) + (-(4))].gameObject;
                    UtilityClass.SetActiveSafe(pGVar5, true);
                    lVar13 = (lVar13) + (1);
                } while ((lVar13) != (9));
                uVar12 = 3;
                while (true)
                {
                    iVar2 = this.GIGPELOBEEF.Count;
                    if ((iVar2) <= ((uVar12) - (3)))
                    {
                        break;
                    }
                    pTVar10 = this.AJFKKECBIFJ;
                    pTVar11 = pTVar10[uVar12];
                    iVar8 = (uVar12) - (3);
                    pDVar6 = this.GIGPELOBEEF[iVar8];
                    pTVar7 = pDVar6.transform;
                    pTVar7.parent = pTVar11;
                    pDVar6 = this.GIGPELOBEEF[iVar8];
                    pTVar11 = pDVar6.transform;
                    VVar14 = Vector3.zero;
                    pTVar11.localPosition = VVar14;
                    pDVar6 = this.GIGPELOBEEF[iVar8];
                    pTVar11 = pDVar6.transform;
                    VVar14 = Vector3.zero;
                    QVar15 = Quaternion.Euler(VVar14);
                    pTVar11.localRotation = QVar15;
                    uVar12 = (uVar12) + (1);
                }
            }
            else
            {
                iVar2 = this.GIGPELOBEEF.Count;
                if ((iVar2) == (3))
                {
                    lVar13 = 4;
                    do
                    {
                        pUVar9 = this.KNFNMJPEEAH;
                        pGVar5 = pUVar9[(lVar13) + (-(4))].gameObject;
                        UtilityClass.SetActiveSafe(pGVar5, true);
                        pTVar10 = this.AJFKKECBIFJ;
                        pGVar5 = pTVar10[(lVar13) + (-(4))].gameObject;
                        UtilityClass.SetActiveSafe(pGVar5, true);
                        lVar13 = (lVar13) + (1);
                    } while ((lVar13) != (7));
                    do
                    {
                        pUVar9 = this.KNFNMJPEEAH;
                        pGVar5 = pUVar9[(lVar13) + (-(4))].gameObject;
                        UtilityClass.SetActiveSafe(pGVar5, false);
                        pTVar10 = this.AJFKKECBIFJ;
                        pGVar5 = pTVar10[(lVar13) + (-(4))].gameObject;
                        UtilityClass.SetActiveSafe(pGVar5, false);
                        lVar13 = (lVar13) + (1);
                    } while ((lVar13) != (9));
                    uVar12 = 0;
                    while (true)
                    {
                        iVar2 = this.GIGPELOBEEF.Count;
                        if ((iVar2) <= (uVar12))
                        {
                            break;
                        }
                        pTVar10 = this.AJFKKECBIFJ;
                        pTVar11 = pTVar10[uVar12];
                        pDVar6 = this.GIGPELOBEEF[uVar12];
                        pTVar7 = pDVar6.transform;
                        pTVar7.parent = pTVar11;
                        pDVar6 = this.GIGPELOBEEF[uVar12];
                        pTVar11 = pDVar6.transform;
                        VVar14 = Vector3.zero;
                        pTVar11.localPosition = VVar14;
                        pDVar6 = this.GIGPELOBEEF[uVar12];
                        pTVar11 = pDVar6.transform;
                        VVar14 = Vector3.zero;
                        QVar15 = Quaternion.Euler(VVar14);
                        pTVar11.localRotation = QVar15;
                        uVar12 = (uVar12) + (1);
                    }
                }
                else
                {
                    lVar13 = 4;
                    do
                    {
                        pUVar9 = this.KNFNMJPEEAH;
                        pGVar5 = pUVar9[(lVar13) + (-(4))].gameObject;
                        UtilityClass.SetActiveSafe(pGVar5, false);
                        pTVar10 = this.AJFKKECBIFJ;
                        pGVar5 = pTVar10[(lVar13) + (-(4))].gameObject;
                        UtilityClass.SetActiveSafe(pGVar5, false);
                        lVar13 = (lVar13) + (1);
                    } while ((lVar13) != (9));
                }
            }
        }
        return;
    }

    public IEnumerator RefreshNexus(GameObject goNexus)
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        Transform pTVar1;
        GameObject pGVar2;

        while (true)
        {
            if ((DKPPOLODFOJ) == (1))
            {
                DKPPOLODFOJ = -(1);
                pTVar1 = goNexus.transform;
                pTVar1 = pTVar1.Find("deco");
                pGVar2 = pTVar1.gameObject;
                pGVar2.SetActive(true);
            }
            else if (DKPPOLODFOJ == 0)
            {
                DKPPOLODFOJ = -(1);
                pTVar1 = goNexus.transform;
                pTVar1 = pTVar1.Find("deco");
                pGVar2 = pTVar1.gameObject;
                if ((pGVar2) != (null))
                {
                    pGVar2.SetActive(false);
                    HNDLHAEMIJF = null;
                    DKPPOLODFOJ = 1;
                    yield return HNDLHAEMIJF; continue;
                }
            }
            yield break;
        }

    }

    public IEnumerator PlayCharacterAnimation_1()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        int iVar1;
        int iVar2;
        EPAWN_ANIMATION_TYPE GVar3;
        RandomClass this_00;
        Pawn pPVar4;
        WaitForSeconds pWVar5;
        UI_Lobby this_01;
        float fVar6;

        int BPDMCCFGNLM = 0;

        while (true)
        {
            iVar1 = DKPPOLODFOJ;
            this_01 = this;
            if ((iVar1) == (2))
            {
                DKPPOLODFOJ = -(1);
                pPVar4 = this_01.GIGPELOBEEF[BPDMCCFGNLM];
                GVar3 = pPVar4.GetCurrentPlayAnimationTypeEnum();
                if (GVar3 == EPAWN_ANIMATION_TYPE.STAND)
                {
                    pPVar4 = this_01.GIGPELOBEEF[BPDMCCFGNLM];
                    fVar6 = pPVar4.GetCurrentPlayAnimationNormalizedTime(GameDefine.EPAWN_ANIMATION_TYPE.STAND);
                    if ((fVar6) <= (0.99f))
                    {
                        pWVar5 = null;
                        iVar2 = 2;
                        HNDLHAEMIJF = pWVar5;
                        DKPPOLODFOJ = iVar2;
                        yield return HNDLHAEMIJF; continue;
                    }
                }
                pPVar4 = this_01.GIGPELOBEEF[BPDMCCFGNLM];
                GVar3 = pPVar4.GetCurrentPlayAnimationTypeEnum();
                if (GVar3 == EPAWN_ANIMATION_TYPE.STAND)
                {
                    this_01.PlayCharacterAnimation(BPDMCCFGNLM);
                }
            }
            else if (iVar1 == 1)
            {
                DKPPOLODFOJ = -(1);
                iVar2 = this_01.GIGPELOBEEF.Count;
                if ((0) < (iVar2))
                {
                    this_00 = RandomClass.Instance;
                    iVar2 = this_01.GIGPELOBEEF.Count;
                    iVar2 = this_00.Random_BaseInt(0, iVar2, false);
                    BPDMCCFGNLM = iVar2;
                    pPVar4 = this_01.GIGPELOBEEF[BPDMCCFGNLM];
                    GVar3 = pPVar4.GetCurrentPlayAnimationTypeEnum();
                    if (GVar3 == EPAWN_ANIMATION_TYPE.STAND)
                    {
                        pPVar4 = this_01.GIGPELOBEEF[BPDMCCFGNLM];
                        fVar6 = pPVar4.GetCurrentPlayAnimationNormalizedTime(GameDefine.EPAWN_ANIMATION_TYPE.STAND);
                        if ((fVar6) <= (0.99f))
                        {
                            pWVar5 = null;
                            iVar2 = 2;
                            HNDLHAEMIJF = pWVar5;
                            DKPPOLODFOJ = iVar2;
                            yield return HNDLHAEMIJF; continue;
                        }
                    }
                    pPVar4 = this_01.GIGPELOBEEF[BPDMCCFGNLM];
                    GVar3 = pPVar4.GetCurrentPlayAnimationTypeEnum();
                    if (GVar3 == EPAWN_ANIMATION_TYPE.STAND)
                    {
                        this_01.PlayCharacterAnimation(BPDMCCFGNLM);
                    }
                }
            }
            else
            {
                if ((iVar1) != (0))
                {
                    yield break;
                }
                DKPPOLODFOJ = -(1);
            }
            pWVar5 = this_01.FGNOIKNKPHH;
            iVar2 = 1;
            HNDLHAEMIJF = pWVar5;
            DKPPOLODFOJ = iVar2;
            yield return HNDLHAEMIJF; continue;
        }

    }

    public void InitLeftButton()
    {
        Transform pTVar1;
        GameObject pGVar2;
        UIButton pUVar5;
        UILabel pUVar6;
        TableManager pTVar7;
        string pSVar8;
        UIGrid pUVar10;
        List<EventDelegate> pLVar11;
        int uVar12;
        UIButton[] pUVar13;
        int local_64;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Main/Group_Btn_Goods");
        pGVar2 = pTVar1.gameObject;
        UtilityClass.SetActiveSafe(pGVar2, true);
        uVar12 = 0;
        do
        {
            if ((this.GMFAJJAPHBJ.Length) <= (uVar12))
            {
                pTVar1 = this.transform;
                pTVar1 = pTVar1.Find("Group_Main/Group_Btn_Goods/Btn_Eventshop");
                pUVar5 = pTVar1.GetComponent<UIButton>();
                this.JJDIPEAOGPL = pUVar5;
                pTVar1 = pUVar5.transform;
                pTVar1 = pTVar1.Find("Label");
                pUVar6 = pTVar1.GetComponent<UILabel>();
                pTVar7 = TableManager.Instance;
                pSVar8 = pTVar7.GetDescription("shop0120");
                pUVar6.text = pSVar8;
                pTVar1 = this.JJDIPEAOGPL.transform;
                pTVar1 = pTVar1.Find("Label_Time");
                pUVar6 = pTVar1.GetComponent<UILabel>();
                this.BDHOJFNGJJA = pUVar6;
                pTVar1 = this.JJDIPEAOGPL.transform;
                pTVar1 = pTVar1.Find("Badge");
                pGVar2 = pTVar1.gameObject;
                this.PLCFNBKIIJN = pGVar2;
                UtilityClass.SetActiveSafe(pGVar2, false);
                pGVar2 = this.JJDIPEAOGPL.gameObject;
                UtilityClass.SetActiveSafe(pGVar2, true);
                pGVar2 = this.BDHOJFNGJJA.gameObject;
                UtilityClass.SetActiveSafe(pGVar2, false);
                pLVar11 = this.JJDIPEAOGPL.onClick;
                EventDelegate.Set(pLVar11, this.ClickEventShop);
                pTVar1 = this.transform;
                pTVar1 = pTVar1.Find("Group_Main/Group_Btn_Goods");
                pUVar10 = pTVar1.GetComponent<UIGrid>();
                this.GDMNEIDDGOF = pUVar10;
                return;
            }
            var selectedIndex = uVar12;
            pUVar13 = this.GMFAJJAPHBJ;
            pTVar1 = this.transform;
            local_64 = uVar12;
            pSVar8 = UtilityClass.StrFormat("Group_Main/Group_Btn_Goods/Btn_Goods{0}", local_64);
            pTVar1 = pTVar1.Find(pSVar8);
            pUVar5 = pTVar1.GetComponent<UIButton>();
            pUVar13[uVar12] = pUVar5;
            pUVar13 = this.GMFAJJAPHBJ;
            pGVar2 = pUVar13[uVar12].gameObject;
            UtilityClass.SetActiveSafe(pGVar2, false);
            pUVar13 = this.GMFAJJAPHBJ;
            pLVar11 = pUVar13[uVar12].onClick;
            EventDelegate.Set(pLVar11, () => this.ClickGoods(selectedIndex));
            switch (uVar12)
            {
                case 0:
                    pUVar13 = this.GMFAJJAPHBJ;
                    pTVar1 = pUVar13[uVar12].transform;
                    pTVar1 = pTVar1.Find("Label");
                    pUVar6 = pTVar1.GetComponent<UILabel>();
                    pTVar7 = TableManager.Instance;
                    pSVar8 = pTVar7.GetDescription("shop0050");
                    pUVar6.text = pSVar8;
                    pUVar13 = this.GMFAJJAPHBJ;
                    break;
                case 1:
                    pUVar13 = this.GMFAJJAPHBJ;
                    pTVar1 = pUVar13[uVar12].transform;
                    pTVar1 = pTVar1.Find("Label");
                    pUVar6 = pTVar1.GetComponent<UILabel>();
                    pTVar7 = TableManager.Instance;
                    pSVar8 = pTVar7.GetDescription("shop0040");
                    pUVar6.text = pSVar8;
                    pUVar13 = this.GMFAJJAPHBJ;
                    break;
                case 2:
                    pUVar13 = this.GMFAJJAPHBJ;
                    pTVar1 = pUVar13[uVar12].transform;
                    pTVar1 = pTVar1.Find("Label");
                    pUVar6 = pTVar1.GetComponent<UILabel>();
                    pTVar7 = TableManager.Instance;
                    pSVar8 = pTVar7.GetDescription("shop0062");
                    pUVar6.text = pSVar8;
                    pUVar13 = this.GMFAJJAPHBJ;
                    break;
                case 3:
                    pUVar13 = this.GMFAJJAPHBJ;
                    pTVar1 = pUVar13[uVar12].transform;
                    pTVar1 = pTVar1.Find("Label");
                    pUVar6 = pTVar1.GetComponent<UILabel>();
                    pTVar7 = TableManager.Instance;
                    pSVar8 = pTVar7.GetDescription("shop0063");
                    pUVar6.text = pSVar8;
                    pUVar13 = this.GMFAJJAPHBJ;
                    break;
                case 4:
                    pUVar13 = this.GMFAJJAPHBJ;
                    pTVar1 = pUVar13[uVar12].transform;
                    pTVar1 = pTVar1.Find("Label");
                    pUVar6 = pTVar1.GetComponent<UILabel>();
                    pTVar7 = TableManager.Instance;
                    pSVar8 = pTVar7.GetDescription("lobby_0031");
                    pUVar6.text = pSVar8;
                    uVar12 = (uVar12) + (1);
                    continue;
                default:
                    uVar12 = (uVar12) + (1);
                    continue;
            }
            pTVar1 = pUVar13[uVar12].transform;
            pTVar1 = pTVar1.Find("Group_New/Icon");
            UIUtilityClass.SetTextImageSprite_1(pTVar1);
            uVar12 = (uVar12) + (1);
        } while (true);
    }

    public bool GetDimensionShiftLock(bool HDGGKDFNOHH)
    {
        bool uVar1;
        CommonMessageBox this_00;
        TableManager this_01;
        string NIALLLEJJJA;
        int DACPJPKFMAG;
        int iVar2;

        iVar2 = -(1);
        DACPJPKFMAG = 0x93030;
        while (true)
        {
            var local_88 = Quest.Manager.Get(DACPJPKFMAG);
            var local_60 = local_88;
            uVar1 = Inlined.FUN_01b27ae4(local_60);
            if (uVar1 || Inlined.FUN_01b27b14(local_60))
            {
                break;
            }
            iVar2 = (iVar2) + (1);
            DACPJPKFMAG = (DACPJPKFMAG) + (10);
            if ((3) < (iVar2))
            {
                if (HDGGKDFNOHH)
                {
                    this_00 = CommonMessageBox.Instance;
                    this_01 = TableManager.Instance;
                    NIALLLEJJJA = this_01.GetDescription("dimensionshift_0002");
                    this_00.ShowOk(NIALLLEJJJA, string.Empty, string.Empty, null);
                }
                return true;
            }
        }
        return false;
    }

    public void RefreshPawnBottomShadow()
    {
        int iVar1;
        Pawn this_00;
        int index;

        index = 0;
        while (true)
        {
            iVar1 = this.GIGPELOBEEF.Count;
            if ((iVar1) <= (index))
            {
                return;
            }
            this_00 = this.GIGPELOBEEF[index];
            if ((this_00) == (null))
            {
                break;
            }
            this_00.ResetBottomShadow();
            index = (index) + (1);
        }
    }


    public void ClickGotoCharacter()
    {
        this.GotoCharacter(0, 0);
        return;
    }

    public void ClickMenu()
    {
        this.ClickBackground();
        if ((this.ADIINOANBGL) == (false))
        {
            this.MGDNOMHOLCH.SetActive(true);
            this.ODHBHHFPJMN.PlayForward();
            this.PNMBMFKJLHJ.PlayForward();
            this.NHLELAAKFOD.PlayForward();
            this.GGMFMJAMDHB.PlayForward();
            this.LGKNACCPMJE.PlayForward();
            this.NOHOOHHOBFC.PlayForward();
            this.DMBEPADLCOC.PlayForward();
            this.CCABBIAPPNA.PlayForward();
            this.NKILEHJBEDI.SetAlpha(true);
            return;
        }
        this.ODHBHHFPJMN.PlayReverse();
        this.PNMBMFKJLHJ.PlayReverse();
        this.NHLELAAKFOD.PlayReverse();
        this.GGMFMJAMDHB.PlayReverse();
        this.LGKNACCPMJE.PlayReverse();
        this.NOHOOHHOBFC.PlayReverse();
        this.DMBEPADLCOC.PlayReverse();
        this.CCABBIAPPNA.PlayReverse();
        return;
    }

    public void ClickNotice()
    {
        bool bVar1;
        TableManager pTVar2;
        CommonMessageBox this_00;
        string NIALLLEJJJA;

        pTVar2 = TableManager.Instance;
        bVar1 = pTVar2.IsBlockedFunctionControl("lobby_notice");
        if (bVar1)
        {
            this_00 = CommonMessageBox.Instance;
            pTVar2 = TableManager.Instance;
            NIALLLEJJJA = pTVar2.GetDescription("common_msg0052");
            this_00.ShowOk(NIALLLEJJJA, string.Empty, string.Empty, null);
            return;
        }
        this.ClickBackground();
        if ((this.ODHILFPAKHP) != (false))
        {
            this.ELHKDNDFILL.PlayReverse();
            return;
        }
        this.DNHPACCCNNI.SetActive(true);
        this.ELHKDNDFILL.PlayForward();
        return;
    }

    public void ClickPost()
    {
        bool bVar1;
        TableManager pTVar2;
        CommonMessageBox this_00;
        string NIALLLEJJJA;
        UIManager pUVar3;
        UPSceneManager this_01;

        pTVar2 = TableManager.Instance;
        bVar1 = pTVar2.IsBlockedFunctionControl("lobby_post");
        if (bVar1)
        {
            this_00 = CommonMessageBox.Instance;
            pTVar2 = TableManager.Instance;
            NIALLLEJJJA = pTVar2.GetDescription("common_msg0052");
            this_00.ShowOk(NIALLLEJJJA, string.Empty, string.Empty, null);
            return;
        }
        this.ClickBackground();
        pUVar3 = UIManager.Instance;
        pUVar3.CreateSubUI(UIManager.eSUB_UI.UI_Block);
        pUVar3 = UIManager.Instance;
        pUVar3.CreateSubUI(UIManager.eSUB_UI.UI_Mailbox);
        this_01 = UPSceneManager.Instance;
        this_01.EndFade(null, 0.5f);
        return;
    }

    public void ClickProfile()
    {
        bool bVar1;
        UserInfo this_00;
        TableManager pTVar2;
        CommonMessageBox this_01;
        string NIALLLEJJJA;
        UIManager this_02;

        this_00 = UserInfo.Instance;
        bVar1 = this_00.IsDoingVisit();
        if (bVar1)
        {
            return;
        }
        pTVar2 = TableManager.Instance;
        bVar1 = pTVar2.IsBlockedFunctionControl("lobby_profile");
        if (bVar1)
        {
            this_01 = CommonMessageBox.Instance;
            pTVar2 = TableManager.Instance;
            NIALLLEJJJA = pTVar2.GetDescription("common_msg0052");
            this_01.ShowOk(NIALLLEJJJA, string.Empty, string.Empty, null);
            return;
        }
        this.ClickBackground();
        this_02 = UIManager.Instance;
        this_02.CreateSubUI(UIManager.eSUB_UI.UI_Settings);
        return;
    }

    public void ClickProfiler()
    {
        throw new NotImplementedException();
    }

    public void ClickSummon()
    {
        bool bVar1;
        TableManager pTVar2;
        CommonMessageBox this_00;
        string NIALLLEJJJA;
        IEnumerator routine;

        pTVar2 = TableManager.Instance;
        bVar1 = pTVar2.IsBlockedFunctionControl("lobby_summon");
        if (!(bVar1))
        {
            this.SetCameraStateMain();
            routine = this.ClickButtomDelay(() =>
            {
                UIManager this_00;
                UPSceneManager this_01;

                this_00 = UIManager.Instance;
                this_00.CreateSubUI(UIManager.eSUB_UI.UI_Block);
                this_01 = UPSceneManager.Instance;
                this_01.BeginFade(() =>
                {
                    UIManager this_00;
                    UPSceneManager this_01;

                    this_00 = UIManager.Instance;
                    this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Block);
                    this_01 = UPSceneManager.Instance;
                    this_01.LoadSceneLobbyOther("Summon", () =>
                    {
                        LoadingTimeProfiler this_00;
                        LoadingTimeProfiler this_01;

                        this_00 = LoadingTimeProfiler.Instance;
                        this_00.ProfilingLoad("UI_Summon Create");
                        this.CreateMainUI(UIManager.eMAIN_UI.UI_Summon);
                        this_01 = LoadingTimeProfiler.Instance;
                        this_01.ProfilingLoad("UI_Summon Create");
                        return;
                    });
                    return;
                }, 0.1f, true, GameDefine.ELOADING_DESCRIPTION_TYPE.SUMMON);
                return;
            });
            this.StartCoroutine(routine);
            return;
        }
        this_00 = CommonMessageBox.Instance;
        pTVar2 = TableManager.Instance;
        NIALLLEJJJA = pTVar2.GetDescription("common_msg0052");
        this_00.ShowOk(NIALLLEJJJA, string.Empty, string.Empty, null);
        return;
    }

    public bool ClickBackground()
    {
        bool bVar1;
        bool bVar2;
        if ((this.ADIINOANBGL) == (false))
        {
            bVar2 = false;
        }
        else
        {
            this.ODHBHHFPJMN.PlayReverse();
            this.PNMBMFKJLHJ.PlayReverse();
            this.NHLELAAKFOD.PlayReverse();
            this.GGMFMJAMDHB.PlayReverse();
            this.LGKNACCPMJE.PlayReverse();
            this.NOHOOHHOBFC.PlayReverse();
            this.DMBEPADLCOC.PlayReverse();
            this.CCABBIAPPNA.PlayReverse();
            bVar2 = true;
        }
        if ((this.ODHILFPAKHP) != (false))
        {
            this.ELHKDNDFILL.PlayReverse();
            bVar2 = true;
        }
        bVar1 = this.GMEIIKOGMFO.IsOpenedHot_Exp();
        if (bVar1)
        {
            this.GMEIIKOGMFO.ClickHot_Exp();
            bVar2 = true;
        }
        bVar1 = this.GMEIIKOGMFO.IsOpenedHot_Gold();
        if (bVar1)
        {
            this.GMEIIKOGMFO.ClickHot_Gold();
            bVar2 = true;
        }
        bVar1 = this.GMEIIKOGMFO.IsOpenedHot_Shoe();
        if (bVar1)
        {
            this.GMEIIKOGMFO.ClickHot_Shoe();
            bVar2 = true;
        }
        bVar1 = this.GMEIIKOGMFO.IsOpenBoost_Exp();
        if (bVar1)
        {
            this.GMEIIKOGMFO.ClickBoost_Exp();
            bVar2 = true;
        }
        bVar1 = this.GMEIIKOGMFO.IsOpenedHot_Equip();
        if (bVar1)
        {
            this.GMEIIKOGMFO.ClickHot_Equip();
            bVar2 = true;
        }
        return bVar2;
    }

    public void ClickGuildWar()
    {
        throw new NotImplementedException();
    }

    public void ClickNoticeList(UI_Lobby.NOTICE_TYPE DLDFJOJNCJD)
    {
        bool bVar1;
        HiveV4Info.CONTENTS_KEY LPBKKHLHGLP;
        TableManager pTVar2;
        CommonMessageBox this_00;

        switch (DLDFJOJNCJD)
        {
            case NOTICE_TYPE.NOTICE:
                pTVar2 = TableManager.Instance;
                bVar1 = pTVar2.IsBlockedFunctionControl("lobby_notice_Notice");
                if (!(bVar1))
                {
                    HiveV4Info.ShowPromotion(PromotionType.NOTICE, true);
                    this.ClickBackground();
                    return;
                }
                break;
            case NOTICE_TYPE.EVENT:
                pTVar2 = TableManager.Instance;
                bVar1 = pTVar2.IsBlockedFunctionControl("lobby_notice_Event");
                if (!(bVar1))
                {
                    this.ClickEvent();
                    this.ClickBackground();
                    return;
                }
                break;
            case NOTICE_TYPE.OFFICIAL_CAFE:
                if ((this.NGFBMKINGCE) != (false))
                {
                    LPBKKHLHGLP = HiveV4Info.CONTENTS_KEY.JapenAnalysisBook;
                    HiveV4Info.CustomWebView(LPBKKHLHGLP, PromotionCustomType.VIEW);
                    this.ClickBackground();
                    return;
                }
                pTVar2 = TableManager.Instance;
                bVar1 = pTVar2.IsBlockedFunctionControl("lobby_notice_OfficialCafe");
                if (!(bVar1))
                {
                    LPBKKHLHGLP = HiveV4Info.CONTENTS_KEY.PublicCafe;
                    HiveV4Info.CustomWebView(LPBKKHLHGLP, PromotionCustomType.VIEW);
                    this.ClickBackground();
                    return;
                }
                break;
            case NOTICE_TYPE.TWITTER_CAFE:
                LPBKKHLHGLP = HiveV4Info.CONTENTS_KEY.PublicCafe;
                HiveV4Info.CustomWebView(LPBKKHLHGLP, PromotionCustomType.VIEW);
                this.ClickBackground();
                return;
            default:
                this.ClickBackground();
                return;
        }
        this_00 = CommonMessageBox.Instance;
        pTVar2 = TableManager.Instance;
        this_00.ShowOk(pTVar2.GetDescription("common_msg0052"), string.Empty, string.Empty, null);
        this.ClickBackground();
        return;
    }

    public void ClickShop(UI_Cheat.eTAB OJONMFMKKMO, bool EGFCNMKDFLB, bool PACBHGPDICK)
    {
        bool bVar1;
        TableManager pTVar2;
        CommonMessageBox this_01;
        string NIALLLEJJJA;
        IEnumerator routine;
        
        var isOpenBestgoods = PACBHGPDICK;
        pTVar2 = TableManager.Instance;
        bVar1 = pTVar2.IsBlockedFunctionControl("lobby_shop");
        if (!(bVar1))
        {
            routine = this.ClickButtomDelay(() =>
            {
                UIManager this_00;
                UPSceneManager this_01;

                this_00 = UIManager.Instance;
                this_00.CreateSubUI(UIManager.eSUB_UI.UI_Block);
                this_01 = UPSceneManager.Instance;
                this_01.BeginFade(() =>
                {
                    UIManager this_00;
                    UI_Shop this_01;
                    ActionPack TVar4;

                    this_00 = UIManager.Instance;
                    this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Block);
                    this_01 = this.CreateMainUI(UIManager.eMAIN_UI.UI_Shop) as UI_Shop;
                    TVar4 = ToMove.GetData();
                    this_01.Init((UI_Shop.TabType)TVar4.mValue1, (isOpenBestgoods) != (false));
                    return;
                }, 0.1f, false, ELOADING_DESCRIPTION_TYPE.NONE);
                return;
            });
            this.StartCoroutine(routine);
            return;
        }
        this_01 = CommonMessageBox.Instance;
        pTVar2 = TableManager.Instance;
        NIALLLEJJJA = pTVar2.GetDescription("common_msg0052");
        this_01.ShowOk(NIALLLEJJJA, string.Empty, string.Empty, null);
        return;
    }

    public void ClickVisitExit()
    {
        UserInfo pUVar1;
        UserInfoObj GStack_1c0;
        UserInfoObj GStack_f8;

        pUVar1 = UserInfo.Instance;
        GStack_f8 = pUVar1.UserInfoObj;
        pUVar1 = UserInfo.Instance;
        GStack_1c0 = pUVar1.UserInfoObj;
        UIUtilityClass.VisitAction(GStack_f8.mUserId, GStack_1c0.mGameNickName, false);
        return;
    }


    public void ClickChapter(ChapterType EODEHPPLFGM, bool CAAEMJPJKCJ, bool NEGGNPDOLKN)
    {
        bool bVar1;
        TableManager pTVar2;
        string pSVar4;
        CommonMessageBox this_00;
        GameInfo this_01;
        ChapterType local_54;

        local_54 = EODEHPPLFGM;
        pTVar2 = TableManager.Instance;
        pSVar4 = local_54.ToString();
        bVar1 = pTVar2.IsBlockedFunctionControl(pSVar4);
        if (bVar1)
        {
            this_00 = CommonMessageBox.Instance;
            pTVar2 = TableManager.Instance;
            pSVar4 = pTVar2.GetDescription("common_msg0052");
            this_00.ShowOk(pSVar4, string.Empty, string.Empty, null);
        }
        else
        {
            this_01 = GameInfo.Instance;
            this_01.NeedOpenReady = CAAEMJPJKCJ;
            this.MOHEOPJHGLC.SelectChapter(local_54, CAAEMJPJKCJ, NEGGNPDOLKN);
        }
        return;
    }


    public void BottomMenuTweenEndFunc()
    {
        bool bVar1;
        ECAMERA_STATE iVar2;

        bVar1 = this.ADIINOANBGL;
        this.ADIINOANBGL = !bVar1;
        this.MGDNOMHOLCH.SetActive((bVar1) == (false));
        iVar2 = UI_Lobby.JNHHAHGGEHA;
        if ((iVar2) != ECAMERA_STATE.MAIN)
        {
            if ((iVar2) != ECAMERA_STATE.CONTENTS_TO_MAIN)
            {
                return;
            }
        }
        this.NKILEHJBEDI.SetAlpha((this.ADIINOANBGL) != (false));
        return;
    }

    public void TopNoticeEndFunc()
    {
        bool bVar1;
        bVar1 = this.ODHILFPAKHP;
        this.ODHILFPAKHP = !bVar1;
        this.DNHPACCCNNI.SetActive((bVar1) == (false));
        return;
    }


    public void CheckDeletePawn1st()
    {
        int iVar1;

        iVar1 = this.GIGPELOBEEF.Count;
        this.PlayCharacterAnimation((iVar1) != (1) ? 1 : 0);
        return;
    }

    public void ClickMenuList(UI_Lobby.MENU_TYPE KCKNAKMIEIK)
    {
        bool bVar1;
        GameInfo this_00;
        UIManager this_01;
        TableManager pTVar2;
        UserInfo this_02;
        CommonMessageBox this_03;
        string pSVar3;
        string AHFAENKFOJE;
        ChapterStr LNENGBAHBKI;
        GameTableDataStr GVar5;
        int local_190;
        int local_150;
        ChapterStr GStack_c8;

        this_00 = GameInfo.Instance;
        GStack_c8 = new();
        LNENGBAHBKI = GStack_c8;
        this_00.CurrentChapter = LNENGBAHBKI;
        switch (KCKNAKMIEIK)
        {
            case MENU_TYPE.LOBBY_BATCH:
                this_01 = UIManager.Instance;
                this_01.CreateSubUI(UIManager.eSUB_UI.UI_Lobby_Character);
                break;
            case MENU_TYPE.REFINERY:
                this.ClickRefinery();
                break;
            case MENU_TYPE.COMBINATION:
                pTVar2 = TableManager.Instance;
                GVar5 = pTVar2.GetGameInfo(0xc3501, 0);
                this_02 = UserInfo.Instance;
                var local_190_1 = this_02.UserInfoObj;
                if ((local_190_1.mLevel) < (GVar5.mValue01))
                {
                    this_03 = CommonMessageBox.Instance;
                    pTVar2 = TableManager.Instance;
                    pSVar3 = pTVar2.GetDescription("combination_012");
                    pTVar2 = TableManager.Instance;
                    GVar5 = pTVar2.GetGameInfo(0xc3501, 0);
                    local_190 = GVar5.mValue01;
                    var LNENGBAHBKI_1 = UtilityClass.StrFormat(pSVar3, local_190);
                    pSVar3 = String.Empty;
                    pTVar2 = TableManager.Instance;
                    AHFAENKFOJE = pTVar2.GetDescription("common0003");
                    this_03.ShowOk(LNENGBAHBKI_1, pSVar3, AHFAENKFOJE, null);
                }
                else
                {
                    this.ClickCombination();
                }
                break;
            case MENU_TYPE.SPECIAL_MISSION:
                this.ClickSpecialMission();
                break;
            case MENU_TYPE.CHALLENGE:
                this.ClickChallenge();
                break;
            case MENU_TYPE.COMMUNITY:
                this.ClickCommunity();
                break;
            case MENU_TYPE.EQUIPMENT:
                ToMove.Excute(Goto.Type.Char, true, 2, 0);
                break;
            case MENU_TYPE.COLLECTION:
                this.ClickCollection();
                break;
            case MENU_TYPE.QUEST:
                this.ClickMainQuest();
                break;
            case MENU_TYPE.NEXUS:
                this.ClickNexusClick();
                break;
            case MENU_TYPE.GUILD_WAR:
                this.ClickGuildWar();
                break;
            case MENU_TYPE.DIMENSION_SHIFT:
                bVar1 = this.GetDimensionShiftLock(true);
                if (!(bVar1))
                {
                    this.DimensionShift();
                }
                break;
            case MENU_TYPE.UNIQUE_SHOP:
                this.ClickUniqueShop();
                break;
            case MENU_TYPE.COSTUME_SHOP:
                this.ClickCostumeShop();
                break;
            case MENU_TYPE.EXPEDITION:
                this.ClickExpedition();
                break;
        }
        this.ClickBackground();
        return;
    }

    public void RefreshStageClearInfo()
    {
        bool bVar1;
        Transform pTVar2;
        UIButton pUVar3;
        TableManager pTVar4;
        GameObject pGVar5;
        UI_Lobby_RightButtons x;
        UI_Lobby_Chapter pUVar6;
        ChapterStr GStack_f30;
        ChapterStr auStack_ea8;
        ChapterStr GStack_e20;
        ChapterStr GStack_d98;
        ChapterStr auStack_d10;
        ChapterStr GStack_c88;
        ChapterStr GStack_c00;
        ChapterStr auStack_b78;
        ChapterStr GStack_af0;
        ChapterStr GStack_a68;
        ChapterStr auStack_9e0;
        ChapterStr GStack_958;
        ChapterStr GStack_8d0;
        ChapterStr auStack_848;
        ChapterStr GStack_7c0;
        ChapterStr GStack_738;
        ChapterStr auStack_6b0;
        ChapterStr GStack_628;
        ChapterStr GStack_5a0;
        ChapterStr auStack_518;
        ChapterStr GStack_490;
        ChapterStr auStack_408;
        ChapterStr auStack_380;
        ChapterStr auStack_2f8;
        ChapterStr auStack_270;
        ChapterStr auStack_1e8;
        ChapterStr auStack_160;
        ChapterStr auStack_d8;

        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Contents/Scroll_Contents/Grid/Group_Page0/Btn_Equipment");
        pUVar3 = pTVar2.GetComponent<UIButton>();
        pTVar4 = TableManager.Instance;
        GStack_490 = pTVar4.GetChapter(GameDefine.ChapterType.Equipment, GameDefine.ChapterIndex.Chapter1, GameDefine.ComplexType.NONE);
        auStack_d8 = GStack_490;
        pTVar2 = pUVar3.transform;
        pTVar2 = pTVar2.Find("Locked");
        pGVar5 = pTVar2.gameObject;
        pUVar6 = this.MOHEOPJHGLC;
        auStack_518 = auStack_d8;
        GStack_5a0 = auStack_518;
        bVar1 = pUVar6.IsOpen_Contents(GStack_5a0);
        UtilityClass.SetActiveSafe(pGVar5, !bVar1);
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Contents/Scroll_Contents/Grid/Group_Page0/Btn_Pvp");
        pUVar3 = pTVar2.GetComponent<UIButton>();
        pTVar4 = TableManager.Instance;
        GStack_628 = pTVar4.GetChapter(GameDefine.ChapterType.PVP, GameDefine.ChapterIndex.None, GameDefine.ComplexType.NONE);
        auStack_160 = GStack_628;
        pTVar2 = pUVar3.transform;
        pTVar2 = pTVar2.Find("Locked");
        pGVar5 = pTVar2.gameObject;
        pUVar6 = this.MOHEOPJHGLC;
        auStack_6b0 = auStack_160;
        GStack_738 = auStack_6b0;
        bVar1 = pUVar6.IsOpen_Contents(GStack_738);
        UtilityClass.SetActiveSafe(pGVar5, !bVar1);
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Contents/Scroll_Contents/Grid/Group_Page0/Btn_Evolution");
        pUVar3 = pTVar2.GetComponent<UIButton>();
        pTVar4 = TableManager.Instance;
        GStack_7c0 = pTVar4.GetChapter(GameDefine.ChapterType.Evolution_Material, GameDefine.ChapterIndex.None, GameDefine.ComplexType.NONE);
        auStack_1e8 = GStack_7c0;
        pTVar2 = pUVar3.transform;
        pTVar2 = pTVar2.Find("Locked");
        pGVar5 = pTVar2.gameObject;
        pUVar6 = this.MOHEOPJHGLC;
        auStack_848 = auStack_1e8;
        GStack_8d0 = auStack_848;
        bVar1 = pUVar6.IsOpen_Contents(GStack_8d0);
        UtilityClass.SetActiveSafe(pGVar5, !bVar1);
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Contents/Scroll_Contents/Grid/Group_Page0/Btn_Cronous");
        pUVar3 = pTVar2.GetComponent<UIButton>();
        pTVar4 = TableManager.Instance;
        GStack_958 = pTVar4.GetChapter(GameDefine.ChapterType.Cronous, GameDefine.ChapterIndex.None, GameDefine.ComplexType.NORMAL);
        auStack_270 = GStack_958;
        pTVar2 = pUVar3.transform;
        pTVar2 = pTVar2.Find("Locked");
        pGVar5 = pTVar2.gameObject;
        pUVar6 = this.MOHEOPJHGLC;
        auStack_9e0 = auStack_270;
        GStack_a68 = auStack_9e0;
        bVar1 = pUVar6.IsOpen_Contents(GStack_a68);
        UtilityClass.SetActiveSafe(pGVar5, !bVar1);
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Contents/Scroll_Contents/Grid/Group_Page0/Btn_Awaken");
        pUVar3 = pTVar2.GetComponent<UIButton>();
        pTVar4 = TableManager.Instance;
        GStack_af0 = pTVar4.GetChapter(GameDefine.ChapterType.Awaken_Material, GameDefine.ChapterIndex.None, GameDefine.ComplexType.NONE);
        auStack_2f8 = GStack_af0;
        pTVar2 = pUVar3.transform;
        pTVar2 = pTVar2.Find("Locked");
        pGVar5 = pTVar2.gameObject;
        pUVar6 = this.MOHEOPJHGLC;
        auStack_b78 = auStack_2f8;
        GStack_c00 = auStack_b78;
        bVar1 = pUVar6.IsOpen_Contents(GStack_c00);
        UtilityClass.SetActiveSafe(pGVar5, !bVar1);
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Contents/Scroll_Contents/Grid/Group_Page0/Btn_Weekly");
        pUVar3 = pTVar2.GetComponent<UIButton>();
        pTVar4 = TableManager.Instance;
        GStack_c88 = pTVar4.GetChapter(GameDefine.ChapterType.Week, GameDefine.ChapterIndex.None, GameDefine.ComplexType.NONE);
        auStack_380 = GStack_c88;
        pTVar2 = pUVar3.transform;
        pTVar2 = pTVar2.Find("Locked");
        pGVar5 = pTVar2.gameObject;
        pUVar6 = this.MOHEOPJHGLC;
        auStack_d10 = auStack_380;
        GStack_d98 = auStack_d10;
        bVar1 = pUVar6.IsOpen_Contents(GStack_d98);
        UtilityClass.SetActiveSafe(pGVar5, !bVar1);
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Contents/Scroll_Contents/Grid/Group_Page0/Btn_WorldBoss");
        pUVar3 = pTVar2.GetComponent<UIButton>();
        pTVar4 = TableManager.Instance;
        GStack_e20 = pTVar4.GetChapter(GameDefine.ChapterType.World_Boss, GameDefine.ChapterIndex.None, GameDefine.ComplexType.NONE);
        auStack_408 = GStack_e20;
        pTVar2 = pUVar3.transform;
        pTVar2 = pTVar2.Find("Locked");
        pGVar5 = pTVar2.gameObject;
        pUVar6 = this.MOHEOPJHGLC;
        auStack_ea8 = auStack_408;
        GStack_f30 = auStack_ea8;
        bVar1 = pUVar6.IsOpen_Contents(GStack_f30);
        UtilityClass.SetActiveSafe(pGVar5, !bVar1);
        x = this.GMEIIKOGMFO;
        bVar1 = x != null;
        if (bVar1)
        {
            this.GMEIIKOGMFO.SetEventDungeon();
        }
        return;
    }

    public void GuildLockSetting()
    {
        GameObject this_00;
        GameObject pGVar1;
        UserInfo pUVar2;
        GuildUserObj GStack_130;
        GuildUserObj GStack_b8;

        this_00 = this.MNKHPMGADML[10];
        pGVar1 = this_00.gameObject;
        pUVar2 = UserInfo.Instance;
        GStack_b8 = pUVar2.mGuildUserInfo;
        pGVar1.SetActive((GStack_b8.mGuildUID) == (0));
        pGVar1 = this.IKPJPBIMPLO;
        pUVar2 = UserInfo.Instance;
        GStack_130 = pUVar2.mGuildUserInfo;
        pGVar1.SetActive((GStack_130.mGuildUID) == (0));
        return;
    }


    public override void OnRefreshMidNight()
    {
        LocalPlayerData.Clear(LocalPlayerData.Type.LIMITEDGOODS_DAILY_OPEN_ID);
        return;
    }

    public void ChangeCameraStateToContents(bool KHPOMPLMDFB)
    {
        if (KHPOMPLMDFB)
        {
            this.PlayCameraAnimation(UI_Lobby.ECAMERA_STATE.MAIN_TO_CONTENTS);
            return;
        }
        this.PlayCameraAnimation(UI_Lobby.ECAMERA_STATE.CONTENTS_TO_MAIN);
        return;
    }

    public bool IsOpenedBottomMenu()
    {
        return this.ADIINOANBGL;
    }

    public void SetCameraStateContents()
    {
        UI_Lobby.JNHHAHGGEHA = ECAMERA_STATE.CONTENTS;
        return;
    }

    public override void CustomBackFunction()
    {
        string KFMOFADCKDD;
        string LCNLOPPLHPI;
        bool bVar2;
        UserInfo this_00;
        UIManager this_01;
        UI_Popup_Exit this_02;
        TableManager pTVar3;
        string pSVar4;
        CommonMessageBox this_03;
        ECAMERA_STATE iVar5;
        string pSVar7;

        this_00 = UserInfo.Instance;
        bVar2 = this_00.IsDoingVisit();
        if (bVar2)
        {
            ClickVisitExit();
            return;
        }
        iVar5 = JNHHAHGGEHA;
        if ((iVar5) == ECAMERA_STATE.CONTENTS_TO_MAIN)
        {
            return;
        }
        if ((iVar5) == ECAMERA_STATE.MAIN_TO_CONTENTS)
        {
            return;
        }
        if ((iVar5) == ECAMERA_STATE.CONTENTS)
        {
            this.PlayCameraAnimation(UI_Lobby.ECAMERA_STATE.CONTENTS_TO_MAIN);
            return;
        }
        bVar2 = this.ClickBackground();
        if (bVar2)
        {
            return;
        }
        this_01 = UIManager.Instance;
        this_02 = this_01.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Exit) as UI_Popup_Exit;
        bVar2 = this_02 != null;
        if (!(bVar2))
        {
            this_03 = CommonMessageBox.Instance;
            pTVar3 = TableManager.Instance;
            pSVar4 = pTVar3.GetDescription("common_msg0025");
            pSVar7 = String.Empty;
            LCNLOPPLHPI = "common0012";
            KFMOFADCKDD = "common0011";
            this_03.ShowYesNo_1(pSVar4, pSVar7, pSVar7, KFMOFADCKDD, LCNLOPPLHPI, (IHDIMAPMCNH) =>
            {
                bool bVar1;
                if ((IHDIMAPMCNH) == (UI_MessageBox.Action.Yes))
                {
                    bVar1 = Application.isEditor;
                    if (!(bVar1))
                    {
                        Application.Quit();
                        return;
                    }
                }
                return;
            });
            return;
        }
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("common_msg0025");
        pSVar7 = String.Empty;
        this_02.Show(pSVar4, pSVar7, pSVar7, (IHDIMAPMCNH) =>
        {
            if ((IHDIMAPMCNH) != (UI_Popup_Exit.ClickAction.Function))
            {
                if (((IHDIMAPMCNH) == (UI_Popup_Exit.ClickAction.Yes)) && !Application.isEditor)
                {
                    Application.Quit();
                    return;
                }
                return;
            }
            HiveV4Info.CustomWebView(HiveV4Info.CONTENTS_KEY.MoreGame, hive.PromotionCustomType.VIEW);
            return;
        });
        return;
    }

    public void UpdateUIBadges()
    {
        int iVar1;
        int iVar2;
        bool bVar3;
        bool bVar4;
        int iVar5;
        int iVar6;
        GameObject pDVar7;
        UserInfo pUVar8;
        int[] pIVar9;
        UserInfo pPVar11;
        TableManager pTVar12;
        UPTutorialManager this_00;
        string this_01;
        Dictionary<int, List<CombinationTableDataStr>> this_02;
        GameInfo this_03;
        GameObject pOVar16;
        GameObject pGVar17;
        Dictionary<MENU_TYPE, bool> this_04;
        bool uVar18;
        GameTableDataStr GVar19;
        UserInfoObj GStack_128;

        pDVar7 = this.HNIJCMLNLMD[7];
        bVar3 = pDVar7 != null;
        if (bVar3)
        {
            pDVar7 = this.HNIJCMLNLMD[7];
            pUVar8 = UserInfo.Instance;
            iVar5 = pUVar8.CollectionStoryRemainReward;
            UtilityClass.SetActiveSafe(pDVar7, (0) < (iVar5));
            pUVar8 = UserInfo.Instance;
            iVar5 = pUVar8.CollectionStoryRemainReward;
            uVar18 = (0) < (iVar5);
        }
        else
        {
            uVar18 = false;
        }
        pOVar16 = this.OINJGHEAODC;
        bVar3 = pOVar16 != null;
        if (bVar3)
        {
            pGVar17 = this.OINJGHEAODC;
            pUVar8 = UserInfo.Instance;
            iVar5 = pUVar8.NewMailCount;
            UtilityClass.SetActiveSafe(pGVar17, (0) < (iVar5));
        }
        pIVar9 = Quest.Manager.GetArrayCountByWorkType();
        pDVar7 = this.HNIJCMLNLMD[8];
        bVar3 = pDVar7 != null;
        if (bVar3)
        {
            iVar1 = pIVar9[1];
            pDVar7 = this.HNIJCMLNLMD[8];
            bVar3 = (0) < (iVar1);
            UtilityClass.SetActiveSafe(pDVar7, bVar3);
            uVar18 = (uVar18) || (bVar3);
        }
        pDVar7 = this.HNIJCMLNLMD[4];
        bVar3 = pDVar7 != null;
        if (bVar3)
        {
            iVar1 = pIVar9[3];
            iVar2 = pIVar9[2];
            pDVar7 = this.HNIJCMLNLMD[4];
            bVar3 = (0) < ((iVar2) + (iVar1));
            UtilityClass.SetActiveSafe(pDVar7, bVar3);
            uVar18 = (uVar18) || (bVar3);
        }
        pOVar16 = this.BLLCOELDBFO;
        bVar3 = pOVar16 != null;
        if (bVar3)
        {
            pUVar8 = UserInfo.Instance;
            iVar5 = pUVar8.GetSummonOfferWallCount();
            pGVar17 = this.BLLCOELDBFO;
            UtilityClass.SetActiveSafe(pGVar17, (0) < (iVar5));
        }
        pDVar7 = this.HNIJCMLNLMD[5];
        bVar3 = pDVar7 != null;
        if (bVar3)
        {
            pPVar11 = UserInfo.Instance;
            iVar1 = pPVar11.FriendReceiveCount;
            pPVar11 = UserInfo.Instance;
            iVar2 = pPVar11.GuildRequestCount;
            pPVar11 = UserInfo.Instance;
            bVar3 = ((0) < pPVar11.GuildAttend || ((0) < ((iVar2) + (iVar1))));
            uVar18 = (uVar18) || (bVar3);
            pDVar7 = this.HNIJCMLNLMD[5];
            pDVar7.SetActive(bVar3);
        }
        pDVar7 = this.HNIJCMLNLMD[3];
        bVar3 = pDVar7 != null;
        if (bVar3)
        {
            bVar3 = this.GMEIIKOGMFO.HasSpecialMissionReward();
            pDVar7 = this.HNIJCMLNLMD[3];
            UtilityClass.SetActiveSafe(pDVar7, bVar3);
            uVar18 = (uVar18) || (bVar3);
        }
        pDVar7 = this.HNIJCMLNLMD[10];
        bVar3 = pDVar7 != null;
        if (bVar3)
        {
            pUVar8 = UserInfo.Instance;
            bVar3 = pUVar8.IsAbleToAttack();
            pDVar7 = this.HNIJCMLNLMD[10];
            UtilityClass.SetActiveSafe(pDVar7, bVar3);
            uVar18 = (uVar18) || (bVar3);
        }
        this.SetShopBadge();
        pTVar12 = TableManager.Instance;
        GVar19 = pTVar12.GetGameInfo(0xc3501, 0);
        pUVar8 = UserInfo.Instance;
        GStack_128 = pUVar8.UserInfoObj;
        if ((GVar19.mValue01) <= (GStack_128.mLevel))
        {
            pDVar7 = this.HNIJCMLNLMD[2];
            bVar3 = pDVar7 != null;
            if (bVar3)
            {
                this_00 = UPTutorialManager.Instance;
                bVar3 = this_00.IsCleared(0x14a);
                if (bVar3)
                {
                    this_01 = LocalPlayerData.GetString(LocalPlayerData.Type.COMBINATION_NEW_TABLE_LIST);
                    bVar3 = this_01.Equals(String.Empty);
                    if (!(bVar3))
                    {
                        pTVar12 = TableManager.Instance;
                        this_02 = pTVar12.GetCombinationTableInfo();
                        iVar5 = this_02.Count;
                        pUVar8 = UserInfo.Instance;
                        iVar6 = pUVar8.GetLocalSavedCombinationCharCount();
                        if ((iVar5) <= (iVar6))
                        {
                            bVar3 = this.OKCIHCHMAPN[MENU_TYPE.DIMENSION_SHIFT];
                            this_04 = this.OKCIHCHMAPN;
                            pPVar11 = UserInfo.Instance;
                            this_04[MENU_TYPE.EXPEDITION] = (0) < (pPVar11.mExpeditionRewardCount);
                            pDVar7 = this.HNIJCMLNLMD[14];
                            bVar4 = this.OKCIHCHMAPN[MENU_TYPE.EXPEDITION];
                            UtilityClass.SetActiveSafe(pDVar7, bVar4);
                            bVar4 = this.OKCIHCHMAPN[MENU_TYPE.EXPEDITION];
                            uVar18 = (uVar18) || ((bVar3) || (bVar4));
                            this.CEPKIDGLBCN.SetActive(false);
                            this.LBDOLOKLPEP.SetActive(uVar18);
                            this.RefreshRightButtons();
                            return;
                        }
                    }
                    pDVar7 = this.HNIJCMLNLMD[2];
                    uVar18 = true;
                    UtilityClass.SetActiveSafe(pDVar7, true);
                }
                else
                {
                    pDVar7 = this.HNIJCMLNLMD[2];
                    UtilityClass.SetActiveSafe(pDVar7, true);
                    this_03 = GameInfo.Instance;
                    this_03.NewCombinationSetting();
                    uVar18 = true;
                }
            }
        }
        bVar3 = this.OKCIHCHMAPN[MENU_TYPE.DIMENSION_SHIFT];
        this_04 = this.OKCIHCHMAPN;
        pPVar11 = UserInfo.Instance;
        this_04[MENU_TYPE.EXPEDITION] = (0) < (pPVar11.mExpeditionRewardCount);
        pDVar7 = this.HNIJCMLNLMD[14];
        bVar4 = this.OKCIHCHMAPN[MENU_TYPE.EXPEDITION];
        UtilityClass.SetActiveSafe(pDVar7, bVar4);
        bVar4 = this.OKCIHCHMAPN[MENU_TYPE.EXPEDITION];
        uVar18 = (uVar18) || ((bVar3) || (bVar4));
        this.CEPKIDGLBCN.SetActive(false);
        this.LBDOLOKLPEP.SetActive(uVar18);
        this.RefreshRightButtons();
        return;
    }

    public override void UpdateTarget()
    {
        UpdateUIBadges();
    }

    public void RefreshRightButtons()
    {
        this.GMEIIKOGMFO.Refresh();
        return;
    }

    public void SetShopBadge()
    {
        bool bVar1;
        UserInfo pUVar2;
        TimeSpan t1;
        GameObject pOVar3;
        GameObject pGVar4;
        MagicShopObj GVar5;

        pOVar3 = this.COHHJIILCON;
        bVar1 = pOVar3 != null;
        if (bVar1)
        {
            pUVar2 = UserInfo.Instance;
            GVar5 = pUVar2.GetMagicshopInfo();
            t1 = ServerTimeInfo.TempGetRemainTimeSpan(GVar5.mNextRefreshTime);
            pGVar4 = this.COHHJIILCON;
            if ((GVar5.mNextRefreshTime) == (0))
            {
                bVar1 = false;
            }
            else
            {
                bVar1 = t1 < TimeSpan.Zero;
            }
            UtilityClass.SetActiveSafe(pGVar4, bVar1);
        }
        pOVar3 = this.FGEDFOMJJGD;
        bVar1 = pOVar3 != null;
        if (bVar1)
        {
            pGVar4 = this.FGEDFOMJJGD;
            pUVar2 = UserInfo.Instance;
            bVar1 = pUVar2.IsLevelupReceive();
            UtilityClass.SetActiveSafe(pGVar4, bVar1);
        }
        this.RefreshLeftButtonNewBadge();
        return;
    }

    public void RefreshLeftButtonNewBadge()
    {
        bool bVar1;
        GameDefine.EDISPLAY_PRODUCT_DISPLAY_TYPE EDIJJKAHHHC;
        TableManager this_00;
        GameObject pGVar3;
        Transform pTVar4;
        GameInfo this_01;
        UIButton[] pUVar5;
        UIButton x;
        int uVar6;

        this_00 = TableManager.Instance;
        bVar1 = this_00.IsBlockedFunctionControl("Disable_Lobbygoods_Newbadge");
        if (!(bVar1))
        {
            uVar6 = 0;
            while (true)
            {
                if (((this.GMFAJJAPHBJ.Length) + (-(1))) <= (uVar6))
                {
                    break;
                }
                pUVar5 = this.GMFAJJAPHBJ;
                x = pUVar5[uVar6];
                bVar1 = x != null;
                if (bVar1)
                {
                    pUVar5 = this.GMFAJJAPHBJ;
                    pGVar3 = pUVar5[uVar6].gameObject;
                    bVar1 = pGVar3.activeSelf;
                    if (bVar1)
                    {
                        pUVar5 = this.GMFAJJAPHBJ;
                        pTVar4 = pUVar5[uVar6].transform;
                        pTVar4 = pTVar4.Find("Group_New");
                        bVar1 = pTVar4 != null;
                        if (bVar1)
                        {
                            if ((uVar6) == (3))
                            {
                                EDIJJKAHHHC = GameDefine.EDISPLAY_PRODUCT_DISPLAY_TYPE.LoobbyWeek;
                            }
                            else if (uVar6 == 2)
                            {
                                EDIJJKAHHHC = GameDefine.EDISPLAY_PRODUCT_DISPLAY_TYPE.LobbyMonth;
                            }
                            else if (uVar6 == 0)
                            {
                                EDIJJKAHHHC = this.GetLobbyRecommendDisplayType();
                            }
                            else
                            {
                                EDIJJKAHHHC = GameDefine.EDISPLAY_PRODUCT_DISPLAY_TYPE.LobbyLimited;
                            }
                            pUVar5 = this.GMFAJJAPHBJ;
                            pTVar4 = pUVar5[uVar6].transform;
                            pTVar4 = pTVar4.Find("Group_New");
                            pGVar3 = pTVar4.gameObject;
                            this_01 = GameInfo.Instance;
                            bVar1 = this_01.CheckLobbyShopNewIcon((int)EDIJJKAHHHC);
                            UtilityClass.SetActiveSafe(pGVar3, bVar1);
                        }
                    }
                }
                uVar6 = (uVar6) + (1);
            }
        }
        return;
    }

    public GameDefine.EDISPLAY_PRODUCT_DISPLAY_TYPE GetLobbyRecommendDisplayType()
    {
        UserInfo this_00;
        TableManager this_01;
        GameDefine.EDISPLAY_PRODUCT_DISPLAY_TYPE GVar1;
        GameTableDataStr GVar2;
        UserInfoObj GStack_e8;

        this_00 = UserInfo.Instance;
        GStack_e8 = this_00.UserInfoObj;
        this_01 = TableManager.Instance;
        GVar2 = this_01.GetGameInfo(0xc35c9, 0);
        GVar1 = GameDefine.EDISPLAY_PRODUCT_DISPLAY_TYPE.LobbyRecommend;
        if ((GVar2.mValue01) < (GStack_e8.mLevel))
        {
            GVar1 = GameDefine.EDISPLAY_PRODUCT_DISPLAY_TYPE.LobbyRecommend2;
        }
        return GVar1;
    }

    public void UpdateContentsPageScroll(float LOAFJAFLDFN)
    {
        bool bVar1;
        UI_Lobby_BackGroundCameraScroll x;

        x = this.GBFBPPKBNHO;
        bVar1 = x != null;
        if (bVar1)
        {
            this.GBFBPPKBNHO.UpdateScrollPosition(LOAFJAFLDFN);
            return;
        }
        return;
    }

    public void TransformView(bool PMBBIECNAAL)
    {
        UI_Lobby.ECAMERA_STATE DJGCFHHJPLL;
        ECAMERA_STATE iVar1;

        iVar1 = UI_Lobby.JNHHAHGGEHA;
        if (((iVar1) != ECAMERA_STATE.MAIN) || (PMBBIECNAAL))
        {
            if (((iVar1) != ECAMERA_STATE.CONTENTS) || (!(PMBBIECNAAL)))
            {
                if ((iVar1) != ECAMERA_STATE.MAIN_TO_CONTENTS)
                {
                    if ((iVar1) != ECAMERA_STATE.CONTENTS_TO_MAIN)
                    {
                        if (PMBBIECNAAL)
                        {
                            DJGCFHHJPLL = ECAMERA_STATE.MAIN_TO_CONTENTS;
                        }
                        else
                        {
                            DJGCFHHJPLL = ECAMERA_STATE.CONTENTS_TO_MAIN;
                        }
                        this.PlayCameraAnimation(DJGCFHHJPLL);
                        return;
                    }
                }
            }
        }
        return;
    }

    public void ClickCollection()
    {
        bool bVar1;
        TableManager pTVar2;
        CommonMessageBox this_00;
        string NIALLLEJJJA;
        NetworkManager this_01;
        HttpData_CollectionInfo BMNGCPCMGPJ;

        pTVar2 = TableManager.Instance;
        bVar1 = pTVar2.IsBlockedFunctionControl("lobby_collection");
        if (bVar1)
        {
            this_00 = CommonMessageBox.Instance;
            pTVar2 = TableManager.Instance;
            NIALLLEJJJA = pTVar2.GetDescription("common_msg0052");
            this_00.ShowOk(NIALLLEJJJA, string.Empty, string.Empty, null);
            return;
        }
        this.SetCameraStateMain();
        this_01 = NetworkManager.Instance;
        BMNGCPCMGPJ = new();
        this_01.SendPacket<HttpData_CollectionInfo>(BMNGCPCMGPJ, (IHDIMAPMCNH) =>
        {
            UserInfo this_00;
            NetworkManager this_01;
            HttpData_CollectionStoryInfo BMNGCPCMGPJ;

            this_00 = UserInfo.Instance;
            this_00.SetCollectionIdList(IHDIMAPMCNH);
            this_01 = NetworkManager.Instance;
            BMNGCPCMGPJ = new();
            this_01.SendPacket<HttpData_CollectionStoryInfo>(BMNGCPCMGPJ, (HNLGIEBJLLO) =>
            {
                UserInfo pUVar1;
                UPSceneManager this_00;

                pUVar1 = UserInfo.Instance;
                pUVar1.SetCollectionGroupList(HNLGIEBJLLO);
                pUVar1 = UserInfo.Instance;
                pUVar1.SetCollectionStoryList(HNLGIEBJLLO);
                this_00 = UPSceneManager.Instance;
                this_00.BeginFade(() =>
                {
                    UIManager this_00;

                    this_00 = UIManager.Instance;
                    this_00.CreateMainUI(UIManager.eMAIN_UI.UI_Collection);
                    return;
                }, 0.1f, true, GameDefine.ELOADING_DESCRIPTION_TYPE.COLLECTION);
                return;
            }, false);
            return;
        }, true);
        return;
    }

    public void ClickCommunity()
    {
        bool bVar1;
        TableManager pTVar2;
        CommonMessageBox this_00;
        string NIALLLEJJJA;
        UIManager pUVar3;

        pTVar2 = TableManager.Instance;
        bVar1 = pTVar2.IsBlockedFunctionControl("lobby_community");
        if (!(bVar1))
        {
            this.SetCameraStateMain();
            pUVar3 = UIManager.Instance;
            pUVar3.CreateSubUI(UIManager.eSUB_UI.UI_Block);
            pUVar3 = UIManager.Instance;
            pUVar3.CreateSubUI(UIManager.eSUB_UI.UI_Community);
            return;
        }
        this_00 = CommonMessageBox.Instance;
        pTVar2 = TableManager.Instance;
        NIALLLEJJJA = pTVar2.GetDescription("common_msg0052");
        this_00.ShowOk(NIALLLEJJJA, string.Empty, string.Empty, null);
        return;
    }

    public void ClickEventShop()
    {
        int iVar1;
        string pSVar2;
        IEnumerator routine;
        TableManager pTVar3;
        List<ShopStr> pLVar4;
        object[] args;
        GameObject pGVar7;
        DateTime local_48;

        local_48 = ServerTimeInfo.GetServerCurrentTime(true);
        var local_4c = Inlined.FUN_013a5854(local_48);
        pSVar2 = Inlined.FUN_024e61d4(local_4c);
        LocalPlayerData.SetData_2(LocalPlayerData.Type.EVENT_SHOP_BADGE, pSVar2);
        pGVar7 = this.PLCFNBKIIJN;
        UtilityClass.SetActiveSafe(pGVar7, false);
        routine = this.ClickButtomDelay(() =>
        {
            UIManager this_00;
            UPSceneManager this_01;

            this_00 = UIManager.Instance;
            this_00.CreateSubUI(UIManager.eSUB_UI.UI_Block);
            this_01 = UPSceneManager.Instance;
            this_01.BeginFade(() =>
            {
                UIManager pUVar2;
                UI_Shop_Event this_00;

                pUVar2 = UIManager.Instance;
                pUVar2.DeleteSubUI(UIManager.eSUB_UI.UI_Block);
                pUVar2 = UIManager.Instance;
                this_00 = pUVar2.CreateMainUI(UIManager.eMAIN_UI.UI_Shop_Event) as UI_Shop_Event;
                this_00.Set();
                return;
            }, 0.1f, false, GameDefine.ELOADING_DESCRIPTION_TYPE.NONE);
            return;
        });
        this.StartCoroutine(routine);
        pTVar3 = TableManager.Instance;
        pLVar4 = pTVar3.GetShopTable_1(GameDefine.Shop_Type.Event);
        iVar1 = pLVar4.Count;
        if ((iVar1) == (0))
        {
            pTVar3 = TableManager.Instance;
            pLVar4 = pTVar3.GetShopTable_1(GameDefine.Shop_Type.EventPermanent);
            iVar1 = pLVar4.Count;
            if ((iVar1) == (0))
            {
                args = Array.Empty<object>();
                pSVar2 = string.Format("no product in shop table", args);
                LogClass.DebugLog(pSVar2, LogClass.EDEBUG_CATEGORY.DEBUG_NONE, 0, null);
                pGVar7 = this.JJDIPEAOGPL.gameObject;
                UtilityClass.SetActiveSafe(pGVar7, false);
                this.RepositionLeftButton();
            }
        }
        return;
    }

    public void ClickRefinery()
    {
        bool bVar1;
        TableManager pTVar2;
        CommonMessageBox this_00;
        string NIALLLEJJJA;
        UPSceneManager this_01;

        pTVar2 = TableManager.Instance;
        bVar1 = pTVar2.IsBlockedFunctionControl("lobby_refinery");
        if (!(bVar1))
        {
            this.SetCameraStateMain();
            this_01 = UPSceneManager.Instance;
            this_01.BeginFade(() =>
            {
                UPSceneManager this_00;

                this.CreateMainUI(UIManager.eMAIN_UI.UI_Refinery);
                this_00 = UPSceneManager.Instance;
                this_00.EndFade(null, 0.5f);
                return;
            }, 0.1f, false, GameDefine.ELOADING_DESCRIPTION_TYPE.NONE);
            return;
        }
        this_00 = CommonMessageBox.Instance;
        pTVar2 = TableManager.Instance;
        NIALLLEJJJA = pTVar2.GetDescription("common_msg0052");
        this_00.ShowOk(NIALLLEJJJA, string.Empty, string.Empty, null);
        return;
    }

    public void SetCameraStateMain()
    {
        JNHHAHGGEHA = 0;
        UI_Lobby_BackGroundCameraScroll.ResetCachedScrollPos();
        return;
    }

    public void SetPositionTopAndBottom(float LNENGBAHBKI)
    {
        bool bVar1;
        UI_Lobby_BackGroundCameraScroll x;

        x = this.GBFBPPKBNHO;
        bVar1 = x != null;
        if (bVar1)
        {
            this.GBFBPPKBNHO.SetPositionTopAndBottom(LNENGBAHBKI);
            return;
        }
        return;
    }

    public void RepositionLeftButton()
    {
        bool bVar1;
        UIGrid pUVar2;

        pUVar2 = this.GDMNEIDDGOF;
        bVar1 = pUVar2 != null;
        if (bVar1)
        {
            pUVar2 = this.GDMNEIDDGOF;
            pUVar2.Reposition();
            return;
        }
        return;
    }

    public IEnumerator ClickButtomDelay(Action callback)
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        bool bVar2;
        UIManager pUVar3;
        BaseSubUI x;
        UI_Fading this_00;
        Action this_01;
        WaitForSeconds pWVar4;
        UI_Lobby pUVar5;

        while (true)
        {
            if ((DKPPOLODFOJ) == (1))
            {
                DKPPOLODFOJ = -(1);
                pUVar3 = UIManager.Instance;
                pUVar3.DeleteSubUI(UIManager.eSUB_UI.UI_Block);
                this_01 = callback;
                if ((this_01) == (null))
                {
                    yield break;
                }
                this_01.Invoke();
            }
            else if (DKPPOLODFOJ == 0)
            {
                DKPPOLODFOJ = -(1);
                pUVar5 = this;
                pUVar3 = UIManager.Instance;
                x = pUVar3.GetSubUI(UIManager.eSUB_UI.UI_Fading);
                bVar2 = x != null;
                if (bVar2)
                {
                    pUVar3 = UIManager.Instance;
                    this_00 = pUVar3.GetSubUI(UIManager.eSUB_UI.UI_Fading) as UI_Fading;
                    bVar2 = this_00.IsRunning;
                    if (bVar2)
                    {
                        this_01 = callback;
                        if ((this_01) == (null))
                        {
                            yield break;
                        }
                        this_01.Invoke();
                        yield break;
                    }
                }
                pUVar3 = UIManager.Instance;
                pUVar3.CreateSubUI(UIManager.eSUB_UI.UI_Block);
                pWVar4 = pUVar5.DGKACMPJOCH;
                DKPPOLODFOJ = 1;
                HNDLHAEMIJF = pWVar4;
                yield return HNDLHAEMIJF;
                continue;
            }
            yield break;
        }
    }

    public BaseMainUI CreateMainUI(eMAIN_UI EAPJIFECIJN)
    {
        UIManager this_00;
        BaseMainUI pBVar1;
        this_00 = UIManager.Instance;
        pBVar1 = this_00.CreateMainUI(EAPJIFECIJN);
        return pBVar1;
    }

    public void ClickCombination()
    {
        bool bVar1;
        TableManager pTVar2;
        CommonMessageBox this_00;
        string NIALLLEJJJA;
        UserInfo this_01;
        NetworkManager this_02;
        HttpData_GetCharCombinationLogList BMNGCPCMGPJ;

        pTVar2 = TableManager.Instance;
        bVar1 = pTVar2.IsBlockedFunctionControl("lobby_combination");
        if (bVar1)
        {
            this_00 = CommonMessageBox.Instance;
            pTVar2 = TableManager.Instance;
            NIALLLEJJJA = pTVar2.GetDescription("common_msg0052");
            this_00.ShowOk(NIALLLEJJJA, string.Empty, string.Empty, null);
            return;
        }
        this_01 = UserInfo.Instance;
        if ((this.BDHOJFNGJJA) != (null))
        {
            this.GoCombinationScene();
            return;
        }
        this_02 = NetworkManager.Instance;
        BMNGCPCMGPJ = new();
        this_02.SendPacket<HttpData_GetCharCombinationLogList>(BMNGCPCMGPJ, (KPKFOPLHEJN) =>
        {
            int item;
            int uVar2;
            UserInfo pPVar3;
            List<int> pLVar4;
            List<object> this_00;
            object value;
            int index;

            pPVar3 = UserInfo.Instance;
            pLVar4 = new();
            pPVar3.mCombinationRewardList = pLVar4;
            this_00 = KPKFOPLHEJN["combination_char_list"] as List<object>;
            index = 0;
            while (true)
            {
                uVar2 = this_00.Count;
                if ((uVar2) <= (index))
                {
                    this.GoCombinationScene();
                    return;
                }
                pPVar3 = UserInfo.Instance;
                pLVar4 = pPVar3.mCombinationRewardList;
                value = this_00[index];
                item = Convert.ToInt32(value);
                if ((pLVar4) == (null))
                {
                    break;
                }
                pLVar4.Add(item);
                index = (index) + (1);
            }
        }, true);
        return;
    }

    public void ClickCostumeShop()
    {
        IEnumerator routine;

        routine = this.ClickButtomDelay(() =>
        {
            UIManager this_00;
            UPSceneManager this_01;

            this_00 = UIManager.Instance;
            this_00.CreateSubUI(UIManager.eSUB_UI.UI_Block);
            this_01 = UPSceneManager.Instance;
            this_01.BeginFade(() =>
            {
                UIManager this_00;
                UI_Shop_Costume this_01;

                this_00 = UIManager.Instance;
                this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Block);
                this_01 = this_00.CreateMainUI(UIManager.eMAIN_UI.UI_Shop_Costume) as UI_Shop_Costume;
                this_01.Init(UI_Shop_Costume.TabType.LIMIT_PACKAGE);
                return;
            }, 0.1f, false, ELOADING_DESCRIPTION_TYPE.NONE);
            return;
        });
        this.StartCoroutine(routine);
        return;
    }


    public void ClickExpedition()
    {
        throw new NotImplementedException();
    }

    public void ClickNexusClick()
    {
        bool bVar2;
        int iVar3;
        TableManager pTVar4;
        CommonMessageBox pCVar5;
        string pSVar6;
        PvPManager this_00;
        List<BattleDeckObj> this_01;
        PvPManager pAVar7;
        string ppSVar8;
        UI_Lobby_Chapter this_02;
        ChapterStr GStack_1e8;
        ChapterStr GStack_d8;

        pTVar4 = TableManager.Instance;
        bVar2 = pTVar4.IsBlockedFunctionControlIntString("PVPDetail", "Nexus");
        if (bVar2)
        {
            pCVar5 = CommonMessageBox.Instance;
            pTVar4 = TableManager.Instance;
            pSVar6 = pTVar4.GetDescription("common_msg0052");
            pCVar5.ShowOk(pSVar6, string.Empty, string.Empty, null);
            return;
        }
        this_00 = PvPManager.Instance;
        this_01 = this_00.GetBattleDeckObjs();
        iVar3 = this_01.Count;
        if ((0) < (iVar3))
        {
            pAVar7 = PvPManager.Instance;
            pAVar7.mIsLobbyMenuNexus = true;
            this.ClickChapter(GameDefine.ChapterType.PVP, false, true);
            return;
        }
        pTVar4 = TableManager.Instance;
        GStack_d8 = pTVar4.GetChapter(GameDefine.ChapterType.PVP, GameDefine.ChapterIndex.None, GameDefine.ComplexType.NONE);
        this_02 = this.MOHEOPJHGLC;
        var auStack_160 = GStack_d8;
        GStack_1e8 = auStack_160;
        bVar2 = this_02.IsOpen_Contents(GStack_1e8);
        if (bVar2)
        {
            pCVar5 = CommonMessageBox.Instance;
            pTVar4 = TableManager.Instance;
            ppSVar8 = "common0068";
        }
        else
        {
            pCVar5 = CommonMessageBox.Instance;
            pTVar4 = TableManager.Instance;
            ppSVar8 = "selectstage_0202";
        }
        pSVar6 = pTVar4.GetDescription(ppSVar8);
        pCVar5.ShowOk(pSVar6, string.Empty, string.Empty, null);
        return;
    }

    public void ClickSpecialMission()
    {
        IEnumerator routine;

        routine = this.ClickButtomDelay(() =>
        {
            UIManager this_00;
            UPSceneManager this_01;

            this_00 = UIManager.Instance;
            this_00.CreateSubUI(UIManager.eSUB_UI.UI_Block);
            this_01 = UPSceneManager.Instance;
            this_01.BeginFade(() =>
            {
                UIManager this_00;
                LoadingTimeProfiler this_01;
                LoadingTimeProfiler this_02;
                UPSceneManager this_03;

                this_00 = UIManager.Instance;
                this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Block);
                this_01 = LoadingTimeProfiler.Instance;
                this_01.ProfilingLoad("UI_Special_Mission Create");
                this.CreateMainUI(UIManager.eMAIN_UI.UI_Special_Mission);
                this_02 = LoadingTimeProfiler.Instance;
                this_02.ProfilingLoad("UI_Special_Mission Create");
                this_03 = UPSceneManager.Instance;
                this_03.EndFade(null, 0.5f);
                return;
            }, 0.1f, false, GameDefine.ELOADING_DESCRIPTION_TYPE.NONE);
            return;
        });
        this.StartCoroutine(routine);
        return;
    }


    public void DimensionShift()
    {
        throw new NotImplementedException();
    }

    public bool GetNewBadgeDimensionShiftDataSettingAndNewFlag()
    {
        bool bVar1;
        bool bVar2;
        int iVar4;
        TableManager pTVar5;
        Dictionary<int, List<DimensionShiftTableDataStr>> this_00;
        Dictionary<UI_Dimension_Shift.eTAB, List<int>> this_01;
        Dictionary<UI_Dimension_Shift.eTAB, List<int>> this_02;
        bool uVar6;
        List<DimensionShiftTableDataStr> pLVar7;
        List<int> pLVar8;
        TableManager this_03;
        List<CombinationCharListTableDataStr> this_04;
        CombinationCharListTableDataStr GVar9;
        List<int> pLVar10;
        UPTutorialManager this_05;
        string pSVar11;
        char[] pCVar12;
        string[] pSVar14;
        int iVar15;
        int item;
        int local_19c;

        pTVar5 = TableManager.Instance;
        this_00 = pTVar5.GetDimensionShiftTableInfo();
        var local_198 = this_00.GetEnumerator();
        var local_90 = local_198;
        this_01 = new();
        this_02 = new();
        uVar6 = local_90.MoveNext();
        while (uVar6)
        {
            var local_d0 = local_90.Current;
            pLVar7 = local_d0.Value;
            var local_198_1 = pLVar7[0];
            var IVar3 = (UI_Dimension_Shift.eTAB)((local_198_1.mType) - 1);
            bVar1 = this_01.ContainsKey(IVar3);
            if (bVar1)
            {
                pLVar8 = this_01[IVar3];
                local_d0 = local_90.Current;
                pLVar7 = local_d0.Value;
                local_198_1 = pLVar7[0];
                pLVar8.Add(local_198_1.mID);
            }
            else
            {
                pLVar8 = new();
                local_d0 = local_90.Current;
                pLVar7 = local_d0.Value;
                local_198_1 = pLVar7[0];
                pLVar8.Add(local_198_1.mID);
                this_01.Add(IVar3, pLVar8);
            }
            uVar6 = local_90.MoveNext();
        }
        var local_198_4 = this_01.GetEnumerator();
        var local_c0 = local_198_4;
        uVar6 = local_c0.MoveNext();
        while (uVar6)
        {
            var local_e0 = local_c0.Current;
            var IVar3 = (UI_Dimension_Shift.eTAB)local_e0.Key;
            local_19c = 0;
            while (true)
            {
                var pLVar8_1 = local_e0.Value;
                iVar4 = pLVar8_1.Count;
                if ((iVar4) <= (local_19c))
                {
                    break;
                }
                pTVar5 = TableManager.Instance;
                this_03 = TableManager.Instance;
                local_e0 = local_c0.Current;
                pLVar8_1 = local_e0.Value;
                iVar4 = pLVar8_1[local_19c];
                pLVar7 = this_03.GetDimensionShiftTableInfo_1(iVar4);
                var local_198_2 = pLVar7[0];
                this_04 = pTVar5.GetCombinationCharListTableInfo_1(local_198_2.mRewardCharListID);
                pLVar8 = new();
                iVar15 = 0;
                while (true)
                {
                    iVar4 = this_04.Count;
                    if ((iVar4) <= (iVar15))
                    {
                        break;
                    }
                    pTVar5 = TableManager.Instance;
                    GVar9 = this_04[iVar15];
                    var local_198_3 = pTVar5.GetCharacterTable(GVar9.mCharID);
                    item = local_198_3.mCharacterGroupUID;
                    bVar1 = pLVar8.Contains(item);
                    if (!(bVar1))
                    {
                        pLVar8.Add(item);
                        bVar1 = this_02.ContainsKey(IVar3);
                        if (bVar1)
                        {
                            pLVar10 = this_02[IVar3];
                            GVar9 = this_04[iVar15];
                            pLVar10.Add(GVar9.mCharID);
                        }
                        else
                        {
                            pLVar10 = new();
                            GVar9 = this_04[iVar15];
                            pLVar10.Add(GVar9.mCharID);
                            this_02.Add(IVar3, pLVar10);
                        }
                    }
                    iVar15 = (iVar15) + (1);
                }
                local_19c = (local_19c) + (1);
            }
            uVar6 = local_c0.MoveNext();
        }
        this_05 = UPTutorialManager.Instance;
        bVar1 = this_05.IsCleared(0x708);
        if (bVar1)
        {
            pLVar8 = new();
            pLVar8 = this_02[0];
            pSVar11 = LocalPlayerData.GetString(LocalPlayerData.Type.DIMENSION_SHIFT_BORN_NEW_LIST);
            bVar1 = pSVar11.Equals(string.Empty);
            if (bVar1)
            {
                iVar15 = 0;
                while (true)
                {
                    iVar4 = pLVar8.Count;
                    if ((iVar4) <= (iVar15))
                    {
                        break;
                    }
                    iVar4 = pLVar8[iVar15];
                    UtilityClass.AddStringLocalData(LocalPlayerData.Type.DIMENSION_SHIFT_BORN_NEW_LIST, iVar4);
                    iVar15 = (iVar15) + (1);
                }
                bVar1 = false;
            }
            else
            {
                pSVar11 = LocalPlayerData.GetString(LocalPlayerData.Type.DIMENSION_SHIFT_BORN_NEW_LIST);
                pCVar12 = new char[1];
                pCVar12[0] = ',';
                pSVar14 = pSVar11.Split(pCVar12);
                iVar4 = pLVar8.Count;
                bVar1 = (pSVar14.Length) < (iVar4);
            }
            pLVar8 = this_02[UI_Dimension_Shift.eTAB.NORMAL_LEGEND];
            pSVar11 = LocalPlayerData.GetString(LocalPlayerData.Type.DIMENSION_SHIFT_NORMAL_NEW_LIST);
            bVar2 = pSVar11.Equals(String.Empty);
            if (bVar2)
            {
                iVar4 = pLVar8.Count;
                if ((iVar4) == (3))
                {
                    iVar4 = pLVar8[0];
                    UtilityClass.AddStringLocalData(LocalPlayerData.Type.DIMENSION_SHIFT_NORMAL_NEW_LIST, iVar4);
                    bVar1 = true;
                }
                else
                {
                    iVar15 = 0;
                    while (true)
                    {
                        iVar4 = pLVar8.Count;
                        if ((iVar4) <= (iVar15))
                        {
                            break;
                        }
                        iVar4 = pLVar8[iVar15];
                        UtilityClass.AddStringLocalData(LocalPlayerData.Type.DIMENSION_SHIFT_NORMAL_NEW_LIST, iVar4);
                        iVar15 = (iVar15) + (1);
                    }
                }
            }
            else
            {
                pSVar11 = LocalPlayerData.GetString(LocalPlayerData.Type.DIMENSION_SHIFT_NORMAL_NEW_LIST);
                pCVar12 = new char[1];
                pCVar12[0] = ',';
                pSVar14 = pSVar11.Split(pCVar12);
                iVar4 = pLVar8.Count;
                if ((pSVar14.Length) < (iVar4))
                {
                    bVar1 = true;
                }
            }
            pLVar8 = this_02[UI_Dimension_Shift.eTAB.MATERIAL_LEGEND];
            pSVar11 = LocalPlayerData.GetString(LocalPlayerData.Type.DIMENSION_SHIFT_MATERIAL_NEW_LIST);
            bVar2 = pSVar11.Equals(String.Empty);
            if (bVar2)
            {
                iVar4 = pLVar8.Count;
                if ((iVar4) == (2))
                {
                    iVar4 = pLVar8[0];
                    UtilityClass.AddStringLocalData(LocalPlayerData.Type.DIMENSION_SHIFT_MATERIAL_NEW_LIST, iVar4);
                    bVar1 = true;
                }
                else
                {
                    iVar15 = 0;
                    while (true)
                    {
                        iVar4 = pLVar8.Count;
                        if ((iVar4) <= (iVar15))
                        {
                            break;
                        }
                        iVar4 = pLVar8[iVar15];
                        UtilityClass.AddStringLocalData(LocalPlayerData.Type.DIMENSION_SHIFT_MATERIAL_NEW_LIST, iVar4);
                        iVar15 = (iVar15) + (1);
                    }
                }
            }
            else
            {
                pSVar11 = LocalPlayerData.GetString(LocalPlayerData.Type.DIMENSION_SHIFT_MATERIAL_NEW_LIST);
                pCVar12 = new char[1];
                pCVar12[0] = ',';
                pSVar14 = pSVar11.Split(pCVar12);
                iVar4 = pLVar8.Count;
                bVar1 = (bVar1) || ((pSVar14.Length) < (iVar4));
            }
        }
        else
        {
            pLVar8 = this_02[0];
            pSVar11 = LocalPlayerData.GetString(LocalPlayerData.Type.DIMENSION_SHIFT_BORN_NEW_LIST);
            bVar1 = pSVar11.Equals(String.Empty);
            if (bVar1)
            {
                iVar15 = 0;
                while (true)
                {
                    iVar4 = pLVar8.Count;
                    if ((iVar4) <= (iVar15))
                    {
                        break;
                    }
                    iVar4 = pLVar8[iVar15];
                    UtilityClass.AddStringLocalData(LocalPlayerData.Type.DIMENSION_SHIFT_BORN_NEW_LIST, iVar4);
                    iVar15 = (iVar15) + (1);
                }
            }
            pLVar8 = this_02[UI_Dimension_Shift.eTAB.NORMAL_LEGEND];
            pSVar11 = LocalPlayerData.GetString(LocalPlayerData.Type.DIMENSION_SHIFT_NORMAL_NEW_LIST);
            bVar1 = pSVar11.Equals(String.Empty);
            if (bVar1)
            {
                iVar15 = 0;
                while (true)
                {
                    iVar4 = pLVar8.Count;
                    if ((iVar4) <= (iVar15))
                    {
                        break;
                    }
                    iVar4 = pLVar8[iVar15];
                    UtilityClass.AddStringLocalData(LocalPlayerData.Type.DIMENSION_SHIFT_NORMAL_NEW_LIST, iVar4);
                    iVar15 = (iVar15) + (1);
                }
            }
            pLVar8 = this_02[UI_Dimension_Shift.eTAB.MATERIAL_LEGEND];
            pSVar11 = LocalPlayerData.GetString(LocalPlayerData.Type.DIMENSION_SHIFT_MATERIAL_NEW_LIST);
            bVar1 = pSVar11.Equals(String.Empty);
            if (bVar1)
            {
                iVar15 = 0;
                while (true)
                {
                    iVar4 = pLVar8.Count;
                    if ((iVar4) <= (iVar15))
                    {
                        break;
                    }
                    iVar4 = pLVar8[iVar15];
                    UtilityClass.AddStringLocalData(LocalPlayerData.Type.DIMENSION_SHIFT_MATERIAL_NEW_LIST, iVar4);
                    iVar15 = (iVar15) + (1);
                }
            }
            LocalPlayerData.SetData_3(LocalPlayerData.Type.DIMENSION_SHIFT_NORMAL_INDEX, 0);
            LocalPlayerData.SetData_3(LocalPlayerData.Type.DIMENSION_SHIFT_MATERIAL_INDEX, 0);
            bVar1 = false;
        }
        return bVar1;
    }

    public IEnumerator EndCharacterAnimation(ViewPawn pawn)
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;
        bool uVar1;
        ViewPawn pVVar2;

        while (true)
        {
            if ((DKPPOLODFOJ) < (2))
            {
                pVVar2 = pawn;
                DKPPOLODFOJ = -(1);
                uVar1 = pVVar2.IsEndPlayAnimation(EPAWN_ANIMATION_TYPE.IDLE_LOBBY);
                if (!uVar1)
                {
                    HNDLHAEMIJF = null;
                    DKPPOLODFOJ = 1;
                    yield return HNDLHAEMIJF; continue;
                }
                pawn.StartAnimation_Stand();
            }
            yield break;
        }
    }

    public void GotoCharacter(int GJFGDJHLAGM, int PLLDLJHECJA)
    {
        bool bVar1;
        TableManager pTVar2;
        CommonMessageBox this_01;
        string NIALLLEJJJA;
        IEnumerator routine;

        var nValue = GJFGDJHLAGM;
        var nValue2 = PLLDLJHECJA;
        pTVar2 = TableManager.Instance;
        bVar1 = pTVar2.IsBlockedFunctionControl("lobby_character");
        if (!(bVar1))
        {
            this.SetCameraStateMain();
            routine = this.ClickButtomDelay(() =>
            {
                UIManager this_00;
                UPSceneManager this_01;

                this_00 = UIManager.Instance;
                this_00.CreateSubUI(UIManager.eSUB_UI.UI_Block);
                this_01 = UPSceneManager.Instance;
                this_01.BeginFade(() =>
                {
                    bool bVar2;
                    UIManager this_00;
                    UserInfo this_01;
                    LoadingTimeProfiler pLVar3;
                    UI_Char this_02;
                    TableManager this_03;
                    UPSceneManager this_04;

                    this_00 = UIManager.Instance;
                    this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Block);
                    this_01 = UserInfo.Instance;
                    bVar2 = this_01.IsDoingVisit();
                    if (bVar2)
                    {
                        this.CreateMainUI(UIManager.eMAIN_UI.UI_Goodwill_Char);
                        this_04 = UPSceneManager.Instance;
                        if ((this_04) != (null))
                        {
                            this_04.EndFade(null, 0.5f);
                            return;
                        }
                        return;
                    }
                    pLVar3 = LoadingTimeProfiler.Instance;
                    pLVar3.ProfilingLoad("UI_Char Create");
                    this_02 = this.CreateMainUI(UIManager.eMAIN_UI.UI_Char) as UI_Char;
                    this_03 = TableManager.Instance;
                    bVar2 = this_03.IsBlockedFunctionControl("135_7_3");
                    if (!(bVar2))
                    {
                        this_02.GotoContent(nValue, nValue2);
                    }
                    pLVar3 = LoadingTimeProfiler.Instance;
                    pLVar3.ProfilingLoad("UI_Char Create");
                    this_04 = UPSceneManager.Instance;
                    if ((this_04) != (null))
                    {
                        this_04.EndFade(null, 0.5f);
                        return;
                    }
                    return;
                }, 0.1f, false, GameDefine.ELOADING_DESCRIPTION_TYPE.NONE);
                return;
            });
            this.StartCoroutine(routine);
            return;
        }
        this_01 = CommonMessageBox.Instance;
        pTVar2 = TableManager.Instance;
        NIALLLEJJJA = pTVar2.GetDescription("common_msg0052");
        this_01.ShowOk(NIALLLEJJJA, string.Empty, string.Empty, null);
        return;
    }

    public void SetContentsLockAll()
    {
        Shader JELPGGIEKMP;
        TableManager pTVar1;
        ChapterStr GStack_9d0;
        ChapterStr GStack_948;
        ChapterStr GStack_8c0;
        ChapterStr GStack_838;
        ChapterStr GStack_7b0;
        ChapterStr GStack_728;
        ChapterStr GStack_6a0;
        ChapterStr GStack_618;
        ChapterStr GStack_590;
        ChapterStr GStack_508;
        ChapterStr GStack_480;
        ChapterStr GStack_3f8;
        ChapterStr GStack_370;
        ChapterStr GStack_2e8;
        ChapterStr GStack_260;
        ChapterStr GStack_1d8;
        ChapterStr GStack_150;
        ChapterStr GStack_c8;

        JELPGGIEKMP = Shader.Find("UP/01_Bg_LobbyIcon_Grey");
        pTVar1 = TableManager.Instance;
        GStack_c8 = pTVar1.GetChapter(ChapterType.RealTime_PVP, ChapterIndex.None, ComplexType.NONE);
        GStack_150 = GStack_c8;
        this.SetContentsLock(GStack_150, "bg_Arena_icon", JELPGGIEKMP);
        pTVar1 = TableManager.Instance;
        GStack_1d8 = pTVar1.GetChapter(ChapterType.Equipment, ChapterIndex.Chapter1, ComplexType.NONE);
        GStack_260 = GStack_1d8;
        this.SetContentsLock(GStack_260, "bg_Equipment_icon", JELPGGIEKMP);
        pTVar1 = TableManager.Instance;
        GStack_2e8 = pTVar1.GetChapter(ChapterType.PVP, ChapterIndex.None, ComplexType.NONE);
        GStack_370 = GStack_2e8;
        this.SetContentsLock(GStack_370, "bg_Pvp_icon", JELPGGIEKMP);
        pTVar1 = TableManager.Instance;
        GStack_3f8 = pTVar1.GetChapter(ChapterType.Evolution_Material, ChapterIndex.None, ComplexType.NONE);
        GStack_480 = GStack_3f8;
        this.SetContentsLock(GStack_480, "bg_Evolution_icon", JELPGGIEKMP);
        pTVar1 = TableManager.Instance;
        GStack_508 = pTVar1.GetChapter(ChapterType.Cronous, ChapterIndex.None, ComplexType.NORMAL);
        GStack_590 = GStack_508;
        this.SetContentsLock(GStack_590, "bg_Cronous_icon", JELPGGIEKMP);
        pTVar1 = TableManager.Instance;
        GStack_618 = pTVar1.GetChapter(ChapterType.Awaken_Material, ChapterIndex.None, ComplexType.NONE);
        GStack_6a0 = GStack_618;
        this.SetContentsLock(GStack_6a0, "bg_Awaken_icon", JELPGGIEKMP);
        pTVar1 = TableManager.Instance;
        GStack_728 = pTVar1.GetChapter(ChapterType.Week, ChapterIndex.None, ComplexType.NONE);
        GStack_7b0 = GStack_728;
        this.SetContentsLock(GStack_7b0, "bg_Weekly_icon", JELPGGIEKMP);
        pTVar1 = TableManager.Instance;
        GStack_838 = pTVar1.GetChapter(ChapterType.GuildWarStone, ChapterIndex.None, ComplexType.NONE);
        GStack_8c0 = GStack_838;
        this.SetContentsLock(GStack_8c0, "bg_Guild_icon", JELPGGIEKMP);
        pTVar1 = TableManager.Instance;
        GStack_948 = pTVar1.GetChapter(ChapterType.World_Boss, ChapterIndex.None, ComplexType.NONE);
        GStack_9d0 = GStack_948;
        this.SetContentsLock(GStack_9d0, "bg_WorldBoss_icon", JELPGGIEKMP);
        return;
    }

    public void ShowObejctChangeContent(bool AIKAHPGFFEC)
    {
        bool bVar2;
        GameObject pGVar3;
        UserInfo this_00;
        UIManager this_01;
        UI_ChatBar this_02;
        Transform pTVar4;

        pGVar3 = this.IJCPEGGIHBN.gameObject;
        pGVar3.SetActive(!(AIKAHPGFFEC));
        pGVar3 = this.HGKOFICMBNI.gameObject;
        if (AIKAHPGFFEC)
        {
            bVar2 = false;
        }
        else
        {
            this_00 = UserInfo.Instance;
            bVar2 = this_00.IsDoingVisit();
            bVar2 = !bVar2;
        }
        pGVar3.SetActive(bVar2);
        pGVar3 = this.ANMOAOKEKKJ.gameObject;
        pGVar3.SetActive(false);
        pGVar3 = this.EELPIMNJPJB.gameObject;
        pGVar3.SetActive(!(AIKAHPGFFEC));
        this_01 = UIManager.Instance;
        this_02 = this_01.GetSubUI(UIManager.eSUB_UI.UI_ChatBar) as UI_ChatBar;
        if (AIKAHPGFFEC)
        {
            pTVar4 = this.transform;
            pTVar4 = pTVar4.Find("Group_Btn_Chat");
        }
        else
        {
            pTVar4 = this.EELPIMNJPJB.transform;
        }
        if ((this_02) != (null))
        {
            this_02.Init_1(pTVar4, UI_ChatBar.eCHAT_TYPE.TYPE_A);
            return;
        }
    }

    public void ClickGoods(int FGNBLEPEEJI)
    {
        bool bVar1;
        TableManager pTVar2;
        CommonMessageBox this_01;
        string NIALLLEJJJA;

        var nIndex = FGNBLEPEEJI;
        pTVar2 = TableManager.Instance;
        bVar1 = pTVar2.IsBlockedFunctionControl("lobby_goods");
        if (!(bVar1))
        {
            this.ClickBackground();
            HiveV4Info.LoadIapV4ShopInfoInHive(() =>
            {
                GameDefine.EDISPLAY_PRODUCT_DISPLAY_TYPE GVar2;
                UI_Limitedgoods pOVar3;
                UIManager pUVar4;
                UI_Limitedgoods_Levelup object_00;

                switch (nIndex)
                {
                    case 0:
                        pUVar4 = UIManager.Instance;
                        pOVar3 = pUVar4.CreateSubUI(UIManager.eSUB_UI.UI_Limitedgoods) as UI_Limitedgoods;
                        GVar2 = this.GetLobbyRecommendDisplayType();
                        break;
                    case 1:
                        pUVar4 = UIManager.Instance;
                        pOVar3 = pUVar4.CreateSubUI(UIManager.eSUB_UI.UI_Limitedgoods) as UI_Limitedgoods;
                        GVar2 = GameDefine.EDISPLAY_PRODUCT_DISPLAY_TYPE.LobbyLimited;
                        break;
                    case 2:
                        pUVar4 = UIManager.Instance;
                        pOVar3 = pUVar4.CreateSubUI(UIManager.eSUB_UI.UI_Limitedgoods) as UI_Limitedgoods;
                        GVar2 = GameDefine.EDISPLAY_PRODUCT_DISPLAY_TYPE.LobbyMonth;
                        break;
                    case 3:
                        pUVar4 = UIManager.Instance;
                        pOVar3 = pUVar4.CreateSubUI(UIManager.eSUB_UI.UI_Limitedgoods) as UI_Limitedgoods;
                        GVar2 = GameDefine.EDISPLAY_PRODUCT_DISPLAY_TYPE.LoobbyWeek;
                        break;
                    case 4:
                        pUVar4 = UIManager.Instance;
                        object_00 = pUVar4.CreateSubUI(UIManager.eSUB_UI.UI_Limitedgoods_Levelup) as UI_Limitedgoods_Levelup;
                        object_00.Set();
                        return;
                    default:
                        return;
                }
                pOVar3.Set((int)GVar2, 0, false, null);
                return;
            }, () =>
            {
                CommonMessageBox this_00;
                TableManager pTVar1;
                string NIALLLEJJJA;
                string AHFAENKFOJE;
                string AACDGMKJPIM;

                this_00 = CommonMessageBox.Instance;
                pTVar1 = TableManager.Instance;
                NIALLLEJJJA = pTVar1.GetDescription("shop0052");
                AACDGMKJPIM = String.Empty;
                pTVar1 = TableManager.Instance;
                AHFAENKFOJE = pTVar1.GetDescription("common0003");
                this_00.ShowOk(NIALLLEJJJA, AACDGMKJPIM, AHFAENKFOJE, null);
                return;
            });
            return;
        }
        this_01 = CommonMessageBox.Instance;
        pTVar2 = TableManager.Instance;
        NIALLLEJJJA = pTVar2.GetDescription("common_msg0052");
        this_01.ShowOk(NIALLLEJJJA, string.Empty, string.Empty, null);
        return;
    }

    public void SetContentsLock(ChapterStr PLGDHFBAGMJ, string OIFPGFCPBOF, Shader JELPGGIEKMP)
    {
        bool bVar1;
        Transform pTVar2;
        string n;
        GameObject pGVar3;
        Animator pUVar4;
        Material pMVar5;
        SkinnedMeshRenderer[] pUVar6;
        UI_Lobby_Chapter this_00;
        int uVar8;
        ChapterStr GStack_160;

        this_00 = this.MOHEOPJHGLC;
        var auStack_d8 = PLGDHFBAGMJ;
        GStack_160 = auStack_d8;
        bVar1 = this_00.IsOpen_Contents(GStack_160);
        if (!(bVar1))
        {
            pTVar2 = this.NPKIGFILGFK.transform;
            n = UtilityClass.StrFormat("group_3d_contents/{0}", OIFPGFCPBOF);
            pTVar2 = pTVar2.Find(n);
            pGVar3 = pTVar2.gameObject;
            pUVar4 = pGVar3.GetComponent<Animator>();
            bVar1 = pUVar4 != null;
            if (bVar1)
            {
                pUVar4 = pGVar3.GetComponent<Animator>();
                pUVar4.Play("Base Layer.none");
            }
            var pUVar4_1 = pGVar3.GetComponent<MeshRenderer>();
            bVar1 = pUVar4_1 != null;
            if (bVar1)
            {
                pUVar4_1 = pGVar3.GetComponent<MeshRenderer>();
                pMVar5 = pUVar4_1.material;
                pMVar5.shader = JELPGGIEKMP;
            }
            pTVar2 = pGVar3.transform;
            pUVar6 = pTVar2.GetComponentsInChildren<SkinnedMeshRenderer>();
            uVar8 = 0;
            while (true)
            {
                if ((pUVar6.Length) <= (uVar8))
                {
                    break;
                }
                pMVar5 = pUVar6[uVar8].material;
                pMVar5.shader = JELPGGIEKMP;
                uVar8 = (uVar8) + (1);
            }
            pTVar2 = pGVar3.transform;
            pTVar2 = pTVar2.Find("fx");
            bVar1 = pTVar2 != null;
            if (bVar1)
            {
                pGVar3 = pTVar2.gameObject;
                UtilityClass.SetActiveSafe(pGVar3, false);
            }
        }
        return;
    }

    public bool CheckFlick()
    {
        bool bVar2;
        eSUB_UI iVar3;
        UserInfo this_00;
        UPTutorialManager this_01;
        UIManager pUVar4;
        BaseSubUI x;
        UI_Fading this_02;
        Dictionary<eSUB_UI, BaseSubUI> this_03;
        bool uVar5;
        string this_04;
        UnityEngine.Object pOVar8;
        Component pCVar9;
        GameObject this_05;
        UI_Lobby_BackGroundCameraScroll x_00;

        x_00 = this.GBFBPPKBNHO;
        bVar2 = x_00 != null;
        if (bVar2)
        {
            bVar2 = this.GBFBPPKBNHO.IsAbleFlick();
            if (!(bVar2))
            {
                return false;
            }
        }
        this_00 = UserInfo.Instance;
        bVar2 = this_00.IsDoingVisit();
        if (!(bVar2))
        {
            this_01 = UPTutorialManager.Instance;
            bVar2 = this_01.IsRunning;
            if (!(bVar2))
            {
                pUVar4 = UIManager.Instance;
                x = pUVar4.GetSubUI(UIManager.eSUB_UI.UI_Fading);
                bVar2 = x != null;
                if (bVar2)
                {
                    pUVar4 = UIManager.Instance;
                    this_02 = pUVar4.GetSubUI(UIManager.eSUB_UI.UI_Fading) as UI_Fading;
                    bVar2 = this_02.IsRunning;
                    if (bVar2)
                    {
                        return false;
                    }
                }
                pUVar4 = UIManager.Instance;
                this_03 = pUVar4.GetSubUIDictionary();
                var auStack_d0 = this_03.GetEnumerator();
                var pDStack_90 = auStack_d0;
                uVar5 = pDStack_90.MoveNext();
                do
                {
                    if (!uVar5)
                    {
                        bVar2 = this.GMEIIKOGMFO.IsDragingScrollView();
                        return !(bVar2);
                    }
                    var auStack_a0 = pDStack_90.Current;
                    iVar3 = auStack_a0.Key;
                    if ((iVar3) != (0))
                    {
                        if ((iVar3) != eSUB_UI.UI_ChatBar)
                        {
                            if ((iVar3) != eSUB_UI.UI_Tutorial)
                            {
                                if ((iVar3) != eSUB_UI.UI_Fade)
                                {
                                    if ((iVar3) != eSUB_UI.UI_Fading)
                                    {
                                        if ((iVar3) != eSUB_UI.UI_GMSNotice)
                                        {
                                            if ((iVar3) != eSUB_UI.UI_Popup_Reward_Simple)
                                            {
                                                var uStack_a4 = auStack_a0.Key;
                                                this_04 = uStack_a4.ToString();
                                                bVar2 = this_04.Contains("UI_Profiler_");
                                                if (!(bVar2))
                                                {
                                                    pOVar8 = auStack_a0.Value;
                                                    bVar2 = pOVar8 != null;
                                                    if (bVar2)
                                                    {
                                                        pCVar9 = auStack_a0.Value;
                                                        pOVar8 = pCVar9.gameObject;
                                                        bVar2 = pOVar8 != null;
                                                        if (bVar2)
                                                        {
                                                            this_05 = pCVar9.gameObject;
                                                            bVar2 = this_05.activeSelf;
                                                            if (bVar2)
                                                            {
                                                                return false;
                                                            }
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                    uVar5 = pDStack_90.MoveNext();
                } while (true);
            }
        }
        return false;
    }

    public GameObject Get3DResObj()
    {
        return this.KBDNFGHPPHO;
    }

    public void OnLeftMouse(Vector3 AOBHAHKJLNJ)
    {
        bool bVar1;
        int iVar2;
        UserInfo this_00;
        float fVar3;
        float fVar4;
        float fVar5;
        float fStack_44;

        fStack_44 = AOBHAHKJLNJ.magnitude;
        bVar1 = Inlined.CompareFloat(fStack_44, 0.0f);
        if (!(bVar1))
        {
            iVar2 = Screen.height;
            fVar4 = this.KEIAEFOPMNP.y;
            this_00 = UserInfo.Instance;
            fVar3 = this_00.Drag_Check_Gap;
            if ((fVar3) < ((iVar2) - (fVar4)))
            {
                fVar4 = (AOBHAHKJLNJ.y) - (this.KEIAEFOPMNP.y);
                var v = fVar4;
                fVar3 = Time.realtimeSinceStartup;
                fVar5 = this.GPPDCAOMAPI;
                UIUtilityClass.CheckFlickMotion((fVar3) - (fVar5), Mathf.Abs(fVar4), () => this.TransformView(v < 0.0f));
            }
        }
        return;
    }

    public void LimitedgoodsSetting()
    {
        bool bVar1;
        GameDefine.EDISPLAY_PRODUCT_DISPLAY_TYPE GVar2;
        int iVar3;
        TableManager pTVar4;
        List<DisplayProductStr> pLVar5;
        UserInfo pUVar7;
        GameObject pGVar8;
        List<ShopStr> pLVar9;
        string pSVar10;
        string value;
        object[] args;
        UIButton[] pUVar12;
        UIButton pUVar13;
        DateTime DStack_48;

        pTVar4 = TableManager.Instance;
        pLVar5 = pTVar4.GetUnSortedDisplayProductList();
        pUVar12 = this.GMFAJJAPHBJ;
        pUVar13 = pUVar12[0];
        bVar1 = pUVar13 != null;
        if (bVar1)
        {
            pUVar7 = UserInfo.Instance;
            bVar1 = pUVar7.IsDoingVisit();
            if (!(bVar1))
            {
                GVar2 = this.GetLobbyRecommendDisplayType();
                // GVar2
                pLVar5 = pLVar5.FindAll((LGMPNDOONNL) => (EDISPLAY_PRODUCT_DISPLAY_TYPE) LGMPNDOONNL.mType == GVar2);
                iVar3 = pLVar5.Count;
                pUVar12 = this.GMFAJJAPHBJ;
                pGVar8 = pUVar12[0].gameObject;
                UtilityClass.SetActiveSafe(pGVar8, (0) < (iVar3));
            }
        }
        pUVar12 = this.GMFAJJAPHBJ;
        pUVar13 = pUVar12[1];
        bVar1 = pUVar13 != null;
        if (bVar1)
        {
            pUVar7 = UserInfo.Instance;
            bVar1 = pUVar7.IsDoingVisit();
            if (!(bVar1))
            {
                pUVar12 = this.GMFAJJAPHBJ;
                pGVar8 = pUVar12[1].gameObject;
                UtilityClass.SetActiveSafe(pGVar8, false);
            }
        }
        pUVar12 = this.GMFAJJAPHBJ;
        pUVar13 = pUVar12[2];
        bVar1 = pUVar13 != null;
        if (bVar1)
        {
            pUVar7 = UserInfo.Instance;
            bVar1 = pUVar7.IsDoingVisit();
            if (!(bVar1))
            {
                pUVar12 = this.GMFAJJAPHBJ;
                pGVar8 = pUVar12[2].gameObject;
                UtilityClass.SetActiveSafe(pGVar8, false);
            }
        }
        pUVar12 = this.GMFAJJAPHBJ;
        pUVar13 = pUVar12[3];
        bVar1 = pUVar13 != null;
        if (bVar1)
        {
            pUVar7 = UserInfo.Instance;
            bVar1 = pUVar7.IsDoingVisit();
            if (!(bVar1))
            {
                pUVar12 = this.GMFAJJAPHBJ;
                pGVar8 = pUVar12[3].gameObject;
                UtilityClass.SetActiveSafe(pGVar8, false);
            }
        }
        pUVar12 = this.GMFAJJAPHBJ;
        pUVar13 = pUVar12[4];
        bVar1 = pUVar13 != null;
        if (bVar1)
        {
            pUVar7 = UserInfo.Instance;
            bVar1 = pUVar7.IsDoingVisit();
            if (!(bVar1))
            {
                pTVar4 = TableManager.Instance;
                pLVar9 = pTVar4.GetShopDisplayTable(GameDefine.Shop_Type.Levelup, GameDefine.Shop_Tab_Tmp.None);
                iVar3 = pLVar9.Count;
                pUVar12 = this.GMFAJJAPHBJ;
                pGVar8 = pUVar12[4].gameObject;
                UtilityClass.SetActiveSafe(pGVar8, (0) < (iVar3));
            }
        }
        pGVar8 = this.JJDIPEAOGPL.gameObject;
        UtilityClass.SetActiveSafe(pGVar8, true);
        pSVar10 = LocalPlayerData.GetString(LocalPlayerData.Type.EVENT_SHOP_BADGE);
        bVar1 = pSVar10.Equals(String.Empty);
        if (bVar1)
        {
            bVar1 = true;
        }
        else
        {
            DStack_48 = ServerTimeInfo.GetServerCurrentTime(true);
            var uStack_54 = Inlined.FUN_013a5854(DStack_48);
            value = Inlined.FUN_024e61d4(uStack_54);
            bVar1 = pSVar10.Equals(value);
            bVar1 = !(bVar1);
        }
        pGVar8 = this.PLCFNBKIIJN;
        UtilityClass.SetActiveSafe(pGVar8, bVar1);
        pTVar4 = TableManager.Instance;
        pLVar9 = pTVar4.GetShopTable_1(GameDefine.Shop_Type.Event);
        iVar3 = pLVar9.Count;
        if ((iVar3) == (0))
        {
            args = Array.Empty<object>();
            pSVar10 = string.Format("no product in shop table", args);
            LogClass.DebugLog(pSVar10, LogClass.EDEBUG_CATEGORY.DEBUG_NONE, 0, null);
            pGVar8 = this.JJDIPEAOGPL.gameObject;
            UtilityClass.SetActiveSafe(pGVar8, false);
        }
        this.RepositionLeftButton();
        return;
    }

    public void ClickChallenge()
    {
        bool bVar1;
        TableManager pTVar2;
        CommonMessageBox this_00;
        string NIALLLEJJJA;
        UPSceneManager this_01;

        pTVar2 = TableManager.Instance;
        bVar1 = pTVar2.IsBlockedFunctionControl("lobby_challenge");
        if (bVar1)
        {
            this_00 = CommonMessageBox.Instance;
            pTVar2 = TableManager.Instance;
            NIALLLEJJJA = pTVar2.GetDescription("common_msg0052");
            this_00.ShowOk(NIALLLEJJJA, string.Empty, string.Empty, null);
            return;
        }
        this_01 = UPSceneManager.Instance;
        this_01.BeginFade(() =>
        {
            bool bVar2;
            UIManager this_00;
            UI_Achievement this_01;
            UPSceneManager this_02;

            this_00 = UIManager.Instance;
            this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Achievement) as UI_Achievement;
            bVar2 = this_01 != null;
            if (bVar2)
            {
                this_01.Open(Quest.Enum.WorkType.TimeLimited);
            }
            this_02 = UPSceneManager.Instance;
            if ((this_02) != (null))
            {
                this_02.EndFade(null, 0.5f);
                return;
            }
        }, 0.1f, false, GameDefine.ELOADING_DESCRIPTION_TYPE.NONE);
        return;
    }

    public void ClickMainQuest()
    {
        bool bVar1;
        TableManager pTVar2;
        CommonMessageBox this_00;
        string NIALLLEJJJA;
        UPSceneManager this_01;

        pTVar2 = TableManager.Instance;
        bVar1 = pTVar2.IsBlockedFunctionControl("lobby_MainQuest");
        if (bVar1)
        {
            this_00 = CommonMessageBox.Instance;
            pTVar2 = TableManager.Instance;
            NIALLLEJJJA = pTVar2.GetDescription("common_msg0052");
            this_00.ShowOk(NIALLLEJJJA, string.Empty, string.Empty, null);
            return;
        }
        this_01 = UPSceneManager.Instance;
        this_01.BeginFade(() =>
        {
            UIManager this_00;
            UPSceneManager this_01;

            this_00 = UIManager.Instance;
            this_00.CreateSubUI(UIManager.eSUB_UI.UI_MainQuest);
            this_01 = UPSceneManager.Instance;
            this_01.EndFade(null, 0.5f);
            return;
        }, 0.1f, false, GameDefine.ELOADING_DESCRIPTION_TYPE.NONE);
        return;
    }

    public void ClickUniqueShop()
    {
        bool bVar1;
        TableManager pTVar2;
        CommonMessageBox this_00;
        string NIALLLEJJJA;
        UPSceneManager this_01;

        pTVar2 = TableManager.Instance;
        bVar1 = pTVar2.IsBlockedFunctionControlIntString("PVPDetail", "Shop");
        if (bVar1)
        {
            this_00 = CommonMessageBox.Instance;
            pTVar2 = TableManager.Instance;
            NIALLLEJJJA = pTVar2.GetDescription("common_msg0052");
            this_00.ShowOk(NIALLLEJJJA, string.Empty, string.Empty, null);
            return;
        }
        this_01 = UPSceneManager.Instance;
        this_01.BeginFade(() =>
        {
            UIManager this_00;
            UI_Shop_Honor this_01;

            this_00 = UIManager.Instance;
            this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Shop_Honor) as UI_Shop_Honor;
            this_01.Set(UI_Shop_Honor.eTYPE.SOUL_STONE, null);
            return;
        }, 0.1f, false, GameDefine.ELOADING_DESCRIPTION_TYPE.NONE);
        return;
    }

    public void SetLobbyBackGroundActive(bool POCNBNHDDBG)
    {
        GameObject this_00;
        this_00 = this.FANEEJGAMAC.gameObject;
        this_00.SetActive(POCNBNHDDBG);
        return;
    }

    public void ClickEvent()
    {
        bool bVar1;
        TableManager pTVar2;
        CommonMessageBox this_00;
        string NIALLLEJJJA;
        UIManager this_01;

        pTVar2 = TableManager.Instance;
        bVar1 = pTVar2.IsBlockedFunctionControl("lobby_event");
        if (!(bVar1))
        {
            this_01 = UIManager.Instance;
            this_01.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Event);
            return;
        }
        this_00 = CommonMessageBox.Instance;
        pTVar2 = TableManager.Instance;
        NIALLLEJJJA = pTVar2.GetDescription("common_msg0052");
        this_00.ShowOk(NIALLLEJJJA, string.Empty, string.Empty, null);
        return;
    }

    public void GoCombinationScene()
    {
        UPSceneManager this_00;

        this_00 = UPSceneManager.Instance;
        this_00.BeginFade(() =>
        {
            UIManager this_00;
            UPSceneManager this_01;

            this_00 = UIManager.Instance;
            this_00.CreateMainUI(UIManager.eMAIN_UI.UI_Combination);
            this_01 = UPSceneManager.Instance;
            this_01.EndFade(null, 0.5f);
            return;
        }, 0.1f, false, GameDefine.ELOADING_DESCRIPTION_TYPE.NONE);
        return;
    }

    public bool GetGroupMainActive()
    {
        bool bVar1;
        bVar1 = this.LIJBKGEJJBP.activeSelf;
        return bVar1;
    }

    public UI_Lobby_RightButtons GetRightButtons()
    {
        return this.GMEIIKOGMFO;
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
        pTVar4 = pTVar4.Find("Group_Btn_Chat");
        if ((this_00) != (null))
        {
            this_00.Init_1(pTVar4, UI_ChatBar.eCHAT_TYPE.TYPE_A);
            return;
        }
    }

    public void PlayVFXTutorial(bool PDDAFEAEAKA)
    {
        bool bVar1;
        GameInfo this_00;
        Transform pTVar2;
        TweenScale pUVar3;
        TweenAlpha pUVar4;
        GameObject pGVar5;
        GameObject x;

        pGVar5 = this.FEGDKBDAPII;
        if (PDDAFEAEAKA)
        {
            bVar1 = false;
        }
        else
        {
            this_00 = GameInfo.Instance;
            bVar1 = this_00.IsClearedStage(this.NPCIEIPAICK, true);
            bVar1 = !bVar1;
        }
        pGVar5.SetActive(bVar1);
        pGVar5 = this.GDOECNAGGFK;
        UtilityClass.SetActiveSafe(pGVar5, PDDAFEAEAKA);
        x = this.GDOECNAGGFK;
        bVar1 = x != null;
        if ((!(bVar1)) || (!(PDDAFEAEAKA)))
        {
            return;
        }
        pGVar5 = this.GDOECNAGGFK;
        UtilityClass.SetActiveSafe(pGVar5, true);
        pTVar2 = this.GDOECNAGGFK.transform;
        pTVar2 = pTVar2.Find("Brim_Ring_Quest");
        pUVar3 = pTVar2.GetComponent<TweenScale>();
        pTVar2 = this.GDOECNAGGFK.transform;
        pTVar2 = pTVar2.Find("Brim_Ring_Quest");
        pUVar4 = pTVar2.GetComponent<TweenAlpha>();
        pUVar3.delay = 0.25f;
        pUVar3.duration = 0.35f;
        pUVar3.ignoreTimeScale = true;
        pUVar3.ResetToBeginning();
        pUVar3.PlayForward();
        pUVar4.delay = 0.25f;
        pUVar4.duration = 0.35f;
        pUVar4.ignoreTimeScale = true;
        pUVar4.ResetToBeginning();
        pUVar4.PlayForward();
        pTVar2 = this.GDOECNAGGFK.transform;
        pTVar2 = pTVar2.Find("Brim_Ring_Challenge");
        pUVar3 = pTVar2.GetComponent<TweenScale>();
        pTVar2 = this.GDOECNAGGFK.transform;
        pTVar2 = pTVar2.Find("Brim_Ring_Challenge");
        pUVar4 = pTVar2.GetComponent<TweenAlpha>();
        if ((pUVar3) != (null))
        {
            pUVar3.delay = 0.75f;
            pUVar3.duration = 0.35f;
            pUVar3.ignoreTimeScale = true;
            pUVar3.ResetToBeginning();
            pUVar3.PlayForward();
            if ((pUVar4) != (null))
            {
                pUVar4.delay = 0.75f;
                pUVar4.duration = 0.35f;
                pUVar4.ignoreTimeScale = true;
                pUVar4.ResetToBeginning();
                pUVar4.PlayForward();
                return;
            }
        }
    }

    public void OnLeftMouseDown(Vector3 AOBHAHKJLNJ)
    {
        float fVar1;

        this.KEIAEFOPMNP.x = AOBHAHKJLNJ.x;
        this.KEIAEFOPMNP.y = AOBHAHKJLNJ.y;
        this.KEIAEFOPMNP.z = AOBHAHKJLNJ.z;
        fVar1 = Time.realtimeSinceStartup;
        this.GPPDCAOMAPI = fVar1;
        return;
    }
}