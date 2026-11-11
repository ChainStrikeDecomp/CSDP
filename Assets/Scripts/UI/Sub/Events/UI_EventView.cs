using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using static GameDefine;
using static GameDefineExtend;
using static UI_Cronous_RewardPopupSlot;

[CanBack]
public class UI_EventView : BaseSubUI
{
    public enum SectionType
    {
        IGNORE = 0,
        TITLE = 1,
        DESCRIPTION = 2,
        SUBTITLE = 3,
        COMPLETION_REWARD = 4,
        POINT_TRACKER = 5,
        PROGRESS_REWARD_LARGE = 6
    }

    private Dictionary<SectionType, GameObject> sourceObjects;

    private UILabel title;
    private UITable table;
    private UIScrollView view;

    private EventBannerObj banner;
    private List<EventPointsData> eventPoints;
    private List<EventQuestData> eventProgress;
    private List<EventRewardData> eventRewards;

    public override void Awake()
    {
        base.Awake();

        title = transform.Find("Base/Title/Label").GetComponent<UILabel>();
        EventDelegate.Set(transform.Find("Btn_x").GetComponent<UIButton>().onClick, CustomBackFunction);

        view = transform.Find("Base/ScrollView").GetComponent<UIScrollView>();
        table = transform.Find("Base/ScrollView/Table").GetComponent<UITable>();

        sourceObjects = new()
        {
            { SectionType.TITLE, transform.Find("Sections/Section_Header").gameObject },
            { SectionType.DESCRIPTION, transform.Find("Sections/Section_Text").gameObject },
            { SectionType.SUBTITLE, transform.Find("Sections/Section_Subtitle").gameObject },
            { SectionType.COMPLETION_REWARD, transform.Find("Sections/Section_CompletionReward").gameObject },
            { SectionType.POINT_TRACKER, transform.Find("Sections/Section_PointTracker").gameObject },
            { SectionType.PROGRESS_REWARD_LARGE, transform.Find("Sections/Section_ProgressReward_Large").gameObject },
        };
    }

    public void SetData(EventBannerObj banner)
    {
        this.banner = banner;

        // clear existing data
        for (int i = table.transform.childCount - 1; i >= 0; i--)
        {
            GameObject child = table.transform.GetChild(i).gameObject;
            child.transform.parent = null;
            Destroy(child);
        }

        this.title.text = TableManager.Instance.GetDescription(banner.titleStr);

        NetworkManager.Instance.SendPacket<HttpData_GetEventQuestProgress>(new(banner.eventID), (result) =>
        {
            this.ParseEventPoints(result);
            this.ParseEventProgress(result);
            this.ParseEventRewards(result);

            var sections = TableManager.Instance.GetEventSections(banner.eventID);
            foreach (var section in sections)
            {
                var sectionObject = Instantiate(sourceObjects[section.sectionType]);
                sectionObject.transform.SetParent(table.transform, false);
                sectionObject.SetActive(true);

                switch (section.sectionType)
                {
                    case SectionType.TITLE:
                        this.SetData_TitleSection(banner, section, sectionObject); break;
                    case SectionType.DESCRIPTION:
                        this.SetData_DescriptionSection(section, sectionObject); break;
                    case SectionType.SUBTITLE:
                        this.SetData_SubtitleSection(section, sectionObject); break;
                    case SectionType.COMPLETION_REWARD:
                        this.SetData_CompletionRewardSection(section, sectionObject); break;
                    case SectionType.POINT_TRACKER:
                        this.SetData_PointTrackerSection(section, sectionObject); break;
                    case SectionType.PROGRESS_REWARD_LARGE:
                        this.SetData_ProgressRewardSection(section, sectionObject); break;
                    default:
                        LogClass.DebugLogWarning($"Don't know how to configure a section with type {section.sectionType}.", null);
                        break;
                }
            }

            table.Reposition();
            view.ResetPosition();
        }, true);
    }

    public override void CustomBackFunction()
    {
        StopAllCoroutines();
        UIManager.Instance.DeleteSubUI(UIManager.eSUB_UI.UI_EventView);
    }

