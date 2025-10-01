using System;
using UnityEngine;

public class UI_Goal_Ready_Pvp : BaseSubUI
{
    private Data[] DHCIFAOFEFL;

    public enum eTYPE
    {
        DEFAULT = 0,
        GUILD = 1,
        WORLDBOSS = 2,
        WORLDBOSS_ATTACK = 3,
        ONLYONEATTACKRANGE = 4
    }

    public struct Data
    {
        public UILabel mLbIng;
        public UILabel mLbClear;
        public UILabel mLbFail;
        public GameObject mGo;
    }

    public override void UpdateTarget()
    {
        GameObject this_00;
        this_00 = this.gameObject;
        this_00.SetActive(false);
        return;
    }

    public void Init(eTYPE EODEHPPLFGM)
    {
        throw new NotImplementedException();
    }
}