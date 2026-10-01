using Goto;
using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using static GameDefine;
using static UI_ChatBar;

public class UI_Collection : BaseMainUI
{
    private Transform JJMOAMBLDHO;
    private UIToggle BCIPALLHADD;
    private UIToggle CPHLOBGEBBM;
    private GameObject EKAHHGCECCN;
    private UILabel IJODIMOPGLG;
    private UIToggle PNJMPHLMDFF;
    private UIToggle PELAAIGGJKF;
    private GameObject HGKCNBAACHD;
    private UIScrollView HHCJEDBPLPP;
    private UITable NLKAHKHLPMJ;
    private Transform EBLNGMJMAPF;
    private GameObject JDIODFEIBGN;
    private UIScrollView BEOPHDJJDNN;
    private UITable PNMGODLLMNL;
    private Transform ELKPCJPKPAM;
    private GameObject IOPEGDNDNMM;
    private GameObject[] CHDCPFMHMPI;
    private UI_UPScrollViewReuse EOFPHHBGELK;
    private UI_UPGridReuse BIFAPPAAONJ;
    public GameObject mGoStoryBg;
    public bool[] mIsLoaded;
    public GameObject mGoValkyrie;
    private Dictionary<int, Dictionary<GameDefine.ECHAR_ATTACK_RANGE_TYPE, List<GameDefine.CharacterTableStr>>> OCCEDKJKDOM;
    private Dictionary<int, Dictionary<GameDefine.ECHAR_ATTACK_RANGE_TYPE, List<GameDefine.CharacterTableStr>>> NBKJBMNCKAE;
    private Dictionary<int, Dictionary<GameDefine.ECHAR_ATTACK_RANGE_TYPE, List<GameDefine.CharacterTableStr>>> JHAOOBIPIOI;
    private int DMAGKFGCFJI;
    private int[] IFINEAFJGOD;
    private Dictionary<eCHARTYPE, int> FNGEFONEJJK;

    public enum eSTATE
    {
        MAIN_COLLECTION = 0,
        MAIN_STORY = 1
    }

    public enum eCHARTYPE
    {
        LEGEND_AWAKEN = 0,
        LEGEND_NORMAL = 1
    }

    public override void Awake()
    {
        UPResourceManager this_00;
        Transform pTVar1;

        base.Awake();
        this_00 = UPResourceManager.Instance;
        this_00.PreLoadBattlePawnResource_SaveData();
        pTVar1 = this.transform;
        this.JJMOAMBLDHO = pTVar1;
        return;
    }

