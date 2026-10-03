using Quest.Enum;
using Quest.Table;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;
using static UPSceneManager;

public class UI_QuestAchievement_Quest : MonoBehaviour
{
    private Transform LOOBBJGDEEF;
    private Transform JKNMHFFODNE;
    private GameObject CJDKLPFDFIK;
    private GameObject COFLAFJBLLA;
    private GameObject AECHDAGOGAB;
    private UIPanel DIPAEFNKOJG;
    private UITable ODAMIKCNFEE;
    private UILabel JGAGPNIODLF;
    private UILabel DBPDHAJDAOH;
    private GameObject GJHMIIAFKHB;
    private UIButton KHCNHEPDEDB;
    private UIButton ABLDHEGMIEI;
    private UISprite IGOJBHCABJM;
    private UIProgressBar JGMMEHAMCBP;
    private List<GameDefine.QuestMainStr> FLLIHNPKMPI;
    private GameDefine.QuestMainStr ODFCLDCFCHL;
    private GameDefine.ChapterIndex BCFIBHHJBOB;
    private GameDefine.ChapterIndex BMBODDFDONL;
    private DelegateEvent mEvent;

    public delegate void DelegateEvent(int LNENGBAHBKI);

    public void Awake()
    {
        Transform pTVar1;
        UIPanel pUVar2;
        UITable pTVar3;
        GameObject pGVar4;
        UIButton pUVar5;
        Callback pEVar6;
        UILabel pUVar7;
        UIButton pUVar8;
        TableManager this_00;
        string LNENGBAHBKI;
        UISprite pUVar9;
        List<EventDelegate> pLVar10;

        pTVar1 = this.transform;
        this.LOOBBJGDEEF = pTVar1;
        pUVar2 = this.GetComponentInChildren<UIPanel>();
        this.DIPAEFNKOJG = pUVar2;
        pTVar3 = this.GetComponentInChildren<UITable>();
        this.ODAMIKCNFEE = pTVar3;
        pTVar1 = this.LOOBBJGDEEF.Find("Scroll View/Grid");
        this.JKNMHFFODNE = pTVar1;
        pTVar1 = this.LOOBBJGDEEF.Find("Scroll View/Slot_Main");
        pGVar4 = pTVar1.gameObject;
        this.CJDKLPFDFIK = pGVar4;
        pTVar1 = this.LOOBBJGDEEF.Find("Scroll View/Slot_Sub");
        pGVar4 = pTVar1.gameObject;
        this.COFLAFJBLLA = pGVar4;
        pTVar1 = this.LOOBBJGDEEF.Find("Scroll View/Slot_Hidden");
        pGVar4 = pTVar1.gameObject;
        this.AECHDAGOGAB = pGVar4;
        pGVar4 = this.CJDKLPFDFIK;
        UtilityClass.SetActiveSafe(pGVar4, false);
        UtilityClass.SetActiveSafe(this.COFLAFJBLLA, false);
        UtilityClass.SetActiveSafe(this.AECHDAGOGAB, false);
        pTVar1 = this.LOOBBJGDEEF.Find("Group_Chapter/Btn_Left");
        pUVar5 = pTVar1.GetComponent<UIButton>();
        this.KHCNHEPDEDB = pUVar5;
        pLVar10 = pUVar5.onClick;
        EventDelegate.Set(pLVar10, this.Previous);
        pTVar1 = this.LOOBBJGDEEF.Find("Group_Chapter/Btn_Right");
        pUVar5 = pTVar1.GetComponent<UIButton>();
        this.ABLDHEGMIEI = pUVar5;
        pLVar10 = pUVar5.onClick;
        EventDelegate.Set(pLVar10, this.Next);
        pTVar1 = this.LOOBBJGDEEF.Find("Group_Chapter/Group_Title/Badge");
        pGVar4 = pTVar1.gameObject;
        this.GJHMIIAFKHB = pGVar4;
        pTVar1 = this.LOOBBJGDEEF.Find("Group_Chapter/Group_Title/Title/Label");
        pUVar7 = pTVar1.GetComponent<UILabel>();
        this.JGAGPNIODLF = pUVar7;
        pTVar1 = this.LOOBBJGDEEF.Find("Group_Chapter/Chapter_Progress/Bar/Gauge");
        var pUVar8_00 = pTVar1.GetComponent<UIProgressBar>();
        this.JGMMEHAMCBP = pUVar8_00;
        pTVar1 = this.LOOBBJGDEEF.Find("Group_Chapter/Chapter_Progress/Bar/Label");
        pUVar7 = pTVar1.GetComponent<UILabel>();
        this.DBPDHAJDAOH = pUVar7;
        pTVar1 = this.LOOBBJGDEEF.Find("Group_Chapter/Chapter_Progress/Label_chapter");
        pUVar7 = pTVar1.GetComponent<UILabel>();
        this_00 = TableManager.Instance;
        LNENGBAHBKI = this_00.GetDescription("quest_txt_0002");
        pUVar7.text = LNENGBAHBKI;
        pTVar1 = this.LOOBBJGDEEF.Find("Group_Chapter/Group_Title/Image");
        pUVar9 = pTVar1.GetComponent<UISprite>();
        this.IGOJBHCABJM = pUVar9;
        return;
    }

