using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

[CanBack]
public class UI_Cronous_RewardPopup : BaseSubUI
{
    private Transform JJMOAMBLDHO;
    private UI_UPGridReuse OKANNJAGFLH;
    private List<GameDefine.StageStr> JDDKHGAKNBH;
    private List<int> HBFNAKELNKK;
    private int MIDMDJCCFDC;

    public override void Awake()
    {
        Transform pTVar1;
        UI_UPGridReuse pUVar2;
        UILabel pUVar3;
        TableManager pTVar4;
        string pSVar5;
        List<EventDelegate> GKMEFHBPPKM;

        pTVar1 = this.transform;
        this.JJMOAMBLDHO = pTVar1;
        base.Awake();
        pTVar1 = this.JJMOAMBLDHO.Find("Btn_Exit");
        var pUVar2_00 = pTVar1.GetComponent<UIButton>();
        GKMEFHBPPKM = pUVar2_00.onClick;
        EventDelegate.Add(GKMEFHBPPKM, this.ClickBack);
        pTVar1 = this.JJMOAMBLDHO.Find("Group_List_Info/Scroll View/Grid");
        pUVar2 = pTVar1.GetComponent<UI_UPGridReuse>();
        this.OKANNJAGFLH = pUVar2;
        pUVar2.InitSlots<UI_Cronous_RewardPopupSlot>(this.InitSlot);
        pTVar1 = this.JJMOAMBLDHO.Find("Label_Title");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("cronous_tower_txt_06");
        pUVar3.text = pSVar5;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_Info_top/Text01");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("cronous_tower_txt_11");
        pUVar3.text = pSVar5;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_Info_top/Text02");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("cronous_tower_txt_12");
        pUVar3.text = pSVar5;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_Info_top/Text03");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("cronous_tower_txt_13");
        pUVar3.text = pSVar5;
        return;
    }

    public void Start()
    {
        CRONUS_GRADE GVar2;
        int iVar3;
        UIManager this_00;
        UI_Cronous this_01;
        TableManager pTVar4;
        GameInfo this_02;
        List<StageStr> this_03;
        int index;
        int item;
        List<int> this_04;
        CronustowerStr GStack_188;
        StageStr GStack_158;

        this_00 = UIManager.Instance;
        this_01 = this_00.GetCurrentMainUI() as UI_Cronous;
        GVar2 = this_01.CurrentGrade;
        this.MIDMDJCCFDC = (int)GVar2;
        this.JDDKHGAKNBH.Clear();
        this.HBFNAKELNKK.Clear();
        pTVar4 = TableManager.Instance;
        this_02 = GameInfo.Instance;
        if ((this_02) != (null))
        {
            var GStack_158_00 = this_02.mCronusSeasonInfo;
            this_03 = pTVar4.GetCronousAllStageList(GStack_158_00.mSeason, this.MIDMDJCCFDC);
            this.JDDKHGAKNBH = this_03;
            index = 0;
            item = 0;
            while (true)
            {
                iVar3 = this_03.Count;
                if ((iVar3) <= (index))
                {
                    this.SetScroll();
                    return;
                }
                pTVar4 = TableManager.Instance;
                GStack_158 = this.JDDKHGAKNBH[index];
                GStack_188 = pTVar4.GetCronustowerInfo(GStack_158.mID);
                this_04 = this.HBFNAKELNKK;
                if ((this_04) == (null))
                {
                    break;
                }
                if ((GStack_188.mIsHidden) == (1))
                {
                    this_04.Add(item);
                    item = (item) + (1);
                }
                else
                {
                    this_04.Add((index) - (item));
                }
                this_03 = this.JDDKHGAKNBH;
                index = (index) + (1);
            }
        }
    }


    public override void CustomBackFunction()
    {
        base.CustomBackFunction();
        this.ClickBack();
        return;
    }

    public UI_Cronous_RewardPopup()
    {
        List<StageStr> this_00;
        List<int> this_01;

        this_00 = new();
        this.JDDKHGAKNBH = this_00;
        this_01 = new();
        this.HBFNAKELNKK = this_01;
        return;
    }

    public void ClickBack()
    {
        bool bVar2;
        UIManager pUVar3;
        UI_Cronous this_00;

        pUVar3 = UIManager.Instance;
        this_00 = pUVar3.GetCurrentMainUI() as UI_Cronous;
        bVar2 = this_00 != null;
        if (bVar2)
        {
            this_00.SetParticleObjects(true);
        }
        pUVar3 = UIManager.Instance;
        if ((pUVar3) != (null))
        {
            pUVar3.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip);
            pUVar3 = UIManager.Instance;
            if ((pUVar3) != (null))
            {
                pUVar3.DeleteSubUI(UIManager.eSUB_UI.UI_Cronous_RewardPopup);
                return;
            }
        }
    }

    public void InitSlot(GameObject KPABBBGBLAP, int FGNBLEPEEJI)
    {
        int NHOHPAGAILN;
        UI_Cronous_RewardPopupSlot this_00;
        StageStr GStack_230;
        StageStr GStack_138;

        this_00 = KPABBBGBLAP.GetComponent<UI_Cronous_RewardPopupSlot>();
        GStack_138 = this.JDDKHGAKNBH[FGNBLEPEEJI];
        NHOHPAGAILN = this.HBFNAKELNKK[FGNBLEPEEJI];
        GStack_230 = GStack_138;
        this_00.SetData(GStack_230, NHOHPAGAILN);
        return;
    }

    public void SetScroll()
    {
        int iVar1;
        GameInfo pPVar2;
        GameInfo this_00;
        UI_UPGridReuse this_01;
        List<CronusHiddenStageObj> pLVar4;
        CronusRecordObj GStack_70;

        this_01 = this.OKANNJAGFLH;
        iVar1 = this.JDDKHGAKNBH.Count;
        this_01.UpdateSlotDatas(iVar1);
        pPVar2 = GameInfo.Instance;
        pLVar4 = pPVar2.mCronusHiddenStageList;
        pLVar4 = pLVar4.FindAll((CronusHiddenStageObj LGMPNDOONNL) =>
        {
            return (LGMPNDOONNL.mState) != (0);
        });
        this_00 = GameInfo.Instance;
        GStack_70 = this_00.GetCronusRecordData(this.MIDMDJCCFDC);
        iVar1 = pLVar4.Count;
        this.OKANNJAGFLH.SetPosition((iVar1) + (GStack_70.mCurrentFloor), false);
        return;
    }
}