    public void Start()
    {
        bool bVar2;
        Transform pTVar3;
        UIButton pUVar4;
        UITable pUVar4_1;
        UI_UPGridReuse pUVar4_2;
        UIToggle pUVar6;
        GameObject pGVar7;
        UILabel pUVar8;
        UIScrollView pUVar9;
        UI_UPScrollViewReuse pUVar12;
        UIManager pUVar13;
        UI_TopInfo this_01;
        UI_TopInfo.eGOODS[] MKIHBKGJBNC;
        TableManager pTVar14;
        string pSVar15;
        string method_00;
        UPSceneManager this_02;
        List<EventDelegate> pLVar17;
        GameObject[] pGVar18;
        ToMove.ActionPack TVar19;

        pTVar3 = this.JJMOAMBLDHO.Find("Group_Top/Btn_Back");
        pUVar4 = pTVar3.GetComponent<UIButton>();
        pLVar17 = pUVar4.onClick;
        EventDelegate.Set(pLVar17, ClickBack);
        pTVar3 = this.JJMOAMBLDHO.Find("Group_List/Group_Tab/Btn_Tab1");
        pUVar6 = pTVar3.GetComponent<UIToggle>();
        this.BCIPALLHADD = pUVar6;
        pLVar17 = pUVar6.onChange;
        EventDelegate.Set(pLVar17, ToggleMainCollection);
        pTVar3 = this.JJMOAMBLDHO.Find("Group_List/Group_Tab/Btn_Tab2");
        pUVar6 = pTVar3.GetComponent<UIToggle>();
        this.CPHLOBGEBBM = pUVar6;
        pLVar17 = pUVar6.onChange;
        EventDelegate.Set(pLVar17, ToggleMainStory);
        pTVar3 = this.JJMOAMBLDHO.Find("Group_List/Group_Sub_Tab/Collection");
        pGVar7 = pTVar3.gameObject;
        this.EKAHHGCECCN = pGVar7;
        pTVar3 = this.JJMOAMBLDHO.Find("Group_List/Group_Sub_Tab/Collection/Group_All_Collect/Label_All");
        pUVar8 = pTVar3.GetComponent<UILabel>();
        this.IJODIMOPGLG = pUVar8;
        pTVar3 = this.JJMOAMBLDHO.Find("Group_List/Group_Sub_Tab/Collection/Group_Toggle/Toggle_Birth");
        pUVar6 = pTVar3.GetComponent<UIToggle>();
        this.PNJMPHLMDFF = pUVar6;
        pLVar17 = pUVar6.onChange;
        EventDelegate.Set(pLVar17, ToggleSubCollectionNormal);
        pTVar3 = this.JJMOAMBLDHO.Find("Group_List/Group_Sub_Tab/Collection/Group_Toggle/Toggle_Awaken");
        pUVar6 = pTVar3.GetComponent<UIToggle>();
        this.PELAAIGGJKF = pUVar6;
        pLVar17 = pUVar6.onChange;
        EventDelegate.Set(pLVar17, ToggleSubCollectionAwaken);
        pTVar3 = this.JJMOAMBLDHO.Find("Group_List/Group_Sub_Tab/Story");
        pGVar7 = pTVar3.gameObject;
        this.HGKCNBAACHD = pGVar7;
        pTVar3 = this.JJMOAMBLDHO.Find("Group_List/Scroll View_Normal");
        pUVar9 = pTVar3.GetComponent<UIScrollView>();
        this.HHCJEDBPLPP = pUVar9;
        pGVar7 = pUVar9.gameObject;
        UtilityClass.SetActiveSafe(pGVar7, true);
        pTVar3 = this.JJMOAMBLDHO.Find("Group_List/Scroll View_Normal/Table_Collection");
        pUVar4_1 = pTVar3.GetComponent<UITable>();
        this.NLKAHKHLPMJ = pUVar4_1;
        pTVar3 = pUVar4_1.transform;
        this.EBLNGMJMAPF = pTVar3;
        pTVar3 = this.JJMOAMBLDHO.Find("Group_List/Scroll View_Normal/Group");
        pGVar7 = pTVar3.gameObject;
        this.JDIODFEIBGN = pGVar7;
        UtilityClass.SetActiveSafe(pGVar7, false);
        pTVar3 = this.JJMOAMBLDHO.Find("Group_List/Scroll View_Awaken");
        pUVar9 = pTVar3.GetComponent<UIScrollView>();
        this.BEOPHDJJDNN = pUVar9;
        pGVar7 = pUVar9.gameObject;
        UtilityClass.SetActiveSafe(pGVar7, true);
        pTVar3 = this.JJMOAMBLDHO.Find("Group_List/Scroll View_Awaken/Table_Collection");
        pUVar4_1 = pTVar3.GetComponent<UITable>();
        this.PNMGODLLMNL = pUVar4_1;
        pTVar3 = pUVar4_1.transform;
        this.ELKPCJPKPAM = pTVar3;
        pTVar3 = this.JJMOAMBLDHO.Find("Group_List/Scroll View_Awaken/Group");
        pGVar7 = pTVar3.gameObject;
        this.IOPEGDNDNMM = pGVar7;
        UtilityClass.SetActiveSafe(pGVar7, false);
        pGVar18 = this.CHDCPFMHMPI;
        pTVar3 = this.JJMOAMBLDHO.Find("Group_List/Group_Tab/Btn_Tab2/Badge");
        pGVar7 = pTVar3.gameObject;
        pGVar18[0] = pGVar7;
        pGVar18 = this.CHDCPFMHMPI;
        pTVar3 = this.JJMOAMBLDHO.Find("Group_List/Group_Tab/Btn_Tab2/Checkmark/Badge");
        pGVar7 = pTVar3.gameObject;
        pGVar18[1] = pGVar7;
        pTVar3 = this.JJMOAMBLDHO.Find("Group_List/Scroll View Reuse");
        pUVar12 = pTVar3.GetComponent<UI_UPScrollViewReuse>();
        this.EOFPHHBGELK = pUVar12;
        pTVar3 = this.JJMOAMBLDHO.Find("Group_List/Scroll View Reuse/Grid");
        pUVar4_2 = pTVar3.GetComponent<UI_UPGridReuse>();
        this.BIFAPPAAONJ = pUVar4_2;
        pUVar4_2.InitSlots<UI_CollectionStorySlot>(InitStorySlots);
        pTVar3 = this.JJMOAMBLDHO.Find("StoryBackground");
        pGVar7 = pTVar3.gameObject;
        this.mGoStoryBg = pGVar7;
        UtilityClass.SetActiveSafe(pGVar7, false);
        pUVar13 = UIManager.Instance;
        this_01 = pUVar13.GetSubUI(UIManager.eSUB_UI.UI_TopInfo) as UI_TopInfo;
        bVar2 = this_01 == null;
        if (bVar2)
        {
            pUVar13 = UIManager.Instance;
            this_01 = pUVar13.CreateSubUI(UIManager.eSUB_UI.UI_TopInfo) as UI_TopInfo;
        }
        MKIHBKGJBNC = new UI_TopInfo.eGOODS[2];
        MKIHBKGJBNC[1] = UI_TopInfo.eGOODS.CASH;
        this_01.ShowOtherType(MKIHBKGJBNC);
        pTVar3 = this.JJMOAMBLDHO.Find("Group_Top/Label_Title");
        pUVar8 = pTVar3.GetComponent<UILabel>();
        pTVar14 = TableManager.Instance;
        pSVar15 = pTVar14.GetDescription("lobby_0014");
        pUVar8.text = pSVar15;
        pTVar3 = this.JJMOAMBLDHO.Find("Group_List/Group_Tab/Btn_Tab1/Background/Label");
        pUVar8 = pTVar3.GetComponent<UILabel>();
        pTVar14 = TableManager.Instance;
        pSVar15 = pTVar14.GetDescription("collection_btn_0001");
        pUVar8.text = pSVar15;
        pTVar3 = this.JJMOAMBLDHO.Find("Group_List/Group_Tab/Btn_Tab1/Checkmark/Label");
        pUVar8 = pTVar3.GetComponent<UILabel>();
        pTVar14 = TableManager.Instance;
        pSVar15 = pTVar14.GetDescription("collection_btn_0001");
        pUVar8.text = pSVar15;
        pTVar3 = this.JJMOAMBLDHO.Find("Group_List/Group_Tab/Btn_Tab2/Background/Label");
        pUVar8 = pTVar3.GetComponent<UILabel>();
        pTVar14 = TableManager.Instance;
        pSVar15 = pTVar14.GetDescription("collection_btn_0002");
        pUVar8.text = pSVar15;
        pTVar3 = this.JJMOAMBLDHO.Find("Group_List/Group_Tab/Btn_Tab2/Checkmark/Label");
        pUVar8 = pTVar3.GetComponent<UILabel>();
        pTVar14 = TableManager.Instance;
        pSVar15 = pTVar14.GetDescription("collection_btn_0002");
        pUVar8.text = pSVar15;
        pTVar3 = this.JJMOAMBLDHO.Find("Group_List/Group_Sub_Tab/Collection/Group_Toggle/Toggle_Birth/Background/Label_Birth");
        pUVar8 = pTVar3.GetComponent<UILabel>();
        pTVar14 = TableManager.Instance;
        pSVar15 = pTVar14.GetDescription("collection_btn_0003");
        pUVar8.text = pSVar15;
        pTVar3 = this.JJMOAMBLDHO.Find("Group_List/Group_Sub_Tab/Collection/Group_Toggle/Toggle_Birth/Checkmark/Label_Awaken");
        pUVar8 = pTVar3.GetComponent<UILabel>();
        pTVar14 = TableManager.Instance;
        pSVar15 = pTVar14.GetDescription("collection_btn_0003");
        pUVar8.text = pSVar15;
        pTVar3 = this.JJMOAMBLDHO.Find("Group_List/Group_Sub_Tab/Collection/Group_Toggle/Toggle_Awaken/Background/Label");
        pUVar8 = pTVar3.GetComponent<UILabel>();
        pTVar14 = TableManager.Instance;
        pSVar15 = pTVar14.GetDescription("collection_btn_0004");
        pUVar8.text = pSVar15;
        pTVar3 = this.JJMOAMBLDHO.Find("Group_List/Group_Sub_Tab/Collection/Group_Toggle/Toggle_Awaken/Checkmark/Label");
        pUVar8 = pTVar3.GetComponent<UILabel>();
        pTVar14 = TableManager.Instance;
        pSVar15 = pTVar14.GetDescription("collection_btn_0004");
        pUVar8.text = pSVar15;
        pTVar3 = this.JJMOAMBLDHO.Find("Group_List/Group_Sub_Tab/Story/Label_Explanation");
        pUVar8 = pTVar3.GetComponent<UILabel>();
        pTVar14 = TableManager.Instance;
        method_00 = pTVar14.GetDescription("collection_txt_0016");
        pUVar8.text = method_00;
        this.CreateCharDic();
        this.SetBadge();
        this.SetNormalScroll();
        this.SetAwakenScroll();
        TVar19 = ToMove.GetData();
        this.SetState((eSTATE) TVar19.mValue1);
        this_02 = UPSceneManager.Instance;
        this_02.EndFade(null, 0.5f);
        return;
    }

