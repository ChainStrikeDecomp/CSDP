using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static GameDefine;
using static UPResourceManager;

public class BaseStoryUI : MonoBehaviour
{
    private Queue<GameDefine.StoryTableStr> NOLECACLPFK;
    private Dictionary<string, UnityEngine.Object> KHJEIGOKPEN;
    private Transform _LIKDLNEJFCK_k__BackingField;
    private GameObject _FKAMOBGOFLJ_k__BackingField;

    public BaseStoryUI()
    {
        Queue<StoryTableStr> this_00;
        Dictionary<string, UnityEngine.Object> this_01;

        this_00 = new();
        this.NOLECACLPFK = this_00;
        this_01 = new();
        this.KHJEIGOKPEN = this_01;
    }

    internal void Skip()
    {
        throw new NotImplementedException();
    }
}