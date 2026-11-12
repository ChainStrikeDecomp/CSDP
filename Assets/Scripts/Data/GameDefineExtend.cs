using System.Collections.Generic;
using UnityEngine;

public class GameDefineExtend
{
    public struct EventBannerObj
    {
        public int eventID;
        public long startsAt;
        public long endsAt;
        public string titleStr;
        public string descriptionStr;
        public string backgroundRes;
        public string iconRes;
        public Color titleGradientTop;
        public Color titleGradientBottom;
    }

    public struct EventSectionObj
    {
        public int eventID;
        public UI_EventView.SectionType sectionType;
        public string[] sectionParameters;
        public int lockTrackingID;
        public string lockTrackingKey;
        public string lockTrackingValue;
    }

    public struct EventQuestObj
    {
        public int eventID;
        public int questID;
        public int conditionMode;
        public int conditionType;
        public int requirement;
    }

    public struct EventRewardObj
    {
        public int eventID;
        public int claimID;
        public int claimType;
        public List<int> questList;
        public int pointID;
        public int pointReward;
        public int packageReward;
        public int claimLimit;
    }

    public struct EventDataObj
    {
        public int eventID;
        public int trackingID;
        public string key;
        public string value;
    }

    public struct EventQuestData
    {
        public int eventID;
        public int questID;
        public int progress;
    }

    public struct EventPointsData
    {
        public int eventID;
        public int pointID;
        public int ownedPoints;
        public int totalPoints;
    }

    public struct EventRewardData
    {
        public int eventID;
        public int claimID;
        public int claimCount;
    }
}