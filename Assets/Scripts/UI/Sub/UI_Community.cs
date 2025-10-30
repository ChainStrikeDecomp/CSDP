using hive;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[CanBack]
public class UI_Community : BaseSubUI
{
    private Transform JJMOAMBLDHO;
    private UIToggle[] AFLFIPOJLAL;
    private List<TCPDefine.UserChatInfo> EIJAOAPKOMM;
    private eSTATE LLADDCOAGMM;
    private bool CMPEDCFMDKB;
    private Dictionary<int, Badge> AAFHGEOMINI;
    private int _DHALHOEJPIE_k__BackingField;
    private bool _GMMJGGMIGPD_k__BackingField;
    private GameObject DGOJPNCMNIG;
    private UIToggle[] MMDOFCILFOK;
    private GameObject JFLNGBGNJPD;
    private UILabel EKENJPACAOP;
    private UILabel AHGBIBAHMNK;
    private UIButton FNJGHIMMJEG;
    private UIButton OCFDOAADMJO;
    private GameObject[] MKKNJEDONGO;
    private UI_UPGridReuse GDMEKFFJOAA;
    private UI_UPScrollViewReuse DIDNKBHHCMB;
    private UI_UPGridReuse AELBJPMNBHC;
    private UI_UPScrollViewReuse PIHEMAJDMCE;
    private GameObject GDNDEKDPGNB;
    private GameObject HIDCLCOHODB;
    private UIButton HOFLGIHLFDL;
    private GameObject NGOKIIJKOCE;
    private GameObject PGDEDDEPGGH;
    private GameObject LDINDNOOGAH;
    private UILabel IBEDGFHOEAL;
    private GameObject ALFKNFILEHI;
    private GameObject EDOEFPLHJFC;
    private UILabel ENPDDGFKFKH;
    private UIButton MGLDBILLOHB;
    private UI_UPGridReuse MHNNLBDCPMF;
    private UI_UPScrollViewReuse LEFIAHDOIBG;
    private List<GameDefine.FriendObj> FEEGLJLGLFF;
    public List<bool> mFriendChoose;
    private List<GameDefine.FriendObj> ECFHOCLONKF;
    private List<GameDefine.FriendObj> KCCNECNANKH;
    private List<GameDefine.FriendObj> DEIAHGHJMEO;
    public List<long> mFriendToggleUserIdList;
    private List<AppInvitationCampaign> PIFFJINAEDH;
    private Dictionary<FriendTabType, Badge> PPCGPENFFNM;
    private GameObject DFNFNIJOFAJ;
    private GameObject[] JIGHLHDOEPK;
    private UIToggle[] MEEODJAKBBB;
    private UIGrid IPFINIBDGCB;
    private GameObject KIAPMAJPLID;
    private GameObject CAADPLLLGFH;
    private GameObject PMJGGAFHGED;
    private GameObject MCMIFAKPBGC;
    private GameObject JHPDDCGDPJJ;
    private UI_UPGridReuse OJJIMNJFOIB;
    private UI_GuildEmblem FKIBBJIIDFN;
    private UIButton BOKHCJBIIOD;
    private UIButton MFGDBACBDKO;
    private UIInput MDFPALKJCBC;
    private UIInput KGNJBMNBACF;
    private GameObject ELFJLMOALPA;
    private GameObject JCEKOPPOGMG;
    private UILabel EKDIPCDNPPO;
    private UI_GuildEmblem KCCIFKADEKC;
    private UILabel CCBCGCDLMCC;
    private UILabel NJKNPEDHPDN;
    private UIButton ADAKPBPNFMD;
    private UIButton IKLBKIJPKGI;
    private UILabel AILCAAAPKAC;
    private UILabel FKLCIANKGHO;
    private UIInput IPOHIBJOKMB;
    private UIInput NKNJHFBAHAM;
    private GameObject HKBNIKJIJKK;
    private GameObject CCBEBOPGOIN;
    private GameDefine.GuildInfoObj GHKIFDPPMCA;
    private List<GameDefine.GuildUserObj> IHHKEJKJMKA;
    private List<GameDefine.GuildUserObj> CDJNDEMMEMK;
    private List<TCPDefine.UserChatInfo> GMGMMGGFPFB;
    public List<bool> mGuildChoose;
    private UILabel KPCDMMJCAMI;
    private UILabel MIFDMOJOKDA;
    private GameObject ABIKPOIHMIH;
    private UILabel EAIOMHDOBDM;
    private GameObject JMHDBJEFJAN;
    private GameObject JNKNNLEHOMA;
    private UILabel AJOBBKGJPEB;
    private GameObject DLFAFCBBIGG;
    private UILabel JHGAPOEELLJ;
    private UILabel COHGONPEMIJ;
    private GameObject NOGOMJKJIFP;
    private UI_UPGridReuse IMHCHJNKGLC;
    private UILabel DMOJGPGJDJL;
    private UILabel PMAGNPIOFOF;
    private UIButton JNHBEFLMNNE;
    private UIButton HOCHIOPGGGG;
    private UI_UPGridReuse BFEIKAGBGFK;
    private UIButton MPFJNCKFEEM;
    private UIButton IDAFJAMNMFK;
    private UIButton FPJIICFIMCP;
    private UIButton OADMKPDPMFN;
    private Badge KLNEEHFPKGG;
    private GameObject EMHPFANCDHN;
    private eGUILD_JOIN_TYPE LBNEBPECGBO;
    private eGUILD_JOIN_TYPE LEMGFPIELOK;
    private UIToggle NHEKEPEEIBM;
    private UIToggle EPLLMECOHEI;
    private UIToggle BACIKMFMFOA;
    private UIToggle FEGHKHPFEEC;
    private bool CKMFPCKNGGG;
    private bool AGMOOGKBGGJ;
    private GameObject KGLDBLIGHNE;