    private void SetRemainTime(UILabel label, long time)
    {
        var d1 = DateTimeOffset.FromUnixTimeSeconds(time).UtcDateTime;
        var d2 = DateTimeOffset.FromUnixTimeSeconds(ServerTimeInfo.TempGetUnixTimeStamp()).UtcDateTime;
        var diff = d1 - d2;
        var ticks = diff.Ticks;
        if ((ticks) <= 0)
        {
            label.text = "Ended - claim rewards";
        }
        else if (diff.Days > 0)
        {
            label.text = $"{diff.Days} day(s) remaining";
        }
        else
        {
            var uStack_4c = Inlined.FUN_00fafb78(diff);
            var uStack_50 = Inlined.FUN_00fafbc0(diff);
            var uStack_54 = Inlined.FUN_00fafc08(diff);
            label.text = UtilityClass.StrFormat("{0:D2}:{1:D2}:{2:D2}", uStack_4c, uStack_50, uStack_54);
        }
    }

    private void SetData_TitleSection(EventBannerObj banner, EventSectionObj section, GameObject sectionObject)
    {
        var background = sectionObject.transform.Find("Background").GetComponent<UISprite>();
        var title = sectionObject.transform.Find("Title").GetComponent<UILabel>();
        var remain = sectionObject.transform.Find("Remain").GetComponent<UILabel>();

        title.text = TableManager.Instance.GetDescription(banner.titleStr);
        title.gradientTop = banner.titleGradientTop;
        title.gradientBottom = banner.titleGradientBottom;
        title.applyGradient = true;

        title.effectStyle = UILabel.Effect.Outline;
        title.effectDistance = new(2, 2);

        UIUtilityClass.SetSprite(banner.backgroundRes, background);

        SetRemainTime(remain, banner.endsAt);
    }

    private void SetData_DescriptionSection(EventSectionObj section, GameObject sectionObject)
    {
        if (section.sectionParameters.Length != 13)
        {
            LogClass.DebugLogWarning($"Incorrect parameter count for event section (expected 13, got {section.sectionParameters.Length})", null);
            return;
        }

        var background = sectionObject.transform.Find("Background").GetComponent<UISprite>();
        var content = sectionObject.transform.Find("Text").GetComponent<UILabel>();

        // description data stored in the parameters:
        // 0. background image resource
        // 1~3. background color tint r/g/b
        // 4. description content (str)
        // 5~7. description upper gradient
        // 8~10. description lower gradient
        // 11. width override
        // 12. text alignment style, or 0 for default

        var backgroundIcon = section.sectionParameters[0];
        var backgroundColor = new Color32(SafeToByte(section.sectionParameters[1]), SafeToByte(section.sectionParameters[2]), SafeToByte(section.sectionParameters[3]), 255);

        UIUtilityClass.SetSprite(backgroundIcon, background);
        background.color = backgroundColor;

        var descriptionStr = section.sectionParameters[4];
        var upperGradient = new Color32(SafeToByte(section.sectionParameters[5]), SafeToByte(section.sectionParameters[6]), SafeToByte(section.sectionParameters[7]), 255);
        var lowerGradient = new Color32(SafeToByte(section.sectionParameters[8]), SafeToByte(section.sectionParameters[9]), SafeToByte(section.sectionParameters[10]), 255);

        content.text = TableManager.Instance.GetDescription(descriptionStr);
        content.gradientTop = upperGradient;
        content.gradientBottom = lowerGradient;
        content.applyGradient = true;

        var contentWidth = SafeToInt(section.sectionParameters[11]);
        if (contentWidth != 0) content.width = contentWidth;

        var contentAlignment = section.sectionParameters[12] == "0" ? NGUIText.Alignment.Center : Enum.Parse<NGUIText.Alignment>(section.sectionParameters[12]);
        content.alignment = contentAlignment;

        // override bg height
        background.height = content.height + 60;
        background.transform.GetComponent<BoxCollider>().size = new(640, background.height, 1);
    }

    private void SetData_SubtitleSection(EventSectionObj section, GameObject sectionObject)
    {
        if (section.sectionParameters.Length != 1)
        {
            LogClass.DebugLogWarning($"Incorrect parameter count for event section (expected 1, got {section.sectionParameters.Length})", null);
            return;
        }

        var title = sectionObject.transform.Find("Text").GetComponent<UILabel>();
        title.text = TableManager.Instance.GetDescription(section.sectionParameters[0]);
        title.applyGradient = true;
    }

