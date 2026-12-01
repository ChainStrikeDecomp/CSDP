using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static GameDefine;
using static GameDefineExtend;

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
        PROGRESS_REWARD_LARGE = 6,
        CHARACTER_SUMMON = 7,
        CHARACTER_SKILLUP = 8,
        CRAFT_GEAR = 9,
        PROGRESS_PURCHASE = 10,
    }

    private struct SectionObject
    {
        public SectionType type;
        public EventSectionObj sectionData;
        public GameObject obj;
    }

    private Dictionary<SectionType, GameObject> sourceObjects;
    private GameObject lockPrefab;
    private List<SectionObject> displayedSections;

    private UILabel title;
    private UITable table;
    private UIScrollView view;

    private EventBannerObj banner;
    private List<EventPointsData> eventPoints;
    private List<EventQuestData> eventProgress;
    private List<EventRewardData> eventRewards;
    private Dictionary<int, Dictionary<string, string>> eventData;

    private UIPlayTween sunburstFx;

    public override void Awake()
    {
        base.Awake();

        title = transform.Find("Base/Title/Label").GetComponent<UILabel>();
        EventDelegate.Set(transform.Find("Btn_x").GetComponent<UIButton>().onClick, CustomBackFunction);

        view = transform.Find("Base/ScrollView").GetComponent<UIScrollView>();
        table = transform.Find("Base/ScrollView/Table").GetComponent<UITable>();

        sunburstFx = transform.Find("Fx/Fx_Sunburst 1").GetComponent<UIPlayTween>();

        sourceObjects = new()
        {
            { SectionType.TITLE, transform.Find("Sections/Section_Header").gameObject },
            { SectionType.DESCRIPTION, transform.Find("Sections/Section_Text").gameObject },
            { SectionType.SUBTITLE, transform.Find("Sections/Section_Subtitle").gameObject },
            { SectionType.COMPLETION_REWARD, transform.Find("Sections/Section_CompletionReward").gameObject },
            { SectionType.POINT_TRACKER, transform.Find("Sections/Section_PointTracker").gameObject },
            { SectionType.PROGRESS_REWARD_LARGE, transform.Find("Sections/Section_ProgressReward_Large").gameObject },
            { SectionType.CHARACTER_SUMMON, transform.Find("Sections/Section_CharSummon").gameObject },
            { SectionType.CHARACTER_SKILLUP, transform.Find("Sections/Section_CharSkillUp").gameObject },
            { SectionType.CRAFT_GEAR, transform.Find("Sections/Section_CraftGear").gameObject },
            { SectionType.PROGRESS_PURCHASE, transform.Find("Sections/Section_CompletionReward").gameObject },
        };
        lockPrefab = transform.Find("Sections/Section_Lock").gameObject;

        displayedSections = new();
    }

    public void SetData(EventBannerObj banner)
    {
        this.banner = banner;
        this.displayedSections.Clear();

        this.title.text = TableManager.Instance.GetDescription(banner.titleStr);

        NetworkManager.Instance.SendPacket<HttpData_GetEventQuestProgress>(new(banner.eventID), (result) =>
        {
            this.ParseEventPoints(result);
            this.ParseEventProgress(result);
            this.ParseEventRewards(result);
            this.ParseEventExtraData(result);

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
                    case SectionType.CHARACTER_SUMMON:
                        this.SetData_CharacterSummonSection(section, sectionObject); break;
                    case SectionType.CHARACTER_SKILLUP:
                        this.SetData_CharacterSkillUpSection(section, sectionObject); break;
                    case SectionType.CRAFT_GEAR:
                        this.SetData_CraftGearSection(section, sectionObject); break;
                    case SectionType.PROGRESS_PURCHASE:
                        this.SetData_ProgressPurchaseSection(section, sectionObject); break;
                    default:
                        LogClass.DebugLogWarning($"Don't know how to configure a section with type {section.sectionType}.", null);
                        break;
                }

                this.displayedSections.Add(new() { type = section.sectionType, sectionData = section, obj = sectionObject });
            }

            this.SetLocks();

            table.Reposition();
            view.ResetPosition();
        }, true);
    }

    private void ReloadData()
    {
        NetworkManager.Instance.SendPacket<HttpData_GetEventQuestProgress>(new(banner.eventID), (result) =>
        {
            this.ParseEventPoints(result);
            this.ParseEventProgress(result);
            this.ParseEventRewards(result);
            this.ParseEventExtraData(result);

            foreach (var section in this.displayedSections)
            {
                switch (section.type)
                {
                    case SectionType.COMPLETION_REWARD:
                        this.RefreshData_CompletionReward(section);
                        break;
                    case SectionType.POINT_TRACKER:
                        this.RefreshData_PointTracker(section);
                        break;
                    case SectionType.PROGRESS_REWARD_LARGE:
                        this.RefreshData_ProgressReward(section);
                        break;
                    case SectionType.CHARACTER_SUMMON:
                        this.RefreshData_CharacterSummon(section);
                        break;
                    case SectionType.CHARACTER_SKILLUP:
                        this.RefreshData_CharacterSkillUp(section);
                        break;
                    case SectionType.CRAFT_GEAR:
                        this.RefreshData_CraftGear(section);
                        break;
                }
            }

            this.SetLocks();
        }, true);
    }

    private void SetLocks()
    {
        foreach (var section in this.displayedSections)
        {
            if (section.obj.transform.Find("Section_Lock") != null)
            {
                Destroy(section.obj.transform.Find("Section_Lock").gameObject);
            }

            if (section.sectionData.lockTrackingID == 0 || section.sectionData.lockTrackingKey == "0")
                continue;

            this.eventData.TryGetValue(section.sectionData.lockTrackingID, out var extraData);
            extraData ??= new();
            if (extraData.TryGetValue(section.sectionData.lockTrackingKey, out var trackingData) && (section.sectionData.lockTrackingValue == "0" || section.sectionData.lockTrackingValue == trackingData))
                continue;

            switch (section.type)
            {
                case SectionType.CHARACTER_SKILLUP:
                    {
                        var newLock = Instantiate(lockPrefab);
                        newLock.transform.SetParent(section.obj.transform, false);
                        newLock.transform.localScale = Vector3.one;
                        newLock.name = "Section_Lock";
                        newLock.SetActive(true);

                        var anchor = section.obj.transform.Find("Background");
                        var background = newLock.transform.Find("Dimmer").GetComponent<UISprite>();

                        background.SetAnchor(anchor);
                        background.leftAnchor.absolute = 0;
                        background.rightAnchor.absolute = 0;
                        background.topAnchor.absolute = 0;
                        background.bottomAnchor.absolute = 0;
                    }
                    break;
            }
        }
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
        var bg = sectionObject.transform.Find("Background").GetComponent<UIEventTrigger>();

        // description data stored in the parameters:
        // 0. icon image resource
        // 1. description content (str)
        // 2. claim ID (view into event_rewards)

        var claimID = SafeToInt(section.sectionParameters[2]);
        var claimData = TableManager.Instance.GetEventClaim(section.eventID, claimID);
        var questProgress = this.eventProgress.Where(x => x.eventID == section.eventID && claimData.questList.Contains(x.questID)).ToList();

        var rewardIcon = section.sectionParameters[0];
        UIUtilityClass.SetSprite(rewardIcon, icon);

        var descriptionStr = section.sectionParameters[1];
        content.text = TableManager.Instance.GetDescription(descriptionStr);

        this.RefreshData_CompletionReward(new() { sectionData = section, obj = sectionObject });

        EventDelegate.Set(button.onClick, () => 
        {
            if (!AreQuestsCompleted(claimData, questProgress))
            {
                return;
            }

            this.ClaimCompletionReward(questProgress, claimData, (success) =>
            {
                this.ReloadData();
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

    private void RefreshData_CompletionReward(SectionObject section)
    {
        var claimID = SafeToInt(section.sectionData.sectionParameters[2]);
        var claimData = TableManager.Instance.GetEventClaim(banner.eventID, claimID);
        var reward = this.eventRewards.FirstOrDefault(x => x.eventID == banner.eventID && x.claimID == claimID);
        var questProgress = this.eventProgress.Where(x => x.eventID == banner.eventID && claimData.questList.Contains(x.questID)).ToList();

        var button = section.obj.transform.Find("Button").GetComponent<UIButton>();
        var progress = section.obj.transform.Find("Button").GetComponent<UISprite>();
        var progressText = section.obj.transform.Find("Button/Text").GetComponent<UILabel>();

        var icon = button.transform.Find("Icon").GetComponent<UISprite>();
        UIUtilityClass.SetCommonRsc(icon, this.GetRewardResource(claimData.packageReward));

        if (!this.AreQuestsCompleted(claimData, questProgress))
        {
            progress.spriteName = "ui_event_reward_item";
            progressText.text = "In progress";
            button.isEnabled = false;
        }
        else if (this.AreQuestsCompleted(claimData, questProgress) && reward.claimCount < claimData.claimLimit)
        {
            progress.spriteName = "ui_event_tap01";
            progressText.text = "Claim";
            button.isEnabled = true;
        }
        else
        {
            progress.spriteName = "ui_event_tap02";
            progressText.text = "Claimed";
            button.isEnabled = false;
        }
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

    private void RefreshData_PointTracker(SectionObject section)
        => SetData_PointTrackerSection(section.sectionData, section.obj);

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
        var bg = sectionObject.transform.Find("Background").GetComponent<UIEventTrigger>();

        // description data stored in the parameters:
        // 0. icon image resource
        // 1. point ID
        // 2. point requirement
        // 3. claim ID (view into event_rewards)

        var claimID = SafeToInt(section.sectionParameters[3]);
        var claimData = TableManager.Instance.GetEventClaim(section.eventID, claimID);

        var pointID = SafeToInt(section.sectionParameters[1]);
        var pointRequirement = SafeToInt(section.sectionParameters[2]);
        var pointData = this.eventPoints.FirstOrDefault(x => x.eventID == banner.eventID && x.pointID == pointID);

        var rewardIcon = section.sectionParameters[0];
        UIUtilityClass.SetSprite(rewardIcon, icon);

        content.text = $"Available at {pointRequirement} points";

        this.RefreshData_ProgressReward(new() { sectionData = section, obj = sectionObject });

        EventDelegate.Set(button.onClick, () =>
        {
            if (pointData.ownedPoints < pointRequirement)
            {
                return;
            }

            this.ClaimProgressReward(claimData, pointData, pointRequirement, (success) =>
            {
                this.ReloadData();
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

    private void RefreshData_ProgressReward(SectionObject section)
    {
        var claimID = SafeToInt(section.sectionData.sectionParameters[3]);
        var claimData = TableManager.Instance.GetEventClaim(banner.eventID, claimID);
        var reward = this.eventRewards.FirstOrDefault(x => x.eventID == banner.eventID && x.claimID == claimID);

        var pointID = SafeToInt(section.sectionData.sectionParameters[1]);
        var pointRequirement = SafeToInt(section.sectionData.sectionParameters[2]);
        var pointData = this.eventPoints.FirstOrDefault(x => x.eventID == banner.eventID && x.pointID == pointID);

        var button = section.obj.transform.Find("Button").GetComponent<UIButton>();
        var progress = section.obj.transform.Find("Button").GetComponent<UISprite>();
        var progressText = section.obj.transform.Find("Button/Text").GetComponent<UILabel>();

        var icon = button.transform.Find("Icon").GetComponent<UISprite>();
        UIUtilityClass.SetCommonRsc(icon, this.GetRewardResource(claimData.packageReward));

        if (pointData.totalPoints < pointRequirement)
        {
            progress.spriteName = "ui_event_reward_item";
            progressText.text = "In progress";
            button.isEnabled = false;
        }
        else if (pointData.totalPoints >= pointRequirement && reward.claimCount < claimData.claimLimit)
        {
            progress.spriteName = "ui_event_tap01";
            progressText.text = "Claim";
            button.isEnabled = true;
        }
        else
        {
            progress.spriteName = "ui_event_tap02";
            progressText.text = "Claimed";
            button.isEnabled = false;
        }
    }

    private void SetData_CharacterSummonSection(EventSectionObj section, GameObject sectionObject)
    {
        if (section.sectionParameters.Length != 7)
        {
            LogClass.DebugLogWarning($"Incorrect parameter count for event section (expected 7, got {section.sectionParameters.Length})", null);
            return;
        }

        var grid = sectionObject.transform.Find("Grid_Summon").GetComponent<UIGrid>();
        var slotPrefab = sectionObject.transform.Find("Grid_Slot").gameObject;

        var summonButton = sectionObject.transform.Find("Button_Summon").GetComponent<UIButton>();
        var claimButton = sectionObject.transform.Find("Button_Claim").GetComponent<UIButton>();

        // description data stored in the parameters:
        // 0. column count for grid
        // 1. slot count in total
        // 2. point ID to use
        // 3. cost to summon
        // 4. cost to claim
        // 5. extra data tracking ID
        // 6. summon ID
        // there's information stored in eventExtraData which encodes the characters already summoned.
        // this is then linked across to other sections (e.g. CharacterPowerup) via tracking ID.
        var slotCount = SafeToInt(section.sectionParameters[1]);
        grid.maxPerLine = SafeToInt(section.sectionParameters[0]);
        grid.cellWidth = (640 / grid.maxPerLine) - 10;

        var extra = grid.cellWidth - 100;
        if (extra > 0) grid.cellHeight = 100 + extra;

        var rowCount = Mathf.CeilToInt(slotCount / grid.maxPerLine);

        var extraDataID = SafeToInt(section.sectionParameters[5]);
        this.eventData.TryGetValue(extraDataID, out var extraData);
        extraData ??= new();

        var selectedIndex = -1;
        if (extraData.TryGetValue($"summon_claimed_slot", out var claimedSlot))
        {
            selectedIndex = int.Parse(claimedSlot);
        }

        var allSummonSlots = new List<GameObject>();
        for(var slotIndex = 0; slotIndex < slotCount; slotIndex++)
        {
            var nextPrefab = Instantiate(slotPrefab);
            nextPrefab.transform.SetParent(grid.transform, false);
            allSummonSlots.Add(nextPrefab);

            var gridIcon = nextPrefab.transform.Find("Grid_Icon").GetComponent<UISprite>();
            var gridDirection = nextPrefab.transform.Find("Grid_Direction").GetComponent<UISprite>();
            var gridSelection = nextPrefab.transform.Find("Grid_Selection").GetComponent<UISprite>();

            gridIcon.gameObject.SetActive(false);
            gridDirection.gameObject.SetActive(false);
            gridSelection.gameObject.SetActive(false);

            nextPrefab.SetActive(true);

            if (extraData.TryGetValue($"summon_slot_{slotIndex}", out var summonText))
            {
                this.CreateSummonSlot(summonText, gridIcon, gridDirection, nextPrefab);
            }

            var targetSlotIndex = slotIndex;

            if (selectedIndex == -1)
            {
                EventDelegate.Set(nextPrefab.GetComponent<UIEventTrigger>().onClick, () =>
                {
                    foreach (var pf in allSummonSlots)
                    {
                        pf.transform.Find("Grid_Selection").gameObject.SetActive(false);
                    }
                    gridSelection.gameObject.SetActive(true);
                    selectedIndex = targetSlotIndex;
                });
            }
            else if (selectedIndex == targetSlotIndex)
            {
                gridSelection.gameObject.SetActive(true);
            }
        }

        grid.gameObject.GetComponent<UIWidget>().topAnchor.absolute = -20 - Mathf.FloorToInt(extra);
        sectionObject.transform.Find("Background").GetComponent<UISprite>().height = (100 * rowCount) + 200 + Mathf.FloorToInt(extra);

        var pointID = SafeToInt(section.sectionParameters[2]);
        var summonCost = SafeToInt(section.sectionParameters[3]);
        var claimCost = SafeToInt(section.sectionParameters[4]);

        summonButton.transform.Find("Text").GetComponent<UILabel>().text = $"Summon (-{summonCost})";
        claimButton.transform.Find("Text").GetComponent<UILabel>().text = $"Claim (-{claimCost})";

        EventDelegate.Set(summonButton.onClick, () =>
        {
            var pointData = this.eventPoints.FirstOrDefault(x => x.eventID == banner.eventID && x.pointID == pointID);
            if (pointData.ownedPoints < summonCost)
            {
                CommonMessageBox.Instance.ShowOk("You don't have enough points to summon a new Guardian.", "", "Not Enough Points", null);
                return;
            }

            // unfortunately, these sorts of event UIs are always going to need custom endpoints so they can set custom data.
            NetworkManager.Instance.SendPacket<HttpData_GetEventSummon>(new(banner.eventID, extraDataID), (result) =>
            {
                UIManager.Instance.CreateSubUI(UIManager.eSUB_UI.UI_Block);

                var nextAvailableSlot = Convert.ToInt32(result["summon_slot"]);
                var characterID = Convert.ToInt32(result["character_id"]);

                var targetSlot = allSummonSlots[nextAvailableSlot];
                var finishFx = targetSlot.transform.Find("Fx_Finish").GetComponent<UIPlayTween>();
                var finishParticles = targetSlot.transform.Find("Fx_Finish/Parti1").GetComponent<ParticleSystem>();
                finishFx.gameObject.SetActive(false);
                finishParticles.gameObject.SetActive(false);

                var startFx = targetSlot.transform.Find("Fx_Start").GetComponent<UIPlayTween>();
                var startParticles = targetSlot.transform.Find("Fx_Start/Particle_Energy").GetComponent<ParticleSystem>();
                startFx.gameObject.SetActive(true);
                startFx.Play(true);
                startParticles.gameObject.SetActive(true);
                startParticles.Play();
                SoundHelper.Play("se_ui_evolve_01", 60.0f);

                sunburstFx.gameObject.SetActive(true);
                EventDelegate.Set(sunburstFx.onFinished, () =>
                {
                    sunburstFx.gameObject.SetActive(false);
                    startParticles.gameObject.SetActive(false);
                    startFx.gameObject.SetActive(false);

                    this.CreateSummonSlot(
                        characterID.ToString(),
                        targetSlot.transform.Find("Grid_Icon").GetComponent<UISprite>(),
                        targetSlot.transform.Find("Grid_Direction").GetComponent<UISprite>(),
                        targetSlot
                    );

                    finishFx.gameObject.SetActive(true);
                    finishFx.Play(true);
                    finishParticles.gameObject.SetActive(true);
                    finishParticles.Play();

                    EventDelegate.Set(finishFx.onFinished, () =>
                    {
                        UIManager.Instance.DeleteSubUI(UIManager.eSUB_UI.UI_Block);
                        ReloadData();
                    });
                });
                sunburstFx.Play(true);
            }, true);
        });

        EventDelegate.Set(claimButton.onClick, () =>
        {
            if (selectedIndex == -1) return;

            var pointData = this.eventPoints.FirstOrDefault(x => x.eventID == banner.eventID && x.pointID == pointID);
            if (pointData.ownedPoints < claimCost)
            {
                CommonMessageBox.Instance.ShowOk("You don't have enough points to claim a Guardian.", "", "Not Enough Points", null);
                return;
            }

            CommonMessageBox.Instance.ShowYesNo("Are you sure you want to claim this Guardian? You can't summon again after claiming.", "", "Claim Guardian", (result) => 
            {
                if (result != UI_MessageBox.Action.Yes) return;
                NetworkManager.Instance.SendPacket<HttpData_GetEventSummonClaim>(new(banner.eventID, extraDataID, selectedIndex), (result) =>
                {
                    var characterData = result["character"] as Dictionary<string, object>;
                    var rangeData = ServerObjectParser.CharGroupIDDirectionSetting(result);
                    var newCharacter = ServerObjectParser.ParseCharacterObj(characterData, rangeData);
                    UserInfo.Instance.AddNewChar(newCharacter);

                    foreach (var pf in allSummonSlots)
                    {
                        pf.GetComponent<UIEventTrigger>().onClick = null;
                    }

                    var popup = UIManager.Instance.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Reward) as UI_Popup_Reward;
                    popup.Init(
                        TableManager.Instance.GetDescription("event_reward_03"),
                        TableManager.Instance.GetDescription("event_reward_04"),
                        new()
                        {
                            mItemType = EGAME_GOODS_TYPE.CHAR,
                            mReward_item_obj_list = new()
                            {
                                new() { mCharObj = newCharacter }
                            }
                        },
                        this.ReloadData,
                        0,
                        string.Empty
                    );
                }, true);
            });
        });

        this.RefreshData_CharacterSummon(new() { sectionData = section, obj = sectionObject });
        grid.Reposition();
    }

    private void RefreshData_CharacterSummon(SectionObject section)
    {
        var summonButton = section.obj.transform.Find("Button_Summon").GetComponent<UIButton>();
        var claimButton = section.obj.transform.Find("Button_Claim").GetComponent<UIButton>();

        var slotCount = SafeToInt(section.sectionData.sectionParameters[1]);
        var pointID = SafeToInt(section.sectionData.sectionParameters[2]);
        var summonCost = SafeToInt(section.sectionData.sectionParameters[3]);
        var claimCost = SafeToInt(section.sectionData.sectionParameters[4]);

        var pointData = this.eventPoints.FirstOrDefault(x => x.eventID == banner.eventID && x.pointID == pointID);

        var extraDataID = SafeToInt(section.sectionData.sectionParameters[5]);
        this.eventData.TryGetValue(extraDataID, out var extraData);
        extraData ??= new();

        summonButton.transform.GetComponent<UISprite>().spriteName = "ui_event_tap01";
        summonButton.isEnabled = true;

        claimButton.transform.GetComponent<UISprite>().spriteName = "ui_event_tap01";
        claimButton.isEnabled = true;

        if (extraData.TryGetValue($"summon_slot_next", out var summonText) && SafeToInt(summonText) == slotCount)
        {
            // disable summon button
            summonButton.transform.GetComponent<UISprite>().spriteName = "ui_event_tap02";
            summonButton.isEnabled = false;
        }

        if (extraData.TryGetValue($"summon_claimed_id", out _))
        {
            // disable claim AND summon buttons
            summonButton.transform.GetComponent<UISprite>().spriteName = "ui_event_tap02";
            summonButton.isEnabled = false;

            claimButton.transform.GetComponent<UISprite>().spriteName = "ui_event_tap02";
            claimButton.isEnabled = false;
        }
    }

    private void SetData_CharacterSkillUpSection(EventSectionObj section, GameObject sectionObject)
    {
        if (section.sectionParameters.Length != 4)
        {
            LogClass.DebugLogWarning($"Incorrect parameter count for event section (expected 4, got {section.sectionParameters.Length})", null);
            return;
        }

        // description data stored in the parameters:
        // 0. max skillup count (0 for unlimited)
        // 1. extra data tracking ID
        // 2. point ID
        // 3. cost per skillup

        var button = sectionObject.transform.Find("Button").GetComponent<UIButton>();
        var extraDataID = SafeToInt(section.sectionParameters[1]);
        var pointID = SafeToInt(section.sectionParameters[2]);
        var levelCost = SafeToInt(section.sectionParameters[3]);

        this.eventData.TryGetValue(extraDataID, out var extraData);
        extraData ??= new();

        // a bunch needs to be handled here, since the section may be locked.
        this.RefreshData_CharacterSkillUp(new() { obj = sectionObject, sectionData = section });

        EventDelegate.Set(button.onClick, () =>
        {
            var pointData = this.eventPoints.FirstOrDefault(x => x.eventID == banner.eventID && x.pointID == pointID);
            if (pointData.ownedPoints < levelCost)
            {
                CommonMessageBox.Instance.ShowOk("You do not have enough points.", "", "OK", null);
                return;
            }

            if (!extraData.TryGetValue("summon_claimed_id", out var characterUIDStr))
            {
                CommonMessageBox.Instance.ShowOk("You need to select a Guardian first.", "", "OK", null);
                return;
            }

            var characterUID = SafeToInt(characterUIDStr);

            NetworkManager.Instance.SendPacket<HttpData_GetEventSkillUp>(new(banner.eventID, extraDataID), (result) =>
            {
                var oldCharacter = UserInfo.Instance.GetCharObj(characterUID);
                var newCharacter = UserInfo.Instance.UpdateCharacter(result["char"] as Dictionary<string, object>);
                var levelUI = UIManager.Instance.CreateSubUI(UIManager.eSUB_UI.UI_Char_Enchant_SkillLvUp) as UI_Char_Enchant_SkillLvUp;
                levelUI.GetComponent<UIPanel>().depth = 200;
                levelUI.SetData(oldCharacter, newCharacter);

                this.ReloadData();
            }, true);
        });
    }

    private void RefreshData_CharacterSkillUp(SectionObject section)
    {
        var background = section.obj.transform.Find("Background").GetComponent<UISprite>();
        var portrait = section.obj.transform.Find("Portrait").GetComponent<UISprite>();
        var name = section.obj.transform.Find("Name").GetComponent<UILabel>();
        var button = section.obj.transform.Find("Button").GetComponent<UIButton>();

        background.height = 760;

        var skills = new List<Transform>()
        {
            section.obj.transform.Find("Skill1"),
            section.obj.transform.Find("Skill2"),
            section.obj.transform.Find("Skill3"),
            section.obj.transform.Find("Skill4")
        };

        var extraDataID = SafeToInt(section.sectionData.sectionParameters[1]);
        this.eventData.TryGetValue(extraDataID, out var extraData);
        extraData ??= new();

        if (!extraData.TryGetValue("summon_claimed_id", out var characterUIDStr))
        {
            portrait.gameObject.SetActive(false);
            name.gameObject.SetActive(false);
            button.gameObject.SetActive(false);
            foreach(var skill in skills)
            {
                skill.gameObject.SetActive(false);
            }
            return;
        }

        portrait.gameObject.SetActive(true);
        name.gameObject.SetActive(true);
        button.gameObject.SetActive(true);
        foreach (var skill in skills)
        {
            skill.gameObject.SetActive(true);
        }

        var maxLevels = SafeToInt(section.sectionData.sectionParameters[0]);
        var pointID = SafeToInt(section.sectionData.sectionParameters[2]);
        var levelCost = SafeToInt(section.sectionData.sectionParameters[3]);

        var characterUID = SafeToInt(characterUIDStr);
        var characterData = UserInfo.Instance.GetCharObj(characterUID);
        var characterTable = TableManager.Instance.GetCharacterTable(characterData.mID);
        var characterRsc = TableManager.Instance.GetCharRscTable(characterData.mID);

        UIUtilityClass.SetSprite(characterRsc.mPortraitIngame, portrait);
        name.text = $"{characterTable.mCharNameStr} ({characterTable.mGrade}★)";

        var skillIndex = 0;
        var sourceSkillIndex = 0;
        foreach (var skill in characterTable.mSkillInfoList)
        {
            if (skillIndex > skills.Count)
            {
                LogClass.DebugLogWarning("Too many skills in CharacterSkillUp section!", null);
                break;
            }
            if (skill.mSkillTableID != 0 && skill.mNaturalTypeEnum == ESKILL_NATURAL_TYPE.NORMAL_SKILL)
            {
                var skillIcon = skills[skillIndex++];
                var skillDetail = TableManager.Instance.GetSkillTable(skill.mSkillTableID);

                UIUtilityClass.SetSprite(skillDetail._mIconSprite_k__BackingField, skillIcon.GetComponent<UISprite>());
                skillIcon.GetComponent<UISprite>().color = Color.white;
                skillIcon.transform.Find("Level").GetComponent<UILabel>().text = $"Lv. {characterData.mSkillLevels[sourceSkillIndex]} / {skill.mSkillMaxLevel}";

                EventDelegate.Set(skillIcon.GetComponent<UIButton>().onClick, () =>
                {
                    var tooltip = UIManager.Instance.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Skill_Tooltip) as UI_Popup_Skill_Tooltip;
                    tooltip.Init();
                    tooltip.transform.SetParent(skillIcon, false);
                    tooltip.transform.localPosition = new(-120, 160, 0);
                    tooltip.transform.GetComponent<UIPanel>().depth = 190;
                    tooltip.SetData_1(characterTable, characterTable.mAttackRangeTableID, skillDetail, characterData.mSkillLevels[sourceSkillIndex]);
                    StartCoroutine(this.FadeSkillTooltip(tooltip));
                });
            }
            sourceSkillIndex++;
        }

        while (skillIndex < skills.Count)
        {
            skills[skillIndex++].gameObject.SetActive(false);
            background.height -= 140;
        }

        button.transform.Find("Text").GetComponent<UILabel>().text = $"Level Up (-{levelCost})";
    }

    private void SetData_CraftGearSection(EventSectionObj section, GameObject sectionObject)
    {
        var selectedGear = -1;
        var selectedSet = -1;
        var selectedStat = -1;
        var lockedStats = new List<int>();

        // description data stored in the parameters:
        // 0. extra data tracking ID
        // 1. point ID
        // 2. build cost
        // 3. roll cost
        // 4. claim cost
        // 5. lock count
        var extraDataID = SafeToInt(section.sectionParameters[0]);
        var pointID = SafeToInt(section.sectionParameters[1]);
        var buildCost = SafeToInt(section.sectionParameters[2]);
        var rollCost = SafeToInt(section.sectionParameters[3]);
        var claimCost = SafeToInt(section.sectionParameters[4]);
        var lockCount = SafeToInt(section.sectionParameters[5]);

        var buildPanel = sectionObject.transform.Find("Panel_StartSelect");
        var craftPanel = sectionObject.transform.Find("Panel_Craft");

        this.eventData.TryGetValue(extraDataID, out var extraData);
        extraData ??= new();
        var isClaimed = extraData.ContainsKey("craft_gear_claimed");

        // refresh for craft vs build, this just swaps the active panel.
        this.RefreshData_CraftGear(new() { obj = sectionObject, sectionData = section });

        // setup build buttons
        var craftSlots = new Dictionary<int, Transform>();
        var craftSets = new Dictionary<int, Transform>();
        var craftStats = new Dictionary<int, Transform>();

        for (var slot = 2; slot < 8; slot++)
        {
            var slotIndex = slot;
            var nextSlot = buildPanel.Find($"Grid_Slots/Slot_Slot0{slot}");
            craftSlots[slotIndex] = nextSlot;
            EventDelegate.Set(nextSlot.GetComponent<UIButton>().onClick, () =>
            {
                selectedGear = slotIndex;
                foreach (var slot in craftSlots.Values)
                {
                    slot.Find("Selected").gameObject.SetActive(false);
                }
                craftSlots[selectedGear].Find("Selected").gameObject.SetActive(true);

                // update valid main stat selections
                selectedStat = -1;
                var possibleStats = TableManager.Instance.GetEquipmentTable().Values.Where(x => x.mSlot == (EEQUIPMENT_SLOT)selectedGear && x.mGrade == 6).Select(x => x.mMainOptionType).Distinct().ToList();
                foreach(var statSlot in craftStats)
                {
                    statSlot.Value.Find("Selected").gameObject.SetActive(false);
                    if (possibleStats.Contains((EEQUIPMENT_STAT_TYPE)statSlot.Key))
                    {
                        statSlot.Value.gameObject.SetActive(true);
                    }
                    else
                    {
                        statSlot.Value.gameObject.SetActive(false);
                    }
                }
            });
        }

        for (var set = 1; set < 13; set++)
        {
            var setIndex = set;
            var nextSet = buildPanel.Find($"Grid_Sets/Slot_Set{setIndex:D2}");
            craftSets[setIndex] = nextSet;
            EventDelegate.Set(nextSet.GetComponent<UIButton>().onClick, () =>
            {
                selectedSet = setIndex;
                foreach (var slot in craftSets.Values)
                {
                    slot.Find("Selected").gameObject.SetActive(false);
                }
                craftSets[selectedSet].Find("Selected").gameObject.SetActive(true);
            });
        }

        for(var stat = 1; stat < 13; stat++)
        {
            var statIndex = stat;
            var nextStat = buildPanel.Find($"Grid_Stats/Slot_Stat{statIndex:D2}");
            craftStats[statIndex] = nextStat;
            EventDelegate.Set(nextStat.GetComponent<UIButton>().onClick, () =>
            {
                selectedStat = statIndex;
                foreach (var slot in craftStats.Values)
                {
                    slot.Find("Selected").gameObject.SetActive(false);
                }
                craftStats[selectedStat].Find("Selected").gameObject.SetActive(true);
            });
        }

        for(var locked = 1; locked < 5; locked++)
        {
            var lockIndex = locked;
            var nextLock = craftPanel.Find($"Stat_Label{lockIndex}/Lock").GetComponent<UIButton>();
            nextLock.gameObject.SetActive(!isClaimed);
            EventDelegate.Set(nextLock.onClick, () =>
            {
                var isLocked = lockedStats.Contains(lockIndex);
                if (!isLocked && lockedStats.Count >= lockCount)
                {
                    CommonMessageBox.Instance.ShowOk($"You can only lock up to {lockCount} stats.", "", "OK", null);
                    return;
                }

                if (isLocked)
                {
                    lockedStats.Remove(lockIndex);
                    nextLock.transform.GetComponent<UISprite>().color = new Color32(100, 100, 100, 255);
                }
                else
                {
                    lockedStats.Add(lockIndex);
                    nextLock.transform.GetComponent<UISprite>().color = new Color32(255, 255, 255, 255);
                }
            });
        }

        var buildButton = buildPanel.Find("Button_Build").GetComponent<UIButton>();
        buildButton.transform.Find("Text").GetComponent<UILabel>().text = $"Start Crafting (-{buildCost})";
        EventDelegate.Set(buildButton.onClick, () =>
        {
            var pointData = this.eventPoints.FirstOrDefault(x => x.eventID == banner.eventID && x.pointID == pointID);
            if (pointData.ownedPoints < buildCost)
            {
                CommonMessageBox.Instance.ShowOk("You do not have enough points.", "", "OK", null);
                return;
            }

            if (selectedSet == -1 || selectedGear == -1)
            {
                CommonMessageBox.Instance.ShowOk("You must select a slot and a set first.", "", "OK", null);
                return;
            }

            // selectedSet + 1 is because set type 1 is for AWAKEN.
            NetworkManager.Instance.SendPacket<HttpData_GetEventCraftingRoll>(new(banner.eventID, extraDataID, selectedSet + 1, selectedGear, selectedStat), (result) =>
            {
                UIManager.Instance.CreateSubUI(UIManager.eSUB_UI.UI_Block);
                sunburstFx.transform.GetComponent<TweenAlpha>().delay = 0;
                sunburstFx.gameObject.SetActive(true);
                EventDelegate.Set(sunburstFx.onFinished, () =>
                {
                    sunburstFx.transform.GetComponent<TweenAlpha>().delay = 2.2f;
                    sunburstFx.gameObject.SetActive(false);
                    UIManager.Instance.DeleteSubUI(UIManager.eSUB_UI.UI_Block);
                    ReloadData();
                });
                sunburstFx.Play(true);
            }, true);
        });

        var rerollButton = craftPanel.Find("Button_Reroll").GetComponent<UIButton>();
        rerollButton.transform.Find("Text").GetComponent<UILabel>().text = $"Reroll (-{rollCost})";
        rerollButton.gameObject.SetActive(!isClaimed);
        EventDelegate.Set(rerollButton.onClick, () =>
        {
            var pointData = this.eventPoints.FirstOrDefault(x => x.eventID == banner.eventID && x.pointID == pointID);
            if (pointData.ownedPoints < rollCost)
            {
                CommonMessageBox.Instance.ShowOk("You do not have enough points.", "", "OK", null);
                return;
            }

            // set and gear and stat don't really matter here.
            NetworkManager.Instance.SendPacket<HttpData_GetEventCraftingRoll>(new(banner.eventID, extraDataID, selectedSet + 1, selectedGear, selectedStat, lockedStats), (result) =>
            {
                UIManager.Instance.CreateSubUI(UIManager.eSUB_UI.UI_Block);
                sunburstFx.transform.GetComponent<TweenAlpha>().delay = 0;
                sunburstFx.transform.GetComponent<TweenScale>().delay = 0;
                sunburstFx.gameObject.SetActive(true);
                EventDelegate.Set(sunburstFx.onFinished, () =>
                {
                    sunburstFx.transform.GetComponent<TweenAlpha>().delay = 2.2f;
                    sunburstFx.transform.GetComponent<TweenScale>().delay = 2.2f;
                    sunburstFx.gameObject.SetActive(false);
                    UIManager.Instance.DeleteSubUI(UIManager.eSUB_UI.UI_Block);
                    ReloadData();
                });
                sunburstFx.Play(true);
            }, true);
        });

        var claimButton = craftPanel.Find("Button_Claim").GetComponent<UIButton>();
        claimButton.transform.Find("Text").GetComponent<UILabel>().text = $"Claim (-{claimCost})";
        claimButton.gameObject.SetActive(!isClaimed);
        EventDelegate.Set(claimButton.onClick, () =>
        {
            var pointData = this.eventPoints.FirstOrDefault(x => x.eventID == banner.eventID && x.pointID == pointID);
            if (pointData.ownedPoints < claimCost)
            {
                CommonMessageBox.Instance.ShowOk("You do not have enough points.", "", "OK", null);
                return;
            }

            CommonMessageBox.Instance.ShowYesNo("Are you sure you want to claim this Equipment? You can't craft again after claiming.", "", "Claim Equipment", (result) =>
            {
                if (result != UI_MessageBox.Action.Yes) return;
                NetworkManager.Instance.SendPacket<HttpData_GetEventCraftingClaim>(new(banner.eventID, extraDataID), (result) =>
                {
                    var equipmentData = result["equipment"] as Dictionary<string, object>;
                    var newEquipment = ServerObjectParser.ParseEquipmentObj(equipmentData);
                    UserInfo.Instance.AddNewEquip(newEquipment);

                    var popup = UIManager.Instance.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Reward) as UI_Popup_Reward;
                    popup.Init(
                        TableManager.Instance.GetDescription("event_reward_03"),
                        TableManager.Instance.GetDescription("event_reward_04"),
                        new()
                        {
                            mItemType = EGAME_GOODS_TYPE.EQUIPMENT,
                            mReward_item_obj_list = new()
                            {
                                new() { mEquipObj = newEquipment }
                            }
                        },
                        this.ReloadData,
                        0,
                        string.Empty
                    );
                }, true);
            });
        });
    }

    private void RefreshData_CraftGear(SectionObject section)
    {
        var buildPanel = section.obj.transform.Find("Panel_StartSelect");
        var craftPanel = section.obj.transform.Find("Panel_Craft");

        var extraDataID = SafeToInt(section.sectionData.sectionParameters[0]);
        this.eventData.TryGetValue(extraDataID, out var extraData);
        extraData ??= new();

        if (extraData.TryGetValue("craft_gear_id", out var craftGearIDStr))
        {
            buildPanel.gameObject.SetActive(false);
            craftPanel.gameObject.SetActive(true);

            var craftGearID = SafeToInt(craftGearIDStr);
            var equipmentTable = TableManager.Instance.GetEquipmentMainTable(craftGearID);
            var equipObj = new EquipmentObj() { mID = craftGearID };

            var mainStatText = UIUtilityClass.GetDescription_StatName(equipmentTable.mMainOptionType);

            // update stats
            if (extraData.TryGetValue("craft_gear_prefix", out var craftGearPrefix))
            {
                craftPanel.Find("Stat_Prefix").gameObject.SetActive(true);
                craftPanel.Find("Stat_Prefix").GetComponent<UILabel>().text = $"{mainStatText} ({this.GetEquipmentStatString(craftGearPrefix)})";
                equipObj.mPrefix_opt_type = (EEQUIPMENT_STAT_TYPE)SafeToInt(craftGearPrefix.Split(";")[0]);
            }
            else
            {
                craftPanel.Find("Stat_Prefix").gameObject.SetActive(true);
                craftPanel.Find("Stat_Prefix").GetComponent<UILabel>().text = mainStatText;
            }

            craftPanel.Find("Stat_Label1").GetComponent<UILabel>().text = this.GetEquipmentStatString(extraData["craft_gear_stat1"]);
            craftPanel.Find("Stat_Label2").GetComponent<UILabel>().text = this.GetEquipmentStatString(extraData["craft_gear_stat2"]);
            craftPanel.Find("Stat_Label3").GetComponent<UILabel>().text = this.GetEquipmentStatString(extraData["craft_gear_stat3"]);
            craftPanel.Find("Stat_Label4").GetComponent<UILabel>().text = this.GetEquipmentStatString(extraData["craft_gear_stat4"]);

            UIUtilityClass.SetCommonRsc(craftPanel.Find("Icon").GetComponent<UISprite>(), equipmentTable.mResource);
            craftPanel.Find("Icon_Set").GetComponent<UISprite>().spriteName = $"ui_common_set_icon_{((int)equipmentTable.mSetType - 1):D2}";
            craftPanel.Find("Title").GetComponent<UILabel>().text = UIUtilityClass.GetEquipName(equipObj);
        }
        else
        {
            buildPanel.gameObject.SetActive(true);
            craftPanel.gameObject.SetActive(false);
        }
    }

    private void SetData_ProgressPurchaseSection(EventSectionObj section, GameObject sectionObject)
    {
        if (section.sectionParameters.Length != 5)
        {
            LogClass.DebugLogWarning($"Incorrect parameter count for event section (expected 5, got {section.sectionParameters.Length})", null);
            return;
        }

        var icon = sectionObject.transform.Find("Icon").GetComponent<UISprite>();
        var content = sectionObject.transform.Find("Description").GetComponent<UILabel>();
        var button = sectionObject.transform.Find("Button").GetComponent<UIButton>();
        var bg = sectionObject.transform.Find("Background").GetComponent<UIEventTrigger>();

        // description data stored in the parameters:
        // 0. icon image resource
        // 1. description content (str)
        // 2. claim ID (view into event_rewards)
        // 3. claim cost
        // 4. point ID

        var claimID = SafeToInt(section.sectionParameters[2]);
        var claimData = TableManager.Instance.GetEventClaim(section.eventID, claimID);

        var claimCost = SafeToInt(section.sectionParameters[3]);
        var pointID = SafeToInt(section.sectionParameters[4]);

        var rewardIcon = section.sectionParameters[0];
        UIUtilityClass.SetSprite(rewardIcon, icon);

        var descriptionStr = section.sectionParameters[1];
        content.text = TableManager.Instance.GetDescription(descriptionStr);

        this.RefreshData_ProgressPurchase(new() { sectionData = section, obj = sectionObject });

        EventDelegate.Set(button.onClick, () =>
        {
            var pointData = this.eventPoints.FirstOrDefault(x => x.eventID == banner.eventID && x.pointID == pointID);
            if (pointData.ownedPoints < claimCost)
            {
                CommonMessageBox.Instance.ShowOk("You do not have enough points.", "", "OK", null);
                return;
            }

            this.ClaimProgressReward(claimData, pointData, claimCost, (success) =>
            {
                this.ReloadData();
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

    private void RefreshData_ProgressPurchase(SectionObject section)
    {
        var claimID = SafeToInt(section.sectionData.sectionParameters[2]);
        var claimData = TableManager.Instance.GetEventClaim(banner.eventID, claimID);
        var claimCost = SafeToInt(section.sectionData.sectionParameters[3]);
        var pointID = SafeToInt(section.sectionData.sectionParameters[4]);
        var pointData = this.eventPoints.FirstOrDefault(x => x.eventID == banner.eventID && x.pointID == pointID);

        var button = section.obj.transform.Find("Button").GetComponent<UIButton>();
        var progress = section.obj.transform.Find("Button").GetComponent<UISprite>();
        var progressText = section.obj.transform.Find("Button/Text").GetComponent<UILabel>();

        var icon = button.transform.Find("Icon").GetComponent<UISprite>();
        UIUtilityClass.SetCommonRsc(icon, this.GetRewardResource(claimData.packageReward));

        if (pointData.ownedPoints >= claimCost)
        {
            progress.spriteName = "ui_event_tap01";
            progressText.text = $"Claim (-{claimCost})";
            button.isEnabled = true;
        }
        else
        {
            progress.spriteName = "ui_event_tap02";
            progressText.text = "Not Enough Points";
            button.isEnabled = false;
        }
    }

    private IEnumerator FadeSkillTooltip(UI_Popup_Skill_Tooltip tooltip)
    {
        yield return new WaitForSeconds(0.7f);
        tooltip.FadeOut();
    }

    private void CreateSummonSlot(string summonText, UISprite gridIcon, UISprite gridDirection, GameObject prefab)
    {
        var summonID = SafeToInt(summonText);
        var resourceTable = TableManager.Instance.GetCharRscTable(summonID);
        var characterTable = TableManager.Instance.GetCharacterTable(summonID);
        UIUtilityClass.SetSprite(resourceTable.mPortraitSprite, gridIcon);
        gridDirection.spriteName = $"ui_common_mark-p{(int)TableManager.Instance.GetAttackRangeTable(characterTable.mAttackRangeTableID).mAttackRangeTypeEnum}";
        gridIcon.gameObject.SetActive(true);
        gridDirection.gameObject.SetActive(true);

        EventDelegate.Set(prefab.GetComponent<UIEventTrigger>().onLongTouch, () =>
        {
            var popup = UIManager.Instance.CreateSubUI(UIManager.eSUB_UI.UI_Popup_PlayerInfo) as UI_Popup_PlayerInfo;
            popup.Init(summonID, 1, false, new());
        });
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

    private string GetEquipmentStatString(string data)
    {
        var dataType = (EEQUIPMENT_STAT_TYPE)SafeToInt(data.Split(";")[0]);
        var dataValue = SafeToInt(data.Split(";")[1]);

        return $"{UIUtilityClass.GetDescription_StatName(dataType)} {UIUtilityClass.GetDescription_StatValue_1(dataType, dataValue)}";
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

    private void ParseEventExtraData(Dictionary<string, object> result)
    {
        this.eventData = new();
        if (!result.TryGetValue("event_extra_data", out var dict))
        {
            return;
        }

        var progressList = dict as List<object>;
        foreach (var item in progressList)
        {
            var progressObj = item as Dictionary<string, object>;
            var trackingID = Convert.ToInt32(progressObj["tracking_id"]);
            this.eventData.TryAdd(trackingID, new());
            this.eventData[trackingID][progressObj["data_key"] as string] = progressObj["data_value"] as string;
        }
    }
}