    public void InitStorySlots(GameObject KPABBBGBLAP, int FGNBLEPEEJI)
    {
        UI_CollectionStorySlot this_00;

        this_00 = KPABBBGBLAP.GetComponent<UI_CollectionStorySlot>();
        this_00.SetData(FGNBLEPEEJI);
        return;
    }

    public void SetState(UI_Collection.eSTATE IINBFAGPPKF)
    {
        if ((IINBFAGPPKF) == (eSTATE.MAIN_STORY))
        {
            this.CPHLOBGEBBM.Set(true, true);
            this.ToggleMainStory();
            return;
        }
        if ((IINBFAGPPKF) == (eSTATE.MAIN_COLLECTION))
        {
            this.BCIPALLHADD.Set(true, true);
            this.ToggleMainCollection();
            return;
        }
        return;
    }

    public void SetAwakenScroll()
    {
        bool[] pBVar2;
        UITable pUVar3;

        this.AddCollectionGroupAwakenLegendBorn();
        this.AddCollectionGroupAwaken();
        this.PNMGODLLMNL.repositionNow = true;
        pUVar3 = this.PNMGODLLMNL;
        pUVar3.Reposition();
        pBVar2 = this.mIsLoaded;
        pBVar2[1] = true;
        return;
    }

    public void SetNormalScroll()
    {
        bool[] pBVar2;
        int FGNBLEPEEJI;
        UITable pUVar3;

        this.AddCollectionGroupLegendBorn();
        FGNBLEPEEJI = 0;
        do
        {
            this.AddCollectionGroupNormal(FGNBLEPEEJI);
            FGNBLEPEEJI = (FGNBLEPEEJI) + (1);
        } while ((FGNBLEPEEJI) != (6));
        this.NLKAHKHLPMJ.repositionNow = true;
        pUVar3 = this.NLKAHKHLPMJ;
        pUVar3.Reposition();
        pBVar2 = this.mIsLoaded;
        pBVar2[0] = true;
        return;
    }

