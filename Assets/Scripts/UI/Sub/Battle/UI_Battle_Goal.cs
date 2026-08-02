using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

public class UI_Battle_Goal : BaseSubUI
{
    private Data[] IMKDKDBJOHJ;
    private Data[] DAFFLOCJFCK;
    private Data[] BPMOOGBBDLP;
    private UISprite NJHPCANBICL;
    private UI_PortraitInfo PDGIBBMGFPM;
    private UI_PortraitInfo_Equip DGBNKFAGGGI;
    private UILabel NDBIDPJNDAK;
    private GameObject OLKEMAJCEOJ;
    private UIToggle NMOLCHEEGKK;
    private GameObject LEOLINFHPJO;
    private UIButton DAEOHPJKFDI;
    private UIPlayTween PKPFKLKGCKE;
    private UITweener[] GNDFCLCDNPB;
    private bool MFAOLJKHCMM;
    private GameObject BCBMEOHOPCK;

    public struct Data
    {
        public UILabel mLbIng;
        public UILabel mLbClear;
        public UILabel mLbFail;
        public GameObject mGo;
        public UISprite mSpRange;
    }

    public void OnDisable()
    {
        bool bVar1;
        TweenAlpha this_00;
        UIPlayTween x;

        bVar1 = this.NMOLCHEEGKK.value;
        if (!(bVar1))
        {
            x = this.PKPFKLKGCKE;
            bVar1 = x != null;
            if (bVar1)
            {
                this_00 = this.PKPFKLKGCKE.GetComponent<TweenAlpha>();
                this_00.value = 0.0f;
                return;
            }
        }
        return;
    }

    public void Init()
    {
        Transform pTVar1;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Button_Mission/Background");
        UIUtilityClass.SetTextImageSprite(pTVar1);
        this.InitPopup();
        this.InitButton();
        return;
    }

    public void ShowGoalButtonEffect()
    {
        bool bVar1;
        UIPlayTween x;

        x = this.PKPFKLKGCKE;
        bVar1 = x != null;
        if ((bVar1) && ((this.MFAOLJKHCMM) == (false)))
        {
            this.PKPFKLKGCKE.Play(true);
            EventDelegate.Set(this.PKPFKLKGCKE.onFinished, _ShowGoalButtonEffect_b__19_0);
            this.MFAOLJKHCMM = true;
        }
        return;
    }

    public void _ShowGoalButtonEffect_b__19_0()
    {
        IEnumerator routine;
        routine = this.ReverseEffect();
        this.StartCoroutine(routine);
        return;
    }

