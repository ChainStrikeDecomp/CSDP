using System;
using System.Collections.Generic;
using UnityEngine;

public class UI_QuestAchievement_TimeLimited : MonoBehaviour
{
    private Transform LOOBBJGDEEF;
    public UIPanel DIPAEFNKOJG;
    private UILabel INEJCLDLMMF;
    public UI_UPGridReuse OKANNJAGFLH;
    public List<GameDefine.QuestAchievementObj> IENANJHPMPM;

    public void Awake()
    {
        Transform pTVar1;
        UIPanel pUVar2;
        UI_UPGridReuse this_00;
        UILabel pUVar3;

        pTVar1 = this.transform;
        this.LOOBBJGDEEF = pTVar1;
        pUVar2 = this.GetComponentInChildren<UIPanel>();
        this.DIPAEFNKOJG = pUVar2;
        pTVar1 = this.LOOBBJGDEEF.Find("Scroll View/Grid");
        this_00 = pTVar1.GetComponent<UI_UPGridReuse>();
        this.OKANNJAGFLH = this_00;
        this_00.InitSlots<UI_QuestAchievement_TimeLimited_Slot>(this.InitSlot_TimeLimited);
        pTVar1 = this.LOOBBJGDEEF.Find("Remain_Time/Label");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.INEJCLDLMMF = pUVar3;
        return;
    }

    public void InitSlot_TimeLimited(GameObject KPABBBGBLAP, int FGNBLEPEEJI)
    {
        bool bVar1;
        UI_QuestAchievement_TimeLimited_Slot this_00;

        this_00 = KPABBBGBLAP.GetComponent<UI_QuestAchievement_TimeLimited_Slot>();
        bVar1 = this_00 != null;
        if (bVar1)
        {
            var auStack_58 = this.IENANJHPMPM[FGNBLEPEEJI];
            var auStack_80 = auStack_58;
            this_00.SetData(auStack_80);
        }
        return;
    }

    public void SetVisible(bool EHBAEIFKANF)
    {
        GameObject BGPFPBHEKJL;
        BGPFPBHEKJL = this.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, EHBAEIFKANF);
        if (EHBAEIFKANF)
        {
            Inlined.FUN_01d55b14(this);
            return;
        }
        return;
    }

    public void UpdateRemainText()
    {
        DateTime d2;
        int iVar5;
        DateTime d1;
        TableManager pTVar6;
        string pSVar7;
        TimeSpan TStack_38;
        DateTime DStack_28;
        int IPJKHGDPJFJ;

        DStack_28 = ServerTimeInfo.GetServerCurrentTime(true);
        Inlined.FUN_013a3cc0(out var uStack_48, DStack_28.Year, DStack_28.Month, DStack_28.Day, 0, 0, 0);
        var uStack_40 = uStack_48;
        d1 = Inlined.FUN_013a4758(1.0, uStack_40);
        d2 = DStack_28;
        TStack_38 = d1 - d2;
        iVar5 = Inlined.FUN_00fafb78(TStack_38);
        if ((iVar5) < (1))
        {
            pTVar6 = TableManager.Instance;
            pSVar7 = pTVar6.GetDescription("achievement_txt_0002");
            IPJKHGDPJFJ = 1;
        }
        else
        {
            pTVar6 = TableManager.Instance;
            pSVar7 = pTVar6.GetDescription("achievement_txt_0001");
            IPJKHGDPJFJ = iVar5;
        }
        pSVar7 = UtilityClass.StrFormat(pSVar7, IPJKHGDPJFJ);
        if ((this.INEJCLDLMMF) != (null))
        {
            this.INEJCLDLMMF.text = pSVar7;
            return;
        }
    }

    public void UpdateContents()
    {
        this.SetVisible(true);
        return;
    }
}