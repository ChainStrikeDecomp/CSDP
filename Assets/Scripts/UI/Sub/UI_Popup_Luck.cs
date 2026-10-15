using System;
using static GameDefine;

[CanBack]
public class UI_Popup_Luck : BaseSubUI
{
    public override void Awake()
    {
        base.Awake();

        var closeButton = this.transform.Find("Button_Exit").GetComponent<UIButton>();
        EventDelegate.Set(closeButton.onClick, this.ClickClose);

        var okButton = this.transform.Find("Button_OK").GetComponent<UIButton>();
        EventDelegate.Set(okButton.onClick, this.ClickClose);

        var rankLabel = this.transform.Find("Box/Label_SRank/Label_Count").GetComponent<UILabel>();
        var rankCount = 0;

        var totalChapters = TableManager.Instance.GetChapters(GameDefine.ChapterType.NormalBattle);
        foreach (var chapter in totalChapters)
        {
            foreach (var stage in TableManager.Instance.GetStageList(chapter.mID))
            {
                var stageClear = GameInfo.Instance.GetStageInProgress(stage.mID);
                if (stageClear.mRank == BattleRank.S) rankCount++;
            }
        }

        rankLabel.text = rankCount.ToString();

        var dungeonLabel = this.transform.Find("Box/Label_Dungeon/Label_Count").GetComponent<UILabel>();
        var dungeonCount = 0;

        totalChapters = TableManager.Instance.GetChapters(GameDefine.ChapterType.Equipment);
        foreach (var chapter in totalChapters)
        {
            foreach (var stage in TableManager.Instance.GetStageList(chapter.mID))
            {
                var stageClear = GameInfo.Instance.GetStageInProgress(stage.mID);
                if (stageClear.mRank != BattleRank.None) dungeonCount++;
            }
        }

        totalChapters = TableManager.Instance.GetChapters(GameDefine.ChapterType.Awaken_Material);
        foreach (var chapter in totalChapters)
        {
            foreach (var stage in TableManager.Instance.GetStageList(chapter.mID))
            {
                var stageClear = GameInfo.Instance.GetStageInProgress(stage.mID);
                if (stageClear.mRank != BattleRank.None) dungeonCount++;
            }
        }

        totalChapters = TableManager.Instance.GetChapters(GameDefine.ChapterType.Evolution_Material);
        foreach (var chapter in totalChapters)
        {
            foreach (var stage in TableManager.Instance.GetStageList(chapter.mID))
            {
                var stageClear = GameInfo.Instance.GetStageInProgress(stage.mID);
                if (stageClear.mRank != BattleRank.None) dungeonCount++;
            }
        }

        totalChapters = TableManager.Instance.GetChapters(GameDefine.ChapterType.Legend_Material);
        foreach (var chapter in totalChapters)
        {
            foreach (var stage in TableManager.Instance.GetStageList(chapter.mID))
            {
                var stageClear = GameInfo.Instance.GetStageInProgress(stage.mID);
                if (stageClear.mRank != BattleRank.None) dungeonCount++;
            }
        }

        dungeonLabel.text = (dungeonCount * 2).ToString();

        var cronusLabel = this.transform.Find("Box/Label_Cronus/Label_Count").GetComponent<UILabel>();
        var cronusCount = 0;
        if (GameInfo.Instance.GetCronusRecordData(1).mBestFloor == 60) cronusCount++;
        if (GameInfo.Instance.GetCronusRecordData(2).mBestFloor == 60) cronusCount++;

        cronusLabel.text = (cronusCount * 30).ToString();
    }

    public override void CustomBackFunction()
    {
        base.CustomBackFunction();
        this.ClickClose();
    }

    public void ClickClose()
    {
        UIManager.Instance.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Luck);
    }
}