    public void InitButton()
    {
        int iVar1;
        Transform pTVar2;
        UIButton pUVar3;
        GameInfo pGVar4;
        GameInfo this_01;
        GameObject pGVar5;
        UIPlayTween this_02;
        UITweener[] pUVar6;
        UILabel pUVar7;
        TableManager this_03;
        string pSVar8;
        Data[] pUVar9;
        UISprite pUVar11;
        DungeonRankMissionManager pDVar12;
        List<InnerDungeonRankMissionTableStr> this_04;
        UIWidget this_05;
        UITweener[] pSVar13;
        int uVar15;
        float fVar16;
        float fVar17;
        InnerDungeonRankMissionTableStr auStack_1f0;
        DungeonStageObj GStack_1a0;
        InnerDungeonRankMissionTableStr auStack_168;

        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Button_Mission");
        pUVar3 = pTVar2.GetComponent<UIButton>();
        this.DAEOHPJKFDI = pUVar3;
        EventDelegate.Set(pUVar3.onClick, ClickGoalButton);
        pGVar4 = GameInfo.Instance;
        var auStack_168_stg = pGVar4.CurrentStage;
        if ((0) < (auStack_168_stg.mStage_s_rank_reward))
        {
            pGVar4 = GameInfo.Instance;
            this_01 = GameInfo.Instance;
            auStack_168_stg = this_01.CurrentStage;
            GStack_1a0 = pGVar4.GetStageInProgress(auStack_168_stg.mID);
            if ((GStack_1a0.mRank) != BattleRank.S)
            {
                goto LAB_01ac048c;
            }
        }
        pGVar4 = GameInfo.Instance;
        var auStack_168_chp = pGVar4.CurrentChapter;
        if ((auStack_168_chp.mType) != ChapterType.Week)
        {
            pGVar4 = GameInfo.Instance;
            auStack_168_chp = pGVar4.CurrentChapter;
            if ((auStack_168_chp.mType) != ChapterType.GuildWarStone)
            {
                if ((this.DAEOHPJKFDI) != (null))
                {
                    pGVar5 = this.DAEOHPJKFDI.gameObject;
                    UtilityClass.SetActiveSafe(pGVar5, false);
                    return;
                }
            }
        }
    LAB_01ac048c:
        pGVar5 = this.DAEOHPJKFDI.gameObject;
        UtilityClass.SetActiveSafe(pGVar5, true);
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Button_Mission/Base");
        this_02 = pTVar2.GetComponent<UIPlayTween>();
        this.PKPFKLKGCKE = this_02;
        this_02.enabled = false;
        pUVar6 = this.DAEOHPJKFDI.GetComponentsInChildren<UITweener>(true);
        uVar15 = 0;
        this.GNDFCLCDNPB = pUVar6;
        while (true)
        {
            if ((pUVar6.Length) <= (uVar15))
            {
                break;
            }
            pUVar6 = this.GNDFCLCDNPB;
            pUVar6[uVar15].enabled = false;
            pUVar6 = this.GNDFCLCDNPB;
            uVar15 = (uVar15) + (1);
        }
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Button_Mission/Base/Group_Goal/Label_Rank (1)");
        pUVar7 = pTVar2.GetComponent<UILabel>();
        this_03 = TableManager.Instance;
        pSVar8 = this_03.GetDescription("battle0058");
        pUVar7.text = pSVar8;
        pUVar9 = new Data[2];
        this.BPMOOGBBDLP = pUVar9;
        uVar15 = 0;
        while (true)
        {
            if ((pUVar9.Length) <= (uVar15))
            {
                pDVar12 = DungeonRankMissionManager.Instance;
                this_04 = pDVar12.GetDungeonRankMissions();
                uVar15 = 0;
                while (true)
                {
                    iVar1 = this_04.Count;
                    if ((iVar1) <= (uVar15))
                    {
                        break;
                    }
                    pUVar9 = this.BPMOOGBBDLP;
                    pGVar5 = pUVar9[uVar15].mGo;
                    UtilityClass.SetActiveSafe(pGVar5, true);
                    pDVar12 = DungeonRankMissionManager.Instance;
                    auStack_168 = this_04[uVar15];
                    auStack_1f0 = auStack_168;
                    pSVar8 = pDVar12.GetDescription(auStack_1f0);
                    pUVar9 = this.BPMOOGBBDLP;
                    pUVar7 = pUVar9[uVar15].mLbIng;
                    pUVar7.text = pSVar8;
                    pUVar9 = this.BPMOOGBBDLP;
                    pUVar7 = pUVar9[uVar15].mLbClear;
                    pUVar7.text = pSVar8;
                    pUVar9 = this.BPMOOGBBDLP;
                    pUVar7 = pUVar9[uVar15].mLbFail;
                    pUVar7.text = pSVar8;
                    uVar15 = (uVar15) + (1);
                }
                uVar15 = 0;
                fVar17 = 0.0f;
                while (true)
                {
                    if ((this.BPMOOGBBDLP.Length) <= (uVar15))
                    {
                        break;
                    }
                    pUVar9 = this.BPMOOGBBDLP;
                    pUVar7 = pUVar9[uVar15].mLbIng;
                    fVar16 = pUVar7.localSize.x;
                    if ((fVar17) < (fVar16))
                    {
                        pUVar9 = this.BPMOOGBBDLP;
                        pUVar7 = pUVar9[uVar15].mLbIng;
                        fVar17 = pUVar7.localSize.x;
                    }
                    uVar15 = (uVar15) + (1);
                }
                if ((530.0) < (fVar17))
                {
                    uVar15 = 0;
                    while (true)
                    {
                        fVar17 = 530.0f;
                        if ((this.BPMOOGBBDLP.Length) <= (uVar15))
                        {
                            break;
                        }
                        pUVar9 = this.BPMOOGBBDLP;
                        pUVar7 = pUVar9[uVar15].mLbIng;
                        pUVar7.overflowMethod = UILabel.Overflow.ShrinkContent;
                        pUVar9 = this.BPMOOGBBDLP;
                        pUVar7 = pUVar9[uVar15].mLbIng;
                        pUVar7.width = 0x212;
                        pUVar9 = this.BPMOOGBBDLP;
                        pUVar7 = pUVar9[uVar15].mLbClear;
                        pUVar7.overflowMethod = UILabel.Overflow.ShrinkContent;
                        pUVar9 = this.BPMOOGBBDLP;
                        pUVar7 = pUVar9[uVar15].mLbClear;
                        pUVar7.width = 0x212;
                        pUVar9 = this.BPMOOGBBDLP;
                        pUVar7 = pUVar9[uVar15].mLbFail;
                        pUVar7.overflowMethod = UILabel.Overflow.ShrinkContent;
                        pUVar9 = this.BPMOOGBBDLP;
                        pUVar7 = pUVar9[uVar15].mLbFail;
                        pUVar7.width = 0x212;
                        uVar15 = (uVar15) + (1);
                    }
                }
                pTVar2 = this.transform;
                pTVar2 = pTVar2.Find("Button_Mission/Base");
                this_05 = pTVar2.GetComponent<UISprite>();
                this_05.width = (int)((fVar17) + 80);
                if ((this.DAEOHPJKFDI) != (null))
                {
                    pSVar13 = this.DAEOHPJKFDI.GetComponentsInChildren<UITweener>(true);
                    uVar15 = 0;
                    while (true)
                    {
                        if ((pSVar13.Length) <= (uVar15))
                        {
                            pTVar2 = this.transform;
                            pTVar2 = pTVar2.Find("Button_Mission/NO clear");
                            if ((pTVar2) != (null))
                            {
                                pGVar5 = pTVar2.gameObject;
                                this.BCBMEOHOPCK = pGVar5;
                                return;
                            }
                        }
                        if ((pSVar13[uVar15]) == (null))
                        {
                            break;
                        }
                        pSVar13[uVar15].enabled = false;
                        uVar15 = (uVar15) + (1);
                    }
                }
            }
            pUVar9 = this.BPMOOGBBDLP;
            pTVar2 = this.transform;
            pSVar8 = UtilityClass.StrFormat("Button_Mission/Base/Group_Goal/Goal{0}", uVar15.ToString());
            pTVar2 = pTVar2.Find(pSVar8);
            pGVar5 = pTVar2.gameObject;
            pUVar9[uVar15].mGo = pGVar5;
            pUVar9 = this.BPMOOGBBDLP;
            pTVar2 = this.transform;
            pTVar2 = pTVar2.transform;
            pSVar8 = UtilityClass.StrFormat("Button_Mission/Base/Group_Goal/Goal{0}/Ing/Label", uVar15.ToString());
            pTVar2 = pTVar2.Find(pSVar8);
            pUVar7 = pTVar2.GetComponent<UILabel>();
            pUVar9[uVar15].mLbIng = pUVar7;
            pUVar9 = this.BPMOOGBBDLP;
            pTVar2 = this.transform;
            pTVar2 = pTVar2.transform;
            pSVar8 = UtilityClass.StrFormat("Button_Mission/Base/Group_Goal/Goal{0}/Clear/Label", uVar15.ToString());
            pTVar2 = pTVar2.Find(pSVar8);
            pUVar7 = pTVar2.GetComponent<UILabel>();
            pUVar9[uVar15].mLbClear = pUVar7;
            pUVar9 = this.BPMOOGBBDLP;
            pTVar2 = this.transform;
            if ((pTVar2) == (null))
            {
                break;
            }
            pTVar2 = pTVar2.transform;
            pSVar8 = UtilityClass.StrFormat("Button_Mission/Base/Group_Goal/Goal{0}/Fail/Label", uVar15.ToString());
            pTVar2 = pTVar2.Find(pSVar8);
            pUVar7 = pTVar2.GetComponent<UILabel>();
            pUVar9[uVar15].mLbFail = pUVar7;
            pUVar9 = this.BPMOOGBBDLP;
            pTVar2 = this.transform;
            pTVar2 = pTVar2.transform;
            pSVar8 = UtilityClass.StrFormat("Button_Mission/Base/Group_Goal/Goal{0}/Range", uVar15.ToString());
            pTVar2 = pTVar2.Find(pSVar8);
            pUVar11 = pTVar2.GetComponent<UISprite>();
            pUVar9[uVar15].mSpRange = pUVar11;
            pUVar9 = this.BPMOOGBBDLP;
            UtilityClass.SetActiveSafe(pUVar9[uVar15].mGo, false);
            pUVar9 = this.BPMOOGBBDLP;
            uVar15 = (uVar15) + (1);
        }
    }

