using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.TerrainUtils;
using static EventDelegate;
using static GameDefine;
using static UI_TopInfo;
using static UIManager;
using static WorldBossAttackManager;

public class UI_WorldBoss_Attack : BaseMainUI
{
    private GameDefine.ChapterStr DLOCLEDHCED;
    private GameDefine.StageStr BMLIHKIJGII;
    private UITable EPPLFKHBPAM;
    private UILabel LJGPIBIDCMC;
    private UILabel DFFBJPFIEDJ;
    private GameObject KCOAFGBGACC;
    private GameObject IDLGIIEICNJ;
    private GameObject IDCMOFOBGNC;
    private GameObject NELPNOHAGDB;
    private UILabel GIPNFBDPHPB;
    private TweenAlpha ONDIAOJGJCL;
    private UIButton NMDGLPBHGNO;
    private DamageInfo HHNFDHHAPCE;
    private DamageInfo MNOIPMCIMNI;
    private Dictionary<int, UI_WorldBoss_BossObject> EJPEPHCPHIE;
    private UIProgressBar MPJIMOAOEAM;
    private UILabel NEMNAAHLAAE;
    private GameObject DMMFELOBPHN;
    private GameObject MFMIDFDCKPC;
    private GameObject IKEDDFEFOOA;
    private int BLEHFJMPPGH;
    private int KACPEDABPMN;
    private int IPDALJMJLJH;
    private readonly int CLDAGCBCIPG;
    private readonly int KJHFGEMHDJB;
    private readonly int HHCLJMEKECP;
    private readonly int MAKACGAAKLJ;
    private bool MIAEOCGLAGK;
    private TweenPosition NFACMGHAAKB;

    public enum eTYPE
    {
        BOSS = 0,
        SEASON = 1
    }

    public struct DamageInfo
    {
        public UISprite mSpRank;
        public UILabel mLbRank;
        public UILabel mLbDamage;
        public eTYPE mType;
    }

    public override void Awake()
    {
        Transform pTVar1;
        TweenPosition this_00;
        UIProgressBar pUVar2;
        UILabel pUVar3;
        GameObject pGVar4;

        base.Awake();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_HighDepth/UI_WorldBoss_Boss_HP/Tween");
        this_00 = pTVar1.GetComponent<TweenPosition>();
        this.NFACMGHAAKB = this_00;
        pTVar1 = this_00.transform;
        pTVar1 = pTVar1.Find("Color");
        pUVar2 = pTVar1.GetComponent<UIProgressBar>();
        this.MPJIMOAOEAM = pUVar2;
        pTVar1 = pUVar2.transform;
        pTVar1 = pTVar1.parent;
        pTVar1 = pTVar1.Find("Label_HP");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.NEMNAAHLAAE = pUVar3;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Fx_Warning");
        pGVar4 = pTVar1.gameObject;
        this.DMMFELOBPHN = pGVar4;
        pTVar1 = pGVar4.transform;
        pTVar1 = pTVar1.Find("Line_Uv_Ani");
        pGVar4 = pTVar1.gameObject;
        this.MFMIDFDCKPC = pGVar4;
        pTVar1 = this.DMMFELOBPHN.transform;
        pTVar1 = pTVar1.Find("Line");
        pGVar4 = pTVar1.gameObject;
        this.IKEDDFEFOOA = pGVar4;
        pTVar1 = this.DMMFELOBPHN.transform;
        pTVar1 = pTVar1.Find("Group_Text/Text");
        pTVar1 = pTVar1.transform;
        UIUtilityClass.SetTextImageSprite(pTVar1);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_MiddleDepth");
        pGVar4 = pTVar1.gameObject;
        this.KCOAFGBGACC = pGVar4;
        pGVar4 = pGVar4.gameObject;
        pGVar4.SetActive(false);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Collider");
        var pUVar2_butt = pTVar1.GetComponent<UIButton>();
        EventDelegate.Set(pUVar2_butt.onClick, HPRefreshClick);
        return;
    }

    public UI_WorldBoss_Attack()
    {
        this.EJPEPHCPHIE = new();
        this.MAKACGAAKLJ = 5;
        this.KJHFGEMHDJB = 100;
        this.HHCLJMEKECP = 10;
        this.IPDALJMJLJH = 10;
        this.CLDAGCBCIPG = 10;
    }

    public void HPRefreshClick()
    {
        WorldBossAttackManager pAVar1;
        NetworkManager this_01;
        WorldBossAttackManager this_02;
        HttpData_GetWorldBossAttackHp this_03;
        WorldBossAttackManager.WorldBossAttackSeasonObj WStack_80;

        if (((this.MIAEOCGLAGK) == (false)) && ((this.MAKACGAAKLJ) <= (this.KACPEDABPMN)))
        {
            this.MIAEOCGLAGK = true;
            pAVar1 = WorldBossAttackManager.Instance;
            var outerHP = pAVar1.mCurrentHP;
            this_01 = NetworkManager.Instance;
            this_02 = WorldBossAttackManager.Instance;
            WStack_80 = this_02.mWorldBossAttackSeasonObj;
            this_03 = new(WStack_80.mSeason);
            this_01.SendPacket<HttpData_GetWorldBossAttackHp>(this_03, (IHDIMAPMCNH) =>
            {
                WorldBossAttackManager this_00;
                WorldBossAttackManager pAVar1_inner;

                this_00 = WorldBossAttackManager.Instance;
                this_00.ParseGetWorldBossAttackHP(IHDIMAPMCNH);
                this.MIAEOCGLAGK = false;
                this.BLEHFJMPPGH = 0;
                this.KACPEDABPMN = 0;
                this.IPDALJMJLJH = this.CLDAGCBCIPG;
                pAVar1_inner = WorldBossAttackManager.Instance;
                this.ShowBossHP(outerHP != (pAVar1_inner.mCurrentHP));
                return;
            }, true);
        }
        return;
    }

