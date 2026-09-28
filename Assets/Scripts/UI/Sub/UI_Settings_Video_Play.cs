using System;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;

[CanBack]
public class UI_Settings_Video_Play : BaseSubUI
{
    public bool IsValidEndingButton
    {
        get
        {
            return GameInfo.Instance.IsClearedStage(0xbd, true);
        }
    }

    public override void Awake()
    {
        bool bVar1;
        Transform pTVar2;
        UILabel pUVar3;
        TableManager pTVar4;
        string pSVar5;
        UIButton pUVar6;
        List<EventDelegate> pLVar8;

        base.Awake();
        pTVar2 = this.LOOBBJGDEEF.Find("Title/Label_Title");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("video_replay01");
        pUVar3.text = pSVar5;
        pTVar2 = this.LOOBBJGDEEF.Find("Intro_Play/Icon/Label");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("video_replay03");
        pUVar3.text = pSVar5;
        pTVar2 = this.LOOBBJGDEEF.Find("Ending_Play/Icon/Label");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("video_replay04");
        pUVar3.text = pSVar5;
        pTVar2 = this.LOOBBJGDEEF.Find("Btn_Ok/Label");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("common0001");
        pUVar3.text = pSVar5;
        pTVar2 = this.LOOBBJGDEEF.Find("Intro_Play/Btn_Option");
        pUVar6 = pTVar2.GetComponent<UIButton>();
        pLVar8 = pUVar6.onClick;
        EventDelegate.Set(pLVar8, this.OnIntro);
        pTVar2 = this.LOOBBJGDEEF.Find("Ending_Play/Btn_Option");
        pUVar6 = pTVar2.GetComponent<UIButton>();
        pLVar8 = pUVar6.onClick;
        EventDelegate.Set(pLVar8, this.OnEnding);
        pTVar2 = this.LOOBBJGDEEF.Find("Btn_Ok");
        pUVar6 = pTVar2.GetComponent<UIButton>();
        pLVar8 = pUVar6.onClick;
        EventDelegate.Set(pLVar8, this.OnClose);
        pTVar2 = this.LOOBBJGDEEF.Find("Ending_Play/Btn_Option/Dim");
        bVar1 = this.IsValidEndingButton;
        UtilityClass.SetActiveSafe(pTVar2.gameObject, !bVar1);
        return;
    }

    public void OnClose()
    {
        UIManager this_00;

        this_00 = UIManager.Instance;
        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Settings_Video_Play);
        return;
    }

    public void OnEnding()
    {
        bool bVar3;
        UIManager pUVar4;
        UI_Video this_00;
        CommonMessageBox this_01;
        TableManager pTVar6;
        string pSVar7;
        string AHFAENKFOJE;
        string pSVar9;
        Vector2 VVar11;

        bVar3 = this.IsValidEndingButton;
        if (!(bVar3))
        {
            this_01 = CommonMessageBox.Instance;
            pTVar6 = TableManager.Instance;
            pSVar7 = pTVar6.GetDescription("video_replay06");
            pSVar9 = String.Empty;
            pTVar6 = TableManager.Instance;
            AHFAENKFOJE = pTVar6.GetDescription("common0003");
            this_01.ShowOk(pSVar7, pSVar9, AHFAENKFOJE, null);
            return;
        }
        pUVar4 = UIManager.Instance;
        VVar11 = pUVar4.GetFullScreenSize();
        pUVar4 = UIManager.Instance;
        this_00 = pUVar4.CreateSubUI(UIManager.eSUB_UI.UI_Video) as UI_Video;
        pSVar9 = "ending.mp4";
        pSVar7 = "ending";
        this_00.PlayVideo(pSVar9, pSVar7, true, (int)VVar11.x, (int)VVar11.y, () =>
        {
            UIManager this_00;
            SoundHelper.Play("bg_main", 0.0f);
            this_00 = UIManager.Instance;
            this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Video);
            return;
        });
        return;
    }

    public void OnIntro()
    {
        UIManager pUVar2;
        UI_Video this_01;
        float fVar5;
        float fVar6;
        Vector2 VVar7;

        pUVar2 = UIManager.Instance;
        VVar7 = pUVar2.GetFullScreenSize();
        var vecScreenSize = VVar7;
        pUVar2 = UIManager.Instance;
        this_01 = pUVar2.CreateSubUI(UIManager.eSUB_UI.UI_Video) as UI_Video;
        fVar5 = vecScreenSize.x;
        fVar6 = vecScreenSize.y;
        this_01.PlayVideo("intro_1.mp4", "intro_1", true, (int)fVar5, (int)fVar6, () =>
        {
            UIManager this_00;

            this_00 = UIManager.Instance;
            this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Video);
            Story.Manager.ShowDirect(1000, Story.Enum.MainType.ChapterStory, () =>
            {
                string NODFIHIECAB;
                string AIAGJMGMGMO;
                UIManager this_00;
                UI_Video this_01;
                float fVar5;
                float fVar6;

                this_00 = UIManager.Instance;
                this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Video) as UI_Video;
                fVar5 = vecScreenSize.x;
                fVar6 = vecScreenSize.y;
                AIAGJMGMGMO = "intro_2";
                NODFIHIECAB = "intro_2.mp4";
                this_01.PlayVideo(NODFIHIECAB, AIAGJMGMGMO, true, (int)fVar5, (int)fVar6, () =>
                {
                    UIManager this_00;
                    SoundHelper.Play("bg_main", 0.0f);
                    this_00 = UIManager.Instance;
                    this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Video);
                    return;
                });
                return;
            });
            return;
        });
        return;
    }
}