    public void SetBadge()
    {
        int iVar1;
        UserInfo pUVar3;
        GameObject[] pGVar4;
        GameObject pGVar5;

        pGVar4 = this.CHDCPFMHMPI;
        pGVar5 = pGVar4[0];
        pUVar3 = UserInfo.Instance;
        iVar1 = pUVar3.CollectionStoryRemainReward;
        UtilityClass.SetActiveSafe(pGVar5, (0) < (iVar1));
        pGVar4 = this.CHDCPFMHMPI;
        pGVar5 = pGVar4[1];
        pUVar3 = UserInfo.Instance;
        iVar1 = pUVar3.CollectionStoryRemainReward;
        UtilityClass.SetActiveSafe(pGVar5, (0) < (iVar1));
        return;
    }

    public void CreateCharDic()
    {
        bool bVar4;
        int iVar5;
        int iVar6;
        TableManager pTVar7;
        Dictionary<int, CharacterTableStr> this_00;
        bool uVar8;
        Dictionary<ECHAR_ATTACK_RANGE_TYPE, List<CharacterTableStr>> pDVar9;
        List<CharacterTableStr> pLVar10;
        UserInfo this_01;
        int uVar12;
        int index;
        Dictionary<int, Dictionary<ECHAR_ATTACK_RANGE_TYPE, List<CharacterTableStr>>> pDVar13;
        Dictionary<eCHARTYPE, int> this_02;
        int[] pIVar14;
        eCHARTYPE key;

        iVar5 = this.OCCEDKJKDOM.Count;
        if ((iVar5) == (0))
        {
            this.FNGEFONEJJK.Clear();
            this.FNGEFONEJJK.Add(eCHARTYPE.LEGEND_NORMAL, 0);
            this.FNGEFONEJJK.Add(eCHARTYPE.LEGEND_AWAKEN, 0);
            pTVar7 = TableManager.Instance;
            this_00 = pTVar7.GetAllCharacterTable();
            var auStack_2d0_00 = this_00.GetEnumerator();
            var auStack_138 = auStack_2d0_00;
            uVar8 = auStack_138.MoveNext();
            while (uVar8)
            {
                var auStack_2d0 = auStack_138.Current;
                var auStack_1f8 = auStack_2d0;
                var GStack_390 = auStack_1f8.Value;
                if ((GStack_390.mCollection) != (0))
                {
                    auStack_1f8 = auStack_138.Current;
                    GStack_390 = auStack_1f8.Value;
                    if ((GStack_390.mIsAwaken) == (false))
                    {
                        auStack_1f8 = auStack_138.Current;
                        var auStack_5f0 = auStack_1f8.Value;
                        var cVar2 = auStack_5f0.mBorn_grade;
                        auStack_1f8 = auStack_138.Current;
                        var auStack_448 = auStack_1f8.Value;
                        if ((cVar2) != (auStack_448.mGrade))
                        {
                            uVar8 = auStack_138.MoveNext();
                            continue;
                        }
                    }
                    pTVar7 = TableManager.Instance;
                    auStack_1f8 = auStack_138.Current;
                    GStack_390 = auStack_1f8.Value;
                    bVar4 = pTVar7.IsBlockedHideCharInCollection(GStack_390.mID);
                    if (!(bVar4))
                    {
                        auStack_1f8 = auStack_138.Current;
                        GStack_390 = auStack_1f8.Value;
                        if ((((GStack_390.mHideColliection) != (1)) || EditorGameOption.IsAbiMode || Application.isEditor))
                        {
                            pTVar7 = TableManager.Instance;
                            auStack_1f8 = auStack_138.Current;
                            var auStack_448 = auStack_1f8.Value;
                            var GStack_478 = pTVar7.GetAttackRangeTable(auStack_448.mAttackRangeTableID);
                            var bVar3 = GStack_478.mAttackRangeTypeEnum;
                            auStack_1f8 = auStack_138.Current;
                            var auStack_530 = auStack_1f8.Value;
                            uVar12 = auStack_530.mGrade;
                            var auStack_5f0 = auStack_138.Current;
                            auStack_1f8 = auStack_5f0;
                            var auStack_6a8 = auStack_1f8.Value;
                            if (auStack_6a8.mIsAwaken != false)
                            {
                                auStack_1f8 = auStack_138.Current;
                                GStack_390 = auStack_1f8.Value;
                                uVar12 = 7;
                                if ((GStack_390.mLegendType) != (0))
                                {
                                    uVar12 = 8;
                                }
                            }
                            auStack_1f8 = auStack_138.Current;
                            GStack_390 = auStack_1f8.Value;
                            if ((GStack_390.mLegendType) == (0))
                            {
                                bVar4 = this.OCCEDKJKDOM.ContainsKey(uVar12);
                                if (!(bVar4))
                                {
                                    pDVar13 = this.OCCEDKJKDOM;
                                    pDVar9 = new();
                                    pDVar13.Add(uVar12, pDVar9);
                                }
                                pDVar9 = this.OCCEDKJKDOM[uVar12];
                                bVar4 = pDVar9.ContainsKey(bVar3);
                                if (!(bVar4))
                                {
                                    pDVar9 = this.OCCEDKJKDOM[uVar12];
                                    pLVar10 = new();
                                    pDVar9.Add(bVar3, pLVar10);
                                }
                                pDVar13 = this.OCCEDKJKDOM;
                                pDVar9 = pDVar13[uVar12];
                                pLVar10 = pDVar9[bVar3];
                                auStack_2d0 = auStack_138.Current;
                                auStack_1f8 = auStack_2d0;
                                GStack_390 = auStack_1f8.Value;
                                pLVar10.Add(GStack_390);
                            }
                            else
                            {
                                auStack_2d0 = auStack_138.Current;
                                auStack_1f8 = auStack_2d0;
                                GStack_390 = auStack_1f8.Value;
                                if ((GStack_390.mLegendType) == ELEGEND_CHAR_TYPE.BIRTH)
                                {
                                    bVar4 = this.NBKJBMNCKAE.ContainsKey(uVar12);
                                    if (!(bVar4))
                                    {
                                        pDVar13 = this.NBKJBMNCKAE;
                                        pDVar9 = new();
                                        pDVar13.Add(uVar12, pDVar9);
                                    }
                                    pDVar9 = this.NBKJBMNCKAE[uVar12];
                                    bVar4 = pDVar9.ContainsKey(bVar3);
                                    if (!(bVar4))
                                    {
                                        pDVar9 = this.NBKJBMNCKAE[uVar12];
                                        pLVar10 = new();
                                        pDVar9.Add(bVar3, pLVar10);
                                    }
                                    pDVar9 = this.NBKJBMNCKAE[uVar12];
                                    pLVar10 = pDVar9[bVar3];
                                    auStack_2d0 = auStack_138.Current;
                                    auStack_1f8 = auStack_2d0;
                                    GStack_390 = auStack_1f8.Value;
                                    pLVar10.Add(GStack_390);
                                    auStack_1f8 = auStack_138.Current;
                                    auStack_448 = auStack_1f8.Value;
                                    if (auStack_448.mIsAwaken != false)
                                    {
                                        bVar4 = this.JHAOOBIPIOI.ContainsKey(uVar12);
                                        if (!(bVar4))
                                        {
                                            pDVar13 = this.JHAOOBIPIOI;
                                            pDVar9 = new();
                                            pDVar13.Add(uVar12, pDVar9);
                                        }
                                        pDVar9 = this.JHAOOBIPIOI[uVar12];
                                        bVar4 = pDVar9.ContainsKey(bVar3);
                                        if (!(bVar4))
                                        {
                                            auStack_2d0 = auStack_138.Current;
                                            auStack_1f8 = auStack_2d0;
                                            GStack_390 = auStack_1f8.Value;
                                            if ((GStack_390.mIsAwaken) != (false))
                                            {
                                                pDVar9 = this.JHAOOBIPIOI[uVar12];
                                                pLVar10 = new();
                                                pDVar9.Add(bVar3, pLVar10);
                                            }
                                        }
                                        pDVar13 = this.JHAOOBIPIOI;
                                        pDVar9 = pDVar13[uVar12];
                                        pLVar10 = pDVar9[bVar3];
                                        auStack_2d0 = auStack_138.Current;
                                        auStack_1f8 = auStack_2d0;
                                        GStack_390 = auStack_1f8.Value;
                                        pLVar10.Add(GStack_390);
                                    }
                                }
                            }
                            this.DMAGKFGCFJI = (this.DMAGKFGCFJI) + (1);
                        }
                    }
                }
                uVar8 = auStack_138.MoveNext();
            }
            this_01 = UserInfo.Instance;
            pLVar10 = this_01.GetCollectionCharTableList();
            uVar12 = 0;
            while (true)
            {
                if ((this.IFINEAFJGOD.Length) <= (uVar12))
                {
                    break;
                }
                pIVar14 = this.IFINEAFJGOD;
                var lVar15 = uVar12;
                uVar12 = (uVar12) + (1);
                pIVar14[lVar15] = 0;
            }
            index = 0;
            while (true)
            {
                iVar5 = pLVar10.Count;
                if ((iVar5) <= (index))
                {
                    break;
                }
                var auStack_2d0 = pLVar10[index];
                if ((auStack_2d0.mIsAwaken) == (false))
                {
                    if ((auStack_2d0.mLegendType) == ELEGEND_CHAR_TYPE.BIRTH)
                    {
                        this_02 = this.FNGEFONEJJK;
                        iVar6 = this_02[eCHARTYPE.LEGEND_NORMAL];
                        key = eCHARTYPE.LEGEND_NORMAL;
                        this_02[key] = (iVar6) + (1);
                    }
                    else
                    {
                        pIVar14 = this.IFINEAFJGOD;
                        pIVar14[auStack_2d0.mGrade] = (pIVar14[auStack_2d0.mGrade]) + (1);
                    }
                }
                else if (auStack_2d0.mLegendType != ELEGEND_CHAR_TYPE.BIRTH)
                {
                    pIVar14 = this.IFINEAFJGOD;
                    pIVar14[7] = (pIVar14[7]) + (1);
                }
                else
                {
                    this_02 = this.FNGEFONEJJK;
                    iVar6 = this_02[eCHARTYPE.LEGEND_AWAKEN];
                    key = eCHARTYPE.LEGEND_AWAKEN;
                    this_02[key] = (iVar6) + (1);
                }
                index = (index) + (1);
            }
        }
        return;
    }