    public enum eSTATE
    {
        NONE = -1,
        FRIEND = 0,
        GUILD = 1
    }

    private struct Badge
    {
        public GameObject mGoCheck;
    }

    public enum FriendTabType
    {
        FriendList = 0,
        ReceiveRequest = 1,
        AddFriend = 2,
        InviteFriend = 3
    }

    public enum GuildTabType
    {
        SearchBefore = 0,
        Make = 1,
        Info = 2,
        Receive = 3,
        Member = 4,
        SearchAfter = 5
    }

    public enum eGUILD_JOIN_TYPE
    {
        NONE = 0,
        APPLY = 1,
        DIRECTLY = 2
    }

    public override void Awake()
    {
        throw new NotImplementedException();
    }

    public override void CustomBackFunction()
    {
        throw new NotImplementedException();
    }

    private void Update()
    {
        throw new NotImplementedException();
    }

    public UI_Community()
    {
        Dictionary<int, Badge> this_00;
        List<GameDefine.FriendObj> pLVar1;
        List<bool> pLVar2;
        List<long> this_01;
        List<AppInvitationCampaign> this_02;
        Dictionary<FriendTabType, Badge> this_03;
        List<GameDefine.GuildUserObj> pLVar3;

        this.LLADDCOAGMM = eSTATE.NONE;
        this_00 = new();
        this.AAFHGEOMINI = this_00;
        pLVar1 = new();
        this.FEEGLJLGLFF = pLVar1;
        pLVar2 = new();
        this.mFriendChoose = pLVar2;
        pLVar1 = new();
        this.ECFHOCLONKF = pLVar1;
        pLVar1 = new();
        this.KCCNECNANKH = pLVar1;
        pLVar1 = new();
        this.DEIAHGHJMEO = pLVar1;
        this_01 = new();
        this.mFriendToggleUserIdList = this_01;
        this_02 = new();
        this.PIFFJINAEDH = this_02;
        this_03 = new();
        this.PPCGPENFFNM = this_03;
        pLVar3 = new();
        this.IHHKEJKJMKA = pLVar3;
        pLVar3 = new();
        this.CDJNDEMMEMK = pLVar3;
        pLVar2 = new();
        this.mGuildChoose = pLVar2;
        this.LBNEBPECGBO = eGUILD_JOIN_TYPE.APPLY;
        this.LEMGFPIELOK = eGUILD_JOIN_TYPE.APPLY;
    }