    public void Next()
    {
        int iVar1;
        int a;
        ChapterIndex IDMNGAEOCBB;
        IEnumerator routine;
        QuestMainStr GStack_d0;

        iVar1 = (int)this.BCFIBHHJBOB;
        a = Mathf.Max((iVar1) + (1), 1);
        IDMNGAEOCBB = (ChapterIndex)Mathf.Min(a, (int)this.BMBODDFDONL);
        this.ODFCLDCFCHL = new();
        GStack_d0 = Quest.Manager.FindClearQuest(IDMNGAEOCBB);
        var auStack_80 = GStack_d0;
        var uVar2 = Inlined.FUN_01b27ce8(auStack_80);
        if (uVar2)
        {
            this.ODFCLDCFCHL = auStack_80;
        }
        routine = this.UpdatePage(IDMNGAEOCBB);
        this.StartCoroutine(routine);
        return;
    }

    public void Previous()
    {
        int iVar1;
        int a;
        ChapterIndex IDMNGAEOCBB;
        IEnumerator routine;
        QuestMainStr GStack_d0;

        iVar1 = (int)this.BCFIBHHJBOB;
        a = Mathf.Max((iVar1) + (-(1)), 1);
        IDMNGAEOCBB = (ChapterIndex)Mathf.Min(a, (int)this.BMBODDFDONL);
        this.ODFCLDCFCHL = new();
        GStack_d0 = Quest.Manager.FindClearQuest(IDMNGAEOCBB);
        var auStack_80 = GStack_d0;
        var uVar2 = Inlined.FUN_01b27ce8(auStack_80);
        if (uVar2)
        {
            this.ODFCLDCFCHL = auStack_80;
        }
        routine = this.UpdatePage(IDMNGAEOCBB);
        this.StartCoroutine(routine);
        return;
    }