    public void ClickBack()
    {
        UIManager this_00;

        this_00 = UIManager.Instance;
        this_00.GoPrevMainUI();
        return;
    }

    public void ToggleMainCollection()
    {
        bool bVar1;
        TableManager this_00;
        string pSVar2;
        UserInfo this_01;
        List<int> this_02;
        GameObject pGVar3;
        UILabel this_03;
        int iStack_38;
        int iStack_34;

        pGVar3 = this.EKAHHGCECCN;
        bVar1 = this.BCIPALLHADD.value;
        UtilityClass.SetActiveSafe(pGVar3, bVar1);
        bVar1 = this.BCIPALLHADD.value;
        if (!(bVar1))
        {
            pGVar3 = this.BEOPHDJJDNN.gameObject;
            UtilityClass.SetActiveSafe(pGVar3, false);
            pGVar3 = this.HHCJEDBPLPP.gameObject;
            UtilityClass.SetActiveSafe(pGVar3, false);
            return;
        }
        pGVar3 = this.HHCJEDBPLPP.gameObject;
        UtilityClass.SetActiveSafe(pGVar3, true);
        this_03 = this.IJODIMOPGLG;
        this_00 = TableManager.Instance;
        pSVar2 = this_00.GetDescription("collection_txt_0001");
        this_01 = UserInfo.Instance;
        this_02 = this_01.GetCollectionIdList();
        iStack_34 = this_02.Count;
        iStack_38 = this.DMAGKFGCFJI;
        pSVar2 = UtilityClass.StrFormat_2("{0} {1} / {2}", pSVar2, iStack_34, iStack_38);
        this_03.text = pSVar2;
        this.PNJMPHLMDFF.Set(true, true);
        this.ToggleSubCollectionNormal();
        return;
    }