    public void SetGuildToggle()
    {
        UIToggle[] pUVar2;

        pUVar2 = this.AFLFIPOJLAL;
        pUVar2[1].Set(true, true);
        this.ToggleTopGuild();
        return;
    }

    public void ToggleTopGuild()
    {
        int BEHCDJMPLOH;
        bool bVar1;
        UserInfo pUVar2;
        NetworkManager this_00;
        HttpData_GetRecommendGuildInfo this_01;
        Action<Transform> this_02;
        GameObject pGVar4;
        UIGrid pUVar5;
        GameObject[] pGVar6;
        UIToggle[] pUVar7;
        GameDefine.GuildUserObj GStack_c8;

        pUVar2 = UserInfo.Instance;
        GStack_c8 = pUVar2.mGuildUserInfo;
        pUVar7 = this.AFLFIPOJLAL;
        pGVar4 = this.DFNFNIJOFAJ;
        bVar1 = pUVar7[1].value;
        UtilityClass.SetActiveSafe(pGVar4, bVar1);
        pUVar7 = this.AFLFIPOJLAL;
        pGVar4 = this.DGOJPNCMNIG;
        bVar1 = pUVar7[0].value;
        UtilityClass.SetActiveSafe(pGVar4, bVar1);
        pUVar7 = this.AFLFIPOJLAL;
        bVar1 = pUVar7[1].value;
        if (bVar1)
        {
            pGVar4 = this.DGOJPNCMNIG;
            UtilityClass.SetActiveSafe(pGVar4, false);
            UtilityClass.SetActiveSafe(this.JFLNGBGNJPD, false);
            UtilityClass.SetActiveSafe(this.EDOEFPLHJFC, false);
            pUVar7 = this.MEEODJAKBBB;
            pGVar4 = pUVar7[3].gameObject;
            if ((GStack_c8.mGuildUID) == (0))
            {
                bVar1 = true;
            }
            else
            {
                pUVar2 = UserInfo.Instance;
                GStack_c8 = pUVar2.mGuildUserInfo;
                bVar1 = (GStack_c8.mGrade) != (3);
            }
            UtilityClass.SetActiveSafe(pGVar4, bVar1);
            this.IPFINIBDGCB.repositionNow = true;
            pUVar5 = this.IPFINIBDGCB;
            pUVar5.Reposition();
            pGVar6 = this.JIGHLHDOEPK;
            UtilityClass.SetActiveSafe(pGVar6[0], (GStack_c8.mGuildUID) == (0));
            pGVar6 = this.JIGHLHDOEPK;
            UtilityClass.SetActiveSafe(pGVar6[1], (GStack_c8.mGuildUID) != (0));
            pUVar7 = this.MEEODJAKBBB;
            if ((GStack_c8.mGuildUID) == (0))
            {
                pUVar7[0].Set(true, true);
                this_00 = NetworkManager.Instance;
                BEHCDJMPLOH = this._DHALHOEJPIE_k__BackingField;
                this_01 = new(BEHCDJMPLOH);
                this_00.SendPacket<HttpData_GetRecommendGuildInfo>(this_01, (KPKFOPLHEJN) =>
                {
                    bool bVar1;
                    GameInfo pGVar2;
                    UserInfo this_00;
                    UPSceneManager this_01;

                    pGVar2 = GameInfo.Instance;
                    pGVar2.SetGuildRequestList(KPKFOPLHEJN);
                    pGVar2 = GameInfo.Instance;
                    pGVar2.SetGuildRecommendList(KPKFOPLHEJN);
                    this_00 = UserInfo.Instance;
                    this_00.GuildJoinCheckAndShow(KPKFOPLHEJN);
                    if ((this.CMPEDCFMDKB) == (false))
                    {
                        bVar1 = this != null;
                        if (bVar1)
                        {
                            this.ToggleGuildSearch();
                        }
                    }
                    this.CMPEDCFMDKB = false;
                    this_01 = UPSceneManager.Instance;
                    this_01.EndFade(null, 0.5f);
                    return;
                }, false);
            }
            else
            {
                pUVar7[2].Set(true, true);
                if ((this.CMPEDCFMDKB) == (false))
                {
                    this.ToggleGuildInfo();
                }
                this.CMPEDCFMDKB = false;
            }
            this.WithdrawSetting();
        }
        return;
    }

