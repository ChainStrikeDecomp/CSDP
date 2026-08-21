using System;
using System.Collections.Generic;
using UnityEngine;
using static GameDefine;

public class UI_Lobby_RightButtons : MonoBehaviour
{
    private UIScrollView IHNKHGMGELB;
    private UIGrid AIMFLHEKDOC;
    private UIProgressBar MPJIMOAOEAM;
    private int GMBCEGOAKKP;
    private int HGOCAEAFDLF;
    private List<GameObject> ODBFHJPMAAP;
    private List<IconOrder> MDGBAMHGHIL;
    private Transform NJMAPOCMEAD;
    private Special KOGOAMGJBFL;
    private SpecialLogin AABPGEECJJG;
    private Hot_Exp KKGEPOLCFKJ;
    private Hot_Gold NGFGHGDEHAJ;
    private Hot_Shoe GAEECLNIAMC;
    private Hot_Equip HDDKOGPNNOJ;
    private Boost_Exp EADCLNLACOJ;
    private Gpgs KIGADEMIMCO;
    private GuardianMission IAEBDBPKOMC;
    private WorldBossAttack HCPPFOKCELC;
    private Coroutine FJIPPLDFCJA;
    private readonly int FOOADKAPMHP;

    public class Special : MonoBehaviour
    {
        private GameObject PEHAIJOKMCH;
        private UIButton AFLAPIBNIEB;

        internal bool HasReward()
        {
            throw new NotImplementedException();
        }
    }

    public class SpecialLogin : MonoBehaviour
    {
        private GameObject ENEKFMAFFDB;
        private UIButton AFLAPIBNIEB;
    }

    public class Hot_Exp : MonoBehaviour
    {
        public bool _MPDDKINAHAG_k__BackingField;
        private UIButton AFLAPIBNIEB;
        private UILabel DFFBJPFIEDJ;
        private List<GameDefine.GmsHotTimeEventObj> EEJCCNIPFBJ;
        private UILabel OKECODHKCIO;
        private UISprite KHMNBGHIMDF;
        private IconOrder PJJLJMCNPNN;

        public void SetData(List<GameDefine.GmsHotTimeEventObj> HDOCPFKHJJF)
        {
            throw new NotImplementedException();
        }
    }

    public class Hot_Gold : MonoBehaviour
    {
        public bool _MPDDKINAHAG_k__BackingField;
        private UIButton AFLAPIBNIEB;
        private UILabel DFFBJPFIEDJ;
        private List<GameDefine.GmsHotTimeEventObj> EEJCCNIPFBJ;
        private UILabel OKECODHKCIO;
        private UISprite KHMNBGHIMDF;
        private IconOrder PJJLJMCNPNN;

        public void SetData(List<GameDefine.GmsHotTimeEventObj> HDOCPFKHJJF)
        {
            throw new NotImplementedException();
        }
    }

    public class Hot_Shoe : MonoBehaviour
    {
        public bool _MPDDKINAHAG_k__BackingField;
        private UIButton AFLAPIBNIEB;
        private UILabel DFFBJPFIEDJ;
        private List<GameDefine.GmsHotTimeEventObj> EEJCCNIPFBJ;
        private UILabel OKECODHKCIO;
        private UISprite KHMNBGHIMDF;
        private IconOrder PJJLJMCNPNN;

        public void SetData(List<GameDefine.GmsHotTimeEventObj> HDOCPFKHJJF)
        {
            throw new NotImplementedException();
        }
    }

    public class Hot_Equip : MonoBehaviour
    {
        public bool _MPDDKINAHAG_k__BackingField;
        private UIButton AFLAPIBNIEB;
        private UILabel DFFBJPFIEDJ;
        private UILabel OKECODHKCIO;
        private IconOrder PJJLJMCNPNN;

        public void SetData(List<GameDefine.GmsHotTimeEventObj> HDOCPFKHJJF)
        {
            throw new NotImplementedException();
        }
    }

