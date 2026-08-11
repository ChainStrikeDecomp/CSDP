using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static GameDefine;

public class UI_Result_Sub_UserLv : MonoBehaviour
{
    private UIPlayTween AKBPOPMDFAD; // 0x18
    private ParticleSystem[] NLCCMGFNOAG; // 0x20
    private UILabel BCNEHLGKABM; // 0x28
    private UIProgressBar CMAHBDOBENA; // 0x30
    private UILabel DPFHBBJNCLL; // 0x38
    private bool _IKDFODBMCFJ_k__BackingField; // 0x40

    public void Init()
    {
        Transform pTVar1;
        UIPlayTween pUVar2;
        ParticleSystem[] pUVar3;
        UserInfo pUVar4;
        TableManager pTVar5;
        UILabel pUVar6;
        object IPJKHGDPJFJ;
        string pSVar7;
        float fVar8;
        UserInfoObj GStack_3c0;
        GameDefine.UserExpStr GStack_2f8;
        UserInfoObj GStack_2e0;
        GameDefine.UserExpStr GStack_218;
        int local_200;
        int local_1c0;
        UserInfoObj GStack_138;
        float local_64;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Progress Bar/Group_Gauge Fx");
        pUVar2 = pTVar1.GetComponent<UIPlayTween>();
        this.AKBPOPMDFAD = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Progress Bar/Group_Gauge Fx");
        pUVar3 = pTVar1.GetComponentsInChildren<ParticleSystem>();
        this.NLCCMGFNOAG = pUVar3;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Progress Bar");
        var pUVar2_1 = pTVar1.GetComponent<UIProgressBar>();
        this.CMAHBDOBENA = pUVar2_1;
        pUVar4 = UserInfo.Instance;
        GStack_138 = pUVar4.UserInfoObj;
        pTVar5 = TableManager.Instance;
        pUVar4 = UserInfo.Instance;
        var local_200_1 = pUVar4.UserInfoObj;
        GStack_218 = pTVar5.GetUserLevel(local_200_1.mLevel);
        fVar8 = UIUtilityClass.CalcUserLevelPercent(GStack_138.mExp, GStack_218.mExp, true);
        pUVar2_1.value = fVar8;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Progress Bar/Label_Per");
        pUVar6 = pTVar1.GetComponent<UILabel>();
        this.BCNEHLGKABM = pUVar6;
        pTVar5 = TableManager.Instance;
        pUVar4 = UserInfo.Instance;
        GStack_2e0 = pUVar4.UserInfoObj;
        GStack_2f8 = pTVar5.GetUserLevel(GStack_2e0.mLevel);
        pUVar4 = UserInfo.Instance;
        GStack_3c0 = pUVar4.UserInfoObj;
        pUVar6 = this.BCNEHLGKABM;
        if ((GStack_3c0.mLevel) < (GStack_2f8.mMax_level))
        {
            fVar8 = this.CMAHBDOBENA.value;
            local_64 = Mathf.Max(((fVar8) * (100.0f)) + (-(0.05f)), 0.0f);
            IPJKHGDPJFJ = Inlined.FUN_0120842c(local_64, "0.0");
            pSVar7 = UtilityClass.StrFormat("{0}%", IPJKHGDPJFJ);
        }
        else
        {
            pTVar5 = TableManager.Instance;
            pSVar7 = pTVar5.GetDescription("common0024");
        }
        pUVar6.text = pSVar7;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Label_Lv");
        pUVar6 = pTVar1.GetComponent<UILabel>();
        this.DPFHBBJNCLL = pUVar6;
        pTVar5 = TableManager.Instance;
        pSVar7 = pTVar5.GetDescription("battleready0021");
        pUVar4 = UserInfo.Instance;
        GStack_138 = pUVar4.UserInfoObj;
        local_200 = GStack_138.mLevel;
        pSVar7 = UtilityClass.StrFormat(pSVar7, local_200);
        pUVar6.text = pSVar7;
        this._IKDFODBMCFJ_k__BackingField = false;
        return;
    }

    public void DoUserExpEffect(Dictionary<string, object> GDCDAPAAKAG)
    {
        IEnumerator routine;

        routine = this.StartUserExp(GDCDAPAAKAG);
        this.StartCoroutine(routine);
        return;
    }

}