    private void SetData_CompletionRewardSection(EventSectionObj section, GameObject sectionObject)
    {
        if (section.sectionParameters.Length != 3)
        {
            LogClass.DebugLogWarning($"Incorrect parameter count for event section (expected 3, got {section.sectionParameters.Length})", null);
            return;
        }

        var icon = sectionObject.transform.Find("Icon").GetComponent<UISprite>();
        var content = sectionObject.transform.Find("Description").GetComponent<UILabel>();

        var button = sectionObject.transform.Find("Button").GetComponent<UIButton>();
        var progress = sectionObject.transform.Find("Button").GetComponent<UISprite>();
        var progressText = sectionObject.transform.Find("Button/Text").GetComponent<UILabel>();

        var bg = sectionObject.transform.Find("Background").GetComponent<UIEventTrigger>();

        // description data stored in the parameters:
        // 0. icon image resource
        // 1. description content (str)
        // 2. claim ID (view into event_rewards)

        var claimID = SafeToInt(section.sectionParameters[2]);
        var claimData = TableManager.Instance.GetEventClaim(section.eventID, claimID);
        var reward = this.eventRewards.FirstOrDefault(x => x.eventID == section.eventID && x.claimID == claimID);
        var questProgress = this.eventProgress.Where(x => x.eventID == section.eventID && claimData.questList.Contains(x.questID)).ToList();

        var rewardIcon = section.sectionParameters[0];

        UIUtilityClass.SetSprite(rewardIcon, icon);

        var descriptionStr = section.sectionParameters[1];
        content.text = TableManager.Instance.GetDescription(descriptionStr);

        this.SetClaimButton(claimData, questProgress, reward, progress, progressText, button);

        EventDelegate.Set(button.onClick, () => 
        {
            this.ClaimCompletionReward(questProgress, claimData, (success) =>
            {
                this.SetData(banner);
            });
        });

        var package = TableManager.Instance.GetPackageTable(claimData.packageReward);
        var rewardTable = TableManager.Instance.GetRewardTable(package.mRewards[0].mRewardTableID);

        if (rewardTable[0].mType == GameDefine.EGAME_GOODS_TYPE.ITEM)
        {
            EventDelegate.Set(bg.onLongTouch, () => this.DisplayTooltip(TableManager.Instance.GetItemInfo(rewardTable[0].mRewardID)));
        }
        else if (rewardTable[0].mType == GameDefine.EGAME_GOODS_TYPE.CHAR)
        {
            EventDelegate.Set(bg.onLongTouch, () => this.DisplayTooltip(button.transform, TableManager.Instance.GetCharacterTable(rewardTable[0].mRewardID)));
        }
        else if (rewardTable[0].mType == GameDefine.EGAME_GOODS_TYPE.EQUIPMENT)
        {
            EventDelegate.Set(bg.onLongTouch, () => this.DisplayTooltip(button.transform, TableManager.Instance.GetEquipmentMainTable(rewardTable[0].mRewardID)));
        }
        else
        {
            EventDelegate.Set(bg.onLongTouch, () => this.DisplayTooltip(TableManager.Instance.GetGoodsTable(rewardTable[0].mType)));
        }

        var count = button.transform.Find("Icon/Count").GetComponent<UILabel>();
        count.text = $"x {package.mRewards[0].mQuantity * rewardTable[0].mReward_value}";
    }

    private void SetData_PointTrackerSection(EventSectionObj section, GameObject sectionObject)
    {
        if (section.sectionParameters.Length != 6)
        {
            LogClass.DebugLogWarning($"Incorrect parameter count for event section (expected 6, got {section.sectionParameters.Length})", null);
            return;
        }

        // parameters:
        // 0. point ID to track
        // 1. title for point tracker (str)
        // 2~4. colors for point count and title
        // 5. tracking mode (0 = current, 1 = total)

        var color = new Color32(SafeToByte(section.sectionParameters[2]), SafeToByte(section.sectionParameters[3]), SafeToByte(section.sectionParameters[4]), 255);

        var description = sectionObject.transform.Find("Description").GetComponent<UILabel>();
        description.text = TableManager.Instance.GetDescription(section.sectionParameters[1]);
        description.gradientTop = color;
        description.applyGradient = true;

        var pointLabel = sectionObject.transform.Find("PointCount").GetComponent<UILabel>();
        var pointID = SafeToInt(section.sectionParameters[0]);
        var pointData = this.eventPoints.FirstOrDefault(x => x.eventID == section.eventID && x.pointID == pointID);

        pointLabel.text = SafeToInt(section.sectionParameters[5]) switch
        {
            0 => pointData.ownedPoints.ToString(),
            1 => pointData.totalPoints.ToString(),
            _ => "0"
        };
        pointLabel.color = color;
    }

