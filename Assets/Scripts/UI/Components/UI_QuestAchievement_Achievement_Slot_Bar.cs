using Quest.Table;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static EventDelegate;
using static GameDefine;
using static UI_QuestAchievement_Achievement;

public class UI_QuestAchievement_Achievement_Slot_Bar : MonoBehaviour
{
    private Transform LOOBBJGDEEF;
    private GameObject EIHBECNPLHF;
    private UILabel BDAFAEPGEPM;
    private UILabel LODOKKEJMJI;
    private UISprite LFCAMMPEDPP;
    private UISprite PHLKOKIHKLC;
    private List<UI_QuestAchievement_Achievement_Slot> KPAGODBJIKO;
    private int IODODAEHJNM;
    private Action<int, bool> PEPGMIHFCOK;
    private bool _GLDFJKNIBNC_k__BackingField;

    public void Awake()
    {
        Transform pTVar1;
        UILabel pUVar2;
        UISprite pUVar3;
        GameObject BGPFPBHEKJL;
        UIButton pUVar4;
        List<EventDelegate> GKMEFHBPPKM;

        pTVar1 = this.transform;
        this.LOOBBJGDEEF = pTVar1;
        pTVar1 = pTVar1.Find("Bar/Label_Title");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.BDAFAEPGEPM = pUVar2;
        pUVar2.text = String.Empty;
        pTVar1 = this.LOOBBJGDEEF.Find("Bar/Label_Count");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.LODOKKEJMJI = pUVar2;
        pUVar2.text = String.Empty;
        pTVar1 = this.LOOBBJGDEEF.Find("Bar/Btn_Down/Background");
        pUVar3 = pTVar1.GetComponent<UISprite>();
        this.LFCAMMPEDPP = pUVar3;
        pUVar3.spriteName = "ui_quest_chapter_arrow_upper";
        pTVar1 = this.LOOBBJGDEEF.Find("Bar/Icon");
        pUVar3 = pTVar1.GetComponent<UISprite>();
        this.PHLKOKIHKLC = pUVar3;
        pUVar3.spriteName = "ui_quest_icon_a_1";
        pTVar1 = this.LOOBBJGDEEF.Find("Bar/Badge");
        BGPFPBHEKJL = pTVar1.gameObject;
        this.EIHBECNPLHF = BGPFPBHEKJL;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
        pTVar1 = this.LOOBBJGDEEF.Find("Bar");
        pUVar4 = pTVar1.GetComponent<UIButton>();
        GKMEFHBPPKM = pUVar4.onClick;
        EventDelegate.Set(GKMEFHBPPKM, this.OnClick);
        return;
    }


    public UI_QuestAchievement_Achievement_Slot_Bar()
    {
        List<UI_QuestAchievement_Achievement_Slot> this_00;

        this_00 = new();
        this.KPAGODBJIKO = this_00;
        return;
    }

    public void AddMember(UI_QuestAchievement_Achievement_Slot FPFPKMALOOM)
    {
        this.KPAGODBJIKO.Add(FPFPKMALOOM);
        return;
    }

    public void OnClick()
    {
        bool bVar1;

        bVar1 = this._GLDFJKNIBNC_k__BackingField;
        this._GLDFJKNIBNC_k__BackingField = !bVar1;
        this.PEPGMIHFCOK.Invoke(this.IODODAEHJNM, (bVar1) == (false));
        return;
    }

    public void SetData(int EIOFOHLMAKM, Action<int, bool> AKBKPOGCDII)
    {
        TableManager this_00;
        string LNENGBAHBKI;
        UILabel this_01;
        QuestAchievementSubjectStr GStack_58;

        this.IODODAEHJNM = EIOFOHLMAKM;
        this.PEPGMIHFCOK = AKBKPOGCDII;
        GStack_58 = Achievenment.GetSubjectByID(EIOFOHLMAKM);
        this_01 = this.BDAFAEPGEPM;
        this_00 = TableManager.Instance;
        LNENGBAHBKI = this_00.GetDescription(GStack_58.mSubjectTextID);
        this_01.text = LNENGBAHBKI;
        this.PHLKOKIHKLC.spriteName = GStack_58.mBarIconRsc;
        return;
    }

    public void SetGroupInfo()
    {
        bool bVar1;
        int iVar2;
        UI_QuestAchievement_Achievement_Slot pUVar3;
        string LNENGBAHBKI;
        int index;
        UILabel this_00;
        int iVar5;
        int iVar6;
        int iStack_58;
        int iStack_54;

        index = 0;
        iVar6 = 0;
        iVar5 = 0;
        while (true)
        {
            iVar2 = this.KPAGODBJIKO.Count;
            if ((iVar2) <= (index))
            {
                this_00 = this.LODOKKEJMJI;
                iStack_54 = iVar5;
                iStack_58 = this.KPAGODBJIKO.Count;
                LNENGBAHBKI = UtilityClass.StrFormat("{0}/{1}", iStack_54, iStack_58);
                this_00.text = LNENGBAHBKI;
                UtilityClass.SetActiveSafe(this.EIHBECNPLHF, (0) < (iVar6));
                return;
            }
            pUVar3 = this.KPAGODBJIKO[index];
            bVar1 = pUVar3.IsComplete;
            iVar5 = (iVar5) + (bVar1 ? 1 : 0);
            pUVar3 = this.KPAGODBJIKO[index];
            if ((pUVar3) == (null))
            {
                break;
            }
            bVar1 = pUVar3.IsClear;
            iVar6 = (iVar6) + (bVar1 ? 1 : 0);
            index = (index) + (1);
        }
    }

    public void SetExpend(bool LDBIJCFMPLJ)
    {
        string ppSVar1;
        int iVar2;
        UI_QuestAchievement_Achievement_Slot this_00;
        int index;

        this._GLDFJKNIBNC_k__BackingField = LDBIJCFMPLJ;
        ppSVar1 = "ui_quest_chapter_arrow_upper";
        if (!(LDBIJCFMPLJ))
        {
            ppSVar1 = "ui_quest_chapter_arrow_down";
        }
        this.LFCAMMPEDPP.spriteName = ppSVar1;
        index = 0;
        while (true)
        {
            iVar2 = this.KPAGODBJIKO.Count;
            if ((iVar2) <= (index))
            {
                return;
            }
            this_00 = this.KPAGODBJIKO[index];
            if ((this_00) == (null))
            {
                break;
            }
            this_00.Show((this._GLDFJKNIBNC_k__BackingField) != (false));
            index = (index) + (1);
        }
    }

    public void Refresh(GroupSubject ILIFILGDBCJ)
    {
        int iVar1;
        UI_QuestAchievement_Achievement_Slot this_00;
        int index;
        QuestArchievementStr GStack_f0;
        QuestArchievementStr GStack_a8;

        index = 0;
        while (true)
        {
            iVar1 = this.KPAGODBJIKO.Count;
            if ((iVar1) <= (index))
            {
                this.SetGroupInfo();
                return;
            }
            if ((ILIFILGDBCJ.mTableItems) == (null))
            {
                break;
            }
            iVar1 = ILIFILGDBCJ.mTableItems.Count;
            if ((index) < (iVar1))
            {
                this_00 = this.KPAGODBJIKO[index];
                GStack_a8 = ILIFILGDBCJ.mTableItems[index];
                GStack_f0 = GStack_a8;
                this_00.SetData(GStack_f0);
            }
            index = (index) + (1);
        }
    }
}