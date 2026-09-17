using Goto;
using hive;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static EventDelegate;
using static GameDefine;
using static Goto.ToMove;
using static hive.Promotion;
using static TCPDefine;
using static UPResourceManager;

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

    public bool IsFriendRemoveMode
    {
        get
        {
            var x = OCFDOAADMJO;
            if (x == null) return false;
            return OCFDOAADMJO.gameObject.activeSelf;
        }
    }

    public FriendTabType currentFriendType
    {
        get
        {
            var UVar3 = 0;
            while(true)
            {
                if (MMDOFCILFOK.Length <= UVar3) return FriendTabType.FriendList;
                var pUVar4 = MMDOFCILFOK;
                var bVar1 = pUVar4[UVar3].value;
                if (bVar1) return (FriendTabType)UVar3;
                UVar3 += 1;
            }
        }
    }

    public bool mCanRecommend { get => _GMMJGGMIGPD_k__BackingField; }

    public override void Awake()
    {
        Transform pTVar1;
        UIToggle[] pUVar2;
        UIToggle pUVar3;
        Badge UVar6;
        UserInfo pPVar7;
        NetworkManager this_00;
        HttpData_GetGuildUser BMNGCPCMGPJ;
        UIButton pUVar9;
        UILabel pUVar10;
        TableManager pTVar11;
        string pSVar12;
        UIManager this_02;
        UserInfo this_03;
        int uVar16;
        List<EventDelegate> pLVar17;
        int IINBFAGPPKF;
        Dictionary<int, Badge> pDVar18;
        int iVar19;
        ActionPack TVar20;
        GuildUserObj GStack_e8;
        int iStack_6c;
        int iStack_68;
        int iStack_64;

        base.Awake();
        this.CMPEDCFMDKB = true;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Background");
        this.JJMOAMBLDHO = pTVar1;
        pUVar2 = new UIToggle[2];
        pTVar1 = this.JJMOAMBLDHO.Find("Menu_Tab/Btn_Tab1");
        pUVar3 = pTVar1.GetComponent<UIToggle>();
        pUVar2[0] = pUVar3;
        pTVar1 = this.JJMOAMBLDHO.Find("Menu_Tab/Btn_Tab2");
        pUVar3 = pTVar1.GetComponent<UIToggle>();
        pUVar2[1] = pUVar3;
        pDVar18 = this.AAFHGEOMINI;
        this.AFLFIPOJLAL = pUVar2;
        pTVar1 = this.JJMOAMBLDHO.Find("Menu_Tab/Btn_Tab1/Background/Badge");
        UVar6.mGoCheck = pTVar1.gameObject;
        pDVar18.Add(0, UVar6);
        pDVar18 = this.AAFHGEOMINI;
        pTVar1 = this.JJMOAMBLDHO.Find("Menu_Tab/Btn_Tab1/Checkmark/Badge");
        UVar6.mGoCheck = pTVar1.gameObject;
        pDVar18.Add(1, UVar6);
        pDVar18 = this.AAFHGEOMINI;
        pTVar1 = this.JJMOAMBLDHO.Find("Menu_Tab/Btn_Tab2/Background/Badge");
        UVar6.mGoCheck = pTVar1.gameObject;
        pDVar18.Add(2, UVar6);
        pDVar18 = this.AAFHGEOMINI;
        pTVar1 = this.JJMOAMBLDHO.Find("Menu_Tab/Btn_Tab2/Checkmark/Badge");
        UVar6.mGoCheck = pTVar1.gameObject;
        pDVar18.Add(3, UVar6);
        pPVar7 = UserInfo.Instance;
        this.SetTopFriendBadge(pPVar7.FriendReceiveCount);
        pPVar7 = UserInfo.Instance;
        this.SetTopGuildBadge(pPVar7.GuildRequestCount);
        pUVar2 = this.AFLFIPOJLAL;
        pLVar17 = pUVar2[0].onChange;
        EventDelegate.Set(pLVar17, () =>
        {
            bool bVar1;
            Badge UVar2;
            Dictionary<int, Badge> this_00;
            UIToggle[] pUVar4;

            UVar2 = this.AAFHGEOMINI[0];
            bVar1 = UVar2.mGoCheck.activeSelf;
            this_00 = this.AAFHGEOMINI;
            if (bVar1)
            {
                UVar2 = this_00[0];
                UtilityClass.SetActiveSafe(UVar2.mGoCheck, false);
                UVar2 = this.AAFHGEOMINI[1];
                bVar1 = true;
            }
            else
            {
                UVar2 = this_00[1];
                bVar1 = UVar2.mGoCheck.activeSelf;
                if (!(bVar1))
                {
                    pUVar4 = this.AFLFIPOJLAL;
                    bVar1 = pUVar4[0].value;
                    if ((bVar1) && ((this.LLADDCOAGMM) != (0)))
                    {
                        this.LLADDCOAGMM = 0;
                        this.ToggleTopFriend();
                        return;
                    }
                    return;
                }
                UVar2 = this.AAFHGEOMINI[0];
                UtilityClass.SetActiveSafe(UVar2.mGoCheck, true);
                UVar2 = this.AAFHGEOMINI[1];
                bVar1 = false;
            }
            UtilityClass.SetActiveSafe(UVar2.mGoCheck, bVar1);
            pUVar4 = this.AFLFIPOJLAL;
            bVar1 = pUVar4[0].value;
            if ((bVar1) && ((this.LLADDCOAGMM) != (0)))
            {
                this.LLADDCOAGMM = 0;
                this.ToggleTopFriend();
                return;
            }
            return;
        });
        this_00 = NetworkManager.Instance;
        BMNGCPCMGPJ = new(0);
        this_00.SendPacket<HttpData_GetGuildUser>(BMNGCPCMGPJ, (CABEIFEDMFA) =>
        {
            UserInfo pUVar1;
            ChatManager this_00;
            UIToggle[] pUVar3;
            List<EventDelegate> GKMEFHBPPKM;
            GuildUserObj GStack_a8;

            pUVar1 = UserInfo.Instance;
            pUVar1.SetGuildInfo(CABEIFEDMFA);
            pUVar1 = UserInfo.Instance;
            GStack_a8 = pUVar1.mGuildUserInfo;
            if ((0) < (GStack_a8.mGuildUID))
            {
                this_00 = ChatManager.Instance;
                this_00.EnterGuildChatChannel();
            }
            pUVar3 = this.AFLFIPOJLAL;
            GKMEFHBPPKM = pUVar3[1].onChange;
            EventDelegate.Set(GKMEFHBPPKM, () =>
            {
                bool bVar1;
                Badge UVar2;
                TableManager pTVar4;
                CommonMessageBox this_00;
                string NIALLLEJJJA;
                Dictionary<int, Badge> this_01;
                UIToggle[] pUVar5;

                UVar2 = this.AAFHGEOMINI[2];
                bVar1 = UVar2.mGoCheck.activeSelf;
                this_01 = this.AAFHGEOMINI;
                if (bVar1)
                {
                    UVar2 = this_01[2];
                    UtilityClass.SetActiveSafe(UVar2.mGoCheck, false);
                    UVar2 = this.AAFHGEOMINI[3];
                    bVar1 = true;
                }
                else
                {
                    UVar2 = this_01[3];
                    bVar1 = UVar2.mGoCheck.activeSelf;
                    if (!(bVar1))
                    {
                        pUVar5 = this.AFLFIPOJLAL;
                        bVar1 = pUVar5[1].value;
                        if (bVar1)
                        {
                            pTVar4 = TableManager.Instance;
                            bVar1 = pTVar4.IsBlockedFunctionControl("CommunityGuildTab");
                            if (bVar1)
                            {
                                this_00 = CommonMessageBox.Instance;
                                pTVar4 = TableManager.Instance;
                                NIALLLEJJJA = pTVar4.GetDescription("common_msg0052");
                                this_00.ShowOk(NIALLLEJJJA, string.Empty, string.Empty, null);
                                return;
                            }
                            if ((this.LLADDCOAGMM) != eSTATE.GUILD)
                            {
                                this.LLADDCOAGMM = eSTATE.GUILD;
                                this.ToggleTopGuild();
                                return;
                            }
                        }
                        return;
                    }
                    UVar2 = this.AAFHGEOMINI[2];
                    UtilityClass.SetActiveSafe(UVar2.mGoCheck, true);
                    UVar2 = this.AAFHGEOMINI[3];
                    bVar1 = false;
                }
                UtilityClass.SetActiveSafe(UVar2.mGoCheck, bVar1);
                pUVar5 = this.AFLFIPOJLAL;
                bVar1 = pUVar5[1].value;
                if (bVar1)
                {
                    pTVar4 = TableManager.Instance;
                    bVar1 = pTVar4.IsBlockedFunctionControl("CommunityGuildTab");
                    if (bVar1)
                    {
                        this_00 = CommonMessageBox.Instance;
                        pTVar4 = TableManager.Instance;
                        NIALLLEJJJA = pTVar4.GetDescription("common_msg0052");
                        this_00.ShowOk(NIALLLEJJJA, string.Empty, string.Empty, null);
                        return;
                    }
                    if ((this.LLADDCOAGMM) != eSTATE.GUILD)
                    {
                        this.LLADDCOAGMM = eSTATE.GUILD;
                        this.ToggleTopGuild();
                        return;
                    }
                }
                return;
            });
            return;
        }, false);
        this.AwakeFriend();
        this.AwakeGuild();
        pTVar1 = this.JJMOAMBLDHO.Find("Btn_Exit");
        pUVar9 = pTVar1.GetComponent<UIButton>();
        pLVar17 = pUVar9.onClick;
        EventDelegate.Set(pLVar17, this.ClickBack);
        pTVar1 = this.JJMOAMBLDHO.Find("Title/Label_Title");
        pUVar10 = pTVar1.GetComponent<UILabel>();
        pTVar11 = TableManager.Instance;
        pSVar12 = pTVar11.GetDescription("lobby_0008");
        pUVar10.text = pSVar12;
        iVar19 = 1;
        while (true)
        {
            pTVar1 = this.JJMOAMBLDHO;
            if ((this.MMDOFCILFOK.Length) <= ((iVar19) + (-(1))))
            {
                break;
            }
            pSVar12 = UtilityClass.StrFormat("Friend_Sub_Menu/Menu{0:00}/Background/Label", iVar19);
            pTVar1 = pTVar1.Find(pSVar12);
            pUVar10 = pTVar1.GetComponent<UILabel>();
            pTVar11 = TableManager.Instance;
            iStack_64 = iVar19;
            pSVar12 = UtilityClass.StrFormat("friend_default_00{0}", iStack_64);
            pSVar12 = pTVar11.GetDescription(pSVar12);
            pUVar10.text = pSVar12;
            pTVar1 = this.JJMOAMBLDHO;
            iStack_68 = iVar19;
            pSVar12 = UtilityClass.StrFormat("Friend_Sub_Menu/Menu{0:00}/Checkmark/Label", iStack_68);
            pTVar1 = pTVar1.Find(pSVar12);
            pUVar10 = pTVar1.GetComponent<UILabel>();
            pTVar11 = TableManager.Instance;
            iStack_6c = iVar19;
            pSVar12 = UtilityClass.StrFormat("friend_default_00{0}", iStack_6c);
            pSVar12 = pTVar11.GetDescription(pSVar12);
            pUVar10.text = pSVar12;
            iVar19 = (iVar19) + (1);
        }
        pTVar1 = pTVar1.Find("Friend_Top_Info/Text_Bg_friend/Friendship/Btn_Delete_Choice/Background/Label/Label");
        pUVar10 = pTVar1.GetComponent<UILabel>();
        pTVar11 = TableManager.Instance;
        pSVar12 = pTVar11.GetDescription("friend_default_013");
        pUVar10.text = pSVar12;
        pTVar1 = this.JJMOAMBLDHO.Find("Friend_Invite/Btn/Label_");
        pUVar10 = pTVar1.GetComponent<UILabel>();
        pTVar11 = TableManager.Instance;
        pSVar12 = pTVar11.GetDescription("friend_default_004_enter");
        pUVar10.text = pSVar12;
        pTVar1 = this.JJMOAMBLDHO.Find("Friend_Invite/Text_bg/Label_Invite");
        pUVar10 = pTVar1.GetComponent<UILabel>();
        pTVar11 = TableManager.Instance;
        pSVar12 = pTVar11.GetDescription("friend_default_018");
        pUVar10.text = pSVar12;
        pTVar1 = this.JJMOAMBLDHO.Find("Friend_Invite/Friend_Reward/Title_bg/Icon/Label");
        pUVar10 = pTVar1.GetComponent<UILabel>();
        pTVar11 = TableManager.Instance;
        pSVar12 = pTVar11.GetDescription("friend_default_020");
        pUVar10.text = pSVar12;
        pTVar1 = this.JJMOAMBLDHO.Find("Menu_Tab/Btn_Tab1/Background/Label");
        pUVar10 = pTVar1.GetComponent<UILabel>();
        pTVar11 = TableManager.Instance;
        pSVar12 = pTVar11.GetDescription("friend_default_001");
        pUVar10.text = pSVar12;
        pTVar1 = this.JJMOAMBLDHO.Find("Menu_Tab/Btn_Tab1/Checkmark/Label");
        pUVar10 = pTVar1.GetComponent<UILabel>();
        pTVar11 = TableManager.Instance;
        pSVar12 = pTVar11.GetDescription("friend_default_001");
        pUVar10.text = pSVar12;
        pTVar1 = this.JJMOAMBLDHO.Find("Menu_Tab/Btn_Tab2/Background/Label");
        pUVar10 = pTVar1.GetComponent<UILabel>();
        pTVar11 = TableManager.Instance;
        pSVar12 = pTVar11.GetDescription("lobby_0003");
        pUVar10.text = pSVar12;
        pTVar1 = this.JJMOAMBLDHO.Find("Menu_Tab/Btn_Tab2/Checkmark/Label");
        pUVar10 = pTVar1.GetComponent<UILabel>();
        pTVar11 = TableManager.Instance;
        pSVar12 = pTVar11.GetDescription("lobby_0003");
        pUVar10.text = pSVar12;
        this_02 = UIManager.Instance;
        this_02.DeleteSubUI(UIManager.eSUB_UI.UI_Block);
        TVar20 = ToMove.GetData();
        this_03 = UserInfo.Instance;
        GStack_e8 = this_03.mGuildUserInfo;
        pUVar2 = this.AFLFIPOJLAL;
        IINBFAGPPKF = TVar20.mValue1;
        if ((IINBFAGPPKF) < (pUVar2.Length))
        {
            if ((GStack_e8.mGuildUID) == (0))
            {
                pUVar2[TVar20.mValue1].value = true;
                this.SetState((eSTATE)IINBFAGPPKF);
                this._DHALHOEJPIE_k__BackingField = 0;
                this._GMMJGGMIGPD_k__BackingField = true;
                return;
            }
            uVar16 = pUVar2.Length;
        }
        else
        {
            uVar16 = pUVar2.Length;
            if ((GStack_e8.mGuildUID) == (0))
            {
                pUVar2[0].value = true;
                if ((this.LLADDCOAGMM) != (0))
                {
                    this.LLADDCOAGMM = 0;
                    this.ToggleTopFriend();
                }
                this._DHALHOEJPIE_k__BackingField = 0;
                this._GMMJGGMIGPD_k__BackingField = true;
                return;
            }
        }
        pUVar2[1].value = true;
        if ((this.LLADDCOAGMM) != eSTATE.GUILD)
        {
            this.LLADDCOAGMM = eSTATE.GUILD;
            this.ToggleTopGuild();
        }
        this._DHALHOEJPIE_k__BackingField = 0;
        this._GMMJGGMIGPD_k__BackingField = true;
        return;
    }

    public override void CustomBackFunction()
    {
        UIManager this_00;

        this.SendChangeJoinType();
        this_00 = UIManager.Instance;
        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Community);
        base.CustomBackFunction();
        return;
    }

    public void Update()
    {
        bool bVar1;
        GameObject this_00;
        UserInfo pUVar2;
        UserGoodsObj pGVar3;
        string LNENGBAHBKI;
        UILabel pUVar5;
        int iStack_38;
        int iStack_34;

        this_00 = this.EKENJPACAOP.gameObject;
        bVar1 = this_00.activeSelf;
        if (bVar1)
        {
            pUVar2 = UserInfo.Instance;
            pGVar3 = pUVar2.Goods;
            if ((pGVar3) != (null))
            {
                pUVar5 = this.EKENJPACAOP;
                pUVar2 = UserInfo.Instance;
                pGVar3 = pUVar2.Goods;
                iStack_34 = pGVar3.mFriendshipPoint;
                LNENGBAHBKI = UtilityClass.StrFormat("{0}", iStack_34);
                pUVar5.text = LNENGBAHBKI;
            }
        }
        pUVar5 = this.AHGBIBAHMNK;
        iStack_38 = this.FEEGLJLGLFF.Count;
        var method_00 = UtilityClass.StrFormat_1("{0} / {1}", iStack_38, 50);
        pUVar5.text = method_00;
        this.UpdateGuild();
        return;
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
                this.OJJIMNJFOIB.UpdateSlotDatas(iVar2);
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

    public void ProcessGuildWithdrawReserve()
    {
        ChatManager this_00;
        GameInfo this_01;
        UserInfo pPVar1;
        UserInfo this_02;
        CommonMessageBox this_03;
        TableManager this_04;
        string NIALLLEJJJA;
        UIManager pUVar2;

        this_00 = ChatManager.Instance;
        this_00.LeaveGuildChatChannel();
        this_01 = GameInfo.Instance;
        this_01.mGuildEmblem = new();
        pPVar1 = UserInfo.Instance;
        pPVar1.GuildRequestCount = 0;
        pPVar1 = UserInfo.Instance;
        pPVar1.GuildAttend = 0;
        this_02 = UserInfo.Instance;
        this_02.ResetGuildInfo();
        this_03 = CommonMessageBox.Instance;
        this_04 = TableManager.Instance;
        NIALLLEJJJA = this_04.GetDescription("guild_member_27");
        this_03.ShowOk(NIALLLEJJJA, string.Empty, string.Empty, null);
        pUVar2 = UIManager.Instance;
        pUVar2.DeleteSubUI(UIManager.eSUB_UI.UI_Guild_Info_Popup);
        pUVar2 = UIManager.Instance;
        pUVar2.DeleteSubUI(UIManager.eSUB_UI.UI_Guild_Popup_Research);
        pUVar2 = UIManager.Instance;
        pUVar2.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Guild_Reward);
        pUVar2 = UIManager.Instance;
        pUVar2.DeleteSubUI(UIManager.eSUB_UI.UI_Community);
        return;
    }

    public void AwakeFriend()
    {
        Transform pTVar1;
        GameObject pGVar2;
        UIToggle[] pUVar3;
        UIToggle pUVar4;
        UILabel pUVar8;
        UIButton pUVar9;
        UI_UPScrollViewReuse pUVar12;
        GameObject[] pGVar13;
        Badge value;
        TableManager pTVar14;
        string pSVar15;
        List<EventDelegate> pLVar16;
        int uVar17;

        pTVar1 = this.JJMOAMBLDHO.Find("Friend_Sub_Menu");
        pGVar2 = pTVar1.gameObject;
        this.DGOJPNCMNIG = pGVar2;
        pUVar3 = new UIToggle[4];
        pTVar1 = this.JJMOAMBLDHO.Find("Friend_Sub_Menu/Menu01");
        pUVar4 = pTVar1.GetComponent<UIToggle>();
        pUVar3[0] = pUVar4;
        pTVar1 = this.JJMOAMBLDHO.Find("Friend_Sub_Menu/Menu02");
        pUVar4 = pTVar1.GetComponent<UIToggle>();
        pUVar3[1] = pUVar4;
        pTVar1 = this.JJMOAMBLDHO.Find("Friend_Sub_Menu/Menu03");
        pUVar4 = pTVar1.GetComponent<UIToggle>();
        pUVar3[2] = pUVar4;
        pTVar1 = this.JJMOAMBLDHO.Find("Friend_Sub_Menu/Menu04");
        pUVar4 = pTVar1.GetComponent<UIToggle>();
        pUVar3[3] = pUVar4;
        this.MMDOFCILFOK = pUVar3;
        pLVar16 = pUVar3[0].onChange;
        EventDelegate.Set(pLVar16, this.ToggleFriendList);
        pUVar3 = this.MMDOFCILFOK;
        pLVar16 = pUVar3[1].onChange;
        EventDelegate.Set(pLVar16, this.ToggleReceiveFriendRequest);
        pUVar3 = this.MMDOFCILFOK;
        pLVar16 = pUVar3[2].onChange;
        EventDelegate.Set(pLVar16, this.ToggleAddFriend);
        pUVar3 = this.MMDOFCILFOK;
        pLVar16 = pUVar3[3].onChange;
        EventDelegate.Set(pLVar16, this.ToggleInviteFriend);
        pTVar1 = this.JJMOAMBLDHO.Find("Friend_Top_Info");
        pGVar2 = pTVar1.gameObject;
        this.JFLNGBGNJPD = pGVar2;
        pTVar1 = this.JJMOAMBLDHO.Find("Friend_Top_Info/Text_Bg_friend");
        pGVar2 = pTVar1.gameObject;
        this.ALFKNFILEHI = pGVar2;
        pTVar1 = this.JJMOAMBLDHO.Find("Friend_Top_Info/Btn_All_Num");
        pGVar2 = pTVar1.gameObject;
        this.PGDEDDEPGGH = pGVar2;
        pTVar1 = this.JJMOAMBLDHO.Find("Friend_Top_Info/Text_Bg_friend/Friendship/Bg/Label");
        pUVar8 = pTVar1.GetComponent<UILabel>();
        this.EKENJPACAOP = pUVar8;
        pTVar1 = this.JJMOAMBLDHO.Find("Friend_Top_Info/Btn_All_Num/Label_Friend_Num");
        pUVar8 = pTVar1.GetComponent<UILabel>();
        this.AHGBIBAHMNK = pUVar8;
        pTVar1 = this.JJMOAMBLDHO.Find("Friend_Top_Info/Btn_Delete");
        pUVar9 = pTVar1.GetComponent<UIButton>();
        this.FNJGHIMMJEG = pUVar9;
        pLVar16 = pUVar9.onClick;
        EventDelegate.Set(pLVar16, this.ClickFriendDeleteState);
        pTVar1 = this.JJMOAMBLDHO.Find("Friend_Top_Info/Btn_Delete_Choice");
        pUVar9 = pTVar1.GetComponent<UIButton>();
        this.OCFDOAADMJO = pUVar9;
        pLVar16 = pUVar9.onClick;
        EventDelegate.Set(pLVar16, this.ClickFriendDelete);
        pGVar2 = this.OCFDOAADMJO.gameObject;
        UtilityClass.SetActiveSafe(pGVar2, false);
        pTVar1 = this.JJMOAMBLDHO.Find("Friend_Top_Info/Scroll View/Grid");
        var pUVar10_00 = pTVar1.GetComponent<UI_UPGridReuse>();
        this.GDMEKFFJOAA = pUVar10_00;
        pUVar10_00.InitSlots<UI_CommunityFriendSlot>(this.InitFriendSlot);
        pTVar1 = this.JJMOAMBLDHO.Find("Friend_Top_Info/Scroll View");
        pUVar12 = pTVar1.GetComponent<UI_UPScrollViewReuse>();
        this.DIDNKBHHCMB = pUVar12;
        pTVar1 = this.JJMOAMBLDHO.Find("Friend_Top_Info/Scroll View_2/Grid");
        pUVar10_00 = pTVar1.GetComponent<UI_UPGridReuse>();
        this.AELBJPMNBHC = pUVar10_00;
        pUVar10_00.InitSlots<UI_CommunityFriendSlot>(this.InitFriendSlot);
        pTVar1 = this.JJMOAMBLDHO.Find("Friend_Top_Info/Scroll View_2");
        pUVar12 = pTVar1.GetComponent<UI_UPScrollViewReuse>();
        this.PIHEMAJDMCE = pUVar12;
        pTVar1 = this.JJMOAMBLDHO.Find("Friend_Top_Info/Btn_All_Num/Btn_All_Get");
        pUVar9 = pTVar1.GetComponent<UIButton>();
        this.HOFLGIHLFDL = pUVar9;
        pTVar1 = this.JJMOAMBLDHO.Find("Friend_Top_Info/Btn_All_Num/Btn_All_Get/Btn_Bg/Dim");
        pGVar2 = pTVar1.gameObject;
        this.NGOKIIJKOCE = pGVar2;
        pLVar16 = this.HOFLGIHLFDL.onClick;
        EventDelegate.Set(pLVar16, this.ClickFriendSendAll);
        pTVar1 = this.JJMOAMBLDHO.Find("Friend_Top_Info/Tit_Bar_Get_friend");
        if ((pTVar1) != (null))
        {
            pGVar2 = pTVar1.gameObject;
            this.LDINDNOOGAH = pGVar2;
            pTVar1 = this.JJMOAMBLDHO.Find("Friend_Top_Info/Tit_Bar_Get_friend/Label_Friend_Num");
            pUVar8 = pTVar1.GetComponent<UILabel>();
            this.IBEDGFHOEAL = pUVar8;
            pGVar13 = new GameObject[2];
            pTVar1 = this.JJMOAMBLDHO.Find("Friend_Top_Info/Scroll View_Line");
            pGVar2 = pTVar1.gameObject;
            pGVar13[0] = pGVar2;
            pTVar1 = this.JJMOAMBLDHO.Find("Friend_Top_Info/Scroll View_2_Line");
            pGVar2 = pTVar1.gameObject;
            pGVar13[1] = pGVar2;
            this.MKKNJEDONGO = pGVar13;
            pTVar1 = this.JJMOAMBLDHO.Find("Friend_Invite");
            pGVar2 = pTVar1.gameObject;
            this.EDOEFPLHJFC = pGVar2;
            pTVar1 = this.JJMOAMBLDHO.Find("Friend_Invite/Text_bg/Label_Num");
            pUVar8 = pTVar1.GetComponent<UILabel>();
            this.ENPDDGFKFKH = pUVar8;
            pUVar8.text = String.Empty;
            pTVar1 = this.JJMOAMBLDHO.Find("Friend_Invite/Btn");
            pUVar9 = pTVar1.GetComponent<UIButton>();
            this.MGLDBILLOHB = pUVar9;
            pLVar16 = pUVar9.onClick;
            EventDelegate.Set(pLVar16, this.InviteFriendAction);
            pTVar1 = this.JJMOAMBLDHO.Find("Friend_Invite/Scroll View/Grid");
            pUVar10_00 = pTVar1.GetComponent<UI_UPGridReuse>();
            this.MHNNLBDCPMF = pUVar10_00;
            pUVar10_00.InitSlots<UI_CommunityInviteSlot>(this.InitFriendSlot);
            pTVar1 = this.JJMOAMBLDHO.Find("Friend_Invite/Scroll View");
            pUVar12 = pTVar1.GetComponent<UI_UPScrollViewReuse>();
            this.LEFIAHDOIBG = pUVar12;
            uVar17 = 0;
            do
            {
                pUVar3 = this.MMDOFCILFOK;
                pTVar1 = pUVar3[uVar17].transform;
                pTVar1 = pTVar1.Find("Badge_Check");
                value.mGoCheck = pTVar1.gameObject;
                UtilityClass.SetActiveSafe(value.mGoCheck, false);
                this.PPCGPENFFNM.Add((FriendTabType)uVar17, value);
                uVar17 = (uVar17) + (1);
            } while ((uVar17) != (4));
            pTVar1 = this.JJMOAMBLDHO.Find("Friend_Top_Info/No_Friend");
            pGVar2 = pTVar1.gameObject;
            this.GDNDEKDPGNB = pGVar2;
            pTVar1 = this.JJMOAMBLDHO.Find("Friend_Top_Info/No_Ask");
            if ((pTVar1) != (null))
            {
                pGVar2 = pTVar1.gameObject;
                this.HIDCLCOHODB = pGVar2;
                pTVar1 = this.JJMOAMBLDHO.Find("Friend_Top_Info/Btn_All_Num/Btn_All_Get/Btn_Bg/Label_All");
                pUVar8 = pTVar1.GetComponent<UILabel>();
                pTVar14 = TableManager.Instance;
                pSVar15 = pTVar14.GetDescription("friend_default_022");
                pUVar8.text = pSVar15;
                pTVar1 = this.JJMOAMBLDHO.Find("Friend_Top_Info/No_Friend/Label_No_Friend");
                pUVar8 = pTVar1.GetComponent<UILabel>();
                pTVar14 = TableManager.Instance;
                pSVar15 = pTVar14.GetDescription("friend_default_021");
                pUVar8.text = pSVar15;
                pTVar1 = this.JJMOAMBLDHO.Find("Friend_Top_Info/No_Ask/Label_No_Ask");
                pUVar8 = pTVar1.GetComponent<UILabel>();
                pTVar14 = TableManager.Instance;
                pSVar15 = pTVar14.GetDescription("friend_request_not_exist");
                pUVar8.text = pSVar15;
                pTVar1 = this.JJMOAMBLDHO.Find("Friend_Top_Info/Tit_Bar_Get_friend/Icon/Label");
                pUVar8 = pTVar1.GetComponent<UILabel>();
                pTVar14 = TableManager.Instance;
                pSVar15 = pTVar14.GetDescription("friend_default_023");
                pUVar8.text = pSVar15;
                if ((this.JJMOAMBLDHO) != (null))
                {
                    pTVar1 = this.JJMOAMBLDHO.Find("Friend_Top_Info/Btn_Delete_Choice/Background/Label");
                    pUVar8 = pTVar1.GetComponent<UILabel>();
                    pTVar14 = TableManager.Instance;
                    if ((pTVar14) != (null))
                    {
                        pSVar15 = pTVar14.GetDescription("friend_default_013");
                        if ((pUVar8) != (null))
                        {
                            pUVar8.text = pSVar15;
                            return;
                        }
                    }
                }
            }
        }
    }

    public void AwakeGuild()
    {
        Transform pTVar1;
        GameObject pGVar2;
        GameObject[] pGVar3;
        UIToggle[] pUVar6;
        UIToggle pUVar7;
        UIGrid pUVar8;
        List<EventDelegate> pLVar10;

        pTVar1 = this.JJMOAMBLDHO.Find("Guild_Sub_Menu");
        pGVar2 = pTVar1.gameObject;
        this.DFNFNIJOFAJ = pGVar2;
        pGVar3 = new GameObject[2];
        pTVar1 = this.JJMOAMBLDHO.Find("Guild_Sub_Menu/Join_Us_Before");
        pGVar2 = pTVar1.gameObject;
        pGVar3[0] = pGVar2;
        pTVar1 = this.JJMOAMBLDHO.Find("Guild_Sub_Menu/Join_Us_After");
        pGVar2 = pTVar1.gameObject;
        pGVar3[1] = pGVar2;
        this.JIGHLHDOEPK = pGVar3;
        pUVar6 = new UIToggle[6];
        pTVar1 = this.JJMOAMBLDHO.Find("Guild_Sub_Menu/Join_Us_Before/Menu01");
        pUVar7 = pTVar1.GetComponent<UIToggle>();
        pUVar6[0] = pUVar7;
        pTVar1 = this.JJMOAMBLDHO.Find("Guild_Sub_Menu/Join_Us_Before/Menu02");
        pUVar7 = pTVar1.GetComponent<UIToggle>();
        pUVar6[1] = pUVar7;
        pTVar1 = this.JJMOAMBLDHO.Find("Guild_Sub_Menu/Join_Us_After/Menu01");
        pUVar7 = pTVar1.GetComponent<UIToggle>();
        pUVar6[2] = pUVar7;
        pTVar1 = this.JJMOAMBLDHO.Find("Guild_Sub_Menu/Join_Us_After/Menu02");
        pUVar7 = pTVar1.GetComponent<UIToggle>();
        pUVar6[3] = pUVar7;
        pTVar1 = this.JJMOAMBLDHO.Find("Guild_Sub_Menu/Join_Us_After/Menu03");
        pUVar7 = pTVar1.GetComponent<UIToggle>();
        pUVar6[4] = pUVar7;
        if ((this.JJMOAMBLDHO) != (null))
        {
            pTVar1 = this.JJMOAMBLDHO.Find("Guild_Sub_Menu/Join_Us_After/Menu04");
            pUVar7 = pTVar1.GetComponent<UIToggle>();
            pUVar6[5] = pUVar7;
            this.MEEODJAKBBB = pUVar6;
            pTVar1 = this.JJMOAMBLDHO.Find("Guild_Sub_Menu/Join_Us_After");
            pUVar8 = pTVar1.GetComponent<UIGrid>();
            pUVar6 = this.MEEODJAKBBB;
            this.IPFINIBDGCB = pUVar8;
            pLVar10 = pUVar6[5].onChange;
            EventDelegate.Set(pLVar10, this.ToggleGuildSearch);
            pUVar6 = this.MEEODJAKBBB;
            pLVar10 = pUVar6[0].onChange;
            EventDelegate.Set(pLVar10, this.ToggleGuildSearch);
            pUVar6 = this.MEEODJAKBBB;
            pLVar10 = pUVar6[1].onChange;
            EventDelegate.Set(pLVar10, this.ToggleGuildMake);
            pUVar6 = this.MEEODJAKBBB;
            pLVar10 = pUVar6[2].onChange;
            EventDelegate.Set(pLVar10, this.ToggleGuildInfo);
            pUVar6 = this.MEEODJAKBBB;
            pLVar10 = pUVar6[3].onChange;
            EventDelegate.Set(pLVar10, this.ToggleGuildReceive);
            pUVar6 = this.MEEODJAKBBB;
            if ((pUVar6[4]) != (null))
            {
                pLVar10 = pUVar6[4].onChange;
                EventDelegate.Set(pLVar10, this.ToggleGuildMember);
                pTVar1 = this.JJMOAMBLDHO.Find("Guild_Main");
                pGVar2 = pTVar1.gameObject;
                this.KIAPMAJPLID = pGVar2;
                pTVar1 = this.JJMOAMBLDHO.Find("Guild_Receive");
                pGVar2 = pTVar1.gameObject;
                this.CAADPLLLGFH = pGVar2;
                pTVar1 = this.JJMOAMBLDHO.Find("Guild_Member");
                pGVar2 = pTVar1.gameObject;
                this.PMJGGAFHGED = pGVar2;
                pTVar1 = this.JJMOAMBLDHO.Find("Guild_Make");
                if ((pTVar1) != (null))
                {
                    pGVar2 = pTVar1.gameObject;
                    this.MCMIFAKPBGC = pGVar2;
                    pTVar1 = this.JJMOAMBLDHO.Find("Guild_Info");
                    pGVar2 = pTVar1.gameObject;
                    this.JHPDDCGDPJJ = pGVar2;
                    pTVar1 = this.JJMOAMBLDHO.Find("Guild_Main/Scroll View/Grid");
                    if ((pTVar1) != (null))
                    {
                        this.FUN_01e6f424(pTVar1);
                        return;
                    }
                }
            }
        }
    }

    public void ClickBack()
    {
        UIManager this_00;

        this.SendChangeJoinType();
        this_00 = UIManager.Instance;
        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Community);
        return;
    }

    public void SetState(UI_Community.eSTATE IINBFAGPPKF)
    {
        if ((this.LLADDCOAGMM) != (IINBFAGPPKF))
        {
            this.LLADDCOAGMM = IINBFAGPPKF;
            if ((IINBFAGPPKF) == (eSTATE.GUILD))
            {
                this.ToggleTopGuild();
                return;
            }
            if ((IINBFAGPPKF) == (eSTATE.FRIEND))
            {
                this.ToggleTopFriend();
                return;
            }
        }
        return;
    }

    public void SetTopFriendBadge(int ECODDPAJPCL)
    {
        bool bVar1;
        Badge UVar2;
        UIToggle[] pUVar4;

        UVar2 = this.AAFHGEOMINI[0];
        if ((ECODDPAJPCL) < (1))
        {
            bVar1 = false;
        }
        else
        {
            pUVar4 = this.AFLFIPOJLAL;
            bVar1 = pUVar4[0].value;
            bVar1 = !bVar1;
        }
        UtilityClass.SetActiveSafe(UVar2.mGoCheck, bVar1);
        UVar2 = this.AAFHGEOMINI[1];
        if ((ECODDPAJPCL) < (1))
        {
            bVar1 = false;
        }
        else
        {
            pUVar4 = this.AFLFIPOJLAL;
            bVar1 = pUVar4[0].value;
        }
        UtilityClass.SetActiveSafe(UVar2.mGoCheck, bVar1);
        return;
    }

    public void ToggleTopFriend()
    {
        bool bVar1;
        UPSceneManager this_00;
        GameObject pGVar4;
        GameObject[] pGVar5;
        UIToggle[] pUVar6;

        pUVar6 = this.AFLFIPOJLAL;
        pGVar4 = this.DGOJPNCMNIG;
        bVar1 = pUVar6[0].value;
        UtilityClass.SetActiveSafe(pGVar4, bVar1);
        pUVar6 = this.AFLFIPOJLAL;
        pGVar4 = this.DFNFNIJOFAJ;
        bVar1 = pUVar6[1].value;
        UtilityClass.SetActiveSafe(pGVar4, bVar1);
        pUVar6 = this.AFLFIPOJLAL;
        bVar1 = pUVar6[0].value;
        if (!(bVar1))
        {
            return;
        }
        this.SendChangeJoinType();
        pGVar5 = this.JIGHLHDOEPK;
        pGVar4 = pGVar5[0];
        UtilityClass.SetActiveSafe(pGVar4, false);
        pGVar5 = this.JIGHLHDOEPK;
        UtilityClass.SetActiveSafe(pGVar5[1], false);
        UtilityClass.SetActiveSafe(this.KIAPMAJPLID, false);
        UtilityClass.SetActiveSafe(this.CAADPLLLGFH, false);
        UtilityClass.SetActiveSafe(this.PMJGGAFHGED, false);
        UtilityClass.SetActiveSafe(this.MCMIFAKPBGC, false);
        UtilityClass.SetActiveSafe(this.JHPDDCGDPJJ, false);
        pUVar6 = this.MMDOFCILFOK;
        pUVar6[0].Set(true, true);
        if ((this.CMPEDCFMDKB) == (false))
        {
            this.ToggleFriendList();
        }
        this.CMPEDCFMDKB = false;
        this_00 = UPSceneManager.Instance;
        this_00.EndFade(null, 0.5f);
        return;
    }

    public void UpdateGuild()
    {
        bool bVar1;
        string pSVar3;
        string pSVar4;
        UIInput pUVar5;
        GameObject pGVar6;

        bVar1 = this.MCMIFAKPBGC.activeSelf;
        if (!(bVar1))
        {
            return;
        }
        bVar1 = this.MDFPALKJCBC.isSelected;
        if (bVar1)
        {
            bVar1 = this.MDFPALKJCBC.isSelected;
            if (bVar1)
            {
                pSVar3 = this.MDFPALKJCBC.value;
                pSVar4 = this.MDFPALKJCBC.defaultText;
                bVar1 = pSVar3.Equals(pSVar4);
                if (bVar1)
                {
                    pUVar5 = this.MDFPALKJCBC;
                    pSVar3 = string.Empty;
                    pUVar5.Set(pSVar3, true);
                }
            }
        }
        else
        {
            var pUVar2 = this.MDFPALKJCBC.value;
            bVar1 = this.CheckGuildNameValid(pUVar2);
            if (bVar1)
            {
                bVar1 = this.MDFPALKJCBC.isSelected;
                if (bVar1)
                {
                    pSVar3 = this.MDFPALKJCBC.value;
                    pSVar4 = this.MDFPALKJCBC.defaultText;
                    bVar1 = pSVar3.Equals(pSVar4);
                    if (bVar1)
                    {
                        pUVar5 = this.MDFPALKJCBC;
                        pSVar3 = string.Empty;
                        pUVar5.Set(pSVar3, true);
                    }
                }
            }
            else
            {
                pUVar5 = this.MDFPALKJCBC;
                pSVar3 = pUVar5.defaultText;
                pUVar5.Set(pSVar3, true);
            }
        }
        bVar1 = this.KGNJBMNBACF.isSelected;
        if (!(bVar1))
        {
            var pUVar2 = this.KGNJBMNBACF.value;
            bVar1 = this.CheckGuildIntroValid(pUVar2);
            if (!(bVar1))
            {
                pUVar5 = this.KGNJBMNBACF;
                pSVar3 = pUVar5.defaultText;
                pUVar5.Set(pSVar3, true);
                pGVar6 = this.ELFJLMOALPA;
                UtilityClass.SetActiveSafe(pGVar6, true);
                pGVar6 = this.JCEKOPPOGMG;
                bVar1 = true;
                UtilityClass.SetActiveSafe(pGVar6, bVar1);
                return;
            }
        }
        bVar1 = this.KGNJBMNBACF.isSelected;
        if (bVar1)
        {
            pSVar3 = this.KGNJBMNBACF.value;
            pSVar4 = this.KGNJBMNBACF.defaultText;
            bVar1 = pSVar3.Equals(pSVar4);
            if (!(bVar1))
            {
                return;
            }
            this.KGNJBMNBACF.Set(String.Empty, true);
        }
        pGVar6 = this.ELFJLMOALPA;
        UtilityClass.SetActiveSafe(pGVar6, false);
        pGVar6 = this.JCEKOPPOGMG;
        bVar1 = false;
        UtilityClass.SetActiveSafe(pGVar6, bVar1);
        return;
    }

    private void FUN_01e6f424(Transform param_1)
    {
        UI_UPGridReuse pUVar1;
        Transform pTVar2;
        GameObject pGVar3;
        UI_GuildEmblem pUVar4;
        UIButton pUVar5;
        UIInput pUVar6;
        UILabel pUVar7;
        TableManager pTVar9;
        string pSVar10;
        UIButton pUVar11;
        Transform pTVar13;
        UIToggle pUVar14;
        UI_Community unaff_x19;
        List<EventDelegate> pLVar15;
        GameTableDataStr GVar16;

        unaff_x19 = this;

        pUVar1 = param_1.GetComponent<UI_UPGridReuse>();
        unaff_x19.OJJIMNJFOIB = pUVar1;
        pUVar1.InitSlots<UI_GuildMainSlot>(this.InitGuildMainSlots);
        pTVar2 = unaff_x19.JJMOAMBLDHO.Find("Guild_Make/Emblem");
        pGVar3 = pTVar2.gameObject;
        pUVar4 = pGVar3.AddComponent<UI_GuildEmblem>();
        unaff_x19.FKIBBJIIDFN = pUVar4;
        pTVar2 = unaff_x19.JJMOAMBLDHO.Find("Guild_Make/Btn_Change");
        pUVar5 = pTVar2.GetComponent<UIButton>();
        unaff_x19.BOKHCJBIIOD = pUVar5;
        pTVar2 = unaff_x19.JJMOAMBLDHO.Find("Guild_Make/Make_Pay_bg/Btn_Make");
        pUVar5 = pTVar2.GetComponent<UIButton>();
        unaff_x19.MFGDBACBDKO = pUVar5;
        pTVar2 = unaff_x19.JJMOAMBLDHO.Find("Guild_Make/Make_Name/Text_Box/Label");
        pUVar6 = pTVar2.GetComponent<UIInput>();
        unaff_x19.MDFPALKJCBC = pUVar6;
        pTVar2 = unaff_x19.JJMOAMBLDHO.Find("Guild_Make/Make_Intro/Text_Box");
        pUVar6 = pTVar2.GetComponent<UIInput>();
        unaff_x19.KGNJBMNBACF = pUVar6;
        pTVar2 = unaff_x19.JJMOAMBLDHO.Find("Guild_Make/Make_Intro/Text_Box/Icon_Img");
        pGVar3 = pTVar2.gameObject;
        unaff_x19.ELFJLMOALPA = pGVar3;
        pTVar2 = unaff_x19.JJMOAMBLDHO.Find("Guild_Make/Make_Intro/Text_Box/Icon");
        pGVar3 = pTVar2.gameObject;
        unaff_x19.JCEKOPPOGMG = pGVar3;
        pTVar2 = unaff_x19.JJMOAMBLDHO.Find("Guild_Make/Make_Intro/Text_Box/Label_Length");
        pUVar7 = pTVar2.GetComponent<UILabel>();
        unaff_x19.EKDIPCDNPPO = pUVar7;
        pLVar15 = unaff_x19.BOKHCJBIIOD.onClick;
        EventDelegate.Set(pLVar15, this.ClickGuildMakeEmblem);
        pLVar15 = unaff_x19.MFGDBACBDKO.onClick;
        EventDelegate.Set(pLVar15, this.ClickGuildMake);
        pLVar15 = unaff_x19.MDFPALKJCBC.onSubmit;
        EventDelegate.Set(pLVar15, this.SubmitGuildName);
        pLVar15 = unaff_x19.KGNJBMNBACF.onSubmit;
        EventDelegate.Set(pLVar15, this.SubmitGuildIntro);
        pLVar15 = unaff_x19.KGNJBMNBACF.onChange;
        EventDelegate.Set(pLVar15, this.SetIntroTextLength);
        unaff_x19.MDFPALKJCBC.selectAllTextOnFocus = false;
        unaff_x19.KGNJBMNBACF.selectAllTextOnFocus = false;
        pUVar6 = unaff_x19.MDFPALKJCBC;
        pTVar9 = TableManager.Instance;
        pSVar10 = pTVar9.GetDescription("common_msg0033");
        pUVar6.defaultText = pSVar10;
        unaff_x19.KGNJBMNBACF.defaultText = String.Empty;
        pTVar2 = unaff_x19.KGNJBMNBACF.transform;
        pTVar2 = pTVar2.Find("Icon/Label_Default");
        pUVar7 = pTVar2.GetComponent<UILabel>();
        pTVar9 = TableManager.Instance;
        pSVar10 = pTVar9.GetDescription("guild_create_06");
        pUVar7.text = pSVar10;
        pTVar2 = unaff_x19.JJMOAMBLDHO.Find("Guild_Info/Emblem");
        pGVar3 = pTVar2.gameObject;
        pUVar4 = pGVar3.AddComponent<UI_GuildEmblem>();
        unaff_x19.KCCIFKADEKC = pUVar4;
        pTVar2 = unaff_x19.JJMOAMBLDHO.Find("Guild_Info/Label_Guild_Name");
        pUVar7 = pTVar2.GetComponent<UILabel>();
        unaff_x19.CCBCGCDLMCC = pUVar7;
        pTVar2 = unaff_x19.JJMOAMBLDHO.Find("Guild_Info/Label_Guild_Master");
        pUVar7 = pTVar2.GetComponent<UILabel>();
        unaff_x19.NJKNPEDHPDN = pUVar7;
        pTVar2 = unaff_x19.JJMOAMBLDHO.Find("Guild_Info/Guild_Intro/Btn_Edit");
        pUVar5 = pTVar2.GetComponent<UIButton>();
        unaff_x19.ADAKPBPNFMD = pUVar5;
        pTVar2 = unaff_x19.JJMOAMBLDHO.Find("Guild_Info/Guild_Notice/Btn_Edit");
        pUVar5 = pTVar2.GetComponent<UIButton>();
        unaff_x19.IKLBKIJPKGI = pUVar5;
        pTVar2 = unaff_x19.JJMOAMBLDHO.Find("Guild_Info/Guild_Intro/Scroll View/Label");
        pUVar7 = pTVar2.GetComponent<UILabel>();
        unaff_x19.AILCAAAPKAC = pUVar7;
        pTVar2 = unaff_x19.JJMOAMBLDHO.Find("Guild_Info/Guild_Notice/Scroll View/Label");
        pUVar7 = pTVar2.GetComponent<UILabel>();
        unaff_x19.FKLCIANKGHO = pUVar7;
        pUVar6 = unaff_x19.AILCAAAPKAC.GetComponent<UIInput>();
        unaff_x19.IPOHIBJOKMB = pUVar6;
        pUVar6.selectAllTextOnFocus = false;
        unaff_x19.IPOHIBJOKMB.enabled = false;
        pUVar6 = unaff_x19.FKLCIANKGHO.GetComponent<UIInput>();
        unaff_x19.NKNJHFBAHAM = pUVar6;
        pUVar6.selectAllTextOnFocus = false;
        unaff_x19.NKNJHFBAHAM.enabled = false;
        pTVar2 = unaff_x19.JJMOAMBLDHO.Find("Guild_Info/Guild_Intro/Scroll View");
        pGVar3 = pTVar2.gameObject;
        unaff_x19.HKBNIKJIJKK = pGVar3;
        pTVar2 = unaff_x19.JJMOAMBLDHO.Find("Guild_Info/Guild_Notice/Scroll View");
        pGVar3 = pTVar2.gameObject;
        unaff_x19.CCBEBOPGOIN = pGVar3;
        pLVar15 = unaff_x19.ADAKPBPNFMD.onClick;
        EventDelegate.Set(pLVar15, this.ClickGuildInfoEditIntro);
        pLVar15 = unaff_x19.IKLBKIJPKGI.onClick;
        EventDelegate.Set(pLVar15, this.ClickGuildInfoEditNotice);
        pLVar15 = unaff_x19.IPOHIBJOKMB.onSubmit;
        EventDelegate.Set(pLVar15, this.SubmitGuildInfoIntro);
        pLVar15 = unaff_x19.NKNJHFBAHAM.onSubmit;
        EventDelegate.Set(pLVar15, this.SubmitGuildInfoNotice);
        pTVar2 = unaff_x19.JJMOAMBLDHO.Find("Guild_Info/Guild_Intro/Icon/Label_Ask");
        pUVar7 = pTVar2.GetComponent<UILabel>();
        pTVar9 = TableManager.Instance;
        pSVar10 = pTVar9.GetDescription("guild_create_05");
        pUVar7.text = pSVar10;
        pTVar2 = unaff_x19.JJMOAMBLDHO.Find("Guild_Info/Guild_Notice/Icon/Label_Ask");
        pUVar7 = pTVar2.GetComponent<UILabel>();
        pTVar9 = TableManager.Instance;
        pSVar10 = pTVar9.GetDescription("guild_info_13");
        pUVar7.text = pSVar10;
        pTVar2 = unaff_x19.ADAKPBPNFMD.transform;
        pTVar2 = pTVar2.Find("Label");
        pUVar7 = pTVar2.GetComponent<UILabel>();
        pTVar9 = TableManager.Instance;
        pSVar10 = pTVar9.GetDescription("guild_info_14");
        pUVar7.text = pSVar10;
        pTVar2 = unaff_x19.IKLBKIJPKGI.transform;
        pTVar2 = pTVar2.Find("Label");
        pUVar7 = pTVar2.GetComponent<UILabel>();
        pTVar9 = TableManager.Instance;
        pSVar10 = pTVar9.GetDescription("guild_info_14");
        pUVar7.text = pSVar10;
        pTVar2 = unaff_x19.JJMOAMBLDHO.Find("Guild_Info/Guild_Attend_Check/Text_bg/Label_Yesterday/Label");
        pUVar7 = pTVar2.GetComponent<UILabel>();
        unaff_x19.KPCDMMJCAMI = pUVar7;
        pTVar2 = unaff_x19.JJMOAMBLDHO.Find("Guild_Info/Guild_Attend_Check/Text_bg/Label_Today/Label");
        pUVar7 = pTVar2.GetComponent<UILabel>();
        unaff_x19.MIFDMOJOKDA = pUVar7;
        pTVar2 = unaff_x19.JJMOAMBLDHO.Find("Guild_Info/Guild_Attend_Check/Button_Attend_Check/Dim");
        pGVar3 = pTVar2.gameObject;
        unaff_x19.ABIKPOIHMIH = pGVar3;
        pTVar2 = unaff_x19.JJMOAMBLDHO.Find("Guild_Info/Guild_Attend_Check/Button_Attend_Check/Label");
        pUVar7 = pTVar2.GetComponent<UILabel>();
        unaff_x19.EAIOMHDOBDM = pUVar7;
        pTVar2 = unaff_x19.JJMOAMBLDHO.Find("Guild_Info/Guild_Attend_Check/Button_Attend_Check/Badge");
        pGVar3 = pTVar2.gameObject;
        unaff_x19.JMHDBJEFJAN = pGVar3;
        pTVar2 = unaff_x19.JJMOAMBLDHO.Find("Guild_Info/Guild_Attend_Check/Button_Reward_Get/Dim");
        pGVar3 = pTVar2.gameObject;
        unaff_x19.JNKNNLEHOMA = pGVar3;
        pTVar2 = unaff_x19.JJMOAMBLDHO.Find("Guild_Info/Guild_Attend_Check/Button_Reward_Get/Label");
        pUVar7 = pTVar2.GetComponent<UILabel>();
        unaff_x19.AJOBBKGJPEB = pUVar7;
        pTVar2 = unaff_x19.JJMOAMBLDHO.Find("Guild_Info/Guild_Attend_Check/Button_Reward_Get/Badge");
        pGVar3 = pTVar2.gameObject;
        unaff_x19.DLFAFCBBIGG = pGVar3;
        pTVar2 = unaff_x19.JJMOAMBLDHO.Find("Guild_Info/Guild_Attend_Check/Text_bg/Button_Reward");
        pUVar11 = pTVar2.GetComponent<UIButton>();
        pLVar15 = pUVar11.onClick;
        EventDelegate.Set(pLVar15, this.ClickAttendRewardPopup);
        pTVar2 = unaff_x19.JJMOAMBLDHO.Find("Guild_Info/Guild_Attend_Check/Button_Attend_Check");
        pUVar11 = pTVar2.GetComponent<UIButton>();
        pLVar15 = pUVar11.onClick;
        EventDelegate.Set(pLVar15, this.ClickAttendCheck);
        pTVar2 = unaff_x19.JJMOAMBLDHO.Find("Guild_Info/Guild_Attend_Check/Button_Reward_Get");
        pUVar11 = pTVar2.GetComponent<UIButton>();
        pLVar15 = pUVar11.onClick;
        EventDelegate.Set(pLVar15, this.ClickAttendRewardGet);
        pTVar2 = unaff_x19.JJMOAMBLDHO.Find("Guild_Info/Guild_Attend_Check/Icon/Label_Ask");
        pUVar7 = pTVar2.GetComponent<UILabel>();
        pTVar9 = TableManager.Instance;
        pSVar10 = pTVar9.GetDescription("guild_attendance_15");
        pUVar7.text = pSVar10;
        pTVar2 = unaff_x19.JJMOAMBLDHO.Find("Guild_Info/Guild_Attend_Check/Text_bg/Label_Yesterday");
        pUVar7 = pTVar2.GetComponent<UILabel>();
        pTVar9 = TableManager.Instance;
        pSVar10 = pTVar9.GetDescription("guild_attendance_02");
        pUVar7.text = pSVar10;
        pTVar2 = unaff_x19.JJMOAMBLDHO.Find("Guild_Info/Guild_Attend_Check/Text_bg/Label_Today");
        pUVar7 = pTVar2.GetComponent<UILabel>();
        pTVar9 = TableManager.Instance;
        pSVar10 = pTVar9.GetDescription("guild_attendance_03");
        pUVar7.text = pSVar10;
        pTVar2 = unaff_x19.JJMOAMBLDHO.Find("Guild_Info/Guild_Attend_Check/Text_bg/Button_Reward/Label");
        pUVar7 = pTVar2.GetComponent<UILabel>();
        pTVar9 = TableManager.Instance;
        pSVar10 = pTVar9.GetDescription("guild_attendance_01");
        pUVar7.text = pSVar10;
        pUVar7 = unaff_x19.EAIOMHDOBDM;
        pTVar9 = TableManager.Instance;
        pSVar10 = pTVar9.GetDescription("guild_attendance_04");
        pUVar7.text = pSVar10;
        pUVar7 = unaff_x19.AJOBBKGJPEB;
        pTVar9 = TableManager.Instance;
        pSVar10 = pTVar9.GetDescription("guild_attendance_06");
        pUVar7.text = pSVar10;
        pTVar2 = unaff_x19.JJMOAMBLDHO.Find("Guild_Receive/Guild_Title_bg/Icon/Label");
        pUVar7 = pTVar2.GetComponent<UILabel>();
        unaff_x19.JHGAPOEELLJ = pUVar7;
        pTVar2 = unaff_x19.JJMOAMBLDHO.Find("Guild_Receive/Guild_Title_bg/Label_Member_Num");
        pUVar7 = pTVar2.GetComponent<UILabel>();
        unaff_x19.COHGONPEMIJ = pUVar7;
        pTVar2 = unaff_x19.JJMOAMBLDHO.Find("Guild_Receive/Default_Icon");
        pGVar3 = pTVar2.gameObject;
        unaff_x19.NOGOMJKJIFP = pGVar3;
        pTVar2 = unaff_x19.JJMOAMBLDHO.Find("Guild_Receive/Scroll View/Grid");
        var pUVar11_00 = pTVar2.GetComponent<UI_UPGridReuse>();
        unaff_x19.IMHCHJNKGLC = pUVar11_00;
        pUVar11_00.InitSlots<UI_GuildReceiveSlot>(this.InitReceiveSlots);
        pTVar2 = unaff_x19.JJMOAMBLDHO.Find("Guild_Member/Guild_Title_bg/Icon/Label");
        pUVar7 = pTVar2.GetComponent<UILabel>();
        unaff_x19.DMOJGPGJDJL = pUVar7;
        pTVar2 = unaff_x19.JJMOAMBLDHO.Find("Guild_Member/Label_Friend_Num");
        pUVar7 = pTVar2.GetComponent<UILabel>();
        unaff_x19.PMAGNPIOFOF = pUVar7;
        pTVar2 = unaff_x19.JJMOAMBLDHO.Find("Guild_Member/Btn_Delete");
        pUVar5 = pTVar2.GetComponent<UIButton>();
        unaff_x19.JNHBEFLMNNE = pUVar5;
        pTVar2 = unaff_x19.JJMOAMBLDHO.Find("Guild_Member/Btn_Delete_Choice");
        pUVar5 = pTVar2.GetComponent<UIButton>();
        unaff_x19.HOCHIOPGGGG = pUVar5;
        pTVar2 = unaff_x19.JJMOAMBLDHO.Find("Guild_Member/Bottom_Btn_Menu/Btn_Breakup");
        pUVar5 = pTVar2.GetComponent<UIButton>();
        unaff_x19.MPFJNCKFEEM = pUVar5;
        pTVar2 = unaff_x19.JJMOAMBLDHO.Find("Guild_Member/Bottom_Btn_Menu/Btn_Master");
        pUVar5 = pTVar2.GetComponent<UIButton>();
        unaff_x19.IDAFJAMNMFK = pUVar5;
        pTVar2 = unaff_x19.JJMOAMBLDHO.Find("Guild_Member/Bottom_Btn_Menu/Btn_SubMaster");
        pUVar5 = pTVar2.GetComponent<UIButton>();
        unaff_x19.FPJIICFIMCP = pUVar5;
        pTVar2 = unaff_x19.JJMOAMBLDHO.Find("Guild_Member/Bottom_Btn_Menu/Btn_Out");
        pUVar5 = pTVar2.GetComponent<UIButton>();
        unaff_x19.OADMKPDPMFN = pUVar5;
        pTVar2 = unaff_x19.JJMOAMBLDHO.Find("Guild_Member/Bottom_Btn_Menu/Label_Out_Reserve");
        pGVar3 = pTVar2.gameObject;
        unaff_x19.KGLDBLIGHNE = pGVar3;
        pTVar2 = unaff_x19.JJMOAMBLDHO.Find("Guild_Member/Scroll View/Grid");
        pUVar11_00 = pTVar2.GetComponent<UI_UPGridReuse>();
        unaff_x19.BFEIKAGBGFK = pUVar11_00;
        pUVar11_00.InitSlots<UI_GuildMemberSlot>(this.InitMemberSlots);
        pLVar15 = unaff_x19.JNHBEFLMNNE.onClick;
        EventDelegate.Set(pLVar15, this.ClickGuildMemberDelete);
        pLVar15 = unaff_x19.HOCHIOPGGGG.onClick;
        EventDelegate.Set(pLVar15, this.ClickGuildMemberSelectDelete);
        pLVar15 = unaff_x19.MPFJNCKFEEM.onClick;
        EventDelegate.Set(pLVar15, this.ClickGuildMemberBreak);
        pLVar15 = unaff_x19.IDAFJAMNMFK.onClick;
        EventDelegate.Set(pLVar15, this.ClickGuildMemberMaster);
        pLVar15 = unaff_x19.FPJIICFIMCP.onClick;
        EventDelegate.Set(pLVar15, this.ClickGuildMemberSubMaster);
        pLVar15 = unaff_x19.OADMKPDPMFN.onClick;
        EventDelegate.Set(pLVar15, this.ClickGuildMemberBreak);
        pTVar2 = unaff_x19.JJMOAMBLDHO.Find("Guild_Sub_Menu/Join_Us_After/Menu02/Badge_Check");
        pGVar3 = pTVar2.gameObject;
        pTVar2 = unaff_x19.JJMOAMBLDHO;
        unaff_x19.KLNEEHFPKGG.mGoCheck = pGVar3;
        pTVar2 = pTVar2.Find("Guild_Sub_Menu/Join_Us_After/Menu01/Badge_Check");
        pGVar3 = pTVar2.gameObject;
        unaff_x19.EMHPFANCDHN = pGVar3;
        pTVar2 = unaff_x19.JJMOAMBLDHO.Find("Guild_Sub_Menu/Join_Us_Before/Menu01/Checkmark/Label");
        pUVar7 = pTVar2.GetComponent<UILabel>();
        pTVar9 = TableManager.Instance;
        pSVar10 = pTVar9.GetDescription("guild_search_08");
        pUVar7.text = pSVar10;
        pTVar2 = unaff_x19.JJMOAMBLDHO.Find("Guild_Sub_Menu/Join_Us_Before/Menu01/Background/Label");
        pUVar7 = pTVar2.GetComponent<UILabel>();
        pTVar9 = TableManager.Instance;
        pSVar10 = pTVar9.GetDescription("guild_search_08");
        pUVar7.text = pSVar10;
        pTVar2 = unaff_x19.JJMOAMBLDHO.Find("Guild_Sub_Menu/Join_Us_Before/Menu02/Checkmark/Label");
        pUVar7 = pTVar2.GetComponent<UILabel>();
        pTVar9 = TableManager.Instance;
        pSVar10 = pTVar9.GetDescription("guild_create_23");
        pUVar7.text = pSVar10;
        pTVar2 = unaff_x19.JJMOAMBLDHO.Find("Guild_Sub_Menu/Join_Us_Before/Menu02/Background/Label");
        pUVar7 = pTVar2.GetComponent<UILabel>();
        pTVar9 = TableManager.Instance;
        pSVar10 = pTVar9.GetDescription("guild_create_23");
        pUVar7.text = pSVar10;
        pTVar2 = unaff_x19.JJMOAMBLDHO.Find("Guild_Sub_Menu/Join_Us_After/Menu01/Checkmark/Label");
        pUVar7 = pTVar2.GetComponent<UILabel>();
        pTVar9 = TableManager.Instance;
        pSVar10 = pTVar9.GetDescription("guardianmanage_0005");
        pUVar7.text = pSVar10;
        pTVar2 = unaff_x19.JJMOAMBLDHO.Find("Guild_Sub_Menu/Join_Us_After/Menu01/Background/Label");
        pUVar7 = pTVar2.GetComponent<UILabel>();
        pTVar9 = TableManager.Instance;
        pSVar10 = pTVar9.GetDescription("guardianmanage_0005");
        pUVar7.text = pSVar10;
        pTVar2 = unaff_x19.JJMOAMBLDHO.Find("Guild_Sub_Menu/Join_Us_After/Menu02/Checkmark/Label");
        pUVar7 = pTVar2.GetComponent<UILabel>();
        pTVar9 = TableManager.Instance;
        pSVar10 = pTVar9.GetDescription("guild_info_10");
        pUVar7.text = pSVar10;
        pTVar2 = unaff_x19.JJMOAMBLDHO.Find("Guild_Sub_Menu/Join_Us_After/Menu02/Background/Label");
        pUVar7 = pTVar2.GetComponent<UILabel>();
        pTVar9 = TableManager.Instance;
        pSVar10 = pTVar9.GetDescription("guild_info_10");
        pUVar7.text = pSVar10;
        pTVar2 = unaff_x19.JJMOAMBLDHO.Find("Guild_Sub_Menu/Join_Us_After/Menu03/Checkmark/Label");
        pUVar7 = pTVar2.GetComponent<UILabel>();
        pTVar9 = TableManager.Instance;
        pSVar10 = pTVar9.GetDescription("guild_info_11");
        pUVar7.text = pSVar10;
        pTVar2 = unaff_x19.JJMOAMBLDHO.Find("Guild_Sub_Menu/Join_Us_After/Menu03/Background/Label");
        pUVar7 = pTVar2.GetComponent<UILabel>();
        pTVar9 = TableManager.Instance;
        pSVar10 = pTVar9.GetDescription("guild_info_11");
        pUVar7.text = pSVar10;
        pTVar2 = unaff_x19.JJMOAMBLDHO.Find("Guild_Sub_Menu/Join_Us_After/Menu04/Checkmark/Label");
        pUVar7 = pTVar2.GetComponent<UILabel>();
        pTVar9 = TableManager.Instance;
        pSVar10 = pTVar9.GetDescription("guild_search_08");
        pUVar7.text = pSVar10;
        pTVar2 = unaff_x19.JJMOAMBLDHO.Find("Guild_Sub_Menu/Join_Us_After/Menu04/Background/Label");
        pUVar7 = pTVar2.GetComponent<UILabel>();
        pTVar9 = TableManager.Instance;
        pSVar10 = pTVar9.GetDescription("guild_search_08");
        pUVar7.text = pSVar10;
        pTVar2 = unaff_x19.JJMOAMBLDHO.Find("Guild_Make/Make_Name/Title_bg01/Icon/Label");
        pUVar7 = pTVar2.GetComponent<UILabel>();
        pTVar9 = TableManager.Instance;
        pSVar10 = pTVar9.GetDescription("guild_create_01");
        pUVar7.text = pSVar10;
        pTVar2 = unaff_x19.JJMOAMBLDHO.Find("Guild_Make/Title_bg02/Icon/Label");
        pUVar7 = pTVar2.GetComponent<UILabel>();
        pTVar9 = TableManager.Instance;
        pSVar10 = pTVar9.GetDescription("guild_create_03");
        pUVar7.text = pSVar10;
        pTVar2 = unaff_x19.JJMOAMBLDHO.Find("Guild_Make/Btn_Change/Label");
        pUVar7 = pTVar2.GetComponent<UILabel>();
        pTVar9 = TableManager.Instance;
        pSVar10 = pTVar9.GetDescription("guild_create_04");
        pUVar7.text = pSVar10;
        pTVar2 = unaff_x19.JJMOAMBLDHO.Find("Guild_Make/Make_Intro/Title_bg01/Icon/Label");
        pUVar7 = pTVar2.GetComponent<UILabel>();
        pTVar9 = TableManager.Instance;
        pSVar10 = pTVar9.GetDescription("guild_create_05");
        pUVar7.text = pSVar10;
        pTVar2 = unaff_x19.JJMOAMBLDHO.Find("Guild_Make/Make_Pay_bg/Label_Terms");
        pUVar7 = pTVar2.GetComponent<UILabel>();
        pTVar9 = TableManager.Instance;
        pSVar10 = pTVar9.GetDescription("guild_create_08");
        pTVar9 = TableManager.Instance;
        GVar16 = pTVar9.GetGameInfo(0x494a9, 0);
        pSVar10 = UtilityClass.StrFormat(pSVar10, GVar16.mValue01);
        pUVar7.text = pSVar10;
        pTVar2 = unaff_x19.JJMOAMBLDHO.Find("Guild_Make/Make_Pay_bg/Label_Pay_Num");
        pUVar7 = pTVar2.GetComponent<UILabel>();
        pTVar9 = TableManager.Instance;
        GVar16 = pTVar9.GetGameInfo(0x494aa, 0);
        pSVar10 = UtilityClass.StrFormat("{0:n0}", GVar16.mValue01);
        pUVar7.text = pSVar10;
        pTVar2 = unaff_x19.JJMOAMBLDHO.Find("Guild_Make/Make_Pay_bg/Btn_Make/Label");
        pUVar7 = pTVar2.GetComponent<UILabel>();
        pTVar9 = TableManager.Instance;
        pSVar10 = pTVar9.GetDescription("guild_create_09");
        pUVar7.text = pSVar10;
        pTVar2 = unaff_x19.JJMOAMBLDHO.Find("Guild_Member/Bottom_Btn_Menu/Btn_Breakup/Label");
        pUVar7 = pTVar2.GetComponent<UILabel>();
        pTVar9 = TableManager.Instance;
        pSVar10 = pTVar9.GetDescription("guild_member_01");
        pUVar7.text = pSVar10;
        pTVar2 = unaff_x19.JJMOAMBLDHO.Find("Guild_Member/Bottom_Btn_Menu/Btn_Out/Label");
        pUVar7 = pTVar2.GetComponent<UILabel>();
        pTVar9 = TableManager.Instance;
        pSVar10 = pTVar9.GetDescription("guild_member_23");
        pUVar7.text = pSVar10;
        pTVar2 = unaff_x19.JJMOAMBLDHO.Find("Guild_Member/Bottom_Btn_Menu/Btn_Master/Label");
        pUVar7 = pTVar2.GetComponent<UILabel>();
        pTVar9 = TableManager.Instance;
        pSVar10 = pTVar9.GetDescription("guild_member_02");
        pUVar7.text = pSVar10;
        pTVar2 = unaff_x19.JJMOAMBLDHO.Find("Guild_Member/Bottom_Btn_Menu/Btn_SubMaster/Label");
        pUVar7 = pTVar2.GetComponent<UILabel>();
        pTVar9 = TableManager.Instance;
        pSVar10 = pTVar9.GetDescription("guild_member_03");
        pUVar7.text = pSVar10;
        pTVar2 = unaff_x19.JJMOAMBLDHO.Find("Guild_Member/Btn_Delete_Choice/Background/Label");
        pUVar7 = pTVar2.GetComponent<UILabel>();
        pTVar9 = TableManager.Instance;
        pSVar10 = pTVar9.GetDescription("friend_default_013");
        pUVar7.text = pSVar10;
        pTVar2 = unaff_x19.JJMOAMBLDHO.Find("Guild_Receive/Default_Icon/Label");
        pUVar7 = pTVar2.GetComponent<UILabel>();
        pTVar9 = TableManager.Instance;
        pSVar10 = pTVar9.GetDescription("guild_request_02");
        pUVar7.text = pSVar10;
        pTVar2 = unaff_x19.JJMOAMBLDHO.Find("Guild_Make/Guild_JoinMethod");
        pTVar13 = pTVar2.Find("Icon/Label_Ask");
        pUVar7 = pTVar13.GetComponent<UILabel>();
        pTVar9 = TableManager.Instance;
        pSVar10 = pTVar9.GetDescription("guild_info_03_0");
        pUVar7.text = pSVar10;
        pTVar13 = pTVar2.Find("Toggle_01");
        pUVar14 = pTVar13.GetComponent<UIToggle>();
        unaff_x19.NHEKEPEEIBM = pUVar14;
        pTVar13 = pUVar14.transform;
        pTVar13 = pTVar13.Find("Label");
        pUVar7 = pTVar13.GetComponent<UILabel>();
        pTVar9 = TableManager.Instance;
        pSVar10 = pTVar9.GetDescription("guild_info_03_3");
        pUVar7.text = pSVar10;
        pLVar15 = unaff_x19.NHEKEPEEIBM.onChange;
        EventDelegate.Set(pLVar15, () =>
        {
            bool bVar1;
            bVar1 = this.NHEKEPEEIBM.value;
            if (bVar1)
            {
                this.LBNEBPECGBO = eGUILD_JOIN_TYPE.APPLY;
            }
            return;
        });
        pTVar2 = pTVar2.Find("Toggle_02");
        pUVar14 = pTVar2.GetComponent<UIToggle>();
        unaff_x19.EPLLMECOHEI = pUVar14;
        pTVar2 = pUVar14.transform;
        pTVar2 = pTVar2.Find("Label");
        pUVar7 = pTVar2.GetComponent<UILabel>();
        pTVar9 = TableManager.Instance;
        pSVar10 = pTVar9.GetDescription("guild_info_03_2");
        pUVar7.text = pSVar10;
        pLVar15 = unaff_x19.EPLLMECOHEI.onChange;
        EventDelegate.Set(pLVar15, () =>
        {
            bool bVar1;
            bVar1 = this.NHEKEPEEIBM.value;
            if (bVar1)
            {
                this.LBNEBPECGBO = eGUILD_JOIN_TYPE.DIRECTLY;
            }
            return;
        });
        pTVar2 = unaff_x19.JJMOAMBLDHO.Find("Guild_Info/Guild_JoinMethod");
        pTVar13 = pTVar2.Find("Icon/Label_Ask");
        pUVar7 = pTVar13.GetComponent<UILabel>();
        pTVar9 = TableManager.Instance;
        pSVar10 = pTVar9.GetDescription("guild_info_03_0");
        pUVar7.text = pSVar10;
        pTVar13 = pTVar2.Find("Toggle_01");
        pUVar14 = pTVar13.GetComponent<UIToggle>();
        unaff_x19.BACIKMFMFOA = pUVar14;
        pTVar13 = pUVar14.transform;
        pTVar13 = pTVar13.Find("Label");
        pUVar7 = pTVar13.GetComponent<UILabel>();
        pTVar9 = TableManager.Instance;
        pSVar10 = pTVar9.GetDescription("guild_info_03_3");
        pUVar7.text = pSVar10;
        pLVar15 = unaff_x19.BACIKMFMFOA.onChange;
        EventDelegate.Set(pLVar15, () =>
        {
            bool bVar1;
            bVar1 = this.BACIKMFMFOA.value;
            if (bVar1)
            {
                this.ClickToggleChangeJoinType(eGUILD_JOIN_TYPE.APPLY);
                return;
            }
            return;
        });
        pTVar2 = pTVar2.Find("Toggle_02");
        pUVar14 = pTVar2.GetComponent<UIToggle>();
        unaff_x19.FEGHKHPFEEC = pUVar14;
        pTVar2 = pUVar14.transform;
        pTVar2 = pTVar2.Find("Label");
        pUVar7 = pTVar2.GetComponent<UILabel>();
        pTVar9 = TableManager.Instance;
        pSVar10 = pTVar9.GetDescription("guild_info_03_2");
        pUVar7.text = pSVar10;
        pLVar15 = unaff_x19.FEGHKHPFEEC.onChange;
        EventDelegate.Set(pLVar15, () =>
        {
            bool bVar1;

            bVar1 = this.FEGHKHPFEEC.value;
            if (bVar1)
            {
                this.ClickToggleChangeJoinType(eGUILD_JOIN_TYPE.DIRECTLY);
                return;
            }
            return;
        });
        pUVar7 = unaff_x19.KGLDBLIGHNE.GetComponent<UILabel>();
        pTVar9 = TableManager.Instance;
        pSVar10 = pTVar9.GetDescription("guild_info_03_6");
        pUVar7.text = pSVar10;
        return;
    }

    public void ToggleGuildMake()
    {
        throw new NotImplementedException();
    }

    public void ToggleGuildReceive()
    {
        throw new NotImplementedException();
    }

    public void ToggleGuildMember()
    {
        throw new NotImplementedException();
    }

    public bool CheckGuildNameValid(string _)
    {
        throw new NotImplementedException();
    }

    public bool CheckGuildIntroValid(string _)
    {
        throw new NotImplementedException();
    }

    public void ClickGuildMakeEmblem()
    {
        throw new NotImplementedException();
    }

    public void ClickGuildMake()
    {
        throw new NotImplementedException();
    }

    public void SubmitGuildName()
    {
        throw new NotImplementedException();
    }

    public void SubmitGuildIntro()
    {
        throw new NotImplementedException();
    }

    public void SetIntroTextLength()
    {
        throw new NotImplementedException();
    }

    public void ClickGuildInfoEditIntro()
    {
        throw new NotImplementedException();
    }

    public void ClickGuildInfoEditNotice()
    {
        throw new NotImplementedException();
    }

    public void SubmitGuildInfoIntro()
    {
        throw new NotImplementedException();
    }

    public void SubmitGuildInfoNotice()
    {
        throw new NotImplementedException();
    }

    public void ClickAttendRewardPopup()
    {
        throw new NotImplementedException();
    }

    public void ClickAttendCheck()
    {
        throw new NotImplementedException();
    }

    public void ClickAttendRewardGet()
    {
        throw new NotImplementedException();
    }

    public void ClickGuildMemberDelete()
    {
        throw new NotImplementedException();
    }

    public void ClickGuildMemberSelectDelete()
    {
        throw new NotImplementedException();
    }

    public void ClickGuildMemberBreak()
    {
        throw new NotImplementedException();
    }

    public void ClickGuildMemberMaster()
    {
        throw new NotImplementedException();
    }

    public void ClickGuildMemberSubMaster()
    {
        throw new NotImplementedException();
    }

    public void ClickFriendDelete()
    {
        int iVar1;
        UI_Community.FriendTabType UVar2;
        TableManager pTVar3;
        string NIALLLEJJJA;
        CommonMessageBox this_01;

        iVar1 = this.mFriendToggleUserIdList.Count;
        if ((iVar1) < (1))
        {
            this.OffFriendDeleteState();
            this.RefreshServerFriendList();
            return;
        }
        pTVar3 = TableManager.Instance;
        NIALLLEJJJA = pTVar3.GetDescription("friend_delete_all");
        var type = 1;
        UVar2 = this.currentFriendType;
        if ((UVar2) == (UI_Community.FriendTabType.ReceiveRequest))
        {
            pTVar3 = TableManager.Instance;
            NIALLLEJJJA = pTVar3.GetDescription("friend_offer_cancel_all");
            type = 2;
        }
        this_01 = CommonMessageBox.Instance;
        this_01.ShowYesNo(NIALLLEJJJA, string.Empty, string.Empty, (LNENGBAHBKI) =>
        {
            int OMFLOJFMKNO;
            NetworkManager this_00;
            HttpData_FriendDelete this_01;
            List<long> ALJLBKKCLKN;

            if ((LNENGBAHBKI) != (UI_MessageBox.Action.Yes))
            {
                return;
            }
            this_00 = NetworkManager.Instance;
            ALJLBKKCLKN = this.mFriendToggleUserIdList;
            OMFLOJFMKNO = type;
            this_01 = new(ALJLBKKCLKN, OMFLOJFMKNO);
            this_00.SendPacket<HttpData_FriendDelete>(this_01, (_) =>
            {
                this.OffFriendDeleteState();
                this.RefreshServerFriendList();
                return;
            }, true);
            return;
        });
        return;
    }

    public void ClickFriendDeleteState()
    {
        GameObject pGVar1;

        pGVar1 = this.FNJGHIMMJEG.gameObject;
        UtilityClass.SetActiveSafe(pGVar1, false);
        pGVar1 = this.OCFDOAADMJO.gameObject;
        UtilityClass.SetActiveSafe(pGVar1, true);
        this.RefreshServerFriendList();
        this.mFriendToggleUserIdList.Clear();
        return;
    }

    public void ClickFriendSendAll()
    {
        bool bVar1;
        int iVar2;
        object this_00;
        TableManager pTVar3;
        CommonMessageBox pCVar4;
        string pSVar5;
        List<long> pLVar6;
        UserInfo this_01;
        UserGoodsObj pGVar7;
        NetworkManager this_02;
        HttpData_FriendshipPointSend this_03;
        Action<Transform> this_04;
        int iVar8;
        List<FriendObj> this_05;
        FriendshipStr GStack_d8;

        pTVar3 = TableManager.Instance;
        bVar1 = pTVar3.IsBlockedFunctionControl("RefineryDismantle");
        if (bVar1)
        {
            pCVar4 = CommonMessageBox.Instance;
            pTVar3 = TableManager.Instance;
            pSVar5 = pTVar3.GetDescription("common_msg0052");
            pCVar4.ShowOk(pSVar5, string.Empty, string.Empty, null);
            return;
        }
        pLVar6 = new();
        var idList = pLVar6;
        iVar8 = 0;
        while (true)
        {
            iVar2 = this.FEEGLJLGLFF.Count;
            if ((iVar2) <= (iVar8))
            {
                break;
            }
            this_05 = this.FEEGLJLGLFF;
            var auStack_c0 = this_05[iVar8];
            bVar1 = this.IsAbleToSendFriendPoint(auStack_c0.mLastGiftTime);
            if (bVar1)
            {
                pLVar6 = idList;
                auStack_c0 = this.FEEGLJLGLFF[iVar8];
                pLVar6.Add(auStack_c0.mUserId);
            }
            iVar8 = (iVar8) + (1);
        }
        this_01 = UserInfo.Instance;
        pGVar7 = this_01.Goods;
        iVar8 = pGVar7.mFriendshipPoint;
        iVar2 = idList.Count;
        pTVar3 = TableManager.Instance;
        var auStack_c0_00 = pTVar3.GetFriendshipTable(0x66);
        pTVar3 = TableManager.Instance;
        GStack_d8 = pTVar3.GetFriendshipTable(0x67);
        if ((GStack_d8.mValue) < ((iVar8) + (auStack_c0_00.mValue * (iVar2))))
        {
            pCVar4 = CommonMessageBox.Instance;
            pTVar3 = TableManager.Instance;
            pSVar5 = pTVar3.GetDescription("friend_point_all_send_full_01");
            pCVar4.ShowOk(pSVar5, string.Empty, string.Empty, null);
        }
        else
        {
            iVar2 = idList.Count;
            if ((0) < (iVar2))
            {
                this_02 = NetworkManager.Instance;
                pLVar6 = idList;
                this_03 = new(pLVar6);
                this_02.SendPacket<HttpData_FriendshipPointSend>(this_03, (HGHKHGHPLOG) =>
                {
                    RuntimePlatform RVar1;
                    int LNENGBAHBKI;
                    CommonMessageBox this_00;
                    TableManager this_01;

                    this_00 = CommonMessageBox.Instance;
                    this_01 = TableManager.Instance;
                    this_00.ShowOk(this_01.GetDescription("friend_point_all_send_01"), string.Empty, string.Empty, null);
                    this.RefreshServerFriendList();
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
            }
        }
        return;
    }

    public void InitFriendSlot(GameObject KPABBBGBLAP, int FGNBLEPEEJI)
    {
        bool EPGDIIJDEPJ;
        UI_Community.FriendTabType UVar2;
        int iVar3;
        int iVar4;
        UI_CommunityFriendSlot this_00;
        UI_CommunityInviteSlot this_01;
        AppInvitationCampaign DLLKILIBEGH;
        FriendObj PHCIOFDAIAM;
        string ppSVar8;
        int iVar9;
        List<FriendObj> pLVar10;
        List<UserChatInfo> pLVar11;
        UserChatInfo TVar12;
        FriendObj GStack_590;
        FriendObj GStack_530;
        FriendObj GStack_4d0;
        FriendObj GStack_470;
        FriendObj GStack_410;

        this_00 = KPABBBGBLAP.GetComponent<UI_CommunityFriendSlot>();
        UVar2 = this.currentFriendType;
        switch (UVar2)
        {
            case FriendTabType.FriendList:
                if (((this.FEEGLJLGLFF) != (null)) && FGNBLEPEEJI < FEEGLJLGLFF.Count)
                {
                    GStack_410 = this.FEEGLJLGLFF[FGNBLEPEEJI];
                    var pOVar1 = GStack_410;
                    var obj = pOVar1;
                    pLVar11 = this.EIJAOAPKOMM;
                    if ((pLVar11) == (null))
                    {
                        iVar3 = -(1);
                    }
                    else
                    {
                        iVar3 = pLVar11.FindIndex((LGMPNDOONNL) => (LGMPNDOONNL.channel_user_id) == (obj.mUserId));
                    }
                    UVar2 = this.currentFriendType;
                    EPGDIIJDEPJ = this.IsFriendRemoveMode;
                    GStack_410 = pOVar1;
                    var auStack_110 = pOVar1;
                    FriendObj auStack_170;
                    if ((iVar3) < (0))
                    {
                        auStack_170 = auStack_110;
                        iVar9 = -(1);
                    }
                    else
                    {
                        var auStack_b0 = GStack_410;
                        TVar12 = this.EIJAOAPKOMM[iVar3];
                        iVar9 = (TVar12.user_group_num) % (1000);
                        auStack_170 = auStack_b0;
                    }
                    GStack_470 = auStack_170;
                    PHCIOFDAIAM = GStack_470;
                    this_00.SetItem(UVar2, EPGDIIJDEPJ, PHCIOFDAIAM, iVar9, FGNBLEPEEJI);
                    return;
                }
                ppSVar8 = "InitFriendSlot out of index=0";
                break;
            case FriendTabType.ReceiveRequest:
                if (((this.ECFHOCLONKF) != (null)) && FGNBLEPEEJI < ECFHOCLONKF.Count)
                {
                    UVar2 = this.currentFriendType;
                    EPGDIIJDEPJ = this.IsFriendRemoveMode;
                    GStack_410 = this.ECFHOCLONKF[FGNBLEPEEJI];
                    GStack_4d0 = GStack_410;
                    PHCIOFDAIAM = GStack_4d0;
                    iVar9 = -(1);
                    this_00.SetItem(UVar2, EPGDIIJDEPJ, PHCIOFDAIAM, iVar9, FGNBLEPEEJI);
                    return;
                }
                ppSVar8 = "InitFriendSlot out of index=1";
                break;
            case FriendTabType.AddFriend:
                pLVar10 = this.KCCNECNANKH;
                if ((pLVar10) == (null))
                {
                    pLVar10 = new();
                    this.KCCNECNANKH = pLVar10;
                }
                if ((FGNBLEPEEJI) == (0))
                {
                    if ((this_00) != (null))
                    {
                        this_00.SetSearch(this.SearchFriendAction);
                        return;
                    }
                }
                if ((0) < (FGNBLEPEEJI))
                {
                    iVar3 = pLVar10.Count;
                    if (((iVar3) + (1)) <= (FGNBLEPEEJI))
                    {
                        pLVar10 = this.KCCNECNANKH;
                        iVar3 = pLVar10.Count;
                        if (((iVar3) + (1)) == (FGNBLEPEEJI))
                        {
                            if ((this_00) != (null))
                            {
                                this_00.SetRecommend();
                                return;
                            }
                        }
                        if ((this.DEIAHGHJMEO) != (null))
                        {
                            iVar3 = this.KCCNECNANKH.Count;
                            iVar9 = (FGNBLEPEEJI) + (-(2));
                            if ((-(1)) < ((iVar9) - (iVar3)))
                            {
                                iVar3 = this.DEIAHGHJMEO.Count;
                                iVar4 = this.KCCNECNANKH.Count;
                                if (((iVar9) - (iVar4)) < (iVar3))
                                {
                                    pLVar10 = this.DEIAHGHJMEO;
                                    iVar3 = this.KCCNECNANKH.Count;
                                    GStack_410 = pLVar10[(iVar9) - (iVar3)];
                                    var pOVar1_00 = GStack_410;
                                    var obj_00 = pOVar1_00;
                                    pLVar11 = this.EIJAOAPKOMM;
                                    if ((pLVar11) == (null))
                                    {
                                        iVar3 = -(1);
                                    }
                                    else
                                    {
                                        iVar3 = pLVar11.FindIndex((LGMPNDOONNL) => (LGMPNDOONNL.channel_user_id) == (obj_00.mUserId));
                                    }
                                    UVar2 = this.currentFriendType;
                                    GStack_410 = pOVar1_00;
                                    var auStack_350 = pOVar1_00;
                                    FriendObj auStack_3b0;
                                    if ((iVar3) < (0))
                                    {
                                        auStack_3b0 = auStack_350;
                                        iVar9 = -(1);
                                    }
                                    else
                                    {
                                        var auStack_2f0 = GStack_410;
                                        TVar12 = this.EIJAOAPKOMM[iVar3];
                                        iVar9 = (TVar12.user_group_num) % (1000);
                                        auStack_3b0 = auStack_2f0;
                                    }
                                    GStack_590 = auStack_3b0;
                                    PHCIOFDAIAM = GStack_590;
                                    EPGDIIJDEPJ = false;
                                    FGNBLEPEEJI = -(1);
                                    this_00.SetItem(UVar2, EPGDIIJDEPJ, PHCIOFDAIAM, iVar9, FGNBLEPEEJI);
                                    return;
                                }
                            }
                        }
                        ppSVar8 = "InitFriendSlot out of index=2";
                        break;
                    }
                    GStack_410 = this.KCCNECNANKH[(FGNBLEPEEJI) + (-(1))];
                    var pOVar1 = GStack_410;
                    var obj = pOVar1;
                    pLVar11 = this.EIJAOAPKOMM;
                    if ((pLVar11) == (null))
                    {
                        iVar3 = -(1);
                    }
                    else
                    {
                        iVar3 = pLVar11.FindIndex((LGMPNDOONNL) => (LGMPNDOONNL.channel_user_id) == (obj.mUserId));
                    }
                    UVar2 = this.currentFriendType;
                    GStack_410 = pOVar1;
                    var auStack_230 = pOVar1;
                    FriendObj auStack_290;
                    if ((iVar3) < (0))
                    {
                        auStack_290 = auStack_230;
                        iVar9 = -(1);
                    }
                    else
                    {
                        var auStack_1d0 = GStack_410;
                        TVar12 = this.EIJAOAPKOMM[iVar3];
                        iVar9 = (TVar12.user_group_num) % (1000);
                        auStack_290 = auStack_1d0;
                    }
                    GStack_530 = auStack_290;
                    EPGDIIJDEPJ = true;
                    PHCIOFDAIAM = GStack_530;
                    FGNBLEPEEJI = -(1);
                    this_00.SetItem(UVar2, EPGDIIJDEPJ, PHCIOFDAIAM, iVar9, FGNBLEPEEJI);
                    return;
                }
                iVar3 = pLVar10.Count;
                if (((iVar3) + (1)) == (FGNBLEPEEJI))
                {
                    if ((this_00) != (null))
                    {
                        this_00.SetRecommend();
                        return;
                    }
                }
                if ((this.DEIAHGHJMEO) != (null))
                {
                    iVar3 = this.KCCNECNANKH.Count;
                    iVar9 = (FGNBLEPEEJI) + (-(2));
                    if ((-(1)) < ((iVar9) - (iVar3)))
                    {
                        iVar3 = this.DEIAHGHJMEO.Count;
                        iVar4 = this.KCCNECNANKH.Count;
                        if (((iVar9) - (iVar4)) < (iVar3))
                        {
                            pLVar10 = this.DEIAHGHJMEO;
                            iVar3 = this.KCCNECNANKH.Count;
                            GStack_410 = pLVar10[(iVar9) - (iVar3)];
                            var pOVar1 = GStack_410;
                            var obj = pOVar1;
                            pLVar11 = this.EIJAOAPKOMM;
                            if ((pLVar11) == (null))
                            {
                                iVar3 = -(1);
                            }
                            else
                            {
                                iVar3 = pLVar11.FindIndex((LGMPNDOONNL) => (LGMPNDOONNL.channel_user_id) == (obj.mUserId));
                            }
                            UVar2 = this.currentFriendType;
                            GStack_410 = pOVar1;
                            var auStack_350 = pOVar1;
                            FriendObj auStack_3b0;
                            if ((iVar3) < (0))
                            {
                                auStack_3b0 = auStack_350;
                                iVar9 = -(1);
                            }
                            else
                            {
                                var auStack_2f0 = GStack_410;
                                TVar12 = this.EIJAOAPKOMM[iVar3];
                                iVar9 = (TVar12.user_group_num) % (1000);
                                auStack_3b0 = auStack_2f0;
                            }
                            GStack_590 = auStack_3b0;
                            PHCIOFDAIAM = GStack_590;
                            EPGDIIJDEPJ = false;
                            FGNBLEPEEJI = -(1);
                            this_00.SetItem(UVar2, EPGDIIJDEPJ, PHCIOFDAIAM, iVar9, FGNBLEPEEJI);
                            return;
                        }
                    }
                }
                ppSVar8 = "InitFriendSlot out of index=2";
                break;
            case FriendTabType.InviteFriend:
                this_01 = KPABBBGBLAP.GetComponent<UI_CommunityInviteSlot>();
                DLLKILIBEGH = this.PIFFJINAEDH[FGNBLEPEEJI];
                this_01.Set(FGNBLEPEEJI, DLLKILIBEGH);
                return;
            default:
                return;
        }
        LogClass.DebugLog(ppSVar8, LogClass.EDEBUG_CATEGORY.DEBUG_NONE, 0, null);
        return;
    }

    public void InitGuildMainSlots(GameObject KPABBBGBLAP, int FGNBLEPEEJI)
    {
        bool bVar2;
        int iVar3;
        string LNENGBAHBKI;
        UIManager this_00;
        UI_Community this_01;
        UI_GuildMainSlot this_02;
        GameInfo pPVar4;
        GuildInfoObj DFEDDGLAIMB;
        UIInput this_04;
        GameObject pGVar6;
        UIButton pUVar7;
        GuildInfoObj GStack_118;
        GuildInfoObj GStack_d0;
        GuildInfoObj GStack_88;

        this_02 = KPABBBGBLAP.GetComponent<UI_GuildMainSlot>();
        switch (FGNBLEPEEJI)
        {
            case 0:
                this_02.TurnOffAllGameObject();
                pGVar6 = this_02.HFELHHHAFNI;
                UtilityClass.SetActiveSafe(pGVar6, true);
                this_04 = this_02.DDFKGLOFGDF;
                LNENGBAHBKI = this_04.defaultText;
                this_04.Set(LNENGBAHBKI, true);
                this_02.HCECBNAGDAI = true;
                return;
            case 1:
                this_02.TurnOffAllGameObject();
                pGVar6 = this_02.BGBBGEAPLNB;
                UtilityClass.SetActiveSafe(pGVar6, true);
                return;
            case 2:
                pPVar4 = GameInfo.Instance;
                iVar3 = pPVar4.mGuildRequestList.Count;
                if ((iVar3) < (1))
                {
                    this_02.TurnOffAllGameObject();
                    pGVar6 = this_02.PBIGBMHAGOB;
                    UtilityClass.SetActiveSafe(pGVar6, true);
                    return;
                }
                pPVar4 = GameInfo.Instance;
                GStack_88 = pPVar4.mGuildRequestList[0];
                GStack_d0 = GStack_88;
                DFEDDGLAIMB = GStack_d0;
                bVar2 = true;
                this_02.Set(DFEDDGLAIMB, bVar2, () =>
                {
                    int BEHCDJMPLOH;
                    NetworkManager this_00;
                    HttpData_GetRecommendGuildInfo this_01;

                    this_00 = NetworkManager.Instance;
                    BEHCDJMPLOH = this._DHALHOEJPIE_k__BackingField;
                    this_01 = new(BEHCDJMPLOH);
                    this_00.SendPacket<HttpData_GetRecommendGuildInfo>(this_01, (KPKFOPLHEJN) =>
                    {
                        bool bVar1;
                        GameInfo pGVar2;

                        pGVar2 = GameInfo.Instance;
                        pGVar2.SetGuildRequestList(KPKFOPLHEJN);
                        pGVar2 = GameInfo.Instance;
                        pGVar2.SetGuildRecommendList(KPKFOPLHEJN);
                        bVar1 = this != null;
                        if (bVar1)
                        {
                            this.ToggleGuildSearch();
                            return;
                        }
                        return;
                    }, false);
                    return;
                });
                return;
            case 3:
                this_02.TurnOffAllGameObject();
                pGVar6 = this_02.MBPHBCPFCAD;
                UtilityClass.SetActiveSafe(pGVar6, true);
                this_00 = UIManager.Instance;
                this_01 = this_00.GetSubUI(UIManager.eSUB_UI.UI_Community) as UI_Community;
                pUVar7 = this_02.OBHADIEIKHP;
                bVar2 = this_01.mCanRecommend;
                pUVar7.isEnabled = (bVar2);
                pUVar7 = this_02.GPPEDOBHFME;
                bVar2 = this_01.mCanRecommend;
                pUVar7.isEnabled = (bVar2);
                return;
            default:
                pPVar4 = GameInfo.Instance;
                GStack_88 = pPVar4.mGuildRecommendList[FGNBLEPEEJI];
                GStack_118 = GStack_88;
                DFEDDGLAIMB = GStack_118;
                bVar2 = false;
                this_02.Set(DFEDDGLAIMB, bVar2, null);
                return;
        }
    }

    public void InitMemberSlots(GameObject KPABBBGBLAP, int FGNBLEPEEJI)
    {
        bool bVar1;
        int iVar2;
        int iVar3;
        UI_GuildMemberSlot this_01;
        GameObject pGVar4;
        int HNIPGCBLNMK;
        List<UserChatInfo> this_04;
        UserChatInfo TVar5;
        GuildUserObj GStack_140;
        GuildUserObj GStack_c8;
        
        var nIndex = FGNBLEPEEJI;
        this_01 = KPABBBGBLAP.GetComponent<UI_GuildMemberSlot>();
        if (((this.GMGMMGGFPFB) != (null)) && ((this.IHHKEJKJMKA) != (null)))
        {
            iVar2 = this.IHHKEJKJMKA.Count;
            if ((nIndex) < (iVar2))
            {
                this_04 = this.GMGMMGGFPFB;
                iVar2 = this_04.FindIndex((LGMPNDOONNL) =>
                {
                    List<GuildUserObj> this_00;
                    GuildUserObj GStack_a8;

                    this_00 = this.IHHKEJKJMKA;
                    GStack_a8 = this_00[nIndex];
                    return (LGMPNDOONNL.channel_user_id) == (GStack_a8.mUserId);
                });
                if ((-(1)) < (iVar2))
                {
                    iVar3 = this.GMGMMGGFPFB.Count;
                    if ((iVar2) < (iVar3))
                    {
                        TVar5 = this.GMGMMGGFPFB[iVar2];
                        HNIPGCBLNMK = (TVar5.user_group_num) % (1000);
                        pGVar4 = this.JNHBEFLMNNE.gameObject;
                        bVar1 = pGVar4.activeSelf;
                        if (bVar1)
                        {
                            bVar1 = false;
                        }
                        else
                        {
                            pGVar4 = this.HOCHIOPGGGG.gameObject;
                            bVar1 = pGVar4.activeSelf;
                        }
                        GStack_c8 = this.IHHKEJKJMKA[nIndex];
                        iVar2 = nIndex;
                        GStack_140 = GStack_c8;
                        this_01.Set(GStack_140, HNIPGCBLNMK, bVar1, iVar2, () =>
                        {
                            this.SendGetGuildInfo(() => this.SetGuildMemberView(true));
                            return;
                        });
                        return;
                    }
                }
            }
        }
        HNIPGCBLNMK = -(1);
        pGVar4 = this.JNHBEFLMNNE.gameObject;
        bVar1 = pGVar4.activeSelf;
        if (bVar1)
        {
            bVar1 = false;
        }
        else
        {
            pGVar4 = this.HOCHIOPGGGG.gameObject;
            bVar1 = pGVar4.activeSelf;
        }
        GStack_c8 = this.IHHKEJKJMKA[nIndex];
        iVar2 = nIndex;
        GStack_140 = GStack_c8;
        this_01.Set(GStack_140, HNIPGCBLNMK, bVar1, iVar2, () =>
        {
            this.SendGetGuildInfo(() => this.SetGuildMemberView(true));
            return;
        });
        return;
    }

    public void InitReceiveSlots(GameObject KPABBBGBLAP, int FGNBLEPEEJI)
    {
        UI_GuildReceiveSlot this_00;
        GuildUserObj GStack_130;
        GuildUserObj GStack_b8;

        this_00 = KPABBBGBLAP.GetComponent<UI_GuildReceiveSlot>();
        GStack_b8 = this.CDJNDEMMEMK[FGNBLEPEEJI];
        GStack_130 = GStack_b8;
        this_00.Set(GStack_130, () =>
        {
            this.SendGetGuildInfo(() =>
            {
                bool bVar1;
                UIToggle[] pUVar4;

                pUVar4 = this.MEEODJAKBBB;
                bVar1 = pUVar4[3].value;
                if (bVar1)
                {
                    this.SendChangeJoinType();
                    this.SetGuildView(UI_Community.GuildTabType.Receive);
                    this.SetGuildReceiveView();
                    return;
                }
                return;
            });
            return;
        });
        return;
    }

    public void InviteFriendAction()
    {
        throw new NotImplementedException();
    }

    public void ToggleAddFriend()
    {
        bool bVar1;
        TableManager pTVar3;
        CommonMessageBox this_00;
        string NIALLLEJJJA;
        UIToggle[] pUVar5;
        GameObject pGVar6;

        pUVar5 = this.MMDOFCILFOK;
        bVar1 = pUVar5[2].value;
        if (!(bVar1))
        {
            return;
        }
        pTVar3 = TableManager.Instance;
        bVar1 = pTVar3.IsBlockedFunctionControl("CommunityAddFriend");
        if (!(bVar1))
        {
            pGVar6 = this.ALFKNFILEHI;
            UtilityClass.SetActiveSafe(pGVar6, false);
            UtilityClass.SetActiveSafe(this.JFLNGBGNJPD, true);
            UtilityClass.SetActiveSafe(this.PGDEDDEPGGH, false);
            UtilityClass.SetActiveSafe(this.EDOEFPLHJFC, false);
            UtilityClass.SetActiveSafe(this.LDINDNOOGAH, false);
            this.OffFriendDeleteState();
            pGVar6 = this.FNJGHIMMJEG.gameObject;
            UtilityClass.SetActiveSafe(pGVar6, false);
            this.RefreshServerFriendList();
            return;
        }
        this_00 = CommonMessageBox.Instance;
        pTVar3 = TableManager.Instance;
        NIALLLEJJJA = pTVar3.GetDescription("common_msg0052");
        this_00.ShowOk(NIALLLEJJJA, string.Empty, string.Empty, null);
        return;
    }

    public void ToggleFriendList()
    {
        bool bVar1;
        TableManager pTVar3;
        CommonMessageBox this_00;
        string NIALLLEJJJA;
        UIToggle[] pUVar4;
        GameObject BGPFPBHEKJL;

        pUVar4 = this.MMDOFCILFOK;
        bVar1 = pUVar4[0].value;
        if (!(bVar1))
        {
            return;
        }
        pTVar3 = TableManager.Instance;
        bVar1 = pTVar3.IsBlockedFunctionControl("CommunityFriendList");
        if (!(bVar1))
        {
            BGPFPBHEKJL = this.ALFKNFILEHI;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
            UtilityClass.SetActiveSafe(this.JFLNGBGNJPD, true);
            UtilityClass.SetActiveSafe(this.PGDEDDEPGGH, true);
            UtilityClass.SetActiveSafe(this.EDOEFPLHJFC, false);
            UtilityClass.SetActiveSafe(this.LDINDNOOGAH, false);
            this.OffFriendDeleteState();
            this.RefreshServerFriendList();
            return;
        }
        this_00 = CommonMessageBox.Instance;
        pTVar3 = TableManager.Instance;
        NIALLLEJJJA = pTVar3.GetDescription("common_msg0052");
        this_00.ShowOk(NIALLLEJJJA, string.Empty, string.Empty, null);
        return;
    }

    public void ToggleInviteFriend()
    {
        bool bVar1;
        TableManager pTVar3;
        CommonMessageBox this_00;
        string NIALLLEJJJA;
        UIToggle[] pUVar5;
        GameObject pGVar6;

        pUVar5 = this.MMDOFCILFOK;
        bVar1 = pUVar5[3].value;
        if (!(bVar1))
        {
            return;
        }
        pTVar3 = TableManager.Instance;
        bVar1 = pTVar3.IsBlockedFunctionControl("CommunityInviteFriend");
        if (!(bVar1))
        {
            pGVar6 = this.ALFKNFILEHI;
            UtilityClass.SetActiveSafe(pGVar6, true);
            UtilityClass.SetActiveSafe(this.JFLNGBGNJPD, false);
            UtilityClass.SetActiveSafe(this.PGDEDDEPGGH, false);
            UtilityClass.SetActiveSafe(this.EDOEFPLHJFC, true);
            UtilityClass.SetActiveSafe(this.LDINDNOOGAH, false);
            this.OffFriendDeleteState();
            pGVar6 = this.FNJGHIMMJEG.gameObject;
            UtilityClass.SetActiveSafe(pGVar6, false);
            this.SetFriendInvitePage();
            return;
        }
        this_00 = CommonMessageBox.Instance;
        pTVar3 = TableManager.Instance;
        NIALLLEJJJA = pTVar3.GetDescription("common_msg0052");
        this_00.ShowOk(NIALLLEJJJA, string.Empty, string.Empty, null);
        return;
    }

    public void ToggleReceiveFriendRequest()
    {
        bool bVar1;
        TableManager pTVar3;
        CommonMessageBox this_00;
        string NIALLLEJJJA;
        UIToggle[] pUVar4;
        GameObject BGPFPBHEKJL;

        pUVar4 = this.MMDOFCILFOK;
        bVar1 = pUVar4[1].value;
        if (!(bVar1))
        {
            return;
        }
        pTVar3 = TableManager.Instance;
        bVar1 = pTVar3.IsBlockedFunctionControl("CommunityReceiveFriendRequest");
        if (!(bVar1))
        {
            BGPFPBHEKJL = this.ALFKNFILEHI;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
            UtilityClass.SetActiveSafe(this.JFLNGBGNJPD, true);
            UtilityClass.SetActiveSafe(this.PGDEDDEPGGH, false);
            UtilityClass.SetActiveSafe(this.EDOEFPLHJFC, false);
            UtilityClass.SetActiveSafe(this.LDINDNOOGAH, true);
            this.IBEDGFHOEAL.text = string.Empty;
            this.OffFriendDeleteState();
            this.RefreshServerFriendList();
            return;
        }
        this_00 = CommonMessageBox.Instance;
        pTVar3 = TableManager.Instance;
        NIALLLEJJJA = pTVar3.GetDescription("common_msg0052");
        this_00.ShowOk(NIALLLEJJJA, string.Empty, string.Empty, null);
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

    public void RefreshServerFriendList()
    {
        bool bVar1;
        FriendTabType UVar2;
        NetworkManager this_00;
        GameObject BGPFPBHEKJL;

        bVar1 = this == null;
        if (bVar1)
        {
            return;
        }
        UVar2 = this.currentFriendType;
        if ((UVar2) < (FriendTabType.AddFriend))
        {
            this_00 = NetworkManager.Instance;
            UVar2 = this.currentFriendType;
            var this_01 = new HttpData_FriendList((int)UVar2 + 1);
            this_00.SendPacket<HttpData_FriendList>(this_01, (HGHKHGHPLOG) =>
            {
                long item;
                bool bVar3;
                int iVar4;
                UI_Community.FriendTabType UVar5;
                object pUVar6;
                UserInfo pPVar7;
                string LNENGBAHBKI;
                List<object> this_00;
                List<long> this_01;
                Dictionary<string, object> GDCDAPAAKAG;
                ChatManager this_02;
                Badge BGPFPBHEKJL;
                GameObject pGVar10;
                GameObject[] pGVar11;
                UI_UPGridReuse this_04;
                bool uVar12;
                UIButton pUVar13;
                UI_UPScrollViewReuse pUVar14;
                UILabel pUVar15;
                List<FriendObj> pLVar16;
                int iVar17;
                List<FriendObj> this_05;
                List<bool> pLVar18;
                List<FriendObj> ppLVar19;

                pUVar13 = this.HOFLGIHLFDL;
                bVar3 = pUVar13 == null;
                if (bVar3)
                {
                    return;
                }
                pUVar14 = this.DIDNKBHHCMB;
                bVar3 = pUVar14 == null;
                if (bVar3)
                {
                    return;
                }
                pUVar14 = this.PIHEMAJDMCE;
                bVar3 = pUVar14 == null;
                if (bVar3)
                {
                    return;
                }
                pUVar15 = this.IBEDGFHOEAL;
                bVar3 = pUVar15 == null;
                if (bVar3)
                {
                    return;
                }
                bVar3 = HGHKHGHPLOG.ContainsKey("friend_request_receive_count");
                if (bVar3)
                {
                    pUVar6 = HGHKHGHPLOG["friend_request_receive_count"];
                    if ((pUVar6) == (null))
                    {
                        pPVar7 = UserInfo.Instance;
                        iVar4 = 0;
                    }
                    else
                    {
                        pPVar7 = UserInfo.Instance;
                        pUVar6 = HGHKHGHPLOG["friend_request_receive_count"];
                        iVar4 = Convert.ToInt32(pUVar6);
                    }
                }
                else
                {
                    pPVar7 = UserInfo.Instance;
                    iVar4 = 0;
                }
                pPVar7.FriendReceiveCount = iVar4;
                pUVar15 = this.IBEDGFHOEAL;
                pPVar7 = UserInfo.Instance;
                LNENGBAHBKI = Inlined.FUN_024e61d4(pPVar7.FriendReceiveCount);
                pUVar15.text = LNENGBAHBKI;
                bVar3 = HGHKHGHPLOG.ContainsKey("friend_list");
                if (bVar3)
                {
                    this_00 = HGHKHGHPLOG["friend_list"] as List<object>;
                }
                else
                {
                    this_00 = new();
                }
                this_01 = new();
                UVar5 = this.currentFriendType;
                if ((UVar5) == (FriendTabType.FriendList))
                {
                    this.FEEGLJLGLFF.Clear();
                    this_01.Clear();
                    this.mFriendChoose.Clear();
                }
                else
                {
                    this.ECFHOCLONKF.Clear();
                    this.mFriendChoose.Clear();
                }
                ppLVar19 = this.FEEGLJLGLFF;
                iVar17 = 0;
                while (true)
                {
                    iVar4 = this_00.Count;
                    if ((iVar4) <= (iVar17))
                    {
                        break;
                    }
                    GDCDAPAAKAG = this_00[iVar17] as Dictionary<string, object>;
                    var auStack_c0 = ServerObjectParser.ParseFriendObj(GDCDAPAAKAG);
                    item = auStack_c0.mUserId;
                    UVar5 = this.currentFriendType;
                    if ((UVar5) == (FriendTabType.FriendList))
                    {
                        pLVar16 = ppLVar19;
                        pLVar16.Add(auStack_c0);
                        this_01.Add(item);
                        pLVar18 = this.mFriendChoose;
                        pLVar18.Add(false);
                    }
                    else
                    {
                        pLVar16 = this.ECFHOCLONKF;
                        pLVar16.Add(auStack_c0);
                        pLVar18 = this.mFriendChoose;
                        pLVar18.Add(false);
                    }
                    iVar17 = (iVar17) + (1);
                }
                UVar5 = this.currentFriendType;
                if ((UVar5) == (FriendTabType.FriendList))
                {
                    iVar17 = 0;
                    uVar12 = true;
                    do
                    {
                        iVar4 = ppLVar19.Count;
                        if ((iVar4) <= (iVar17))
                        {
                            uVar12 = false;
                            break;
                        }
                        this_05 = ppLVar19;
                        var auStack_c0 = this_05[iVar17];
                        bVar3 = this.IsAbleToSendFriendPoint(auStack_c0.mLastGiftTime);
                        iVar17 = (iVar17) + (1);
                    } while (!(bVar3));
                    pUVar13 = this.HOFLGIHLFDL;
                    pUVar13.isEnabled = (uVar12);
                    pGVar10 = this.NGOKIIJKOCE;
                    UtilityClass.SetActiveSafe(pGVar10, !uVar12);
                    pGVar10 = this.GDNDEKDPGNB;
                    iVar4 = this.FEEGLJLGLFF.Count;
                    UtilityClass.SetActiveSafe(pGVar10, (iVar4) == (0));
                    UtilityClass.SetActiveSafe(this.HIDCLCOHODB, false);
                    iVar4 = this_01.Count;
                    if ((0) < (iVar4))
                    {
                        this_02 = ChatManager.Instance;
                        this_02.GetConnectUser(this_01, (FNFMGAEGLJP) =>
                        {
                            int NFCBLLCLGHM;
                            GameObject pGVar2;
                            UI_UPGridReuse this_00;
                            GameObject[] pGVar3;

                            pGVar3 = this.MKKNJEDONGO;
                            this.EIJAOAPKOMM = FNFMGAEGLJP;
                            pGVar2 = pGVar3[0];
                            UtilityClass.SetActiveSafe(pGVar2, true);
                            pGVar3 = this.MKKNJEDONGO;
                            UtilityClass.SetActiveSafe(pGVar3[1], false);
                            pGVar2 = this.DIDNKBHHCMB.gameObject;
                            UtilityClass.SetActiveSafe(pGVar2, true);
                            pGVar2 = this.PIHEMAJDMCE.gameObject;
                            UtilityClass.SetActiveSafe(pGVar2, false);
                            this_00 = this.GDMEKFFJOAA;
                            NFCBLLCLGHM = this.FEEGLJLGLFF.Count;
                            this_00.UpdateSlotDatas(NFCBLLCLGHM);
                            this.DIDNKBHHCMB.ResetPosition();
                            return;
                        });
                        bVar3 = this.PPCGPENFFNM.ContainsKey(FriendTabType.ReceiveRequest);
                        if (bVar3)
                        {
                            pPVar7 = UserInfo.Instance;
                            iVar4 = pPVar7.FriendReceiveCount;
                            BGPFPBHEKJL = this.PPCGPENFFNM[FriendTabType.ReceiveRequest];
                            UtilityClass.SetActiveSafe(BGPFPBHEKJL.mGoCheck, (0) < (iVar4));
                            this.SetTopFriendBadge(iVar4);
                        }
                        return;
                    }
                    pGVar11 = this.MKKNJEDONGO;
                    this.EIJAOAPKOMM = null;
                    pGVar10 = pGVar11[0];
                    UtilityClass.SetActiveSafe(pGVar10, true);
                    pGVar11 = this.MKKNJEDONGO;
                    UtilityClass.SetActiveSafe(pGVar11[1], false);
                    pGVar10 = this.DIDNKBHHCMB.gameObject;
                    UtilityClass.SetActiveSafe(pGVar10, true);
                    pGVar10 = this.PIHEMAJDMCE.gameObject;
                    UtilityClass.SetActiveSafe(pGVar10, false);
                    pLVar16 = this.FEEGLJLGLFF;
                    this_04 = this.GDMEKFFJOAA;
                }
                else
                {
                    pGVar10 = this.GDNDEKDPGNB;
                    UtilityClass.SetActiveSafe(pGVar10, false);
                    pGVar10 = this.HIDCLCOHODB;
                    iVar4 = this.ECFHOCLONKF.Count;
                    UtilityClass.SetActiveSafe(pGVar10, (iVar4) == (0));
                    pGVar11 = this.MKKNJEDONGO;
                    UtilityClass.SetActiveSafe(pGVar11[0], true);
                    pGVar11 = this.MKKNJEDONGO;
                    UtilityClass.SetActiveSafe(pGVar11[1], false);
                    pGVar10 = this.DIDNKBHHCMB.gameObject;
                    UtilityClass.SetActiveSafe(pGVar10, true);
                    pGVar10 = this.PIHEMAJDMCE.gameObject;
                    UtilityClass.SetActiveSafe(pGVar10, false);
                    pLVar16 = this.ECFHOCLONKF;
                    this_04 = this.GDMEKFFJOAA;
                }
                iVar4 = pLVar16.Count;
                this_04.UpdateSlotDatas(iVar4);
                this.DIDNKBHHCMB.ResetPosition();
                bVar3 = this.PPCGPENFFNM.ContainsKey(FriendTabType.ReceiveRequest);
                if (bVar3)
                {
                    pPVar7 = UserInfo.Instance;
                    iVar4 = pPVar7.FriendReceiveCount;
                    BGPFPBHEKJL = this.PPCGPENFFNM[FriendTabType.ReceiveRequest];
                    UtilityClass.SetActiveSafe(BGPFPBHEKJL.mGoCheck, (0) < (iVar4));
                    this.SetTopFriendBadge(iVar4);
                }
                return;
            }, false);
            return;
        }
        else
        {
            if ((UVar2) != (FriendTabType.AddFriend))
            {
                return;
            }
            BGPFPBHEKJL = this.GDNDEKDPGNB;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
            UtilityClass.SetActiveSafe(this.HIDCLCOHODB, false);
            this_00 = NetworkManager.Instance;
            var this_01 = new HttpData_FriendAddList();
            this_00.SendPacket<HttpData_FriendAddList>(this_01, (HGHKHGHPLOG) =>
            {
                long iVar3;
                bool bVar4;
                int iVar5;
                int iVar6;
                List<long> this_00;
                List<object> pLVar7;
                Dictionary<string, object> pDVar8;
                ChatManager this_01;
                GameObject[] pGVar10;
                GameObject pGVar11;
                UI_UPGridReuse this_03;
                int iVar12;
                List<FriendObj> pLVar13;

                this_00 = new();
                this.KCCNECNANKH.Clear();
                bVar4 = HGHKHGHPLOG.ContainsKey("send_friend_list");
                if (bVar4)
                {
                    pLVar7 = HGHKHGHPLOG["send_friend_list"] as List<object>;
                    if (pLVar7 != null && 0 < pLVar7.Count)
                    {
                        iVar12 = 0;
                        do
                        {
                            pDVar8 = pLVar7[iVar12] as Dictionary<string, object>;
                            var auStack_120 = ServerObjectParser.ParseFriendObj(pDVar8);
                            iVar3 = auStack_120.mUserId;
                            pLVar13 = this.KCCNECNANKH;
                            var auStack_c0 = auStack_120;
                            pLVar13.Add(auStack_c0);
                            this_00.Add(iVar3);
                            iVar12 = (iVar12) + (1);
                            iVar5 = pLVar7.Count;
                        } while ((iVar12) < (iVar5));
                    }
                }
                if (((this.DEIAHGHJMEO) == (null)) || 0 < DEIAHGHJMEO.Count)
                {
                    goto LAB_01e6253c;
                }
                bVar4 = HGHKHGHPLOG.ContainsKey("recommend_friend_list");
                if (!(bVar4))
                {
                    goto LAB_01e6253c;
                }
                pLVar7 = HGHKHGHPLOG["recommend_friend_list"] as List<object>;
                this.DEIAHGHJMEO.Clear();
                if (((pLVar7) != (null)) && 0 < pLVar7.Count)
                {
                    iVar12 = 0;
                    do
                    {
                        pDVar8 = pLVar7[iVar12] as Dictionary<string, object>;
                        var auStack_120 = ServerObjectParser.ParseFriendObj(pDVar8);
                        iVar3 = auStack_120.mUserId;
                        pLVar13 = this.DEIAHGHJMEO;
                        var auStack_c0 = auStack_120;
                        pLVar13.Add(auStack_c0);
                        this_00.Add(iVar3);
                        iVar12 = (iVar12) + (1);
                        iVar5 = pLVar7.Count;
                    } while ((iVar12) < (iVar5));
                }
            LAB_01e6253c:
                iVar5 = this_00.Count;
                if ((iVar5) < (1))
                {
                    pGVar10 = this.MKKNJEDONGO;
                    this.EIJAOAPKOMM = null;
                    pGVar11 = pGVar10[0];
                    UtilityClass.SetActiveSafe(pGVar11, false);
                    pGVar10 = this.MKKNJEDONGO;
                    UtilityClass.SetActiveSafe(pGVar10[1], true);
                    pGVar11 = this.DIDNKBHHCMB.gameObject;
                    UtilityClass.SetActiveSafe(pGVar11, false);
                    pGVar11 = this.PIHEMAJDMCE.gameObject;
                    UtilityClass.SetActiveSafe(pGVar11, true);
                    this_03 = this.AELBJPMNBHC;
                    iVar5 = this.KCCNECNANKH.Count;
                    iVar6 = this.DEIAHGHJMEO.Count;
                    this_03.UpdateSlotDatas((iVar5) + ((iVar6) + (2)));
                    this.PIHEMAJDMCE.ResetPosition();
                }
                else
                {
                    this_01 = ChatManager.Instance;
                    this_01.GetConnectUser(this_00, (FNFMGAEGLJP) =>
                    {
                        int iVar1;
                        int iVar2;
                        GameObject pGVar4;
                        UI_UPGridReuse this_00;
                        GameObject[] pGVar5;

                        pGVar5 = this.MKKNJEDONGO;
                        this.EIJAOAPKOMM = FNFMGAEGLJP;
                        pGVar4 = pGVar5[0];
                        UtilityClass.SetActiveSafe(pGVar4, false);
                        pGVar5 = this.MKKNJEDONGO;
                        UtilityClass.SetActiveSafe(pGVar5[1], true);
                        pGVar4 = this.DIDNKBHHCMB.gameObject;
                        UtilityClass.SetActiveSafe(pGVar4, false);
                        pGVar4 = this.PIHEMAJDMCE.gameObject;
                        UtilityClass.SetActiveSafe(pGVar4, true);
                        this_00 = this.AELBJPMNBHC;
                        iVar1 = this.KCCNECNANKH.Count;
                        iVar2 = this.DEIAHGHJMEO.Count;
                        this_00.UpdateSlotDatas((iVar1) + ((iVar2) + (2)));
                        this.PIHEMAJDMCE.ResetPosition();
                        return;
                    });
                }
                return;
            }, false);
            return;
        }
    }

    public void ClickToggleChangeJoinType(eGUILD_JOIN_TYPE GAOCIMLCNBO)
    {
        bool bVar1;
        int iVar2;
        UserInfo this_00;
        CommonMessageBox pCVar3;
        TableManager pTVar4;
        string pSVar5;
        UIToggle this_01;
        GuildUserObj GStack_a8;

        this_00 = UserInfo.Instance;
        GStack_a8 = this_00.mGuildUserInfo;
        if ((GStack_a8.mGrade) == (3))
        {
            if ((this.CKMFPCKNGGG) == (false))
            {
                if ((GAOCIMLCNBO) == (eGUILD_JOIN_TYPE.APPLY))
                {
                    this_01 = this.BACIKMFMFOA;
                }
                else
                {
                    this_01 = this.FEGHKHPFEEC;
                }
                bVar1 = this_01.value;
                if (bVar1)
                {
                    pCVar3 = CommonMessageBox.Instance;
                    pTVar4 = TableManager.Instance;
                    pSVar5 = pTVar4.GetDescription("guild_default_17");
                    pCVar3.ShowOk(pSVar5, string.Empty, string.Empty, null);
                }
            }
            else
            {
                this.CKMFPCKNGGG = false;
            }
            this.BACIKMFMFOA.value = (this.LEMGFPIELOK) == eGUILD_JOIN_TYPE.APPLY;
            this.FEGHKHPFEEC.value = (this.LEMGFPIELOK) == eGUILD_JOIN_TYPE.DIRECTLY;
        }
        else
        {
            if ((GAOCIMLCNBO) == (eGUILD_JOIN_TYPE.DIRECTLY))
            {
                iVar2 = this.CDJNDEMMEMK.Count;
                if ((0) < (iVar2))
                {
                    this.BACIKMFMFOA.value = (this.LEMGFPIELOK) == eGUILD_JOIN_TYPE.APPLY;
                    if ((this.FEGHKHPFEEC) != (null))
                    {
                        this.FEGHKHPFEEC.value = (this.LEMGFPIELOK) == eGUILD_JOIN_TYPE.DIRECTLY;
                        pCVar3 = CommonMessageBox.Instance;
                        pTVar4 = TableManager.Instance;
                        if ((pTVar4) != (null))
                        {
                            pSVar5 = pTVar4.GetDescription("guild_default_107");
                            if ((pCVar3) != (null))
                            {
                                pCVar3.ShowOk(pSVar5, string.Empty, string.Empty, null);
                                return;
                            }
                        }
                    }
                }
            }
            this.LEMGFPIELOK = GAOCIMLCNBO;
        }
        return;
    }

    public void OffFriendDeleteState()
    {
        GameObject pGVar1;

        pGVar1 = this.FNJGHIMMJEG.gameObject;
        UtilityClass.SetActiveSafe(pGVar1, true);
        pGVar1 = this.OCFDOAADMJO.gameObject;
        UtilityClass.SetActiveSafe(pGVar1, false);
        this.mFriendToggleUserIdList.Clear();
        return;
    }

    public void SearchFriendAction(string CGNEHDAOPEB)
    {
        bool bVar2;
        string pSVar3;
        string oldValue;
        CommonMessageBox pCVar5;
        TableManager pTVar6;

        pSVar3 = CGNEHDAOPEB.Trim();
        oldValue = Environment.NewLine;
        pSVar3 = pSVar3.Replace(oldValue, string.Empty);
        pSVar3 = pSVar3.Replace("\n", string.Empty);
        var pOVar4 = pSVar3.Replace(" ", string.Empty);
        var name = pOVar4;
        bVar2 = string.IsNullOrEmpty(pOVar4);
        if (bVar2)
        {
            pCVar5 = CommonMessageBox.Instance;
            pTVar6 = TableManager.Instance;
            pSVar3 = pTVar6.GetDescription("friend_invite_01");
            pCVar5.ShowOk(pSVar3, string.Empty, string.Empty, null);
            return;
        }
        pCVar5 = CommonMessageBox.Instance;
        pTVar6 = TableManager.Instance;
        pSVar3 = pTVar6.GetDescription("friend_invite_02");
        pOVar4 = name;
        pSVar3 = UtilityClass.StrFormat(pSVar3, pOVar4);
        pCVar5.ShowYesNo(pSVar3, string.Empty, string.Empty, (JPJMAICOPIE) =>
        {
            NetworkManager this_00;
            HttpData_FriendRequestSend this_01;
            string CMBOGGHNNOH;

            if ((JPJMAICOPIE) != (UI_MessageBox.Action.Yes))
            {
                return;
            }
            this_00 = NetworkManager.Instance;
            CMBOGGHNNOH = this.name;
            this_01 = new(CMBOGGHNNOH);
            this_00.SendPacket<HttpData_FriendRequestSend>(this_01, (HGHKHGHPLOG) =>
            {
                this.RefreshServerFriendList();
                Achievement.Clear(6);
                return;
            }, true);
            return;
        });
        return;
    }

    public void SetFriendInvitePage()
    {
        bool bVar1;
        CommonMessageBox this_01;
        bVar1 = EditorGameOption.IsValid_HiveModule;
        if (bVar1)
        {
            this.PIFFJINAEDH.Clear();
            Promotion.getAppInvitationData((ResultAPI NOOCCCJJMLB, object FGKKHENIPNA) =>
            {
                // UI_Community__SetFriendInvitePage_b__82_0
                // not implemented, hive. just implementing the positioning code.
                var this_02 = this.MHNNLBDCPMF;
                var iVar2 = this.PIFFJINAEDH.Count;
                this_02.UpdateSlotDatas(iVar2);
                this.LEFIAHDOIBG.ResetPosition();
                return;
            });
            return;
        }
        this_01 = CommonMessageBox.Instance;
        this_01.ShowDebug("hiveë¥¼ ì?¬ì?©í??ì§? ì??ê±°ë?? Editorì??ì??ë?? ë??ì??í??ì§? ì??ë?? ê¸°ë?¥ì??ë??ë?¤.", string.Empty);
        return;
    }

    public void SetFriendToggleUserId(long NCBKBOGDOJO, bool AIDCGDBLBNG)
    {
        int index;
        List<long> this_02;
        
        var userId = NCBKBOGDOJO;
        this_02 = this.mFriendToggleUserIdList;
        index = this_02.FindIndex((LGMPNDOONNL) => userId == LGMPNDOONNL);
        if (((index) < (0)) && (AIDCGDBLBNG))
        {
            this.mFriendToggleUserIdList.Add(userId);
            return;
        }
        if ((!(AIDCGDBLBNG)) && ((-(1)) < (index)))
        {
            this.mFriendToggleUserIdList.RemoveAt(index);
            return;
        }
        return;
    }

    public void SetGuildMemberView(bool EPGDIIJDEPJ)
    {
        bool bVar1;
        int iVar2;
        TableManager this_00;
        string pSVar3;
        GameObject pGVar4;
        UserInfo pUVar5;
        List<long> this_01;
        ChatManager this_02;
        UI_UPGridReuse this_04;
        int index;
        UILabel pUVar6;
        GuildUserObj GStack_230;
        GuildUserObj GStack_c8;

        pUVar6 = this.DMOJGPGJDJL;
        this_00 = TableManager.Instance;
        pSVar3 = this_00.GetDescription("guild_info_11");
        pSVar3 = UtilityClass.StrFormat("{0}", pSVar3);
        pUVar6.text = pSVar3;
        pUVar6 = this.PMAGNPIOFOF;
        var iStack_140 = this.GHKIFDPPMCA.mMemberCount;
        var iStack_1b8 = this.GHKIFDPPMCA.mMaxMember;
        pSVar3 = UtilityClass.StrFormat_1("{0}/{1}", iStack_140, iStack_1b8);
        pUVar6.text = pSVar3;
        pGVar4 = this.JNHBEFLMNNE.gameObject;
        pUVar5 = UserInfo.Instance;
        GStack_c8 = pUVar5.mGuildUserInfo;
        bVar1 = (GStack_c8.mGrade) == (1);
        UtilityClass.SetActiveSafe(pGVar4, (bVar1) && (!(EPGDIIJDEPJ)));
        pGVar4 = this.HOCHIOPGGGG.gameObject;
        pUVar5 = UserInfo.Instance;
        GStack_c8 = pUVar5.mGuildUserInfo;
        bVar1 = (GStack_c8.mGrade) == (1);
        UtilityClass.SetActiveSafe(pGVar4, (bVar1) && (EPGDIIJDEPJ));
        pGVar4 = this.IDAFJAMNMFK.gameObject;
        pUVar5 = UserInfo.Instance;
        GStack_c8 = pUVar5.mGuildUserInfo;
        UtilityClass.SetActiveSafe(pGVar4, (GStack_c8.mGrade) == (1));
        pGVar4 = this.FPJIICFIMCP.gameObject;
        pUVar5 = UserInfo.Instance;
        var iStack_140_00 = pUVar5.mGuildUserInfo;
        UtilityClass.SetActiveSafe(pGVar4, (iStack_140_00.mGrade) == (1));
        pGVar4 = this.MPFJNCKFEEM.gameObject;
        pUVar5 = UserInfo.Instance;
        var iStack_1b8_00 = pUVar5.mGuildUserInfo;
        UtilityClass.SetActiveSafe(pGVar4, (iStack_1b8_00.mGrade) == (1));
        pGVar4 = this.OADMKPDPMFN.gameObject;
        pUVar5 = UserInfo.Instance;
        GStack_230 = pUVar5.mGuildUserInfo;
        UtilityClass.SetActiveSafe(pGVar4, (GStack_230.mGrade) != (1));
        this_01 = new();
        index = 0;
        while (true)
        {
            iVar2 = this.IHHKEJKJMKA.Count;
            if ((iVar2) <= (index))
            {
                break;
            }
            GStack_c8 = this.IHHKEJKJMKA[index];
            this_01.Add(GStack_c8.mUserId);
            index = (index) + (1);
        }
        iVar2 = this_01.Count;
        if ((iVar2) < (1))
        {
            this.GMGMMGGFPFB = null;
            this.SortMyGuildMemberList();
            this_04 = this.BFEIKAGBGFK;
            iVar2 = this.IHHKEJKJMKA.Count;
            this_04.UpdateSlotDatas(iVar2);
        }
        else
        {
            this_02 = ChatManager.Instance;
            this_02.GetConnectUser(this_01, (GKMEFHBPPKM) =>
            {
                int NFCBLLCLGHM;
                UI_UPGridReuse this_00;

                this.GMGMMGGFPFB = GKMEFHBPPKM;
                this.SortMyGuildMemberList();
                this_00 = this.BFEIKAGBGFK;
                NFCBLLCLGHM = this.IHHKEJKJMKA.Count;
                this_00.UpdateSlotDatas(NFCBLLCLGHM);
                return;
            });
        }
        return;
    }

    public void SortMyGuildMemberList()
    {
        List<GuildUserObj> pLVar3;

        pLVar3 = this.IHHKEJKJMKA;
        var GStack_228 = pLVar3.Find((LGMPNDOONNL) => LGMPNDOONNL.mGrade == 1);
        var auStack_140 = GStack_228;
        pLVar3 = this.IHHKEJKJMKA;
        var auStack_2a0 = GStack_228;
        var auStack_c8 = auStack_2a0;
        pLVar3.Remove(auStack_c8);
        pLVar3 = this.IHHKEJKJMKA;
        auStack_c8 = pLVar3.Find((LGMPNDOONNL) => LGMPNDOONNL.mGrade == 2);
        if ((0) < (auStack_c8.mUserId))
        {
            pLVar3 = this.IHHKEJKJMKA;
            pLVar3.Remove(auStack_c8);
        }
        pLVar3 = this.IHHKEJKJMKA;
        pLVar3.Sort((GuildUserObj LEMPMCEDILC, GuildUserObj NJMBLOOJCCK) =>
        {
            int iVar1;
            List<UserChatInfo> pLVar3;

            var obj0 = LEMPMCEDILC;
            var auStack_d8 = obj0;
            var obj1 = NJMBLOOJCCK;
            var auStack_150 = obj1;
            if (obj1.mLevel < obj0.mLevel)
            {
                iVar1 = -(1);
            }
            else
            {
                if (obj1.mLevel <= obj0.mLevel)
                {
                    pLVar3 = this.GMGMMGGFPFB;
                    if ((pLVar3) != (null))
                    {
                        iVar1 = pLVar3.FindIndex((LGMPNDOONNL) => LGMPNDOONNL.channel_user_id == obj0.mUserId);
                        if ((-(1)) < (iVar1))
                        {
                            return -1;
                        }
                        pLVar3 = this.GMGMMGGFPFB;
                        if ((pLVar3) != (null))
                        {
                            iVar1 = pLVar3.FindIndex((LGMPNDOONNL) => LGMPNDOONNL.channel_user_id == obj1.mUserId);
                            if ((-(1)) < (iVar1))
                            {
                                return 1;
                            }
                        }
                    }
                    if (obj1.mLastLoginTime < obj0.mLastLoginTime)
                    {
                        return -1;
                    }
                    if (obj1.mLastLoginTime <= obj0.mLastLoginTime)
                    {
                        iVar1 = string.Compare(obj0.mNickname, obj1.mNickname, true);
                        return iVar1;
                    }
                }
                iVar1 = 1;
            }
            return iVar1;
        });
        if ((0) < (auStack_c8.mUserId))
        {
            pLVar3 = this.IHHKEJKJMKA;
            pLVar3.Insert(0, auStack_c8);
        }
        pLVar3 = this.IHHKEJKJMKA;
        GStack_228 = auStack_140;
        auStack_c8 = GStack_228;
        pLVar3.Insert(0, auStack_c8);
        return;
    }

    public void RemoveFriendRecommend(long NCBKBOGDOJO)
    {
        List<FriendObj> pLVar2;

        var userId = NCBKBOGDOJO;
        if (((this.DEIAHGHJMEO) != (null)) && 0 < DEIAHGHJMEO.Count)
        {
            pLVar2 = this.DEIAHGHJMEO;
            var auStack_a0 = pLVar2.Find((LGMPNDOONNL) => LGMPNDOONNL.mUserId == userId);
            if ((0) < (auStack_a0.mUserId))
            {
                pLVar2 = this.DEIAHGHJMEO;
                pLVar2.Remove(auStack_a0);
            }
        }
        return;
    }

    public void SetGuildReceiveView()
    {
        int iVar1;
        TableManager this_00;
        string pSVar2;
        UI_UPGridReuse this_01;
        UILabel pUVar3;
        GameObject BGPFPBHEKJL;
        int iStack_38;
        int iStack_34;

        iStack_34 = 0;
        pUVar3 = this.JHGAPOEELLJ;
        this_00 = TableManager.Instance;
        pSVar2 = this_00.GetDescription("guild_request_01");
        iStack_38 = this.CDJNDEMMEMK.Count;
        pSVar2 = UtilityClass.StrFormat(pSVar2, iStack_38);
        pUVar3.text = pSVar2;
        pUVar3 = this.COHGONPEMIJ;
        iStack_34 = this.CDJNDEMMEMK.Count;
        pSVar2 = Inlined.FUN_024e61d4(iStack_34);
        pUVar3.text = pSVar2;
        BGPFPBHEKJL = this.NOGOMJKJIFP;
        iVar1 = this.CDJNDEMMEMK.Count;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, (iVar1) < (1));
        this_01 = this.IMHCHJNKGLC;
        iVar1 = this.CDJNDEMMEMK.Count;
        this_01.UpdateSlotDatas(iVar1);
        return;
    }
}