    public class Gpgs : MonoBehaviour
    {
        private GameObject LFBCJKKPJGL;
        public bool _JBNIPBKPCLM_k__BackingField;
    }

    public class Boost_Exp : MonoBehaviour
    {
        public bool _MPDDKINAHAG_k__BackingField;
        private UIButton AFLAPIBNIEB;
        private UILabel DFFBJPFIEDJ;
        private UISprite KHMNBGHIMDF;
        private IconOrder PJJLJMCNPNN;
        private UILabel OKECODHKCIO;

        public void SetData(List<GameDefine.UserBoosterObj> KNKPPNNFKLB)
        {
            throw new NotImplementedException();
        }
    }

    public class IconOrder : MonoBehaviour
    {
        public GameDefine.LobbyIconOrder mIconValue;
    }

    public class GuardianMission : MonoBehaviour
    {
        private GameObject PNCCOKDMHEJ;
        private UILabel INEJCLDLMMF;
        private UISprite ADPGKHJFOIO;
        private GameObject EIHBECNPLHF;
        private IconOrder PJJLJMCNPNN;
        private WaitForSeconds MGKEPHIOJBG;
    }

    public class WorldBossAttack : MonoBehaviour
    {
        private UILabel INEJCLDLMMF;
        private UISprite ADPGKHJFOIO;
        private GameObject EIHBECNPLHF;
        private IconOrder PJJLJMCNPNN;
        private WaitForSeconds MGKEPHIOJBG;
        private List<GameObject> DMMFELOBPHN;
    }

    public void Update()
    {
        UserInfo pUVar1;
        List<GmsHotTimeEventObj> pLVar2;
        List<GameDefine.UserBoosterObj> pMVar3;
        Hot_Exp this_00;
        Hot_Gold this_01;
        Hot_Shoe this_02;
        Hot_Equip this_03;
        Boost_Exp this_04;

        this_00 = this.KKGEPOLCFKJ;
        pUVar1 = UserInfo.Instance;
        pLVar2 = pUVar1.GetGmsHotTimeEvents(GameDefine.GmsHotTimeEventObj.eEVENT_TYPE.EXP);
        this_00.SetData(pLVar2);
        this_01 = this.NGFGHGDEHAJ;
        pUVar1 = UserInfo.Instance;
        pLVar2 = pUVar1.GetGmsHotTimeEvents(GameDefine.GmsHotTimeEventObj.eEVENT_TYPE.GOLD);
        this_01.SetData(pLVar2);
        this_02 = this.GAEECLNIAMC;
        pUVar1 = UserInfo.Instance;
        pLVar2 = pUVar1.GetGmsHotTimeEvents(GameDefine.GmsHotTimeEventObj.eEVENT_TYPE.FREE_STAMINA);
        this_02.SetData(pLVar2);
        this_03 = this.HDDKOGPNNOJ;
        pUVar1 = UserInfo.Instance;
        pLVar2 = pUVar1.GetGmsHotTimeEvents(GameDefine.GmsHotTimeEventObj.eEVENT_TYPE.EQUIP);
        this_03.SetData(pLVar2);
        this_04 = this.EADCLNLACOJ;
        pUVar1 = UserInfo.Instance;
        pMVar3 = pUVar1.GetUserBooster(GameDefine.UserBoosterObj.eBOOST_TYPE.EXP);
        this_04.SetData(pMVar3);
        this.CheckPosition();
        return;
    }

    private void CheckPosition()
    {
        throw new NotImplementedException();
    }

    public void ClickBoost_Exp()
    {
        this.EADCLNLACOJ.ClickButton();
        return;
    }

    public bool IsOpenedHot_Equip()
    {
        return this.HDDKOGPNNOJ._MPDDKINAHAG_k__BackingField;
    }

    public void ClickHot_Equip()
    {
        this.HDDKOGPNNOJ.ClickButton();
        return;
    }