    public void SetVisible(bool EHBAEIFKANF)
    {
        GameObject BGPFPBHEKJL;
        IEnumerator routine;
        QuestMainStr GStack_128;

        BGPFPBHEKJL = this.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, EHBAEIFKANF);
        if (EHBAEIFKANF)
        {
            var auStack_d8 = Quest.Manager.GetFocusedQuest(true);
            var auStack_88 = auStack_d8.mPrev;
            this.BMBODDFDONL = (ChapterIndex)auStack_d8.mChapter;
            GStack_128 = this.GetQuest();
            this.ODFCLDCFCHL = GStack_128;
            var uVar1 = Inlined.FUN_01b27ce8(this.ODFCLDCFCHL);
            if (!uVar1)
            {
                this.ODFCLDCFCHL.mID = auStack_d8.mID;
                this.ODFCLDCFCHL.mChapter = auStack_d8.mChapter;
                this.ODFCLDCFCHL.mPrev = auStack_88;
            }
            else
            {
                auStack_d8.mChapter = (int)this.ODFCLDCFCHL.mChapter;
            }
            routine = this.UpdatePage((ChapterIndex)auStack_d8.mChapter);
            this.StartCoroutine(routine);
        }
        return;
    }

    public void UpdateContents()
    {
        ChapterIndex IDMNGAEOCBB;
        IEnumerator routine;
        QuestMainStr GStack_120;

        IDMNGAEOCBB = this.BCFIBHHJBOB;
        GStack_120 = Quest.Manager.FindClearQuest(IDMNGAEOCBB);
        var aiStack_80 = GStack_120;
        var auVar3 = Inlined.FUN_01b27ce8(aiStack_80);
        if (!auVar3)
        {
            GStack_120 = this.GetQuest();
            var auStack_d0 = GStack_120;
            auVar3 = Inlined.FUN_01b27ce8(auStack_d0);
            if (!auVar3)
            {
                if ((this.mEvent) != (null))
                {
                    this.mEvent.Invoke(0);
                }
                this.UpdateProgressing();
            }
            else
            {
                this.SetVisible(true);
            }
        }
        else
        {
            if ((this.mEvent) != (null))
            {
                this.mEvent.Invoke(0);
            }
            this.UpdateProgressing();
            if ((this.ODFCLDCFCHL.mID) != (aiStack_80.mID))
            {
                this.ODFCLDCFCHL = aiStack_80;
                routine = this.AutoSlotFocusing(this.ODFCLDCFCHL.mID);
                this.StartCoroutine(routine);
            }
        }
        return;
    }

    public void UpdateProgressing()
    {
        bool bVar1;
        int iVar2;
        string LNENGBAHBKI;
        int index;
        UILabel this_00;
        List<QuestMainStr> this_01;
        int iVar3;
        int iVar4;
        QuestMainStr GStack_b0;

        index = 0;
        iVar3 = 0;
        iVar4 = 0;
        while (true)
        {
            iVar2 = this.FLLIHNPKMPI.Count;
            this_01 = this.FLLIHNPKMPI;
            if ((iVar2) <= (index))
            {
                break;
            }
            GStack_b0 = this_01[index];
            iVar2 = GStack_b0.mID;
            bVar1 = Quest.Manager.IsComplete(iVar2);
            if (bVar1)
            {
                iVar4 = (iVar4) + (1);
            }
            else
            {
                GStack_b0 = this.FLLIHNPKMPI[index];
                iVar2 = GStack_b0.mID;
                bVar1 = Quest.Manager.IsClear(iVar2);
                iVar3 = (iVar3) + (bVar1 ? 1 : 0);
            }
            index = (index) + (1);
        }
        iVar2 = this_01.Count;
        if ((iVar2) == (0))
        {
            this.JGMMEHAMCBP.value = 0.0f;
            this.DBPDHAJDAOH.text = "00%";
        }
        else
        {
            iVar2 = this.FLLIHNPKMPI.Count;
            this.JGMMEHAMCBP.value = (iVar4) / ((float)iVar2);
            this_00 = this.DBPDHAJDAOH;
            LNENGBAHBKI = UtilityClass.StrFormat("{0}%", Mathf.RoundToInt(((iVar4) / ((float)iVar2)) * (100.0f)));
            this_00.text = LNENGBAHBKI;
            UtilityClass.SetActiveSafe(this.GJHMIIAFKHB, (0) < (iVar3));
        }
        return;
    }

    public QuestMainStr GetQuest()
    {
        SceneType UVar1;
        UPSceneManager this_00;
        GameInfo this_01;
        bool uVar2;
        QuestMainStr GStack_158;
        ChapterStr GStack_108;

        this_00 = UPSceneManager.Instance;
        UVar1 = this_00.CurrentSceneType;
        if ((UVar1) == (UPSceneManager.SceneType.Battle))
        {
            this_01 = GameInfo.Instance;
            GStack_108 = this_01.CurrentChapter;
            GStack_158 = Quest.Manager.FindClearQuest((ChapterIndex)GStack_108.mChapter_button);
            var auStack_80 = GStack_158;
            uVar2 = Inlined.FUN_01b27ce8(auStack_80);
            if (uVar2)
            {
                return auStack_80;
            }
        }
        return Quest.Manager.GetFirstClearedQuest();
    }

    public IEnumerator UpdatePage(ChapterIndex cIndex)
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        int iVar1;
        ChapterIndex GKMBPABFCML;
        ChapterIndex GVar2;
        bool bVar3;
        int iVar4;
        List<QuestMainStr> pLVar5;
        TableManager this_00;
        string value;
        GameObject pGVar6;
        IEnumerator routine;
        UI_QuestAchievement_Quest this_01;
        ChapterStr GStack_160;
        ChapterStr GStack_d8;
        int iStack_44;

        while (true)
        {
            iStack_44 = 0;
            iVar1 = DKPPOLODFOJ;
            this_01 = this;
            if ((iVar1) == (2))
            {
                DKPPOLODFOJ = -(1);
            }
            else
            {
                if ((iVar1) != (1))
                {
                    if ((iVar1) != (0))
                    {
                        yield break;
                    }
                    DKPPOLODFOJ = -(1);
                    if ((this_01.FLLIHNPKMPI) != (null))
                    {
                        this_01.FLLIHNPKMPI.Clear();
                        this_01.FLLIHNPKMPI = null;
                    }
                    GKMBPABFCML = cIndex;
                    GVar2 = this_01.BCFIBHHJBOB;
                    this_01.BCFIBHHJBOB = GKMBPABFCML;
                    pLVar5 = Main.Gets(GKMBPABFCML);
                    this_01.FLLIHNPKMPI = pLVar5;
                    this_00 = TableManager.Instance;
                    GStack_160 = this_00.GetChapter(ChapterType.NormalBattle, this_01.BCFIBHHJBOB, ComplexType.NORMAL);
                    GStack_d8 = GStack_160;
                    var auVar8 = Inlined.FUN_01a25100(GStack_d8);
                    if (auVar8)
                    {
                        this_01.JGAGPNIODLF.text = GStack_d8.mChapter_NameStr;
                    }
                    this_01.UpdateProgressing();
                    value = string.Format("ui_quest_chapter_{0}", GStack_d8.mChapter_button);
                    bVar3 = string.IsNullOrEmpty(value);
                    if (!(bVar3))
                    {
                        this_01.IGOJBHCABJM.spriteName = value;
                    }
                    pGVar6 = this_01.KHCNHEPDEDB.gameObject;
                    iVar1 = (int)this_01.BCFIBHHJBOB;
                    UtilityClass.SetActiveSafe(pGVar6, (iVar1) != (1));
                    pGVar6 = this_01.ABLDHEGMIEI.gameObject;
                    bVar3 = (this_01.BCFIBHHJBOB) < (this_01.BMBODDFDONL);
                    UtilityClass.SetActiveSafe(pGVar6, bVar3);
                    if ((GVar2) != (GKMBPABFCML))
                    {
                        this_01.ClearGridItems();
                        HNDLHAEMIJF = null;
                        DKPPOLODFOJ = 1;
                        yield return HNDLHAEMIJF; continue;
                    }
                    routine = this_01.AutoSlotFocusing(this_01.ODFCLDCFCHL.mID);
                    this_01.StartCoroutine(routine);
                    yield break;
                }
                DKPPOLODFOJ = -(1);
                iVar4 = this_01.JKNMHFFODNE.childCount;
                if ((0) < (iVar4))
                {
                    if ((this_01.JKNMHFFODNE) != (null))
                    {
                        iStack_44 = this_01.JKNMHFFODNE.childCount;
                        var pMVar7 = Inlined.FUN_024e61d4(iStack_44);
                        UtilityClass.DeviceTestLogger("ë©?ì?¸ í??ì?¤í?¸ Gridê°? ì ?ì??ì ?ì?¼ë¡? ì ?ë¦¬ë??ì§? ì??ì??ì?? í??ë²? ë?? ì ?ë¦¬í??ë?¤.", pMVar7);
                        this_01.ClearGridItems();
                        HNDLHAEMIJF = null;
                        DKPPOLODFOJ = 2;
                        yield return HNDLHAEMIJF; continue;
                    }
                }
            }
            if ((this_01.FLLIHNPKMPI) != (null))
            {
                this_01.UpdateSlotDatas(this_01.FLLIHNPKMPI);
            }
            routine = this_01.AutoSlotFocusing(this_01.ODFCLDCFCHL.mID);
            this_01.StartCoroutine(routine);
            yield break;
        }
    }

    public IEnumerator AutoSlotFocusing(int focusID)
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        int iVar1;
        float fVar2;
        bool bVar3;
        int iVar4;
        Transform this_01;
        BoxCollider x;
        UIScrollView pUVar6;
        GameObject KPABBBGBLAP;
        int index;
        UIPanel x_00;
        List<QuestMainStr> this_02;
        UI_QuestAchievement_Quest pUVar7;
        float fVar8;
        float fVar9;
        Vector4 VVar10;
        Vector3 VVar11;
        Vector3 VStack_60;

        while (true)
        {
            if ((DKPPOLODFOJ) == (1))
            {
                pUVar7 = this;
                DKPPOLODFOJ = -(1);
                this_02 = pUVar7.FLLIHNPKMPI;
                iVar4 = this_02.FindIndex((QuestMainStr JPEPGIHBKDG) =>
                {
                    var uVar1 = Inlined.FUN_024e61bc(JPEPGIHBKDG.mID, focusID);
                    return uVar1;
                });
                index = 0;
                fVar9 = 0.0f;
                iVar1 = 0;
                if ((iVar4) != (-(1)))
                {
                    iVar1 = iVar4;
                }
                fVar8 = 0.0f;
                while (true)
                {
                    iVar4 = pUVar7.JKNMHFFODNE.childCount;
                    if ((iVar4) <= (index))
                    {
                        break;
                    }
                    this_01 = pUVar7.JKNMHFFODNE.GetChild(index);
                    x = this_01.GetComponentInChildren<BoxCollider>();
                    bVar3 = x != null;
                    fVar2 = fVar9;
                    if (bVar3)
                    {
                        VVar11 = x.size;
                        fVar8 = (fVar8) + (VVar11.y);
                        fVar2 = fVar8;
                        if ((iVar1) <= (index))
                        {
                            fVar2 = fVar9;
                        }
                    }
                    fVar9 = fVar2;
                    index = (index) + (1);
                }
                VVar10 = pUVar7.DIPAEFNKOJG.finalClipRegion;
                fVar8 = (fVar8) - (VVar10.w);
                if ((fVar9) <= (fVar8))
                {
                    fVar8 = fVar9;
                }
                x_00 = pUVar7.DIPAEFNKOJG;
                fVar9 = 0.0f;
                if (((0.0) <= (fVar8)) || ((iVar1) != (0)))
                {
                    fVar9 = fVar8;
                }
                bVar3 = x_00 != null;
                if (bVar3)
                {
                    pUVar6 = pUVar7.DIPAEFNKOJG.GetComponent<UIScrollView>();
                    bVar3 = pUVar6 != null;
                    if (bVar3)
                    {
                        pUVar6 = pUVar7.DIPAEFNKOJG.GetComponent<UIScrollView>();
                        pUVar6.disableDragIfFits = true;
                    }
                }
                KPABBBGBLAP = pUVar7.DIPAEFNKOJG.gameObject;
                VStack_60 = new(0.0f, fVar9, 0.0f);
                VVar11.z = VStack_60.z;
                VVar11.x = VStack_60.x;
                VVar11.y = VStack_60.y;
                SpringPanel.Begin(KPABBBGBLAP, VVar11, 13.0f);
            }
            else if (DKPPOLODFOJ == 0)
            {
                DKPPOLODFOJ = -(1);
                HNDLHAEMIJF = null;
                DKPPOLODFOJ = 1;
                yield return HNDLHAEMIJF; continue;
            }
            yield break;
        }
    }

    public void ClearGridItems()
    {
        bool bVar1;
        int iVar2;
        GameObject obj;
        int index;
        Transform pTVar3;

        pTVar3 = this.JKNMHFFODNE;
        bVar1 = pTVar3 == null;
        if (!(bVar1))
        {
            index = 0;
            while (true)
            {
                iVar2 = this.JKNMHFFODNE.childCount;
                if ((iVar2) <= (index))
                {
                    break;
                }
                pTVar3 = this.JKNMHFFODNE.GetChild(index);
                obj = pTVar3.gameObject;
                Destroy(obj);
                index = (index) + (1);
            }
        }
        return;
    }

    public void UpdateSlotDatas(List<QuestMainStr> JFGEPFDJCMH)
    {
        int iVar1;
        DelegateEvent LNENGBAHBKI;
        UITable pUVar4;
        int index;
        GameObject pGVar5;

        pGVar5 = this.CJDKLPFDFIK;
        UtilityClass.SetActiveSafe(pGVar5, true);
        UtilityClass.SetActiveSafe(this.COFLAFJBLLA, true);
        UtilityClass.SetActiveSafe(this.AECHDAGOGAB, true);
        this.mEvent = null;
        index = 0;
        do
        {
            iVar1 = JFGEPFDJCMH.Count;
            if ((iVar1) <= (index))
            {
                pUVar4 = this.ODAMIKCNFEE;
                pUVar4.Reposition();
                pGVar5 = this.CJDKLPFDFIK;
                UtilityClass.SetActiveSafe(pGVar5, false);
                UtilityClass.SetActiveSafe(this.COFLAFJBLLA, false);
                UtilityClass.SetActiveSafe(this.AECHDAGOGAB, false);
                return;
            }
            var pSStack_100 = JFGEPFDJCMH[index];
            if ((pSStack_100.mType) == MainQuestType.Main)
            {
                var this_00 = this.AddSlot<UI_QuestAchievement_Quest_Slot_Main>(MainQuestType.Main);
                pUVar4 = this.ODAMIKCNFEE;
                var pSStack_160 = pSStack_100;
                this_00.SetData(pSStack_160, pUVar4);
                LNENGBAHBKI = this_00.EventHandler;
                this.mEvent += LNENGBAHBKI;
            }
            else
            {
                if ((pSStack_100.mType) == MainQuestType.Sub)
                {
                    var this_00 = this.AddSlot<UI_QuestAchievement_Quest_Slot_Sub>(MainQuestType.Sub);
                    pUVar4 = this.ODAMIKCNFEE;
                    var pSStack_1b0 = pSStack_100;
                    this_00.SetData(pSStack_1b0, pUVar4);
                    LNENGBAHBKI = this_00.EventHandler;
                    this.mEvent += LNENGBAHBKI;
                }
                else
                {
                    if ((pSStack_100.mType) == MainQuestType.Hidden)
                    {
                        var this_00 = this.AddSlot<UI_QuestAchievement_Quest_Slot_Hidden>(MainQuestType.Hidden);
                        pUVar4 = this.ODAMIKCNFEE;
                        var pSStack_200 = pSStack_100;
                        this_00.SetData(pSStack_200, pUVar4);
                        LNENGBAHBKI = this_00.EventHandler;
                        this.mEvent += LNENGBAHBKI;
                    }
                }
            }
            index = (index) + (1);
        } while (true);
    }

    public T AddSlot<T>(MainQuestType OMFLOJFMKNO)
        where T : UI_QuestAchievement_Quest_Slot
    {
        bool bVar1;
        string pSVar2;
        GameObject pUVar3;
        T pUVar4;
        Transform value;
        Transform pTVar5;
        Vector3 VVar6;
        Quaternion value_00;
        MainQuestType MStack_58;

        pTVar5 = this.LOOBBJGDEEF;
        MStack_58 = OMFLOJFMKNO;
        pSVar2 = MStack_58.ToString();
        pSVar2 = string.Concat("Scroll View/Slot_", pSVar2);
        pTVar5 = pTVar5.Find(pSVar2);
        pUVar3 = pTVar5.gameObject;
        pUVar3 = Instantiate<GameObject>(pUVar3);
        bVar1 = pUVar3 != null;
        pUVar4 = null;
        if (bVar1)
        {
            pTVar5 = pUVar3.transform;
            value = this.ODAMIKCNFEE.transform;
            pTVar5.parent = value;
            pTVar5 = pUVar3.transform;
            VVar6 = Vector3.zero;
            pTVar5.localPosition = VVar6;
            pTVar5 = pUVar3.transform;
            VVar6 = Vector3.zero;
            value_00 = Quaternion.Euler(VVar6);
            pTVar5.localRotation = value_00;
            pTVar5 = pUVar3.transform;
            VVar6 = Vector3.one;
            pTVar5.localScale = VVar6;
            pUVar4 = pUVar3.AddComponent<T>();
        }
        return pUVar4;
    }
}