    public void ToggleMainStory()
    {
        bool bVar1;
        int NFCBLLCLGHM;
        TableManager this_00;
        List<CollectionStoryStr> this_01;
        UI_UPGridReuse this_02;
        GameObject pGVar2;

        pGVar2 = this.HGKCNBAACHD;
        bVar1 = this.CPHLOBGEBBM.value;
        UtilityClass.SetActiveSafe(pGVar2, bVar1);
        pGVar2 = this.EOFPHHBGELK.gameObject;
        bVar1 = this.CPHLOBGEBBM.value;
        UtilityClass.SetActiveSafe(pGVar2, bVar1);
        bVar1 = this.CPHLOBGEBBM.value;
        if (!(bVar1))
        {
            return;
        }
        this_02 = this.BIFAPPAAONJ;
        this_00 = TableManager.Instance;
        this_01 = this_00.GetCollectionStoryList();
        NFCBLLCLGHM = this_01.Count;
        this_02.UpdateSlotDatas(NFCBLLCLGHM);
        return;
    }

    public void ToggleSubCollectionNormal()
    {
        bool bVar1;
        GameObject pGVar2;
        bool[] pBVar4;

        pGVar2 = this.HHCJEDBPLPP.gameObject;
        bVar1 = this.PNJMPHLMDFF.value;
        UtilityClass.SetActiveSafe(pGVar2, bVar1);
        pGVar2 = this.BEOPHDJJDNN.gameObject;
        bVar1 = this.PELAAIGGJKF.value;
        UtilityClass.SetActiveSafe(pGVar2, bVar1);
        bVar1 = this.PNJMPHLMDFF.value;
        if (!(bVar1))
        {
            return;
        }
        pBVar4 = this.mIsLoaded;
        if ((pBVar4[0]) != (false))
        {
            this.HHCJEDBPLPP.ResetPosition();
            return;
        }
        this.SetNormalScroll();
        return;
    }