    public void ShowLock()
    {
        this.CancelInvoke("HPTimer");
        this.SetLockType();
        this.DMMFELOBPHN.SetActive(false);
        return;
    }

    public void SetLockType()
    {
        bool bVar1;
        GameObject pGVar2;
        WorldBossAttackManager pWVar3;
        Transform pTVar4;
        WorldBossAttackManager.WorldBossAttackSeasonObj WStack_90;

        this.IDCMOFOBGNC.SetActive(false);
        this.IDLGIIEICNJ.SetActive(false);
        pGVar2 = this.NMDGLPBHGNO.gameObject;
        pWVar3 = WorldBossAttackManager.Instance;
        bVar1 = pWVar3.IsOpened();
        pGVar2.SetActive(bVar1);
        pGVar2 = this.KCOAFGBGACC;
        pWVar3 = WorldBossAttackManager.Instance;
        bVar1 = pWVar3.IsOpened();
        pGVar2.SetActive(!bVar1);
        pTVar4 = this.MPJIMOAOEAM.transform;
        pTVar4 = pTVar4.parent;
        if ((pTVar4) != (null))
        {
            pGVar2 = pTVar4.gameObject;
            pWVar3 = WorldBossAttackManager.Instance;
            bVar1 = pWVar3.IsOpened();
            if (bVar1)
            {
                bVar1 = true;
            }
            else
            {
                pWVar3 = WorldBossAttackManager.Instance;
                WStack_90 = pWVar3.mWorldBossAttackSeasonObj;
                bVar1 = (WStack_90.mCurrentStep) == WorldBossAttackManager.eSTATE.SEASON_POST;
            }
            pGVar2.SetActive(bVar1);
            if ((this.DFFBJPFIEDJ) != (null))
            {
                pGVar2 = this.DFFBJPFIEDJ.gameObject;
                pWVar3 = WorldBossAttackManager.Instance;
                if ((pWVar3) != (null))
                {
                    bVar1 = pWVar3.IsOpened();
                    if (bVar1)
                    {
                        bVar1 = true;
                    }
                    else
                    {
                        pWVar3 = WorldBossAttackManager.Instance;
                        WStack_90 = pWVar3.mWorldBossAttackSeasonObj;
                        bVar1 = (WStack_90.mCurrentStep) == WorldBossAttackManager.eSTATE.SEASON_POST;
                    }
                    pGVar2.SetActive(bVar1);
                    return;
                }
            }
        }
    }

    public void ShowBossHP(bool EAIBLINMNPC)
    {
        WorldBossAttackManager pAVar1;
        string LNENGBAHBKI;
        UILabel this_00;
        UIProgressBar this_01;

        if (EAIBLINMNPC)
        {
            this.StartCoroutine("HPPlay");
            return;
        }
        this_01 = this.MPJIMOAOEAM;
        pAVar1 = WorldBossAttackManager.Instance;
        this_01.value = pAVar1.mProgressBarValue;
        this_00 = this.NEMNAAHLAAE;
        pAVar1 = WorldBossAttackManager.Instance;
        LNENGBAHBKI = pAVar1.mCurrentHP.ToString();
        this_00.text = LNENGBAHBKI;
        return;
    }

    public IEnumerator HPPlay()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        WaitForSeconds this_00;
        Transform this_01;
        UI_WorldBoss_Attack this_02;
        Vector3 value;

