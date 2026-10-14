using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

[CanBack]
public class UI_Dungeon_Awaken_RewardPopup : BaseSubUI
{
    private Transform JJMOAMBLDHO;
    private UILabel[] DDNLDGNMECP;
    private UISprite[] BCLALINODKO;
    private UILabel[] GDCFBNFIOJP;
    private UIEventTrigger[] FNMCEJAGEGL;
    private Transform[] CMOMDPDGBGL;

    public override void Awake()
    {
        int iVar1;
        Transform pTVar2;
        UILabel[] pUVar3;
        UILabel pUVar4;
        UISprite[] pUVar7;
        UISprite pUVar8;
        UIEventTrigger[] pUVar9;
        UIEventTrigger pUVar10;
        Transform[] pTVar11;
        UIButton pUVar12;
        TableManager pTVar13;
        List<StageStr> this_01;
        List<RewardTableStr> this_02;
        GameObject BGPFPBHEKJL;
        string pSVar14;
        List<EventDelegate> GKMEFHBPPKM;
        int index;

        base.Awake();
        pTVar2 = this.transform;
        this.JJMOAMBLDHO = pTVar2;
        pUVar3 = new UILabel[3];
        pTVar2 = this.JJMOAMBLDHO.Find("Group_List_Info/Grid/In_List_0/Bar/Left_bg/Label_Name");
        pUVar4 = pTVar2.GetComponent<UILabel>();
        pUVar3[0] = pUVar4;
        pTVar2 = this.JJMOAMBLDHO.Find("Group_List_Info/Grid/In_List_1/Bar/Left_bg/Label_Name");
        pUVar4 = pTVar2.GetComponent<UILabel>();
        pUVar3[1] = pUVar4;
        pTVar2 = this.JJMOAMBLDHO.Find("Group_List_Info/Grid/In_List_2/Bar/Left_bg/Label_Name");
        pUVar4 = pTVar2.GetComponent<UILabel>();
        pUVar3[2] = pUVar4;
        this.DDNLDGNMECP = pUVar3;
        pUVar7 = new UISprite[3];
        pTVar2 = this.JJMOAMBLDHO.Find("Group_List_Info/Grid/In_List_0/Bar/Group_Reward/Reward_R/Item_Bg/Item");
        pUVar8 = pTVar2.GetComponent<UISprite>();
        pUVar7[0] = pUVar8;
        pTVar2 = this.JJMOAMBLDHO.Find("Group_List_Info/Grid/In_List_1/Bar/Group_Reward/Reward_R/Item_Bg/Item");
        pUVar8 = pTVar2.GetComponent<UISprite>();
        pUVar7[1] = pUVar8;
        pTVar2 = this.JJMOAMBLDHO.Find("Group_List_Info/Grid/In_List_2/Bar/Group_Reward/Reward_R/Item_Bg/Item");
        pUVar8 = pTVar2.GetComponent<UISprite>();
        pUVar7[2] = pUVar8;
        this.BCLALINODKO = pUVar7;
        pUVar3 = new UILabel[3];
        pTVar2 = this.JJMOAMBLDHO.Find("Group_List_Info/Grid/In_List_0/Bar/Group_Reward/Reward_R/Item_Bg/Label_Num");
        pUVar4 = pTVar2.GetComponent<UILabel>();
        pUVar3[0] = pUVar4;
        pTVar2 = this.JJMOAMBLDHO.Find("Group_List_Info/Grid/In_List_1/Bar/Group_Reward/Reward_R/Item_Bg/Label_Num");
        pUVar4 = pTVar2.GetComponent<UILabel>();
        pUVar3[1] = pUVar4;
        pTVar2 = this.JJMOAMBLDHO.Find("Group_List_Info/Grid/In_List_2/Bar/Group_Reward/Reward_R/Item_Bg/Label_Num");
        pUVar4 = pTVar2.GetComponent<UILabel>();
        pUVar3[2] = pUVar4;
        this.GDCFBNFIOJP = pUVar3;
        pUVar9 = new UIEventTrigger[3];
        pTVar2 = this.JJMOAMBLDHO.Find("Group_List_Info/Grid/In_List_0/Bar/Group_Reward/Reward_R");
        pUVar10 = pTVar2.GetComponent<UIEventTrigger>();
        pUVar9[0] = pUVar10;
        pTVar2 = this.JJMOAMBLDHO.Find("Group_List_Info/Grid/In_List_1/Bar/Group_Reward/Reward_R");
        pUVar10 = pTVar2.GetComponent<UIEventTrigger>();
        pUVar9[1] = pUVar10;
        pTVar2 = this.JJMOAMBLDHO.Find("Group_List_Info/Grid/In_List_2/Bar/Group_Reward/Reward_R");
        pUVar10 = pTVar2.GetComponent<UIEventTrigger>();
        pUVar9[2] = pUVar10;
        this.FNMCEJAGEGL = pUVar9;
        pTVar11 = new Transform[3];
        pTVar2 = this.JJMOAMBLDHO.Find("Group_List_Info/Grid/In_List_0/Bar/Group_Reward/Reward_R/Tooltip_Position");
        pTVar11[0] = pTVar2;
        pTVar2 = this.JJMOAMBLDHO.Find("Group_List_Info/Grid/In_List_1/Bar/Group_Reward/Reward_R/Tooltip_Position");
        pTVar11[1] = pTVar2;
        pTVar2 = this.JJMOAMBLDHO.Find("Group_List_Info/Grid/In_List_2/Bar/Group_Reward/Reward_R/Tooltip_Position");
        pTVar11[2] = pTVar2;
        this.CMOMDPDGBGL = pTVar11;
        pTVar2 = this.JJMOAMBLDHO.Find("Btn_Exit");
        pUVar12 = pTVar2.GetComponent<UIButton>();
        GKMEFHBPPKM = pUVar12.onClick;
        EventDelegate.Set(GKMEFHBPPKM, this.ClickBack);
        pTVar13 = TableManager.Instance;
        var GStack_158 = pTVar13.GetChapter(ChapterType.Awaken_Material, ChapterIndex.None, ComplexType.NONE);
        pTVar13 = TableManager.Instance;
        this_01 = pTVar13.GetStageList(GStack_158.mID);
        index = 0;
        while (true)
        {
            iVar1 = this_01.Count;
            if ((iVar1) <= (index))
            {
                break;
            }
            pUVar3 = this.DDNLDGNMECP;
            pUVar4 = pUVar3[index];
            var GStack_158_00 = this_01[index];
            pUVar4.text = GStack_158_00.mStage_NameStr;
            pTVar13 = TableManager.Instance;
            var GStack_250 = this_01[index];
            this_02 = pTVar13.GetRewardTable(GStack_250.mAdditional_reward_1);
            iVar1 = this_02.Count;
            if ((iVar1) < (1))
            {
                pUVar7 = this.BCLALINODKO;
                BGPFPBHEKJL = pUVar7[index].gameObject;
                UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
                pUVar3 = this.GDCFBNFIOJP;
                pUVar3[index].text = string.Empty;
            }
            else
            {
                var GStack_158_01 = this_02[0];
                this.SetRewardIcon(GStack_158_01, index);
            }
            index = (index) + (1);
        }
        pTVar2 = this.JJMOAMBLDHO.Find("Label_Title");
        pUVar4 = pTVar2.GetComponent<UILabel>();
        pTVar13 = TableManager.Instance;
        pSVar14 = pTVar13.GetDescription("cronous_tower_txt_06");
        pUVar4.text = pSVar14;
        pTVar2 = this.JJMOAMBLDHO.Find("Group_Info_top/Text01");
        pUVar4 = pTVar2.GetComponent<UILabel>();
        pTVar13 = TableManager.Instance;
        pSVar14 = pTVar13.GetDescription("dungeon_popup_txt_06");
        pUVar4.text = pSVar14;
        if ((this.JJMOAMBLDHO) != (null))
        {
            pTVar2 = this.JJMOAMBLDHO.Find("Group_Info_top/Text02");
            pUVar4 = pTVar2.GetComponent<UILabel>();
            pTVar13 = TableManager.Instance;
            if ((pTVar13) != (null))
            {
                pSVar14 = pTVar13.GetDescription("dungeon_popup_txt_09");
                if ((pUVar4) != (null))
                {
                    pUVar4.text = pSVar14;
                    return;
                }
            }
        }
    }

