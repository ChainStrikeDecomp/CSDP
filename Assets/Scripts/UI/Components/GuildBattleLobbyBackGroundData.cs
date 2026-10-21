using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class GuildBattleLobbyBackGroundData : MonoBehaviour
{
    public Color colorFriend;
    public Color colorEnemy;
    public Color outLineColorFriend;
    public Color outLineColorEnemy;
    public float failStoneDimmed;
    public List<GroupPos> groupPosList;
    public BloomInfo bloomDay;
    public BloomInfo bloomNight;

    [Serializable]
    public class BloomInfo
    {
        public float threshold_Bloom;
        public float softKnee_Bloom;
        public float intensity_Bloom;
        public float radius_Bloom;
        public bool antiFlicker_Bloom;

        public BloomInfo()
        {
            this.antiFlicker_Bloom = true;
            this.intensity_Bloom = 0.8f;
            this.radius_Bloom = 2.5f;
            this.threshold_Bloom = 0.8f;
            this.softKnee_Bloom = 0.5f;
            return;
        }

    }

    [Serializable]
    public class GroupPos
    {
        public List<Transform> posList;

        public GroupPos()
        {
            this.posList = new();
        }
    }

    public GuildBattleLobbyBackGroundData()
    {
        List<GroupPos> this_00;
        Color CVar5;

        CVar5 = Color.green;
        this.outLineColorFriend = CVar5;
        CVar5 = Color.red;
        this.outLineColorEnemy = CVar5;
        this.failStoneDimmed = 0.6f;
        this_00 = new();
        this.groupPosList = this_00;
        this.bloomDay = new()
        {
            intensity_Bloom = 0.8f,
            radius_Bloom = 2.5f,
            threshold_Bloom = 0.8f,
            softKnee_Bloom = 0.5f,
            antiFlicker_Bloom = true
        };
        this.bloomNight = new()
        {
            intensity_Bloom = 0.8f,
            radius_Bloom = 2.5f,
            threshold_Bloom = 0.8f,
            softKnee_Bloom = 0.5f,
            antiFlicker_Bloom = true
        };
        return;
    }
}