        while (true)
        {
            this_02 = this;
            if ((DKPPOLODFOJ) == (1))
            {
                DKPPOLODFOJ = -(1);
                this_02.NFACMGHAAKB.enabled = false;
                this_01 = this_02.NFACMGHAAKB.transform;
                value = Vector3.zero;
                this_01.localPosition = value;
            }
            else if (DKPPOLODFOJ == 0)
            {
                DKPPOLODFOJ = -(1);
                if ((this_02.NFACMGHAAKB) != (null))
                {
                    this_02.NFACMGHAAKB.enabled = true;
                    this_02.ShowBossHP(false);
                    this_00 = new(0.25f);
                    HNDLHAEMIJF = this_00;
                    DKPPOLODFOJ = 1;
                    yield return HNDLHAEMIJF; continue;
                }
            }
            yield break;
        }
    }

    public void Init(Dictionary<string, object> KPKFOPLHEJN)
    {
        bool bVar2;
        UIManager pUVar3;
        UI_TopInfo this_00;
        eGOODS[] MKIHBKGJBNC;
        WorldBossAttackManager pWVar5;
        WorldBossAttackManager this_01;
        TableManager pTVar6;
        WorldBossAttackManager pAVar7;
        Transform pTVar8;
        UILabel pUVar9;
        GameObject pGVar10;
        string pSVar11;
        TweenAlpha this_03;
        IEnumerator routine;
        GameInfo pGVar13;
        UPSceneManager pUVar14;
        UI_Ready_WorldBoss this_05;
        UI_WorldBoss_Attack.eTYPE in_w4;
        WorldBossAttackMain WStack_2a0;
        WorldBossAttackMain WStack_278;
        ChapterStr GStack_230;
        WorldBossAttackSeasonObj WStack_b0;

        pUVar3 = UIManager.Instance;
        this_00 = pUVar3.CreateSubUI(UIManager.eSUB_UI.UI_TopInfo) as UI_TopInfo;
        MKIHBKGJBNC = new UI_TopInfo.eGOODS[1];
        MKIHBKGJBNC[0] = UI_TopInfo.eGOODS.DIMENSION_ENERGY_ATTACK;
        this_00.ShowOtherType(MKIHBKGJBNC);
        pWVar5 = WorldBossAttackManager.Instance;
        pWVar5.SetWorldBossAttackMain(KPKFOPLHEJN);
        pWVar5 = WorldBossAttackManager.Instance;
        this_01 = WorldBossAttackManager.Instance;
        WStack_b0 = this_01.mWorldBossAttackSeasonObj;
        pWVar5.SetWorldBossAttackTable(WStack_b0.mBossID);
        pTVar6 = TableManager.Instance;
        pAVar7 = WorldBossAttackManager.Instance;
        var auStack_1a8 = pTVar6.GetStage_1(pAVar7.mWorldBossAttackTable.mAttackStage);
        this.BMLIHKIJGII = auStack_1a8;
        pTVar6 = TableManager.Instance;
        GStack_230 = pTVar6.GetChapter_1(this.BMLIHKIJGII.mChapter_id);
        this.DLOCLEDHCED = GStack_230;
        pTVar8 = this.transform;
        pTVar8 = pTVar8.Find("Group_HighDepth/UI_WorldBoss_Title/Table");
        var this_02 = pTVar8.GetComponent<UITable>();
        this.EPPLFKHBPAM = this_02;
        pTVar8 = this_02.transform;
        pTVar8 = pTVar8.Find("Label_Name");
        pUVar9 = pTVar8.GetComponent<UILabel>();
        this.LJGPIBIDCMC = pUVar9;
        pTVar8 = this.EPPLFKHBPAM.transform;
        pTVar8 = pTVar8.Find("Label_RemainTime");
        pUVar9 = pTVar8.GetComponent<UILabel>();
        this.DFFBJPFIEDJ = pUVar9;
        pTVar8 = this.KCOAFGBGACC.transform;
        pTVar8 = pTVar8.Find("Locked/UI_WorldBoss_Label_Record");
        pGVar10 = pTVar8.gameObject;
        this.IDLGIIEICNJ = pGVar10;
        pUVar9 = pGVar10.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar11 = pTVar6.GetDescription("worldboss048");
        pUVar9.text = pSVar11;
        pTVar8 = this.KCOAFGBGACC.transform;
        pTVar8 = pTVar8.Find("Locked/Label_Remain_Time");
        pGVar10 = pTVar8.gameObject;
        this.IDCMOFOBGNC = pGVar10;
        pUVar9 = pGVar10.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar11 = pTVar6.GetDescription("guild_main_12");
        pUVar9.text = pSVar11;
        pTVar8 = this.IDCMOFOBGNC.transform;
        pTVar8 = pTVar8.Find("Label_RemainTime");
        pUVar9 = pTVar8.GetComponent<UILabel>();
        this.GIPNFBDPHPB = pUVar9;
        pTVar8 = this.transform;
        pTVar8 = pTVar8.Find("Dimmed");
        this_03 = pTVar8.GetComponent<TweenAlpha>();
        this.ONDIAOJGJCL = this_03;
        pGVar10 = this_03.gameObject;
        pGVar10.SetActive(false);
        pTVar8 = this.transform;
        pTVar8 = pTVar8.Find("Group_Top/Label_Title");
        pUVar9 = pTVar8.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pUVar9.text = pTVar6.GetDescription("worldboss_attack_0002");
        this.InitButtons();
        this.InitRank();
        this.InitChat();
        this.SetInfo();
        routine = this.CheckTime();
        this.StartCoroutine(routine);
        var pUStack_250 = this.MNOIPMCIMNI;
        pWVar5 = WorldBossAttackManager.Instance;
        WStack_278 = pWVar5.mWorldBossAttackMain;
        var this_04 = WorldBossAttackManager.Instance;
        WStack_2a0 = this_04.mWorldBossAttackMain;
        var auStack_2c0 = pUStack_250;
        this.SetRank(auStack_2c0, WStack_278.mWorldBossAttackDamageRank.mRank, WStack_2a0.mWorldBossAttackDamageRank.mDamage, 0);
        pGVar13 = GameInfo.Instance;
        bVar2 = pGVar13.NeedOpenReady;
        if (bVar2)
        {
            pWVar5 = WorldBossAttackManager.Instance;
            var auStack_1a8_00 = pWVar5.mWorldBossAttackSeasonObj;
            if ((auStack_1a8_00.mCurrentStep) != eSTATE.SEASON_POST)
            {
                pWVar5 = WorldBossAttackManager.Instance;
                auStack_1a8_00 = pWVar5.mWorldBossAttackSeasonObj;
                if ((auStack_1a8_00.mCurrentStep) != eSTATE.SEASON_PRE)
                {
                    pGVar13 = GameInfo.Instance;
                    pGVar13.NeedOpenReady = false;
                    pUVar14 = UPSceneManager.Instance;
                    pUVar14.EndFade(null, 0.5f);
                    pUVar3 = UIManager.Instance;
                    this_05 = pUVar3.CreateSubUI(UIManager.eSUB_UI.UI_Ready_WorldBoss) as UI_Ready_WorldBoss;
                    this_05.Init(UI_Ready_WorldBoss.eTYPE.WORLD_BOSS_ATTACK);
                    goto LAB_01ce0a88;
                }
            }
        }
        pUVar14 = UPSceneManager.Instance;
        pUVar14.EndFade(null, 0.5f);
    LAB_01ce0a88:
        this.ShowBossHP(false);
        SoundHelper.Play("bgm_worldboss_attack_ready", 0.0f);
        pWVar5 = WorldBossAttackManager.Instance;
        bVar2 = pWVar5.IsOpened();
        pGVar10 = this.DMMFELOBPHN;
        if (bVar2)
        {
            pGVar10.SetActive(true);
            this.InvokeRepeating("HPTimer", 0.0f, 1.0f);
        }
        else
        {
            pGVar10.SetActive(false);
        }
        pAVar7 = WorldBossAttackManager.Instance;
        if ((pAVar7) != (null))
        {
            if (pAVar7.mVisit != false)
            {
                pUVar3 = UIManager.Instance;
                pUVar3.CreateSubUI(UIManager.eSUB_UI.UI_WorldBoss_Attack_RankPopup);
            }
            return;
        }
    }

    public void HPTimer()
    {
        WorldBossAttackManager pAVar1;
        NetworkManager this_01;
        WorldBossAttackManager this_02;
        HttpData_GetWorldBossAttackHp this_03;
        int iVar2;
        WorldBossAttackSeasonObj WStack_90;

        if ((this.MIAEOCGLAGK) == (false))
        {
            iVar2 = this.BLEHFJMPPGH;
            if ((this.IPDALJMJLJH) <= (iVar2))
            {
                this.MIAEOCGLAGK = true;
                pAVar1 = WorldBossAttackManager.Instance;
                var lBossHP = pAVar1.mCurrentHP;
                this_01 = NetworkManager.Instance;
                this_02 = WorldBossAttackManager.Instance;
                WStack_90 = this_02.mWorldBossAttackSeasonObj;
                this_03 = new(WStack_90.mSeason);
                this_01.SendPacket<HttpData_GetWorldBossAttackHp>(this_03, (Dictionary<string, object> IHDIMAPMCNH) =>
                {
                    WorldBossAttackManager this_00;
                    WorldBossAttackManager pAVar1;

                    this_00 = WorldBossAttackManager.Instance;
                    this_00.ParseGetWorldBossAttackHP(IHDIMAPMCNH);
                    this.MIAEOCGLAGK = false;
                    this.BLEHFJMPPGH = 0;
                    this.KACPEDABPMN = 0;
                    this.IPDALJMJLJH = (this.HHCLJMEKECP) + (this.IPDALJMJLJH);
                    if ((this.KJHFGEMHDJB) < (this.IPDALJMJLJH))
                    {
                        this.IPDALJMJLJH = this.KJHFGEMHDJB;
                    }
                    var pAVar3 = lBossHP;
                    pAVar1 = WorldBossAttackManager.Instance;
                    this.ShowBossHP((pAVar3) != (pAVar1.mCurrentHP));
                    return;
                }, true);
                iVar2 = this.BLEHFJMPPGH;
            }
            this.BLEHFJMPPGH = (iVar2) + (1);
            this.KACPEDABPMN = (this.KACPEDABPMN) + (1);
        }
        return;
    }

    public void InitButtons()
    {
        Transform pTVar1;
        UILabel pUVar4;
        TableManager pTVar5;
        string pSVar6;
        UIButton pUVar7;
        List<EventDelegate> pLVar9;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Top/Btn_Back");
        var pUVar2 = pTVar1.GetComponent<UIButton>();
        pLVar9 = pUVar2.onClick;
        EventDelegate.Set(pLVar9, this.ClickBack);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_HighDepth/UI_WorldBoss_Btn_BossInfo");
        pUVar2 = pTVar1.GetComponent<UIButton>();
        pTVar1 = pUVar2.transform;
        pTVar1 = pTVar1.Find("Label_BossInfo");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("worldboss002");
        pUVar4.text = pSVar6;
        pLVar9 = pUVar2.onClick;
        EventDelegate.Set(pLVar9, () =>
        {
            TableManager this_00;
            GameInfo this_01;
            UIManager this_02;
            UI_Popup_EnemyInfo this_03;
            PlacementTableStr GVar4;
            CharacterPlacementTableStr GStack_510;
            CharacterPlacementTableStr GStack_398;
            StageStr GStack_220;
            StageStr GStack_128;

            this_00 = TableManager.Instance;
            this_01 = GameInfo.Instance;
            GStack_128 = this_01.CurrentStage;
            GStack_220 = GStack_128;
            GVar4 = this_00.GetPlacementTable(GStack_220, 0);
            this_02 = UIManager.Instance;
            this_03 = this_02.CreateSubUI(UIManager.eSUB_UI.UI_Popup_EnemyInfo) as UI_Popup_EnemyInfo;
            GStack_398 = GVar4.mCharacterPlacementList[0];
            GStack_510 = GStack_398;
            this_03.Init(GStack_510, true);
            return;
        });
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_HighDepth/UI_WorldBoss_Btn_Tactics");
        pUVar2 = pTVar1.GetComponent<UIButton>();
        pTVar1 = pUVar2.transform;
        pTVar1 = pTVar1.Find("Label_Tactics");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("cronous_tower_txt_05");
        pUVar4.text = pSVar6;
        pLVar9 = pUVar2.onClick;
        EventDelegate.Set(pLVar9, () =>
        {
            UIManager this_00;
            UI_WorldBoss_TacticsInfoPopup this_01;

            this_00 = UIManager.Instance;
            this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_WorldBoss_TacticsInfoPopup) as UI_WorldBoss_TacticsInfoPopup;
            this_01.Set(ChapterType.World_Boss);
            return;
        });
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_HighDepth/UI_WorldBoss_Btn_Reward");
        pUVar2 = pTVar1.GetComponent<UIButton>();
        pTVar1 = pUVar2.transform;
        pTVar1 = pTVar1.Find("Label_Reward");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("cronous_tower_txt_06");
        pUVar4.text = pSVar6;
        pLVar9 = pUVar2.onClick;
        EventDelegate.Set(pLVar9, () =>
        {
            UIManager this_00;

            this_00 = UIManager.Instance;
            this_00.CreateSubUI(UIManager.eSUB_UI.UI_WorldBoss_Attack_RewardPopup);
            return;
        });
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_HighDepth/UI_WorldBoss_Btn_Ranking");
        pUVar2 = pTVar1.GetComponent<UIButton>();
        pTVar1 = pUVar2.transform;
        pTVar1 = pTVar1.Find("UI_WorldBoss_Label_Ranking");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("worldboss_attack_0025");
        pUVar4.text = pSVar6;
        pLVar9 = pUVar2.onClick;
        EventDelegate.Set(pLVar9, () =>
        {
            UIManager this_00;

            this_00 = UIManager.Instance;
            this_00.CreateSubUI(UIManager.eSUB_UI.UI_WorldBoss_Attack_RankPopup);
            return;
        });
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_HighDepth/UI_WorldBoss_Btn_Start");
        pUVar7 = pTVar1.GetComponent<UIButton>();
        this.NMDGLPBHGNO = pUVar7;
        pLVar9 = pUVar7.onClick;
        EventDelegate.Set(pLVar9, () =>
        {
            byte bVar1;
            bool bVar2;
            WorldBossAttackManager pAVar3;
            WorldBossAttackManager pWVar4;
            UIManager this_00;
            UI_Ready_WorldBoss this_01;
            CommonMessageBox this_02;
            TableManager this_03;
            string NIALLLEJJJA;

            pAVar3 = WorldBossAttackManager.Instance;
            bVar2 = pAVar3.mLastUserNickName.Equals(string.Empty);
            if (!(bVar2))
            {
                this_02 = CommonMessageBox.Instance;
                this_03 = TableManager.Instance;
                NIALLLEJJJA = this_03.GetDescription("worldboss_attack_0018");
                this_02.ShowOk(NIALLLEJJJA, string.Empty, string.Empty, (UI_MessageBox.Action HAIGDEJKPGC) =>
                {
                    GameObject this_00;
                    if ((HAIGDEJKPGC) != (UI_MessageBox.Action.OKorNO))
                    {
                        return;
                    }
                    this_00 = this.NMDGLPBHGNO.gameObject;
                    this_00.SetActive(false);
                    return;
                });
                return;
            }
            pWVar4 = WorldBossAttackManager.Instance;
            bVar2 = pWVar4.IsEnoughGoods();
            if (bVar2)
            {
                this_00 = UIManager.Instance;
                this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Ready_WorldBoss) as UI_Ready_WorldBoss;
                this_01.Init(UI_Ready_WorldBoss.eTYPE.WORLD_BOSS_ATTACK);
                return;
            }
            pWVar4 = WorldBossAttackManager.Instance;
            pWVar4.ShowNotEnoughPopup(() =>
            {
                UIManager this_00;
                UI_TopInfo this_01;
                eGOODS[] MKIHBKGJBNC;

                this_00 = UIManager.Instance;
                this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_TopInfo) as UI_TopInfo;
                MKIHBKGJBNC = new UI_TopInfo.eGOODS[1];
                if ((MKIHBKGJBNC.Length) != (0))
                {
                    MKIHBKGJBNC[0] = UI_TopInfo.eGOODS.DIMENSION_ENERGY_ATTACK;
                    this_01.ShowOtherType(MKIHBKGJBNC);
                    return;
                }
            });
            return;
        });
        pTVar1 = this.NMDGLPBHGNO.transform;
        pTVar1 = pTVar1.Find("Label_Start");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("equip_dungeon_txt_05");
        pUVar4.text = pSVar6;
        return;
    }

    public void InitChat()
    {
        Transform pTVar2;
        UIManager this_01;
        UI_ChatBar this_02;
        GameObject pGVar3;
        SubscribeWhisperBadge this_03;
        List<EventDelegate> GKMEFHBPPKM;

        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_HighDepth/Btn_chat");
        var this_00 = pTVar2.GetComponent<UIButton>();
        GKMEFHBPPKM = this_00.onClick;
        EventDelegate.Set(GKMEFHBPPKM, () =>
        {
            ChatManager this_00;

            this_00 = ChatManager.Instance;
            this_00.OpenMainUI();
            return;
        });
        this_01 = UIManager.Instance;
        this_02 = this_01.CreateSubUI(UIManager.eSUB_UI.UI_ChatBar) as UI_ChatBar;
        pTVar2 = this_00.transform;
        this_02.Init_1(pTVar2, UI_ChatBar.eCHAT_TYPE.TYPE_A);
        pTVar2 = this_00.transform;
        if ((pTVar2) != (null))
        {
            pTVar2 = pTVar2.Find("Background/Badge");
            if ((pTVar2) != (null))
            {
                pGVar3 = pTVar2.gameObject;
                this.NELPNOHAGDB = pGVar3;
                UtilityClass.SetActiveSafe(pGVar3, false);
                pGVar3 = this.NELPNOHAGDB;
                this_03 = new(pGVar3);
                this.mIWhisper = this_03;
                return;
            }
        }
    }

    public void InitRank()
    {
        Transform pTVar1;
        UILabel pUVar2;
        TableManager pTVar3;
        string pSVar4;
        UISprite pUVar5;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_HighDepth/UI_Record_Damage_Best/Label_Damage_Best");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("worldboss003");
        pUVar2.text = pSVar4;
        this.HHNFDHHAPCE.mType = 0;
        this.HHNFDHHAPCE.mLbDamage = null;
        this.HHNFDHHAPCE.mLbRank = null;
        this.HHNFDHHAPCE.mSpRank = null;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_HighDepth/UI_Record_Damage_Best/Group_Rank/Icon_Rank");
        pUVar5 = pTVar1.GetComponent<UISprite>();
        this.HHNFDHHAPCE.mSpRank = pUVar5;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_HighDepth/UI_Record_Damage_Best/Group_Rank/Label_Rank");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.HHNFDHHAPCE.mLbRank = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_HighDepth/UI_Record_Damage_Best/Label_Score");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.HHNFDHHAPCE.mLbDamage = pUVar2;
        this.HHNFDHHAPCE.mType = 0;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_HighDepth/UI_Record_Damage_Total/Label_Damage_Total");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("worldboss_attack_0026");
        pUVar2.text = pSVar4;
        this.MNOIPMCIMNI.mType = 0;
        this.MNOIPMCIMNI.mLbDamage = null;
        this.MNOIPMCIMNI.mLbRank = null;
        this.MNOIPMCIMNI.mSpRank = null;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_HighDepth/UI_Record_Damage_Total/Group_Rank/Icon_Rank");
        pUVar5 = pTVar1.GetComponent<UISprite>();
        this.MNOIPMCIMNI.mSpRank = pUVar5;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_HighDepth/UI_Record_Damage_Total/Group_Rank/Label_Rank");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.MNOIPMCIMNI.mLbRank = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_HighDepth/UI_Record_Damage_Total/Label_Score");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.MNOIPMCIMNI.mLbDamage = pUVar2;
        this.MNOIPMCIMNI.mType = eTYPE.SEASON;
        return;
    }

    public void SetInfo()
    {
        GameInfo pGVar1;
        Transform pTVar2;
        List<EventDelegate> GKMEFHBPPKM;
        StageStr GStack_340;
        ChapterStr GStack_150;

        pGVar1 = GameInfo.Instance;
        var auStack_c8 = this.DLOCLEDHCED;
        GStack_150 = auStack_c8;
        pGVar1.CurrentChapter = GStack_150;
        pGVar1 = GameInfo.Instance;
        var auStack_248 = this.BMLIHKIJGII;
        GStack_340 = auStack_248;
        pGVar1.CurrentStage = GStack_340;
        this.ShowBoss();
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_HighDepth/UI_WorldBoss_Btn_Help");
        var pUVar3 = pTVar2.GetComponent<UIButton>();
        GKMEFHBPPKM = pUVar3.onClick;
        EventDelegate.Set(GKMEFHBPPKM, () =>
        {
            UIManager this_00;
            UI_Settings_Help this_01;

            this_00 = UIManager.Instance;
            this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Settings_Help) as UI_Settings_Help;
            this_01.Init(0x28cbc, false, null);
            return;
        });
        return;
    }

    public void SetRank(DamageInfo GJLKJCLADJF, int EFJNFCBLEFK, long OHHLEPDKMCN, UI_WorldBoss_Attack.eTYPE EODEHPPLFGM)
    {
        string pSVar1;
        GameObject pGVar2;
        string ppSVar3;
        UISprite this_00;
        UILabel pUVar4;
        long local_40;
        int local_34;

        local_40 = OHHLEPDKMCN;
        local_34 = EFJNFCBLEFK;
        pUVar4 = GJLKJCLADJF.mLbDamage;
        pSVar1 = Inlined.FUN_024e6d34(local_40, "N0");
        pUVar4.text = pSVar1;
        if ((EFJNFCBLEFK) == (3))
        {
            pGVar2 = GJLKJCLADJF.mLbRank.gameObject;
            pGVar2.SetActive(false);
            pGVar2 = GJLKJCLADJF.mSpRank.gameObject;
            pGVar2.SetActive(true);
            this_00 = GJLKJCLADJF.mSpRank;
            ppSVar3 = "ui_guild_rank_icon03";
        }
        else if (EFJNFCBLEFK == 2)
        {
            pGVar2 = GJLKJCLADJF.mLbRank.gameObject;
            pGVar2.SetActive(false);
            pGVar2 = GJLKJCLADJF.mSpRank.gameObject;
            pGVar2.SetActive(true);
            this_00 = GJLKJCLADJF.mSpRank;
            ppSVar3 = "ui_guild_rank_icon02";
        }
        else
        {
            if ((EFJNFCBLEFK) != (1))
            {
                pGVar2 = GJLKJCLADJF.mLbRank.gameObject;
                pGVar2.SetActive(true);
                pUVar4 = GJLKJCLADJF.mLbRank;
                pSVar1 = "-";
                if ((local_34) != (0))
                {
                    pSVar1 = Inlined.FUN_024e61d4(local_34);
                }
                pUVar4.text = pSVar1;
                pGVar2 = GJLKJCLADJF.mSpRank.gameObject;
                if ((pGVar2) != (null))
                {
                    pGVar2.SetActive(false);
                    return;
                }
            }
            pGVar2 = GJLKJCLADJF.mLbRank.gameObject;
            pGVar2.SetActive(false);
            pGVar2 = GJLKJCLADJF.mSpRank.gameObject;
            pGVar2.SetActive(true);
            this_00 = GJLKJCLADJF.mSpRank;
            ppSVar3 = "ui_guild_rank_icon01";
        }
        this_00.spriteName = ppSVar3;
        return;
    }

    public IEnumerator CheckTime()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        int iVar1;
        WorldBossAttackManager pWVar2;
        TableManager pTVar3;
        string pSVar4;
        Transform pTVar5;
        Transform pTVar6;
        GameObject this_00;
        IEnumerator routine;
        WaitForSeconds this_01;
        DateTime d1;
        DateTime d2;
        string pSVar7;
        string pSVar8;
        string BCAGOMIEDPN;
        UI_WorldBoss_Attack this_02;
        UILabel pUVar9;
        double dVar10;
        Vector3 VVar13;
        Vector3 VVar14;
        TimeSpan TStack_58;

        while (true)
        {
            if ((1) < (DKPPOLODFOJ))
            {
                yield break;
            }
            DKPPOLODFOJ = -(1);
            this_02 = this;
            pWVar2 = WorldBossAttackManager.Instance;
            var auStack_b0 = pWVar2.mWorldBossAttackSeasonObj;
            if (auStack_b0.mCurrentStep == eSTATE.CLOSING)
            {
                this_01 = new(1.0f);
                HNDLHAEMIJF = this_01;
                DKPPOLODFOJ = 1;
                yield return HNDLHAEMIJF; continue;
            }
            if (auStack_b0.mCurrentStep != eSTATE.SEASON)
            {
                pWVar2 = WorldBossAttackManager.Instance;
                auStack_b0 = pWVar2.mWorldBossAttackSeasonObj;
                pUVar9 = this_02.DFFBJPFIEDJ;
                if (auStack_b0.mCurrentStep == eSTATE.SEASON_POST)
                {
                    pTVar3 = TableManager.Instance;
                    pSVar4 = pTVar3.GetDescription("worldboss_attack_0032");
                    pUVar9.text = pSVar4;
                    pTVar5 = this_02.DFFBJPFIEDJ.transform;
                    pTVar6 = this_02.DFFBJPFIEDJ.transform;
                    VVar13 = pTVar6.localPosition;
                    pTVar6 = this_02.DFFBJPFIEDJ.transform;
                    VVar14 = pTVar6.localPosition;
                    var auStack_b0_00 = new Vector3(0.0f, VVar13.y, VVar14.z);
                    VVar13 = auStack_b0_00;
                    pTVar5.localPosition = VVar13;
                    pTVar5 = this_02.DFFBJPFIEDJ.transform;
                    pTVar5 = pTVar5.Find("Sprite");
                    this_00 = pTVar5.gameObject;
                    this_00.SetActive(false);
                }
                else
                {
                    pUVar9.text = string.Empty;
                }
                routine = this_02.CheckTime();
                this_02.StopCoroutine(routine);
                this_01 = new(1.0f);
                HNDLHAEMIJF = this_01;
                DKPPOLODFOJ = 1;
                yield return HNDLHAEMIJF; continue;
            }
            pWVar2 = WorldBossAttackManager.Instance;
            auStack_b0 = pWVar2.mWorldBossAttackSeasonObj;
            d1 = ServerTimeInfo.TempTimestampToDateTime(auStack_b0.mEndTime);
            d2 = ServerTimeInfo.GetServerCurrentTime(true);
            TStack_58 = d1 - d2;
            pTVar3 = TableManager.Instance;
            pSVar4 = pTVar3.GetDescription("common0043");
            pTVar3 = TableManager.Instance;
            pSVar7 = pTVar3.GetDescription("common0044");
            pTVar3 = TableManager.Instance;
            pSVar8 = pTVar3.GetDescription("common0045");
            pTVar3 = TableManager.Instance;
            BCAGOMIEDPN = pTVar3.GetDescription("common0046");
            dVar10 = TStack_58.Ticks;
            int IPJKHGDPJFJ;
            int IBCMBJBAJOD;
            int FJIFEIABLFE;
            if ((dVar10) <= (0.0))
            {
                pUVar9 = this_02.DFFBJPFIEDJ;
                IPJKHGDPJFJ = 0;
                IBCMBJBAJOD = 0;
                FJIFEIABLFE = 0;
                pSVar4 = pSVar7;
                pSVar7 = pSVar8;
            }
            else
            {
                iVar1 = Inlined.FUN_00fafb4c(TStack_58);
                pUVar9 = this_02.DFFBJPFIEDJ;
                if ((iVar1) < (1))
                {
                    IPJKHGDPJFJ = Inlined.FUN_00fafb78(TStack_58);
                    IBCMBJBAJOD = Inlined.FUN_00fafbc0(TStack_58);
                    FJIFEIABLFE = Inlined.FUN_00fafc08(TStack_58);
                    pSVar4 = pSVar7;
                    pSVar7 = pSVar8;
                }
                else
                {
                    IPJKHGDPJFJ = Inlined.FUN_00fafb4c(TStack_58);
                    IBCMBJBAJOD = Inlined.FUN_00fafb78(TStack_58);
                    FJIFEIABLFE = Inlined.FUN_00fafbc0(TStack_58);
                    BCAGOMIEDPN = pSVar8;
                }
            }
            pSVar4 = UtilityClass.StrFormat_5("{0}{3} {1}{4} {2}{5}", IPJKHGDPJFJ, IBCMBJBAJOD, FJIFEIABLFE, pSVar4, pSVar7, BCAGOMIEDPN);
            pUVar9.text = pSVar4;
            this_01 = new(1.0f);
            HNDLHAEMIJF = this_01;
            DKPPOLODFOJ = 1;
            yield return HNDLHAEMIJF; continue;
        }
    }

    public void ClickBack()
    {
        eMAIN_UI UVar2;
        ChatManager this_00;
        UIManager pUVar3;
        UI_Lobby this_01;

        this_00 = ChatManager.Instance;
        this_00.UnSubscribeWhisper(this.NELPNOHAGDB);
        pUVar3 = UIManager.Instance;
        pUVar3.GoPrevMainUI();
        pUVar3 = UIManager.Instance;
        UVar2 = pUVar3.GetCurrentMainUiType();
        if ((UVar2) != (UIManager.eMAIN_UI.UI_Lobby))
        {
            return;
        }
        pUVar3 = UIManager.Instance;
        this_01 = pUVar3.GetCurrentMainUI() as UI_Lobby;
        this_01.SetCameraStateMain();
        return;
    }

    public void ShowBoss()
    {
        int key;
        bool bVar1;
        GameObject pGVar3;
        UPResourceManager this_01;
        Transform this_04;
        Transform value;
        UI_WorldBoss_BossObject this_06;
        WorldBossAttackManager this_07;
        UI_WorldBoss_Attack.eTYPE EODEHPPLFGM = eTYPE.BOSS;
        UITable pUVar5;
        UILabel this_09;
        DamageInfo UStack_d0;

        var auStack_a8 = this.EJPEPHCPHIE.GetEnumerator();
        var pDStack_70 = auStack_a8;
        var uVar2 = pDStack_70.MoveNext();
        while (uVar2)
        {
            var auVar6 = pDStack_70.Current;
            var auStack_80 = auVar6;
            var this_00 = auStack_80.Value;
            pGVar3 = this_00.gameObject;
            pGVar3.SetActive(false);
            uVar2 = pDStack_70.MoveNext();
        }
        bVar1 = this.EJPEPHCPHIE.ContainsKey(this.DLOCLEDHCED.mID);
        if (!(bVar1))
        {
            this_01 = UPResourceManager.Instance;
            var this_02 = this_01.LoadResource<GameObject>(this.DLOCLEDHCED.mMapResourceName, null, -(1), null, UPSoundManager.Type.None);
            var this_03 = this_02.AddComponent<UI_WorldBoss_BossObject>();
            this_04 = this_03.transform;
            value = this.transform;
            this_04.parent = value;
            this.EJPEPHCPHIE.Add(this.DLOCLEDHCED.mID, this_03);
        }
        var this_05 = this.EJPEPHCPHIE[this.DLOCLEDHCED.mID];
        pGVar3 = this_05.gameObject;
        pGVar3.SetActive(true);
        key = this.DLOCLEDHCED.mID;
        this_06 = this.EJPEPHCPHIE[key];
        this_06.Show();
        this_09 = this.LJGPIBIDCMC;
        this_07 = WorldBossAttackManager.Instance;
        this_09.text = this_07.GetBossName();
        this.SetLockType();
        var this_08 = WorldBossAttackManager.Instance;
        var auStack_a8_00 = this_08.mWorldBossAttackMain;
        UStack_d0 = this.HHNFDHHAPCE;
        this.SetRank(UStack_d0, auStack_a8_00.mWorldBossAttackDamageRank.mRank, auStack_a8_00.mWorldBossAttackDamageRank.mDamage, EODEHPPLFGM);
        pUVar5 = this.EPPLFKHBPAM;
        pUVar5.Reposition();
        return;
    }
}