    public void InitPopup()
    {
        bool bVar1;
        Transform pTVar2;
        UILabel pUVar3;
        TableManager pTVar4;
        string pSVar5;
        UIButton pUVar6;
        Data[] pUVar8;
        UISprite pUVar11;
        GameObject pGVar12;
        UI_PortraitInfo this_00;
        UI_PortraitInfo_Equip pUVar13;
        GameInfo pGVar14;
        UIToggle pUVar15;
        int uVar17;
        StageStr GStack_168;

        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Popup/Base/Label -Title");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("battleready0038");
        pUVar3.text = pSVar5;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Popup/Base/Button_Resume");
        pUVar6 = pTVar2.GetComponent<UIButton>();
        pTVar2 = pUVar6.transform;
        pTVar2 = pTVar2.Find("Label");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("common0001");
        pUVar3.text = pSVar5;
        EventDelegate.Set(pUVar6.onClick, ClickResume);
        pUVar8 = new Data[2];
        this.IMKDKDBJOHJ = pUVar8;
        uVar17 = 0;
        while (true)
        {
            if ((pUVar8.Length) <= (uVar17))
            {
                break;
            }
            pUVar8 = this.IMKDKDBJOHJ;
            pTVar2 = this.transform;
            pSVar5 = UtilityClass.StrFormat("Popup/Base/Label_Goal/Goal{0}", uVar17.ToString());
            pTVar2 = pTVar2.Find(pSVar5);
            pGVar12 = pTVar2.gameObject;
            pUVar8[uVar17].mGo = pGVar12;
            pUVar8 = this.IMKDKDBJOHJ;
            pGVar12 = pUVar8[uVar17].mGo;
            pTVar2 = pGVar12.transform;
            pTVar2 = pTVar2.transform;
            pTVar2 = pTVar2.Find("Ing/Label");
            pUVar3 = pTVar2.GetComponent<UILabel>();
            pUVar8[uVar17].mLbIng = pUVar3;
            pUVar8 = this.IMKDKDBJOHJ;
            pGVar12 = pUVar8[uVar17].mGo;
            pTVar2 = pGVar12.transform;
            pTVar2 = pTVar2.transform;
            pTVar2 = pTVar2.Find("Clear/Label");
            pUVar3 = pTVar2.GetComponent<UILabel>();
            pUVar8[uVar17].mLbClear = pUVar3;
            pUVar8 = this.IMKDKDBJOHJ;
            pGVar12 = pUVar8[uVar17].mGo;
            pTVar2 = pGVar12.transform;
            pTVar2 = pTVar2.transform;
            pTVar2 = pTVar2.Find("Fail/Label");
            pUVar3 = pTVar2.GetComponent<UILabel>();
            pUVar8[uVar17].mLbFail = pUVar3;
            pUVar8 = this.IMKDKDBJOHJ;
            uVar17 = (uVar17) + (1);
        }
        pUVar8 = new Data[2];
        this.DAFFLOCJFCK = pUVar8;
        uVar17 = 0;
        while (true)
        {
            if ((pUVar8.Length) <= (uVar17))
            {
                break;
            }
            pUVar8 = this.DAFFLOCJFCK;
            pTVar2 = this.transform;
            pSVar5 = UtilityClass.StrFormat("Popup/Base/Label_Rank/Rank{0}", uVar17.ToString());
            pTVar2 = pTVar2.Find(pSVar5);
            pGVar12 = pTVar2.gameObject;
            pUVar8[uVar17].mGo = pGVar12;
            pUVar8 = this.DAFFLOCJFCK;
            pTVar2 = this.transform;
            pTVar2 = pTVar2.transform;
            pSVar5 = UtilityClass.StrFormat("Popup/Base/Label_Rank/Rank{0}/Ing/Label", uVar17.ToString());
            pTVar2 = pTVar2.Find(pSVar5);
            pUVar3 = pTVar2.GetComponent<UILabel>();
            pUVar8[uVar17].mLbIng = pUVar3;
            pUVar8 = this.DAFFLOCJFCK;
            pTVar2 = this.transform;
            pTVar2 = pTVar2.transform;
            pSVar5 = UtilityClass.StrFormat("Popup/Base/Label_Rank/Rank{0}/Clear/Label", uVar17.ToString());
            pTVar2 = pTVar2.Find(pSVar5);
            pUVar3 = pTVar2.GetComponent<UILabel>();
            pUVar8[uVar17].mLbClear = pUVar3;
            pUVar8 = this.DAFFLOCJFCK;
            pTVar2 = this.transform;
            pTVar2 = pTVar2.transform;
            pSVar5 = UtilityClass.StrFormat("Popup/Base/Label_Rank/Rank{0}/Fail/Label", uVar17.ToString());
            pTVar2 = pTVar2.Find(pSVar5);
            pUVar3 = pTVar2.GetComponent<UILabel>();
            pUVar8[uVar17].mLbFail = pUVar3;
            pUVar8 = this.DAFFLOCJFCK;
            pTVar2 = this.transform;
            pTVar2 = pTVar2.transform;
            pSVar5 = UtilityClass.StrFormat("Popup/Base/Label_Rank/Rank{0}/Range", uVar17.ToString());
            pTVar2 = pTVar2.Find(pSVar5);
            pUVar11 = pTVar2.GetComponent<UISprite>();
            pUVar8[uVar17].mSpRange = pUVar11;
            pUVar8 = this.DAFFLOCJFCK;
            uVar17 = (uVar17) + (1);
        }
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Popup/Base/Label_Goal");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("battleresult_0025");
        pUVar3.text = pSVar5;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Popup/Base/Label_Rank");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("battleresult_0026");
        pUVar3.text = pSVar5;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Popup/Base/Label_Srank");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("battleresult_0027");
        pUVar3.text = pSVar5;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Popup/Base/Label_Srank/Reward/Label");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("battleresult_0028");
        pUVar3.text = pSVar5;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Popup/Base/Label_Srank/Reward/Item/Item");
        pUVar11 = pTVar2.GetComponent<UISprite>();
        this.NJHPCANBICL = pUVar11;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Popup/Base/Label_Srank/Reward/Char");
        pGVar12 = pTVar2.gameObject;
        this_00 = pGVar12.AddComponent<UI_PortraitInfo>();
        this.PDGIBBMGFPM = this_00;
        this_00.Init();
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Popup/Base/Label_Srank/Reward/Equip");
        pGVar12 = pTVar2.gameObject;
        pUVar13 = pGVar12.AddComponent<UI_PortraitInfo_Equip>();
        this.DGBNKFAGGGI = pUVar13;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Popup/Base/Label_Srank/Reward/Item/Label_Info");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        this.NDBIDPJNDAK = pUVar3;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Popup/Base/Label_Srank/Reward/Label_Complete");
        bVar1 = pTVar2 != null;
        if (bVar1)
        {
            pGVar12 = pTVar2.gameObject;
            this.OLKEMAJCEOJ = pGVar12;
            UtilityClass.SetActiveSafe(pGVar12, false);
        }
        pGVar14 = GameInfo.Instance;
        GStack_168 = pGVar14.CurrentStage;
        if ((GStack_168.mStage_s_rank_reward) < (1))
        {
            pGVar14 = GameInfo.Instance;
            var GStack_168_ch = pGVar14.CurrentChapter;
            if ((GStack_168_ch.mType) != ChapterType.Week)
            {
                pGVar14 = GameInfo.Instance;
                GStack_168_ch = pGVar14.CurrentChapter;
                if ((GStack_168_ch.mType) != ChapterType.GuildWarStone)
                {
                    pTVar2 = this.transform;
                    pTVar2 = pTVar2.Find("Popup/Base/Hide/Background");
                    pUVar15 = pTVar2.GetComponent<UIToggle>();
                    this.NMOLCHEEGKK = pUVar15;
                    pTVar2 = this.transform;
                    pTVar2 = pTVar2.Find("Popup/Base/Hide/Background");
                    pUVar6 = pTVar2.GetComponent<UIButton>();
                    EventDelegate.Set(pUVar6.onClick, ShowForcedGoal);
                    pTVar2 = this.transform;
                    pTVar2 = pTVar2.Find("Popup/Base/Hide/Label");
                    pUVar3 = pTVar2.GetComponent<UILabel>();
                    pTVar4 = TableManager.Instance;
                    pSVar5 = pTVar4.GetDescription("battleresult_0104");
                    pUVar3.text = pSVar5;
                    pTVar2 = this.transform;
                    pTVar2 = pTVar2.Find("Popup");
                    pGVar12 = pTVar2.gameObject;
                    this.LEOLINFHPJO = pGVar12;
                    UtilityClass.SetActiveSafe(pGVar12, false);
                    return;
                }
            }
            pGVar12 = this.PDGIBBMGFPM.gameObject;
            UtilityClass.SetActiveSafe(pGVar12, false);
            pGVar12 = this.DGBNKFAGGGI.gameObject;
            UtilityClass.SetActiveSafe(pGVar12, false);
            pGVar12 = this.NJHPCANBICL.gameObject;
            UtilityClass.SetActiveSafe(pGVar12, false);
            UtilityClass.SetActiveSafe(this.OLKEMAJCEOJ, false);
            pGVar12 = this.NDBIDPJNDAK.gameObject;
            UtilityClass.SetActiveSafe(pGVar12, false);
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Popup/Base/Label_Srank");
            pGVar12 = pTVar2.gameObject;
            UtilityClass.SetActiveSafe(pGVar12, false);
        }
        else
        {
            this.SetReward();
        }
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Popup/Base/Hide/Background");
        pUVar15 = pTVar2.GetComponent<UIToggle>();
        this.NMOLCHEEGKK = pUVar15;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Popup/Base/Hide/Background");
        pUVar6 = pTVar2.GetComponent<UIButton>();
        EventDelegate.Set(pUVar6.onClick, ShowForcedGoal);
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Popup/Base/Hide/Label");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("battleresult_0104");
        pUVar3.text = pSVar5;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Popup");
        pGVar12 = pTVar2.gameObject;
        this.LEOLINFHPJO = pGVar12;
        UtilityClass.SetActiveSafe(pGVar12, false);
        return;
    }

    public IEnumerator ReverseEffect()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        WaitForSeconds this_00;
        List<EventDelegate> this_01;
        UI_Battle_Goal pUVar1;
        
        while (true)
        {
            if ((DKPPOLODFOJ) == (1))
            {
                pUVar1 = this;
                DKPPOLODFOJ = -(1);
                pUVar1.PKPFKLKGCKE.Play(false);
                this_01 = pUVar1.PKPFKLKGCKE.onFinished;
                this_01.Clear();
            }
            else if (DKPPOLODFOJ == 0)
            {
                DKPPOLODFOJ = -(1);
                this_00 = new(1.6f);
                HNDLHAEMIJF = this_00;
                DKPPOLODFOJ = 1;
                yield return HNDLHAEMIJF; continue;
            }
            yield break;
        }
    }

    public void ClickGoalButton()
    {
        bool bVar2;
        GameObject BGPFPBHEKJL;

        bVar2 = this.LEOLINFHPJO.activeSelf;
        BGPFPBHEKJL = this.LEOLINFHPJO;
        if (bVar2)
        {
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
            return;
        }
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
        this.Refresh();
        return;
    }

    public void ClickResume()
    {
        GameObject BGPFPBHEKJL;

        BGPFPBHEKJL = this.LEOLINFHPJO;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
        return;
    }

    public void SetReward()
    {
        EGAME_GOODS_TYPE uVar1;
        int JCCKOJJLIHL;
        string IKJABLBJKOG;
        int iVar2;
        string LNENGBAHBKI;
        BattleRank iVar3;
        bool bVar4;
        TableManager pTVar5;
        GameInfo pGVar6;
        List<RewardTableStr> this_00;
        GameObject pGVar7;
        TableManager this_01;
        UIAtlas LNENGBAHBKI_00;
        string LNENGBAHBKI_01;
        GameInfo this_02;
        UILabel this_03;
        GameObject x;
        UISprite this_04;
        UI_PortraitInfo this_05;
        UI_PortraitInfo_Equip this_06;
        RewardTableStr local_2e8;
        EquipmentMainStr GStack_2b0;
        CharacterTableStr GStack_210;
        StageStr local_158;
        int resourceID;

        pTVar5 = TableManager.Instance;
        pGVar6 = GameInfo.Instance;
        local_158 = pGVar6.CurrentStage;
        this_00 = pTVar5.GetRewardTable(local_158.mStage_s_rank_reward);
        local_2e8 = this_00[0];
        uVar1 = local_2e8.mType;
        JCCKOJJLIHL = local_2e8.mRewardID;
        iVar2 = local_2e8.mReward_value;
        pGVar7 = this.PDGIBBMGFPM.gameObject;
        UtilityClass.SetActiveSafe(pGVar7, false);
        pGVar7 = this.DGBNKFAGGGI.gameObject;
        UtilityClass.SetActiveSafe(pGVar7, false);
        pGVar7 = this.NJHPCANBICL.gameObject;
        UtilityClass.SetActiveSafe(pGVar7, false);
        switch (uVar1)
        {
            case EGAME_GOODS_TYPE.CHAR:
                pGVar7 = this.PDGIBBMGFPM.gameObject;
                UtilityClass.SetActiveSafe(pGVar7, true);
                this_05 = this.PDGIBBMGFPM;
                pTVar5 = TableManager.Instance;
                var local_158_ch = pTVar5.GetCharacterTable(JCCKOJJLIHL);
                GStack_210 = local_158_ch;
                this_05.SetData_1(GStack_210, GameDefine.EPARTY_TYPE.USER, 1, new());
                this_03 = this.NDBIDPJNDAK;
                LNENGBAHBKI_01 = UtilityClass.StrFormat("x{0}", iVar2.ToString());
                this_03.text = LNENGBAHBKI_01;
                x = this.OLKEMAJCEOJ;
                bVar4 = x != null;
                if (bVar4)
                {
                    pGVar6 = GameInfo.Instance;
                    this_02 = GameInfo.Instance;
                    local_158 = this_02.CurrentStage;
                    var local_2e8_d = pGVar6.GetStageInProgress(local_158.mID);
                    iVar3 = local_2e8_d.mRank;
                    pGVar7 = this.OLKEMAJCEOJ;
                    UtilityClass.SetActiveSafe(pGVar7, (iVar3) == BattleRank.S);
                    pGVar7 = this.NDBIDPJNDAK.gameObject;
                    UtilityClass.SetActiveSafe(pGVar7, (iVar3) != BattleRank.S);
                }
                return;
            case EGAME_GOODS_TYPE.ITEM:
                pGVar7 = this.NJHPCANBICL.gameObject;
                UtilityClass.SetActiveSafe(pGVar7, true);
                pTVar5 = TableManager.Instance;
                var local_158_it = pTVar5.GetItemInfo(JCCKOJJLIHL);
                this_01 = TableManager.Instance;
                resourceID = local_158_it.mCommonRscTableId;
                break;
            case EGAME_GOODS_TYPE.EQUIPMENT:
                pGVar7 = this.DGBNKFAGGGI.gameObject;
                UtilityClass.SetActiveSafe(pGVar7, true);
                this_06 = this.DGBNKFAGGGI;
                pTVar5 = TableManager.Instance;
                var local_158_eq = pTVar5.GetEquipmentMainTable(JCCKOJJLIHL);
                GStack_2b0 = local_158_eq;
                this_06.SetData_1(GStack_2b0, false);
                this_03 = this.NDBIDPJNDAK;
                LNENGBAHBKI_01 = UtilityClass.StrFormat("x{0}", iVar2.ToString());
                this_03.text = LNENGBAHBKI_01;
                x = this.OLKEMAJCEOJ;
                bVar4 = x != null;
                if (bVar4)
                {
                    pGVar6 = GameInfo.Instance;
                    this_02 = GameInfo.Instance;
                    local_158 = this_02.CurrentStage;
                    var local_2e8_d = pGVar6.GetStageInProgress(local_158.mID);
                    iVar3 = local_2e8_d.mRank;
                    pGVar7 = this.OLKEMAJCEOJ;
                    UtilityClass.SetActiveSafe(pGVar7, (iVar3) == BattleRank.S);
                    pGVar7 = this.NDBIDPJNDAK.gameObject;
                    UtilityClass.SetActiveSafe(pGVar7, (iVar3) != BattleRank.S);
                }
                return;
            case EGAME_GOODS_TYPE.COSTUME:
            case EGAME_GOODS_TYPE.GOLD:
            case EGAME_GOODS_TYPE.ELYON:
            case EGAME_GOODS_TYPE.PVE_TICKET:
            case EGAME_GOODS_TYPE.PVP_TICKET:
            case EGAME_GOODS_TYPE.NORMAL_SUMMON_TICKET:
            case EGAME_GOODS_TYPE.HIGH_SUMMON_TICKET:
            case EGAME_GOODS_TYPE.FRIENDSHIP_POINT:
            case EGAME_GOODS_TYPE.LEGEND_SUMMON_TICKET:
                pGVar7 = this.NJHPCANBICL.gameObject;
                UtilityClass.SetActiveSafe(pGVar7, true);
                this_01 = TableManager.Instance;
                pTVar5 = TableManager.Instance;
                var local_158_goods = pTVar5.GetGoodsTable(uVar1);
                resourceID = local_158_goods.mResourceID;
                break;
            default:
                x = this.OLKEMAJCEOJ;
                bVar4 = x != null;
                if (bVar4)
                {
                    pGVar6 = GameInfo.Instance;
                    this_02 = GameInfo.Instance;
                    local_158 = this_02.CurrentStage;
                    var local_2e8_d = pGVar6.GetStageInProgress(local_158.mID);
                    iVar3 = local_2e8_d.mRank;
                    pGVar7 = this.OLKEMAJCEOJ;
                    UtilityClass.SetActiveSafe(pGVar7, (iVar3) == BattleRank.S);
                    pGVar7 = this.NDBIDPJNDAK.gameObject;
                    UtilityClass.SetActiveSafe(pGVar7, (iVar3) != BattleRank.S);
                }
                return;
        }
        var local_2e8_rsc = this_01.GetCommonRscInfo(resourceID);
        LNENGBAHBKI = local_2e8_rsc.mRsc1_Sprite;
        IKJABLBJKOG = local_2e8_rsc.mRsc1;
        this_04 = this.NJHPCANBICL;
        LNENGBAHBKI_00 = UIUtilityClass.LoadAtlas(IKJABLBJKOG);
        this_04.atlas = LNENGBAHBKI_00;
        this.NJHPCANBICL.spriteName = LNENGBAHBKI;
        this_03 = this.NDBIDPJNDAK;
        LNENGBAHBKI_01 = UtilityClass.StrFormat("x{0}", iVar2.ToString());
        this_03.text = LNENGBAHBKI_01;
        x = this.OLKEMAJCEOJ;
        bVar4 = x != null;
        if (bVar4)
        {
            pGVar6 = GameInfo.Instance;
            this_02 = GameInfo.Instance;
            local_158 = this_02.CurrentStage;
            var local_2e8_d = pGVar6.GetStageInProgress(local_158.mID);
            iVar3 = local_2e8_d.mRank;
            pGVar7 = this.OLKEMAJCEOJ;
            UtilityClass.SetActiveSafe(pGVar7, (iVar3) == BattleRank.S);
            pGVar7 = this.NDBIDPJNDAK.gameObject;
            UtilityClass.SetActiveSafe(pGVar7, (iVar3) != BattleRank.S);
        }
        return;
    }

    public void ShowForcedGoal()
    {
        bool ELPCBILDDOO;
        UITweener[] pUVar2;
        uint uVar3;

        uVar3 = 0;
        while (true)
        {
            if ((this.GNDFCLCDNPB.Length) <= (uVar3))
            {
                ELPCBILDDOO = this.NMOLCHEEGKK.value;
                if ((this.PKPFKLKGCKE) != (null))
                {
                    this.PKPFKLKGCKE.Play(ELPCBILDDOO);
                    return;
                }
            }
            pUVar2 = this.GNDFCLCDNPB;
            if ((pUVar2.Length) <= (uVar3))
            {
                break;
            }
            pUVar2[uVar3].enabled = false;
            uVar3 = (uVar3) + (1);
        }
    }

    public void Refresh()
    {
        GameInfo pGVar1;
        StageStr GStack_138;

        pGVar1 = GameInfo.Instance;
        GStack_138 = pGVar1.CurrentStage;
        if ((GStack_138.mStage_s_rank_reward) < (1))
        {
            pGVar1 = GameInfo.Instance;
            var GStack_138_ch = pGVar1.CurrentChapter;
            if ((GStack_138_ch.mType) != ChapterType.Week)
            {
                pGVar1 = GameInfo.Instance;
                GStack_138_ch = pGVar1.CurrentChapter;
                if ((GStack_138_ch.mType) != ChapterType.GuildWarStone)
                {
                    return;
                }
            }
        }
        this.SetGoal();
        this.SetRanks();
        return;
    }

    private void SetRanks()
    {
        throw new NotImplementedException();
    }

    private void SetGoal()
    {
        throw new NotImplementedException();
    }

    public void SetVisible_UI_ForTutorial(bool EHBAEIFKANF)
    {
        GameObject BGPFPBHEKJL;
        BGPFPBHEKJL = this.DAEOHPJKFDI.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, EHBAEIFKANF);
        return;
    }
}