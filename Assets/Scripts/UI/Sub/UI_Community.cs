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

    public new void Awake()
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
}