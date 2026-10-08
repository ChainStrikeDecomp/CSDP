using System;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

public class UI_CronousHiddenSlot : MonoBehaviour
{
    private Transform JJMOAMBLDHO;
    private UISprite KBPPGBIHCAJ;
    private UISprite JHPIJHKNGJM;
    private UISprite DIDOKPLOGAH;
    private GameObject[] AGJAMCJIPHL;
    private UILabel[] HMGMLAPEKHK;
    private UILabel[] GHHJPMPJMOD;
    private GameObject INCGCOFHDMM;
    private UIEventTrigger FNMCEJAGEGL;
    private GameDefine.StageStr IDOCHKLCDJG;
    private GameDefine.CronusHiddenStageObj PKFBGNNFAGE;

    public void Awake()
    {
        Transform pTVar1;
        UIEventTrigger pUVar2;
        GameObject[] pGVar3;
        GameObject pGVar4;
        UILabel[] pUVar7;
        UILabel pUVar8;
        UISprite pUVar9;

        pTVar1 = this.transform;
        this.JJMOAMBLDHO = pTVar1;
        pUVar2 = pTVar1.GetComponent<UIEventTrigger>();
        this.FNMCEJAGEGL = pUVar2;
        pGVar3 = new GameObject[3];
        pTVar1 = this.JJMOAMBLDHO.Find("Secret_Floor_Closed");
        pGVar4 = pTVar1.gameObject;
        pGVar3[0] = pGVar4;
        pTVar1 = this.JJMOAMBLDHO.Find("Secret_Floor_Open");
        pGVar4 = pTVar1.gameObject;
        pGVar3[1] = pGVar4;
        pTVar1 = this.JJMOAMBLDHO.Find("Secret_Floor_Clear");
        pGVar4 = pTVar1.gameObject;
        pGVar3[2] = pGVar4;
        this.AGJAMCJIPHL = pGVar3;
        pUVar7 = new UILabel[3];
        pTVar1 = this.JJMOAMBLDHO.Find("Secret_Floor_Closed/Label_Secret");
        pUVar8 = pTVar1.GetComponent<UILabel>();
        pUVar7[0] = pUVar8;
        pTVar1 = this.JJMOAMBLDHO.Find("Secret_Floor_Open/Label_Secret");
        pUVar8 = pTVar1.GetComponent<UILabel>();
        pUVar7[1] = pUVar8;
        pTVar1 = this.JJMOAMBLDHO.Find("Secret_Floor_Clear/Label_Secret");
        pUVar8 = pTVar1.GetComponent<UILabel>();
        pUVar7[2] = pUVar8;
        this.HMGMLAPEKHK = pUVar7;
        pUVar7 = new UILabel[3];
        pTVar1 = this.JJMOAMBLDHO.Find("Secret_Floor_Closed/Label_Num");
        pUVar8 = pTVar1.GetComponent<UILabel>();
        pUVar7[0] = pUVar8;
        if ((this.JJMOAMBLDHO) != (null))
        {
            pTVar1 = this.JJMOAMBLDHO.Find("Secret_Floor_Open/Label_Num");
            pUVar8 = pTVar1.GetComponent<UILabel>();
            pUVar7[1] = pUVar8;
            pTVar1 = this.JJMOAMBLDHO.Find("Secret_Floor_Clear/Label_Num");
            pUVar8 = pTVar1.GetComponent<UILabel>();
            pUVar7[2] = pUVar8;
            this.GHHJPMPJMOD = pUVar7;
            if ((this.JJMOAMBLDHO) != (null))
            {
                pTVar1 = this.JJMOAMBLDHO.Find("Secret_Floor_Open/fx");
                pGVar4 = pTVar1.gameObject;
                this.INCGCOFHDMM = pGVar4;
                pTVar1 = this.JJMOAMBLDHO.Find("Bg");
                pUVar9 = pTVar1.GetComponent<UISprite>();
                this.JHPIJHKNGJM = pUVar9;
                if ((this.JJMOAMBLDHO) != (null))
                {
                    pTVar1 = this.JJMOAMBLDHO.Find("Bg_High");
                    pUVar9 = pTVar1.GetComponent<UISprite>();
                    this.DIDOKPLOGAH = pUVar9;
                    if ((this.JJMOAMBLDHO) != (null))
                    {
                        pTVar1 = this.JJMOAMBLDHO.Find("Secret_Floor_Closed/Img_Door");
                        if ((pTVar1) != (null))
                        {
                            pUVar9 = pTVar1.GetComponent<UISprite>();
                            this.KBPPGBIHCAJ = pUVar9;
                            return;
                        }
                    }
                }
            }
        }
    }

