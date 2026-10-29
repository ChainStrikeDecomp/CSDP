using System;
using System.Collections.Generic;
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

        NetworkManager.Instance.SendPacket<HttpData_GetLuckBonus>(new(), (bonus) =>
        {
            var rankLabel = this.transform.Find("Box/Label_SRank/Label_Count").GetComponent<UILabel>();
            var rankCount = Convert.ToInt32(bonus["ranks"]);
            rankLabel.text = rankCount.ToString();

            var dungeonLabel = this.transform.Find("Box/Label_Dungeon/Label_Count").GetComponent<UILabel>();
            var dungeonCount = Convert.ToInt32(bonus["dungeons"]);
            dungeonLabel.text = dungeonCount.ToString();

            var cronusLabel = this.transform.Find("Box/Label_Cronus/Label_Count").GetComponent<UILabel>();
            var cronusCount = Convert.ToInt32(bonus["cronus"]);
            cronusLabel.text = cronusCount.ToString();
        }, true);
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