    public void ToggleGuildInfo()
    {
        bool bVar1;
        UIToggle[] pUVar3;

        pUVar3 = this.MEEODJAKBBB;
        bVar1 = pUVar3[2].value;
        if (bVar1)
        {
            this.SendGetGuildInfo(() =>
            {
                int iVar1;
                UPSceneManager this_00;

                this.SetGuildView(UI_Community.GuildTabType.Info);
                this.SetGuildInfoView();
                iVar1 = (int)this.GHKIFDPPMCA.mJoinType;
                this.LEMGFPIELOK = (eGUILD_JOIN_TYPE)iVar1;
                this.BACIKMFMFOA.value = (iVar1) == (1);
                this.FEGHKHPFEEC.value = (this.GHKIFDPPMCA.mJoinType) == eGUILD_JOIN_TYPE.DIRECTLY;
                this_00 = UPSceneManager.Instance;
                this_00.EndFade(null, 0.5f);
                return;
            });
            return;
        }
        return;
    }

    public void SendGetGuildInfo(Action DJGAFAIEFOB)
    {
        NetworkManager this_01;
        UserInfo this_02;
        HttpData_GetGuildInfo this_03;
        GameDefine.GuildUserObj GStack_a8;

        this_01 = NetworkManager.Instance;
        this_02 = UserInfo.Instance;
        GStack_a8 = this_02.mGuildUserInfo;
        this_03 = new(GStack_a8.mGuildUID);
        this_01.SendPacket<HttpData_GetGuildInfo>(this_03, (KPKFOPLHEJN) =>
        {
            bool bVar2;
            int iVar3;
            int EGJJPBMJMIB;
            Dictionary<string, object> pDVar4;
            List<object> pLVar5;
            UserInfo this_00;
            UserInfo pPVar6;
            object pUVar7;
            UI_Community pUVar9;
            List<GameDefine.GuildUserObj> pLVar10;
            List<bool> pLVar11;
            int iVar12;
            GameObject BGPFPBHEKJL;
            GameDefine.GuildUserObj auStack_2b8;
            GameDefine.GuildUserObj GStack_240;
            GameDefine.GuildUserObj auStack_1c8;
            GameDefine.GuildUserObj auStack_150;
            GameDefine.GuildInfoObj GStack_d8;

            auStack_150 = new();
            auStack_1c8 = new();
            bVar2 = KPKFOPLHEJN.ContainsKey("guild_info_obj");
            if (bVar2)
            {
                pUVar9 = this;
                pDVar4 = KPKFOPLHEJN["guild_info_obj"] as Dictionary<string, object>;
                GStack_d8 = ServerObjectParser.ParseGuildInfoObj(pDVar4);
                pUVar9.GHKIFDPPMCA = GStack_d8;
            }
            pLVar10 = this.IHHKEJKJMKA;
            pLVar10.Clear();
            pLVar11 = this.mGuildChoose;
            pLVar11.Clear();
            bVar2 = KPKFOPLHEJN.ContainsKey("guild_user_list");
            if (bVar2)
            {
                pLVar5 = KPKFOPLHEJN["guild_user_list"] as List<object>;
                iVar12 = 0;
                while (true)
                {
                    iVar3 = pLVar5.Count;
                    if ((iVar3) <= (iVar12))
                    {
                        break;
                    }
                    pDVar4 = pLVar5[iVar12] as Dictionary<string, object>;
                    GStack_240 = ServerObjectParser.ParseGuildUserObj(pDVar4);
                    auStack_150 = GStack_240;
                    pLVar10 = this.IHHKEJKJMKA;
                    auStack_2b8 = auStack_150;
                    pLVar10.Add(auStack_2b8);
                    pLVar11 = this.mGuildChoose;
                    pLVar11.Add(false);
                    iVar12 = (iVar12) + (1);
                }
            }
            pLVar10 = this.CDJNDEMMEMK;
            pLVar10.Clear();
            bVar2 = KPKFOPLHEJN.ContainsKey("request_user_id_list");
            if (bVar2)
            {
                pLVar5 = KPKFOPLHEJN["request_user_id_list"] as List<object>;
                if ((pLVar5) != (null))
                {
                    iVar12 = 0;
                    do
                    {
                        pDVar4 = pLVar5[iVar12] as Dictionary<string, object>;
                        GStack_240 = ServerObjectParser.ParseGuildUserObj(pDVar4);
                        auStack_1c8 = GStack_240;
                        pLVar10 = this.CDJNDEMMEMK;
                        auStack_2b8 = auStack_1c8;
                        pLVar10.Add(auStack_2b8);
                        iVar12 = (iVar12) + (1);
                        iVar3 = pLVar5.Count;
                    } while ((iVar12) < (iVar3));
                }
            }
            this_00 = UserInfo.Instance;
            this_00.SetGuildAttendanceObj(KPKFOPLHEJN);
            pLVar10 = this.CDJNDEMMEMK;
            EGJJPBMJMIB = pLVar10.Count;
            pPVar6 = UserInfo.Instance;
            pLVar10 = this.CDJNDEMMEMK;
            iVar3 = pLVar10.Count;
            pPVar6.GuildRequestCount = iVar3;
            if ((KPKFOPLHEJN) != (null))
            {
                bVar2 = KPKFOPLHEJN.ContainsKey("is_guildbattle_contributor");
                if (bVar2)
                {
                    pPVar6 = UserInfo.Instance;
                    pUVar7 = KPKFOPLHEJN["is_guildbattle_contributor"];
                    iVar3 = Convert.ToInt32(pUVar7);
                    pPVar6.IsGuildBattleContributor = iVar3;
                }
                BGPFPBHEKJL = this.KLNEEHFPKGG.mGoCheck;
                UtilityClass.SetActiveSafe(BGPFPBHEKJL, (0) < (EGJJPBMJMIB));
                this.SetTopGuildBadge(EGJJPBMJMIB);
                if (DJGAFAIEFOB != (null))
                {
                    DJGAFAIEFOB.Invoke();
                }
                this.SetGuildJoinType();
                bVar2 = KPKFOPLHEJN.ContainsKey("is_guild_battle_entry");
                if (bVar2)
                {
                    pUVar9 = this;
                    pUVar7 = KPKFOPLHEJN["is_guild_battle_entry"];
                    bVar2 = Convert.ToBoolean(pUVar7);
                    pUVar9.AGMOOGKBGGJ = bVar2;
                }
                return;
            }
        }, false);
        return;
    }