    public void ToggleSubCollectionAwaken()
    {
        bool bVar1;
        GameObject pGVar2;
        bool[] pBVar4;

        pGVar2 = this.BEOPHDJJDNN.gameObject;
        bVar1 = this.PELAAIGGJKF.value;
        UtilityClass.SetActiveSafe(pGVar2, bVar1);
        pGVar2 = this.HHCJEDBPLPP.gameObject;
        bVar1 = this.PNJMPHLMDFF.value;
        UtilityClass.SetActiveSafe(pGVar2, bVar1);
        bVar1 = this.PELAAIGGJKF.value;
        if (!(bVar1))
        {
            return;
        }
        pBVar4 = this.mIsLoaded;
        if ((pBVar4[1]) != (false))
        {
            this.BEOPHDJJDNN.ResetPosition();
            return;
        }
        this.SetAwakenScroll();
        return;
    }

    public GameObject GetValkyrie()
    {
        return this.mGoValkyrie;
    }

    public UI_Collection()
    {
        GameObject[] pGVar1;
        bool[] pBVar2;
        Dictionary<int, Dictionary<GameDefine.ECHAR_ATTACK_RANGE_TYPE, List<GameDefine.CharacterTableStr>>> pDVar3;
        int[] pIVar4;
        Dictionary<eCHARTYPE, int> this_00;
        pGVar1 = new GameObject[2];
        this.CHDCPFMHMPI = pGVar1;
        pBVar2 = new bool[2];
        this.mIsLoaded = pBVar2;
        pDVar3 = new();
        this.OCCEDKJKDOM = pDVar3;
        pDVar3 = new();
        this.NBKJBMNCKAE = pDVar3;
        pDVar3 = new();
        this.JHAOOBIPIOI = pDVar3;
        pIVar4 = new int[9];
        this.IFINEAFJGOD = pIVar4;
        this_00 = new();
        this.FNGEFONEJJK = this_00;
    }

    public override void BeginTutorial()
    {
        bool bVar1;
        UIScrollView x;

        x = this.HHCJEDBPLPP;
        bVar1 = x != null;
        if (bVar1)
        {
            this.HHCJEDBPLPP.enabled = false;
            return;
        }
        return;
    }

    public override void EndTutorial()
    {
        bool bVar1;
        UIScrollView x;

        x = this.HHCJEDBPLPP;
        bVar1 = x != null;
        if (bVar1)
        {
            this.HHCJEDBPLPP.enabled = true;
            return;
        }
        return;
    }

    public void AddCollectionGroupAwaken()
    {
        int FODBNBLMMHD;
        UI_CollectionGroupSlot this_00;
        Transform pTVar1;
        Transform value;
        string value_00;
        GameObject BGPFPBHEKJL;
        Dictionary<ECHAR_ATTACK_RANGE_TYPE, List<CharacterTableStr>> LKOBEGMOCCD;
        UIManager this_01;
        GameObject pUVar3;
        int[] pIVar4;

        pUVar3 = this.IOPEGDNDNMM;
        pUVar3 = Instantiate<GameObject>(pUVar3);
        this_00 = pUVar3.AddComponent<UI_CollectionGroupSlot>();
        pTVar1 = this_00.transform;
        value = this.ELKPCJPKPAM.transform;
        pTVar1.parent = value;
        pTVar1 = this_00.transform;
        var value_01 = Vector3.one;
        pTVar1.localScale = value_01;
        value_00 = UtilityClass.StrFormat("item_{0}", 1);
        if ((this_00) != (null))
        {
            this_00.name = value_00;
            BGPFPBHEKJL = this_00.gameObject;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
            LKOBEGMOCCD = this.OCCEDKJKDOM[7];
            pIVar4 = this.IFINEAFJGOD;
            FODBNBLMMHD = pIVar4[7];
            this_01 = UIManager.Instance;
            var VVar7 = this_01.GetFullScreenSize();
            this_00.SetData(6, true, LKOBEGMOCCD, FODBNBLMMHD, (int)VVar7.x);
            return;
        }
    }