    private void SetData_ProgressRewardSection(EventSectionObj section, GameObject sectionObject)
    {
        if (section.sectionParameters.Length != 4)
        {
            LogClass.DebugLogWarning($"Incorrect parameter count for event section (expected 4, got {section.sectionParameters.Length})", null);
            return;
        }

        var icon = sectionObject.transform.Find("Icon").GetComponent<UISprite>();
        var content = sectionObject.transform.Find("Description").GetComponent<UILabel>();

        var button = sectionObject.transform.Find("Button").GetComponent<UIButton>();
        var progress = sectionObject.transform.Find("Button").GetComponent<UISprite>();
        var progressText = sectionObject.transform.Find("Button/Text").GetComponent<UILabel>();

        var bg = sectionObject.transform.Find("Background").GetComponent<UIEventTrigger>();

        // description data stored in the parameters:
        // 0. icon image resource
        // 1. point ID
        // 2. point requirement
        // 3. claim ID (view into event_rewards)

        var claimID = SafeToInt(section.sectionParameters[3]);
        var claimData = TableManager.Instance.GetEventClaim(section.eventID, claimID);
        var reward = this.eventRewards.FirstOrDefault(x => x.eventID == section.eventID && x.claimID == claimID);

        var pointID = SafeToInt(section.sectionParameters[1]);
        var pointRequirement = SafeToInt(section.sectionParameters[2]);
        var pointData = this.eventPoints.FirstOrDefault(x => x.eventID == banner.eventID && x.pointID == pointID);

        var rewardIcon = section.sectionParameters[0];
        UIUtilityClass.SetSprite(rewardIcon, icon);

        content.text = $"Available at {pointRequirement} points";

        this.SetClaimButton_Progress(claimData, reward, pointData, pointRequirement, progress, progressText, button);

        EventDelegate.Set(button.onClick, () =>
        {
            this.ClaimProgressReward(claimData, pointData, pointRequirement, (success) =>
            {
                this.SetData(banner);
            });
        });

        var package = TableManager.Instance.GetPackageTable(claimData.packageReward);
        var rewardTable = TableManager.Instance.GetRewardTable(package.mRewards[0].mRewardTableID);

        if (rewardTable[0].mType == GameDefine.EGAME_GOODS_TYPE.ITEM)
        {
            EventDelegate.Set(bg.onLongTouch, () => this.DisplayTooltip(TableManager.Instance.GetItemInfo(rewardTable[0].mRewardID)));
        }
        else if (rewardTable[0].mType == GameDefine.EGAME_GOODS_TYPE.CHAR)
        {
            EventDelegate.Set(bg.onLongTouch, () => this.DisplayTooltip(button.transform, TableManager.Instance.GetCharacterTable(rewardTable[0].mRewardID)));
        }
        else if (rewardTable[0].mType == GameDefine.EGAME_GOODS_TYPE.EQUIPMENT)
        {
            EventDelegate.Set(bg.onLongTouch, () => this.DisplayTooltip(button.transform, TableManager.Instance.GetEquipmentMainTable(rewardTable[0].mRewardID)));
        }
        else
        {
            EventDelegate.Set(bg.onLongTouch, () => this.DisplayTooltip(TableManager.Instance.GetGoodsTable(rewardTable[0].mType)));
        }

        var count = button.transform.Find("Icon/Count").GetComponent<UILabel>();
        count.text = $"x {package.mRewards[0].mQuantity * rewardTable[0].mReward_value}";
    }