    public void SetAniActive(bool HMJKFJGNEOP)
    {
        GameObject BGPFPBHEKJL;

        if ((this.PKFBGNNFAGE.mState) == (1))
        {
            BGPFPBHEKJL = this.INCGCOFHDMM;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, HMJKFJGNEOP);
            return;
        }
        return;
    }

    public void CloseHiddenStage()
    {
        GameObject BGPFPBHEKJL;
        BGPFPBHEKJL = this.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
        return;
    }

    public void SetHiddenStage(StageStr NHAEODCLFJH)
    {
        int iVar1;
        bool bVar2;
        GameObject pGVar3;
        GameInfo pPVar4;
        TableManager pTVar5;
        Transform this_01;
        UILabel pUVar7;
        string pSVar8;
        GameInfo this_02;
        UIAtlas LNENGBAHBKI;
        GameObject[] pGVar9;
        UILabel[] pUVar10;
        List<EventDelegate> GKMEFHBPPKM;
        List<CronusHiddenStageObj> this_04;
        int uVar11;

        pGVar3 = this.gameObject;
        UtilityClass.SetActiveSafe(pGVar3, true);
        this.IDOCHKLCDJG = NHAEODCLFJH;
        pPVar4 = GameInfo.Instance;
        this_04 = pPVar4.mCronusHiddenStageList;
        var auStack_c0 = this_04.Find((CronusHiddenStageObj LGMPNDOONNL) =>
        {
            return (LGMPNDOONNL.mId) == (this.IDOCHKLCDJG.mID);
        });
        this.PKFBGNNFAGE = auStack_c0;
        pTVar5 = TableManager.Instance;
        var auStack_f0 = pTVar5.GetCronustowerInfo(this.IDOCHKLCDJG.mID);
        iVar1 = auStack_f0.mFloor;
        var uStack_70 = auStack_f0;
        pGVar9 = this.AGJAMCJIPHL;
        UtilityClass.SetActiveSafe(pGVar9[0], (this.PKFBGNNFAGE.mState) == (0));
        pGVar9 = this.AGJAMCJIPHL;
        UtilityClass.SetActiveSafe(pGVar9[1], (this.PKFBGNNFAGE.mState) == (1));
        UtilityClass.SetActiveSafe(this.INCGCOFHDMM, (this.PKFBGNNFAGE.mState) == (1));
        pGVar9 = this.AGJAMCJIPHL;
        UtilityClass.SetActiveSafe(pGVar9[2], (this.PKFBGNNFAGE.mState) == (2));
        uVar11 = 0;
        while (true)
        {
            if ((this.HMGMLAPEKHK.Length) <= (uVar11))
            {
                break;
            }
            pUVar10 = this.HMGMLAPEKHK;
            pUVar7 = pUVar10[uVar11];
            pTVar5 = TableManager.Instance;
            pSVar8 = pTVar5.GetDescription("cronous_tower_txt_16");
            pUVar7.text = pSVar8;
            pUVar10 = this.GHHJPMPJMOD;
            pUVar7 = pUVar10[uVar11];
            pTVar5 = TableManager.Instance;
            pSVar8 = pTVar5.GetDescription("cronous_tower_txt_03");
            pSVar8 = UtilityClass.StrFormat(pSVar8, iVar1);
            pUVar7.text = pSVar8;
            uVar11 = (uVar11) + (1);
        }
        this_01 = this.JJMOAMBLDHO.Find("Secret_Floor_Clear/Img_Finish/Label_Cleared");
        pUVar7 = this_01.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar8 = pTVar5.GetDescription("cronous_tower_txt_28");
        pUVar7.text = pSVar8;
        pTVar5 = TableManager.Instance;
        bVar2 = pTVar5.IsBlockedFunctionControl("Block_Cronous_High_Stage");
        if (!(bVar2))
        {
            this_02 = GameInfo.Instance;
            var auStack_120 = uStack_70;
            LNENGBAHBKI = this_02.GetCronusAtlas(auStack_120);
            this.KBPPGBIHCAJ.atlas = LNENGBAHBKI;
            pGVar3 = this.JHPIJHKNGJM.gameObject;
            UtilityClass.SetActiveSafe(pGVar3, (auStack_f0.mUIType) == (0));
            pGVar3 = this.DIDOKPLOGAH.gameObject;
            UtilityClass.SetActiveSafe(pGVar3, (auStack_f0.mUIType) == (1));
        }
        GKMEFHBPPKM = this.FNMCEJAGEGL.onClick;
        EventDelegate.Set(GKMEFHBPPKM, this.DoClick);
        return;
    }

    public void DoClick()
    {
        bool bVar3;
        TableManager pTVar4;
        CommonMessageBox this_00;
        string pSVar5;
        UIManager pUVar6;
        UI_Cronous this_01;
        GameInfo pPVar7;
        GameInfo pGVar8;
        GameInfo pGVar9;
        UI_Ready_Cronous this_03;
        string ppSVar12;
        List<CronusHiddenStageObj> this_04;
        ChapterStr GStack_4e8;
        ChapterStr GStack_460;
        ChapterStr GStack_3d8;
        StageStr GStack_350;
        StageStr GStack_258;

        pTVar4 = TableManager.Instance;
        bVar3 = pTVar4.IsBlockedFunctionControlInt("CronousDetail", this.IDOCHKLCDJG.mID);
        if (bVar3)
        {
            this_00 = CommonMessageBox.Instance;
            pTVar4 = TableManager.Instance;
            pSVar5 = pTVar4.GetDescription("common_msg0052");
            this_00.ShowOk(pSVar5, string.Empty, string.Empty, null);
            return;
        }
        pUVar6 = UIManager.Instance;
        this_01 = pUVar6.GetCurrentMainUI() as UI_Cronous;
        pPVar7 = GameInfo.Instance;
        this_04 = pPVar7.mCronusHiddenStageList;
        var aGStack_160 = this_04.Find((CronusHiddenStageObj LGMPNDOONNL) =>
        {
            return (LGMPNDOONNL.mId) == (this.IDOCHKLCDJG.mID);
        });
        if ((aGStack_160.mState) == (0))
        {
            bVar3 = this_01 != null;
            if (!(bVar3))
            {
                return;
            }
            pTVar4 = TableManager.Instance;
            ppSVar12 = "cronous_tower_txt_23";
        }
        else
        {
            if ((0) < (aGStack_160.mRemainCount))
            {
                bVar3 = this_01 != null;
                if (bVar3)
                {
                    this_01.SetParticleObjects(false);
                }
                pGVar8 = GameInfo.Instance;
                GStack_258 = this.IDOCHKLCDJG;
                pGVar8.CurrentStage = GStack_258;
                pGVar8 = GameInfo.Instance;
                pTVar4 = TableManager.Instance;
                pGVar9 = GameInfo.Instance;
                GStack_350 = pGVar9.CurrentStage;
                GStack_3d8 = pTVar4.GetChapter_1(GStack_350.mChapter_id);
                GStack_460 = GStack_3d8;
                pGVar8.CurrentChapter = GStack_460;
                pGVar8 = GameInfo.Instance;
                pGVar9 = GameInfo.Instance;
                GStack_4e8 = pGVar9.CurrentChapter;
                pGVar8.CurrentComplex = GStack_4e8.mGrade;
                pUVar6 = UIManager.Instance;
                this_03 = pUVar6.CreateSubUI(UIManager.eSUB_UI.UI_Ready_Cronous) as UI_Ready_Cronous;
                this_03.Init();
                return;
            }
            bVar3 = this_01 != null;
            if (!(bVar3))
            {
                return;
            }
            pTVar4 = TableManager.Instance;
            ppSVar12 = "cronous_tower_txt_24";
        }
        pSVar5 = pTVar4.GetDescription(ppSVar12);
        if ((this_01) != (null))
        {
            this_01.ShowCommonMsgOk(pSVar5, null, string.Empty);
            return;
        }
    }
}