    public void SetGuildJoinType()
    {
        eGUILD_JOIN_TYPE iVar1;

        iVar1 = this.GHKIFDPPMCA.mJoinType;
        this.CKMFPCKNGGG = true;
        this.LEMGFPIELOK = iVar1;
        this.BACIKMFMFOA.value = (iVar1) == eGUILD_JOIN_TYPE.APPLY;
        this.FEGHKHPFEEC.value = (this.LEMGFPIELOK) == eGUILD_JOIN_TYPE.DIRECTLY;
        return;
    }


    public void SetGuildInfoView()
    {
        string ppSVar1;
        int iVar2;
        bool bVar3;
        GameObject pGVar4;
        UserInfo pUVar5;
        object IBCMBJBAJOD;
        object FJIFEIABLFE;
        TableManager pTVar6;
        UserInfo pPVar7;
        UIButton x;
        UILabel pUVar9;
        string pSVar10;
        List<GameDefine.GuildUserObj> this_00;
        GameDefine.GuildUserObj iStack_160;
        GameDefine.GuildUserObj iStack_e8;
        int iStack_160_1;
        int iStack_e8_1;
        GameDefine.GuildAttendanceObj GStack_70;

        GStack_70 = new();
        x = this.ADAKPBPNFMD;
        bVar3 = x == null;
        if (!(bVar3))
        {
            pGVar4 = this.ADAKPBPNFMD.gameObject;
            pUVar5 = UserInfo.Instance;
            iStack_e8 = pUVar5.mGuildUserInfo;
            iVar2 = iStack_e8.mGrade;
            UtilityClass.SetActiveSafe(pGVar4, (iVar2) == (1));
            pGVar4 = this.IKLBKIJPKGI.gameObject;
            pUVar5 = UserInfo.Instance;
            iStack_160 = pUVar5.mGuildUserInfo;
            if ((iStack_160.mGrade) == (1))
            {
                bVar3 = true;
            }
            else
            {
                pUVar5 = UserInfo.Instance;
                iStack_e8 = pUVar5.mGuildUserInfo;
                bVar3 = (iStack_e8.mGrade) == (2);
            }
            UtilityClass.SetActiveSafe(pGVar4, bVar3);
            this.KCCIFKADEKC.Set(this.GHKIFDPPMCA.mEmblem);
            pUVar9 = this.CCBCGCDLMCC;
            pSVar10 = this.GHKIFDPPMCA.mName;
            iStack_e8_1 = this.GHKIFDPPMCA.mMemberCount;
            IBCMBJBAJOD = iStack_e8_1.ToString();
            iStack_160_1 = this.GHKIFDPPMCA.mMaxMember;
            FJIFEIABLFE = iStack_160_1.ToString();
            pSVar10 = UtilityClass.StrFormat("{0}({1}/{2})", pSVar10, IBCMBJBAJOD, FJIFEIABLFE);
            pUVar9.text = pSVar10;
            pUVar9 = this.NJKNPEDHPDN;
            this_00 = this.IHHKEJKJMKA;
            pSVar10 = "{0}";
            iStack_e8 = this_00.Find((LGMPNDOONNL) => LGMPNDOONNL.mGrade == 1);
            pSVar10 = UtilityClass.StrFormat(pSVar10, iStack_e8.mNickname);
            pUVar9.text = pSVar10;
            this.AILCAAAPKAC.text = this.GHKIFDPPMCA.mIntro;
            this.FKLCIANKGHO.text = this.GHKIFDPPMCA.mNotice;
            pUVar5 = UserInfo.Instance;
            GStack_70 = pUVar5.mGuildAttendanceObj;
            pUVar9 = this.KPCDMMJCAMI;
            pSVar10 = GStack_70.mYesterdayAttendCount.ToString();
            pUVar9.text = pSVar10;
            pUVar9 = this.MIFDMOJOKDA;
            pSVar10 = GStack_70.mTodayAttendCount.ToString();
            pUVar9.text = pSVar10;
            UtilityClass.SetActiveSafe(this.ABIKPOIHMIH, (GStack_70.mIsAttend) != (false));
            pUVar9 = this.EAIOMHDOBDM;
            pTVar6 = TableManager.Instance;
            ppSVar1 = "guild_attendance_05";
            if ((GStack_70.mIsAttend) == (false))
            {
                ppSVar1 = "guild_attendance_04";
            }
            pSVar10 = pTVar6.GetDescription(ppSVar1);
            pUVar9.text = pSVar10;
            pGVar4 = this.JNKNNLEHOMA;
            bVar3 = GStack_70.mIsReward;
            UtilityClass.SetActiveSafe(pGVar4, (bVar3) == (false));
            pUVar9 = this.AJOBBKGJPEB;
            pTVar6 = TableManager.Instance;
            ppSVar1 = "guild_attendance_06";
            if ((GStack_70.mIsReward) == (false))
            {
                ppSVar1 = "guild_attendance_07";
            }
            pSVar10 = pTVar6.GetDescription(ppSVar1);
            pUVar9.text = pSVar10;
            this.JMHDBJEFJAN.SetActive((GStack_70.mIsAttend) == (false));
            this.DLFAFCBBIGG.SetActive((GStack_70.mIsReward) != (false));
            this.EMHPFANCDHN.SetActive(((GStack_70.mIsReward) != (false)) || ((GStack_70.mIsAttend) == (false)));
            pPVar7 = UserInfo.Instance;
            this.SetTopGuildBadge(pPVar7.GuildRequestCount);
        }
        return;
    }