    public override void CustomBackFunction()
    {
        base.CustomBackFunction();
        this.ClickBack();
        return;
    }

    public void ClickBack()
    {
        UIManager pUVar2;
        UI_Dungeon_Awaken this_00;

        pUVar2 = UIManager.Instance;
        this_00 = pUVar2.GetCurrentMainUI() as UI_Dungeon_Awaken;
        this_00.SetActiveFx(true, false);
        pUVar2 = UIManager.Instance;
        if ((pUVar2) != (null))
        {
            pUVar2.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip);
            pUVar2 = UIManager.Instance;
            if ((pUVar2) != (null))
            {
                pUVar2.DeleteSubUI(UIManager.eSUB_UI.UI_Dungeon_Awaken_RewardPopup);
                return;
            }
        }
    }

    public void SetRewardIcon(RewardTableStr IKBOLEAJEND, int IDMNGAEOCBB)
    {
        int BNIBFABJFMI;
        TableManager pTVar2;
        string LNENGBAHBKI;
        UIAtlas LNENGBAHBKI_00;
        UILabel[] pUVar6;
        UIEventTrigger[] pUVar7;
        List<EventDelegate> pLVar8;
        UISprite[] pUVar9;
        UISprite pUVar10;
        CharRscTableStr GStack_258;

        var tooltipTitle = string.Empty;
        var tooltipDesc = string.Empty;

        var uVar1 = IKBOLEAJEND.mType;
        if ((uVar1) == EGAME_GOODS_TYPE.EQUIPMENT)
        {
            pTVar2 = TableManager.Instance;
            var auStack_1d0 = pTVar2.GetEquipmentMainTable(IKBOLEAJEND.mRewardID);
            pUVar9 = this.BCLALINODKO;
            pUVar10 = pUVar9[IDMNGAEOCBB];
            UIUtilityClass.SetCommonRsc(pUVar10, auStack_1d0.mResource);
            tooltipTitle = auStack_1d0.mNameDesStr;
            tooltipDesc = auStack_1d0.mNameDesStr;
        }
        else if (uVar1 == EGAME_GOODS_TYPE.ITEM)
        {
            pTVar2 = TableManager.Instance;
            var auStack_1d0 = pTVar2.GetItemInfo(IKBOLEAJEND.mRewardID);
            pUVar9 = this.BCLALINODKO;
            pUVar10 = pUVar9[IDMNGAEOCBB];
            LNENGBAHBKI = UtilityClass.StrFormat("item_{0}", IKBOLEAJEND.mRewardID);
            pUVar10.spriteName = LNENGBAHBKI;
            tooltipTitle = auStack_1d0.mNameStr;
            tooltipDesc = auStack_1d0.mDescriptionStr;
        }
        else if (uVar1 == EGAME_GOODS_TYPE.CHAR)
        {
            pTVar2 = TableManager.Instance;
            var auStack_1d0 = pTVar2.GetCharacterTable(IKBOLEAJEND.mRewardID);
            var GStack_118 = auStack_1d0;
            pTVar2 = TableManager.Instance;
            BNIBFABJFMI = Inlined.FUN_01a25718(GStack_118);
            GStack_258 = pTVar2.GetCharResourceTable(BNIBFABJFMI);
            pUVar9 = this.BCLALINODKO;
            pUVar10 = pUVar9[IDMNGAEOCBB];
            UIUtilityClass.SetSprite(GStack_258.mPortraitSprite, pUVar10);
            tooltipTitle = GStack_118.mCharNameStr;
            tooltipDesc = GStack_118.mCharInfoStr;
        }
        else
        {
            pTVar2 = TableManager.Instance;
            var auStack_1d0 = pTVar2.GetGoodsTable(IKBOLEAJEND.mType);
            pTVar2 = TableManager.Instance;
            var GStack_258_00 = pTVar2.GetCommonRscInfo(auStack_1d0.mResourceID);
            pUVar9 = this.BCLALINODKO;
            pUVar10 = pUVar9[IDMNGAEOCBB];
            LNENGBAHBKI_00 = UIUtilityClass.LoadAtlas(GStack_258_00.mRsc1);
            pUVar10.atlas = LNENGBAHBKI_00;
            pUVar9 = this.BCLALINODKO;
            pUVar9[IDMNGAEOCBB].spriteName = GStack_258_00.mRsc1_Sprite;
            tooltipTitle = auStack_1d0.mNameDesStr;
            tooltipDesc = auStack_1d0.mDescriptionStr;
        }
        pUVar6 = this.GDCFBNFIOJP;
        pUVar6[IDMNGAEOCBB].text = string.Empty;
        var selectedIndex = IDMNGAEOCBB;
        pUVar7 = this.FNMCEJAGEGL;
        pLVar8 = pUVar7[selectedIndex].onPress;
        EventDelegate.Set(pLVar8, () =>
        {
            bool bVar2;
            UIManager pUVar3;
            UI_Popup_Material_Tooltip this_00;
            Transform[] pTVar5;

            pUVar3 = UIManager.Instance;
            this_00 = pUVar3.GetSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip) as UI_Popup_Material_Tooltip;
            bVar2 = this_00 == null;
            if (bVar2)
            {
                pUVar3 = UIManager.Instance;
                this_00 = pUVar3.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip) as UI_Popup_Material_Tooltip;
            }
            pTVar5 = this.CMOMDPDGBGL;
            this_00.Set_1(pTVar5[selectedIndex], tooltipTitle, tooltipDesc);
            return;
        });
        pUVar7 = this.FNMCEJAGEGL;
        EventDelegate.Set(pUVar7[selectedIndex].onDragOver, () =>
        {
            bool bVar2;
            UIManager pUVar3;
            UI_Popup_Material_Tooltip this_00;
            Transform[] pTVar5;

            pUVar3 = UIManager.Instance;
            this_00 = pUVar3.GetSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip) as UI_Popup_Material_Tooltip;
            bVar2 = this_00 == null;
            if (bVar2)
            {
                pUVar3 = UIManager.Instance;
                this_00 = pUVar3.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip) as UI_Popup_Material_Tooltip;
            }
            pTVar5 = this.CMOMDPDGBGL;
            this_00.Set_1(pTVar5[selectedIndex], tooltipTitle, tooltipDesc);
            return;
        });
        pUVar7 = this.FNMCEJAGEGL;
        pLVar8 = pUVar7[selectedIndex].onRelease;
        EventDelegate.Set(pLVar8, () =>
        {
            UIManager this_00;

            this_00 = UIManager.Instance;
            this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip);
            return;
        });
        pUVar7 = this.FNMCEJAGEGL;
        pLVar8 = pUVar7[selectedIndex].onDragOut;
        EventDelegate.Set(pLVar8, () =>
        {
            UIManager this_00;

            this_00 = UIManager.Instance;
            this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip);
            return;
        });
        return;
    }
}