    public void AddCollectionGroupAwakenLegendBorn()
    {
        bool bVar1;
        int FODBNBLMMHD;
        UI_CollectionGroupSlot this_00;
        Transform pTVar2;
        Transform value;
        string value_00;
        GameObject pGVar3;
        Dictionary<ECHAR_ATTACK_RANGE_TYPE, List<CharacterTableStr>> LKOBEGMOCCD;
        UIManager this_01;
        GameObject pUVar4;

        pUVar4 = this.JDIODFEIBGN;
        pUVar4 = GameObject.Instantiate<GameObject>(pUVar4);
        this_00 = pUVar4.AddComponent<UI_CollectionGroupSlot>();
        pTVar2 = this_00.transform;
        value = this.ELKPCJPKPAM.transform;
        pTVar2.parent = value;
        pTVar2 = this_00.transform;
        var value_01 = Vector3.one;
        pTVar2.localScale = value_01;
        value_00 = UtilityClass.StrFormat("item_{0}", 0);
        this_00.name = value_00;
        bVar1 = this.JHAOOBIPIOI.ContainsKey(8);
        if (bVar1)
        {
            pGVar3 = this_00.gameObject;
            UtilityClass.SetActiveSafe(pGVar3, true);
            LKOBEGMOCCD = this.JHAOOBIPIOI[8];
            FODBNBLMMHD = this.FNGEFONEJJK[0];
            this_01 = UIManager.Instance;
            var VVar7 = this_01.GetFullScreenSize();
            this_00.SetData(6, true, LKOBEGMOCCD, FODBNBLMMHD, (int)VVar7.x);
        }
        else
        {
            LogClass.DebugLog("there are no characters AwakenlegendBorn", LogClass.EDEBUG_CATEGORY.DEBUG_NONE, 0, null);
            pGVar3 = this_00.gameObject;
            UtilityClass.SetActiveSafe(pGVar3, false);
        }
        return;
    }

    public void AddCollectionGroupLegendBorn()
    {
        bool LNENGBAHBKI;
        int FODBNBLMMHD;
        UI_CollectionGroupSlot this_00;
        Transform pTVar1;
        Transform value;
        string value_00;
        GameObject BGPFPBHEKJL;
        Dictionary<ECHAR_ATTACK_RANGE_TYPE, List<CharacterTableStr>> LKOBEGMOCCD;
        UIManager this_01;
        GameObject pUVar2;

        pUVar2 = this.JDIODFEIBGN;
        pUVar2 = GameObject.Instantiate<GameObject>(pUVar2);
        this_00 = pUVar2.AddComponent<UI_CollectionGroupSlot>();
        pTVar1 = this_00.transform;
        value = this.EBLNGMJMAPF.transform;
        pTVar1.parent = value;
        pTVar1 = this_00.transform;
        var value_01 = Vector3.one;
        pTVar1.localScale = value_01;
        value_00 = UtilityClass.StrFormat("item_{0}", 0);
        this_00.name = value_00;
        LNENGBAHBKI = this.NBKJBMNCKAE.ContainsKey(5);
        BGPFPBHEKJL = this_00.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, LNENGBAHBKI);
        if (LNENGBAHBKI)
        {
            LKOBEGMOCCD = this.NBKJBMNCKAE[5];
            FODBNBLMMHD = this.FNGEFONEJJK[eCHARTYPE.LEGEND_NORMAL];
            this_01 = UIManager.Instance;
            var VVar5 = this_01.GetFullScreenSize();
            this_00.SetData(5, false, LKOBEGMOCCD, FODBNBLMMHD, (int)VVar5.x);
        }
        return;
    }

    public void AddCollectionGroupNormal(int FGNBLEPEEJI)
    {
        int FODBNBLMMHD;
        int key;
        bool LNENGBAHBKI;
        UI_CollectionGroupSlot this_00;
        Transform pTVar1;
        Transform value;
        string value_00;
        GameObject BGPFPBHEKJL;
        Dictionary<ECHAR_ATTACK_RANGE_TYPE, List<CharacterTableStr>> LKOBEGMOCCD;
        UIManager this_01;
        GameObject pUVar3;
        int[] pIVar4;

        pUVar3 = this.JDIODFEIBGN;
        pUVar3 = GameObject.Instantiate<GameObject>(pUVar3);
        this_00 = pUVar3.AddComponent<UI_CollectionGroupSlot>();
        pTVar1 = this_00.transform;
        value = this.EBLNGMJMAPF.transform;
        pTVar1.parent = value;
        pTVar1 = this_00.transform;
        var value_01 = Vector3.one;
        pTVar1.localScale = value_01;
        value_00 = UtilityClass.StrFormat("item_{0}", (FGNBLEPEEJI) + (1));
        this_00.name = value_00;
        key = (6) - (FGNBLEPEEJI);
        LNENGBAHBKI = this.OCCEDKJKDOM.ContainsKey(key);
        BGPFPBHEKJL = this_00.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, LNENGBAHBKI);
        if (LNENGBAHBKI)
        {
            LKOBEGMOCCD = this.OCCEDKJKDOM[key];
            pIVar4 = this.IFINEAFJGOD;
            FODBNBLMMHD = pIVar4[key];
            this_01 = UIManager.Instance;
            var VVar7 = this_01.GetFullScreenSize();
            this_00.SetData(key, false, LKOBEGMOCCD, FODBNBLMMHD, (int)VVar7.x);
        }
        return;
    }
}