    private bool AreQuestsCompleted(EventRewardObj claimData, List<EventQuestData> questProgress)
    {
        foreach(var questID in claimData.questList)
        {
            var questDetail = TableManager.Instance.GetEventQuestDetail(claimData.eventID, questID);
            var quest = questProgress.FirstOrDefault(x => x.eventID == claimData.eventID && x.questID == questID);
            if (quest.progress < questDetail.requirement || quest.progress == 0) return false;
        }
        return true;
    }

    private void SetClaimButton(EventRewardObj claim, List<EventQuestData> progress, EventRewardData reward, UISprite sprite, UILabel text, UIButton button)
    {
        var icon = button.transform.Find("Icon").GetComponent<UISprite>();
        UIUtilityClass.SetCommonRsc(icon, this.GetRewardResource(claim.packageReward));

        if (!this.AreQuestsCompleted(claim, progress))
        {
            sprite.spriteName = "ui_event_reward_item";
            text.text = "In progress";
            button.hover = button.defaultColor;
        }
        else if (this.AreQuestsCompleted(claim, progress) && reward.claimCount < claim.claimLimit)
        {
            sprite.spriteName = "ui_event_tap01";
            text.text = "Claim";
        }
        else
        {
            sprite.spriteName = "ui_event_tap02";
            text.text = "Claimed";
            button.hover = button.defaultColor;
        }
    }

    private void SetClaimButton_Progress(EventRewardObj claim, EventRewardData reward, EventPointsData points, int requirement, UISprite sprite, UILabel text, UIButton button)
    {
        var icon = button.transform.Find("Icon").GetComponent<UISprite>();
        UIUtilityClass.SetCommonRsc(icon, this.GetRewardResource(claim.packageReward));

        if (points.totalPoints < requirement)
        {
            sprite.spriteName = "ui_event_reward_item";
            text.text = "In progress";
            button.hover = button.defaultColor;
        }
        else if (points.totalPoints >= requirement && reward.claimCount < claim.claimLimit)
        {
            sprite.spriteName = "ui_event_tap01";
            text.text = "Claim";
        }
        else
        {
            sprite.spriteName = "ui_event_tap02";
            text.text = "Claimed";
            button.hover = button.defaultColor;
        }
    }

    private int GetRewardResource(int packageID)
    {
        var package = TableManager.Instance.GetPackageTable(packageID);
        var rewardTable = TableManager.Instance.GetRewardTable(package.mRewards[0].mRewardTableID);

        var resourceID = 0;
        if (rewardTable[0].mType == GameDefine.EGAME_GOODS_TYPE.ITEM)
        {
            resourceID = TableManager.Instance.GetItemInfo(rewardTable[0].mRewardID).mCommonRscTableId;
        }
        else if (rewardTable[0].mType == GameDefine.EGAME_GOODS_TYPE.CHAR)
        {
            resourceID = TableManager.Instance.GetCharacterTable(rewardTable[0].mRewardID)._mResourceTableID_k__BackingField;
        }
        else if (rewardTable[0].mType == GameDefine.EGAME_GOODS_TYPE.EQUIPMENT)
        {
            resourceID = TableManager.Instance.GetEquipmentMainTable(rewardTable[0].mRewardID).mResource;
        }
        else
        {
            resourceID = TableManager.Instance.GetGoodsTable(rewardTable[0].mType).mResourceID;
        }

        return resourceID;
    }

    private void DisplayTooltip(ItemTableStr table)
    {
        var tooltip = UIManager.Instance.CreateSubUI(UIManager.eSUB_UI.UI_Common_MaterialTooltip) as UI_Common_MaterialTooltip;
        tooltip.SetData(table);
    }

    private void DisplayTooltip(GoodsStr table)
    {
        var tooltip = UIManager.Instance.CreateSubUI(UIManager.eSUB_UI.UI_Common_MaterialTooltip) as UI_Common_MaterialTooltip;
        tooltip.SetData_1(table);
    }

