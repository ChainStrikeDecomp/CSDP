using static UI_ChatBar;
using System.Collections.Generic;
using UnityEngine;
using Goto;
using System;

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
        pTVar3 = pUVar4.transform;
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
        pTVar3 = pUVar4.transform;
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
        MKIHBKGJBNC = new UI_TopInfo.eGOODS[1];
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

    private void InitStorySlots(GameObject KPABBBGBLAP, int FGNBLEPEEJI)
    {

    }

    private void SetState(eSTATE IINBFAGPPKF)
    {
        throw new NotImplementedException();
    }

    private void SetAwakenScroll()
    {
        throw new NotImplementedException();
    }

    private void SetNormalScroll()
    {
        throw new NotImplementedException();
    }

    private void SetBadge()
    {
        throw new NotImplementedException();
    }

    private void CreateCharDic()
    {
        throw new NotImplementedException();
    }

    public void ClickBack()
    {
        throw new NotImplementedException();
    }

    public void ToggleMainCollection()
    {
        throw new NotImplementedException();
    }

    public void ToggleMainStory()
    {
        throw new NotImplementedException();
    }

    public void ToggleSubCollectionNormal()
    {
        throw new NotImplementedException();
    }

    public void ToggleSubCollectionAwaken()
    {
        throw new NotImplementedException();
    }

    internal GameObject GetValkyrie()
    {
        throw new NotImplementedException();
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


}