    public void SetGuildView(UI_Community.GuildTabType JAGNGAEKOCK)
    {
        GameObject BGPFPBHEKJL;
        BGPFPBHEKJL = this.KIAPMAJPLID;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, ((JAGNGAEKOCK) == (UI_Community.GuildTabType.SearchAfter)) || ((JAGNGAEKOCK) == (UI_Community.GuildTabType.SearchBefore)));
        UtilityClass.SetActiveSafe(this.CAADPLLLGFH, (JAGNGAEKOCK) == (UI_Community.GuildTabType.Receive));
        UtilityClass.SetActiveSafe(this.PMJGGAFHGED, (JAGNGAEKOCK) == (UI_Community.GuildTabType.Member));
        UtilityClass.SetActiveSafe(this.MCMIFAKPBGC, (JAGNGAEKOCK) == (UI_Community.GuildTabType.Make));
        UtilityClass.SetActiveSafe(this.JHPDDCGDPJJ, (JAGNGAEKOCK) == (UI_Community.GuildTabType.Info));
        return;
    }

    public void SetTopGuildBadge(int EGJJPBMJMIB)
    {
        int iVar1;
        bool bVar2;
        UserInfo pPVar3;
        UI_Community.Badge UVar3;
        UIToggle[] pUVar5;

        pPVar3 = UserInfo.Instance;
        iVar1 = pPVar3.GuildAttend;
        UVar3 = this.AAFHGEOMINI[2];
        if (((EGJJPBMJMIB) < (1)) && ((iVar1) < (1)))
        {
            bVar2 = false;
        }
        else
        {
            pUVar5 = this.AFLFIPOJLAL;
            bVar2 = pUVar5[1].value;
            bVar2 = !bVar2;
        }
        UtilityClass.SetActiveSafe(UVar3.mGoCheck, bVar2);
        UVar3 = this.AAFHGEOMINI[3];
        if (((EGJJPBMJMIB) < (1)) && ((iVar1) < (1)))
        {
            bVar2 = false;
        }
        else
        {
            pUVar5 = this.AFLFIPOJLAL;
            bVar2 = pUVar5[1].value;
        }
        UtilityClass.SetActiveSafe(UVar3.mGoCheck, bVar2);
        return;
    }

    public void ToggleGuildSearch()
    {
        bool bVar1;
        int iVar2;
        GameInfo pPVar4;
        GameObject[] pGVar4;
        UIToggle[] pUVar5;

        pGVar4 = this.JIGHLHDOEPK;
        bVar1 = pGVar4[0].activeSelf;
        if (bVar1)
        {
            pUVar5 = this.MEEODJAKBBB;
            bVar1 = pUVar5[0].value;
            if (bVar1)
            {
                this.SetGuildView(UI_Community.GuildTabType.SearchBefore);
                pPVar4 = GameInfo.Instance;
                iVar2 = pPVar4.mGuildRecommendList.Count;
                this.OJJIMNJFOIB.UpdateSlotDatas((iVar2) + (4));
                return;
            }
        }
        pGVar4 = this.JIGHLHDOEPK;
        bVar1 = pGVar4[1].activeSelf;
        if (bVar1)
        {
            pUVar5 = this.MEEODJAKBBB;
            bVar1 = pUVar5[5].value;
            if (bVar1)
            {
                this.SetGuildView(UI_Community.GuildTabType.SearchAfter);
                this.OJJIMNJFOIB.UpdateSlotDatas(1);
                this.SendChangeJoinType();
                return;
            }
        }
        return;
    }

    public void SendChangeJoinType()
    {
        UI_Community.eGUILD_JOIN_TYPE GAOCIMLCNBO;
        UserInfo pUVar1;
        NetworkManager this_00;
        string MLOMMMGEHGH;
        string LPLAMHIKCFK;
        HttpData_SetGuildInfo this_01;
        string IBNNNEKJJJF;
        GameDefine.GuildUserObj GStack_c8;

        pUVar1 = UserInfo.Instance;
        GStack_c8 = pUVar1.mGuildUserInfo;
        if ((GStack_c8.mGuildUID) != (0))
        {
            pUVar1 = UserInfo.Instance;
            GStack_c8 = pUVar1.mGuildUserInfo;
            if ((((GStack_c8.mGrade) != (3)) && ((this.LEMGFPIELOK) != (0))) && ((this.LEMGFPIELOK) != (this.GHKIFDPPMCA.mJoinType)))
            {
                this_00 = NetworkManager.Instance;
                IBNNNEKJJJF = this.GHKIFDPPMCA.mName;
                MLOMMMGEHGH = this.AILCAAAPKAC.text;
                LPLAMHIKCFK = this.FKLCIANKGHO.text;
                GAOCIMLCNBO = this.LEMGFPIELOK;
                this_01 = new(IBNNNEKJJJF, MLOMMMGEHGH, LPLAMHIKCFK, GAOCIMLCNBO);
                this_00.SendPacket<HttpData_SetGuildInfo>(this_01, (KPKFOPLHEJN) =>
                {
                    Dictionary<string, object> LKOBEGMOCCD;
                    GameDefine.GuildInfoObj GStack_78;

                    if ((KPKFOPLHEJN) != (null))
                    {
                        LKOBEGMOCCD = KPKFOPLHEJN["guild_info_obj"] as Dictionary<string, object>;
                        GStack_78 = ServerObjectParser.ParseGuildInfoObj(LKOBEGMOCCD);
                        this.GHKIFDPPMCA = GStack_78;
                        return;
                    }
                }, false);
            }
        }
        return;
    }

    public void WithdrawSetting()
    {
        ushort uVar1;
        UserInfo pUVar2;
        Transform pTVar3;
        UILabel this_00;
        TableManager this_01;
        string LNENGBAHBKI;
        string ppSVar4;
        GameObject this_02;
        GameDefine.GuildUserObj GStack_130;
        GameDefine.GuildUserObj GStack_b8;

        this_02 = this.KGLDBLIGHNE;
        pUVar2 = UserInfo.Instance;
        GStack_b8 = pUVar2.mGuildUserInfo;
        this_02.SetActive((GStack_b8.mGuildWithdrawReservation) != (false));
        pTVar3 = this.OADMKPDPMFN.transform;
        pTVar3 = pTVar3.Find("Label");
        this_00 = pTVar3.GetComponent<UILabel>();
        pUVar2 = UserInfo.Instance;
        GStack_130 = pUVar2.mGuildUserInfo;
        if ((GStack_130.mGuildWithdrawReservation) == (false))
        {
            this_01 = TableManager.Instance;
            ppSVar4 = "guild_member_23";
        }
        else
        {
            this_01 = TableManager.Instance;
            ppSVar4 = "guild_info_03_5";
        }
        LNENGBAHBKI = this_01.GetDescription(ppSVar4);
        this_00.text = LNENGBAHBKI;
        return;
    }
}