    private void DisplayTooltip(Transform tf, CharacterTableStr table)
    {
        var tooltip = UIManager.Instance.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip) as UI_Popup_Material_Tooltip;
        tooltip.Set_1(tf, TableManager.Instance.GetDescription(table.mCharNameStr), TableManager.Instance.GetDescription(table.mCharInfoStr));
    }

    private void DisplayTooltip(Transform tf, EquipmentMainStr table)
    {
        var tooltip = UIManager.Instance.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip) as UI_Popup_Material_Tooltip;
        tooltip.Set_1(tf, table.mNameDesStr, UIUtilityClass.GetDescription_EquipSetEffect_Full(table.mSetType));
    }

    private byte SafeToByte(string str)
    {
        if (byte.TryParse(str, out var res)) return res;
        return 0;
    }

    private int SafeToInt(string str)
    {
        if (int.TryParse(str, out var res)) return res;
        return 0;
    }

    private void ClaimCompletionReward(List<EventQuestData> progress, EventRewardObj claim, Action<bool> callback)
    {
        if (!AreQuestsCompleted(claim, progress))
        {
            callback(false);
            return;
        }

        NetworkManager.Instance.SendPacket<HttpData_GetEventReward>(new(claim.eventID, claim.claimID), (result) =>
        {
            if (result.TryGetValue("reward_item_obj_list", out var rewards))
            {
                var rewardList = ServerObjectParser.ParseRewardItemObjList(rewards as List<object>);
                this.ShowEachRewardItem(rewardList);
            }
            callback(true);
        }, true);
    }

    private void ClaimProgressReward(EventRewardObj claim, EventPointsData points, int requirement, Action<bool> callback)
    {
        if (points.totalPoints < requirement)
        {
            callback(false);
            return;
        }

        NetworkManager.Instance.SendPacket<HttpData_GetEventReward>(new(claim.eventID, claim.claimID), (result) =>
        {
            if (result.TryGetValue("reward_item_obj_list", out var rewards))
            {
                var rewardList = ServerObjectParser.ParseRewardItemObjList(rewards as List<object>);
                this.ShowEachRewardItem(rewardList);
            }
            callback(true);
        }, true);
    }

    private void ShowEachRewardItem(List<RewardItemObj> rewards)
    {
        if (rewards.Count == 0) return;

        var nextReward = rewards[0];
        var remainReward = rewards.Skip(1).ToList();
        var popup = UIManager.Instance.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Reward) as UI_Popup_Reward;
        popup.Init(
            TableManager.Instance.GetDescription("event_reward_01"),
            TableManager.Instance.GetDescription("event_reward_02"),
            nextReward,
            () => this.ShowEachRewardItem(remainReward),
            0,
            string.Empty
        );
        popup.Show(true, null);
    }

    private void ParseEventPoints(Dictionary<string, object> result)
    {
        this.eventPoints = new();
        if (!result.TryGetValue("event_progress", out var dict))
        {
            return;
        }

        var progressList = dict as List<object>;
        foreach (var item in progressList)
        {
            var progressObj = item as Dictionary<string, object>;
            this.eventPoints.Add(new()
            {
                eventID = Convert.ToInt32(progressObj["event_id"]),
                pointID = Convert.ToInt32(progressObj["point_id"]),
                ownedPoints = Convert.ToInt32(progressObj["point_count"]),
                totalPoints = Convert.ToInt32(progressObj["total_point_count"])
            });
        }
    }

    private void ParseEventProgress(Dictionary<string, object> result)
    {
        this.eventProgress = new();
        if (!result.TryGetValue("quest_progress_list", out var dict))
        {
            return;
        }

        var progressList = dict as List<object>;
        foreach (var item in progressList)
        {
            var progressObj = item as Dictionary<string, object>;
            this.eventProgress.Add(new()
            {
                eventID = Convert.ToInt32(progressObj["event_id"]),
                questID = Convert.ToInt32(progressObj["quest_id"]),
                progress = Convert.ToInt32(progressObj["progress"])
            });
        }
    }

    private void ParseEventRewards(Dictionary<string, object> result)
    {
        this.eventRewards = new();
        if (!result.TryGetValue("event_reward_list", out var dict))
        {
            return;
        }

        var progressList = dict as List<object>;
        foreach (var item in progressList)
        {
            var progressObj = item as Dictionary<string, object>;
            this.eventRewards.Add(new()
            {
                eventID = Convert.ToInt32(progressObj["event_id"]),
                claimID = Convert.ToInt32(progressObj["claim_id"]),
                claimCount = Convert.ToInt32(progressObj["claim_count"])
            });
        }
    }
}