using System;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

[CanBack]
public class UI_Popup_Continue : BaseSubUI
{
    private Action PBJJCCDEKAH;
    private Action AOJIPIEIDIH;

    public void Init(Action LHFHDHKKOFP, Action PHCICFGOOAF)
    {
        bool bVar1;
        UIPlayTween pUVar2;
        Transform pTVar3;
        UILabel pUVar5;
        TableManager pTVar6;
        string pSVar7;
        GameInfo pGVar8;
        UI_Battle pUVar10;
        UIManager this_00;
        UICamera this_01;
        GameObject this_02;
        SaveData_RepeatOption GVar12;
        ChapterStr GStack_170;
        ChapterStr GStack_e8;
        int local_58;
        int local_54;

        this.PBJJCCDEKAH = LHFHDHKKOFP;
        this.AOJIPIEIDIH = PHCICFGOOAF;
        pUVar2 = this.GetComponent<UIPlayTween>();
        pUVar2.Play(true);
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Background/Button_No");
        var pUVar2_1 = pTVar3.GetComponent<UIButton>();
        EventDelegate.Set(pUVar2_1.onClick, ClickNo);
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Background/Button_No/Label_No");
        pUVar5 = pTVar3.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar7 = pTVar6.GetDescription("common0012");
        pUVar5.text = pSVar7;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Background/Button_Yes");
        pUVar2_1 = pTVar3.GetComponent<UIButton>();
        EventDelegate.Set(pUVar2_1.onClick, ClickYes);
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Background/Button_Yes/Label_Yes");
        pUVar5 = pTVar3.GetComponent<UILabel>();
        pGVar8 = GameInfo.Instance;
        GStack_e8 = pGVar8.CurrentChapter;
        local_54 = GStack_e8.mContinuePrice;
        pSVar7 = UtilityClass.StrFormat("X {0}", local_54);
        pUVar5.text = pSVar7;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Background/Title/Label_Title");
        pUVar5 = pTVar3.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar7 = pTVar6.GetDescription("common0003");
        pUVar5.text = pSVar7;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Background/Label_Contents");
        pUVar5 = pTVar3.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar7 = pTVar6.GetDescription("battleresult_0042");
        pUVar5.text = pSVar7;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Background/SubContents/Label_SubContents");
        pUVar5 = pTVar3.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar7 = pTVar6.GetDescription("battleresult_0043");
        pGVar8 = GameInfo.Instance;
        GStack_170 = pGVar8.CurrentChapter;
        local_58 = GStack_170.mcontinueAddTurn;
        pSVar7 = UtilityClass.StrFormat(pSVar7, local_58);
        pUVar5.text = pSVar7;
        pUVar10 = UI_Battle.Instance;
        bVar1 = pUVar10.GetActive_RepeatBattle();
        if (bVar1)
        {
            pGVar8 = GameInfo.Instance;
            GVar12 = pGVar8.LoadRepeatOption();
            if (GVar12.mIgnoreDepeat != false)
            {
                this.ClickNo();
                this_00 = UIManager.Instance;
                this_01 = this_00.mUiCamera;
                this_02 = this_01.gameObject;
                this_02.SetActive(true);
                return;
            }
        }
        pUVar10 = UI_Battle.Instance;
        pUVar10.TurnOff_RepeatBattle();
        this_00 = UIManager.Instance;
        this_01 = this_00.mUiCamera;
        this_02 = this_01.gameObject;
        this_02.SetActive(true);
        return;
    }

    public void ClickNo()
    {
        UIManager this_00;

        if ((this.AOJIPIEIDIH) != (null))
        {
            this.AOJIPIEIDIH.Invoke();
        }
        this_00 = UIManager.Instance;
        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Continue);
        return;
    }

    public void ClickYes()
    {
        if ((this.PBJJCCDEKAH) != (null))
        {
            this.PBJJCCDEKAH.Invoke();
            return;
        }
        return;
    }

    public override void CustomBackFunction()
    {
        base.CustomBackFunction();
        this.ClickNo();
        return;
    }
}