    internal bool IsOpenBoost_Exp()
    {
        return this.EADCLNLACOJ._MPDDKINAHAG_k__BackingField;
    }

    public void ClickHot_Shoe()
    {
        this.GAEECLNIAMC.ClickButton();
        return;
    }

    public bool IsOpenedHot_Shoe()
    {
        return this.GAEECLNIAMC._MPDDKINAHAG_k__BackingField;
    }

    public void ClickHot_Gold()
    {
        this.NGFGHGDEHAJ.ClickButton();
        return;
    }

    public bool IsOpenedHot_Gold()
    {
        return this.NGFGHGDEHAJ._MPDDKINAHAG_k__BackingField;
    }

    public void ClickHot_Exp()
    {
        this.KKGEPOLCFKJ.ClickButton();
        return;
    }

    public bool IsOpenedHot_Exp()
    {
        return this.KKGEPOLCFKJ._MPDDKINAHAG_k__BackingField;
    }

    public void Init(Action OHCCBEDEIME)
    {
        throw new NotImplementedException();
    }

    public void SetEventDungeon()
    {
        bool bVar1;
        int iVar2;
        UserInfo this_00;
        Transform pTVar3;
        GameObject BGPFPBHEKJL;
        GameObject BGPFPBHEKJL_00;
        TableManager pTVar4;
        GameInfo this_01;
        GameDefine.GameTableDataStr GVar6;

        this_00 = UserInfo.Instance;
        bVar1 = this_00.IsDoingVisit();
        if (bVar1)
        {
            return;
        }
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Scrollview/Grid/Btn_Eventdungeon");
        BGPFPBHEKJL = pTVar3.gameObject;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Scrollview/Grid/Btn_Eventdungeon/Badge");
        BGPFPBHEKJL_00 = pTVar3.gameObject;
        pTVar4 = TableManager.Instance;
        bVar1 = pTVar4.IsBlockedFunctionControl("Event_Dungeon_Hide");
        if (bVar1)
        {
            bVar1 = false;
        }
        else
        {
            this_01 = GameInfo.Instance;
            pTVar4 = TableManager.Instance;
            GVar6 = pTVar4.GetGameInfo(0xc3691, 0);
            bVar1 = this_01.IsClearedStage(GVar6.mValue01, true);
        }
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, bVar1);
        if ((bVar1) == (false))
        {
            bVar1 = false;
        }
        else
        {
            iVar2 = UtilityClass.GetCountAbleToEnterLimitedDungeon(GameDefine.ChapterType.Event);
            bVar1 = (0) < (iVar2);
        }
        UtilityClass.SetActiveSafe(BGPFPBHEKJL_00, bVar1);
        return;
    }

    public bool HasSpecialMissionReward()
    {
        bool bVar1;
        bVar1 = this.KOGOAMGJBFL.HasReward();
        return bVar1;
    }

    internal void Refresh()
    {
        throw new NotImplementedException();
    }

    public void ClickGpgs()
    {
        bool bVar1;

        bVar1 = this.IsValidGPGS;
        if (bVar1)
        {
            if ((this.KIGADEMIMCO._JBNIPBKPCLM_k__BackingField) != (false))
            {
                this.KIGADEMIMCO.ClickGPGS();
                return;
            }
        }
        return;
    }

    public void RePositionProgressBar()
    {
        bool bVar1;
        GameObject pGVar2;
        Transform pTVar3;

        pGVar2 = this.gameObject;
        bVar1 = pGVar2.activeSelf;
        if (bVar1)
        {
            pGVar2 = this.gameObject;
            pTVar3 = pGVar2.transform;
            pTVar3 = pTVar3.parent;
            pGVar2 = pTVar3.gameObject;
            bVar1 = pGVar2.activeSelf;
            if (bVar1)
            {
                this.StartCoroutine("UpdateProgressBar");
                return;
            }
        }
        return;
    }
}