using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;
using static UI_TopInfo;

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

}