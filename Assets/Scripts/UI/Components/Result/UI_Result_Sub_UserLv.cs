using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static GameDefine;
using static UPResourceManager;

public class UI_Result_Sub_UserLv : MonoBehaviour
{
    private UIPlayTween AKBPOPMDFAD; // 0x18
    private ParticleSystem[] NLCCMGFNOAG; // 0x20
    private UILabel BCNEHLGKABM; // 0x28
    private UIProgressBar CMAHBDOBENA; // 0x30
    private UILabel DPFHBBJNCLL; // 0x38
    public bool _IKDFODBMCFJ_k__BackingField; // 0x40

    public bool mLevelUp { get => _IKDFODBMCFJ_k__BackingField; }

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

    public IEnumerator StartUserExp(Dictionary<string, object> receiveData)
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        int iVar1;
        int iVar2;
        bool bVar3;
        int iVar5;
        TableManager pTVar6;
        UserInfo pUVar7;
        object value;
        string pSVar8;
        object pOVar9;
        UILabel pUVar11;
        UIProgressBar pUVar12;
        ParticleSystem[] pPVar13;
        uint uVar14;
        UI_Result_Sub_UserLv pUVar15;
        float fVar16;
        float fVar17;
        UserInfoObj GStack_218;
        UserExpStr GStack_150;

        var CIOIGNONMFB = 0;
        var CBHACEAHLBL = 0;
        var LHPGPMCLMFN = 0;
        var IGAGEEJIKNN = 0;
        var ECKDOEOAMMP = 0;
        var KJIFHAJNGMC = false;

        while (true)
        {
            var fStack_54 = 0.0f;
            pUVar15 = this;
            if ((DKPPOLODFOJ) == (1))
            {
                DKPPOLODFOJ = -(1);
                pTVar6 = TableManager.Instance;
                var auStack_138 = pTVar6.GetUserLevel(CIOIGNONMFB);
                if ((auStack_138.mMax_level) == (CIOIGNONMFB))
                {
                    pTVar6 = TableManager.Instance;
                    auStack_138 = pTVar6.GetUserLevel(CIOIGNONMFB);
                    pUVar12 = pUVar15.CMAHBDOBENA;
                    if ((auStack_138.mMax_level) == (CIOIGNONMFB))
                    {
                        pUVar12.value = 1.0f;
                        pUVar11 = pUVar15.BCNEHLGKABM;
                        pTVar6 = TableManager.Instance;
                        pSVar8 = pTVar6.GetDescription("common0024");
                    }
                    else
                    {
                        iVar1 = CBHACEAHLBL;
                        iVar2 = LHPGPMCLMFN;
                        fVar16 = UIUtilityClass.CalcUserLevelPercent(iVar2, iVar1, true);
                        pUVar12.value = fVar16;
                        pUVar11 = pUVar15.BCNEHLGKABM;
                        fVar16 = pUVar15.CMAHBDOBENA.value;
                        fStack_54 = Mathf.Max(((fVar16) * (100.0f)) + (-(0.05f)), 0.0f);
                        pOVar9 = Inlined.FUN_0120842c(fStack_54, "0.0");
                        pSVar8 = UtilityClass.StrFormat("{0}%", pOVar9);
                    }
                    if ((pUVar11) != (null))
                    {
                        pUVar11.text = pSVar8;
                        SoundHelper.Stop_1("se_battle_result_gauge_loop");
                        yield break;
                    }
                }
                if ((CIOIGNONMFB) == (IGAGEEJIKNN))
                {
                    iVar1 = CBHACEAHLBL;
                    iVar2 = LHPGPMCLMFN;
                    fVar16 = pUVar15.CMAHBDOBENA.value;
                    if ((((iVar2) / ((float) iVar1)) + (-(0.0001f))) <= (fVar16))
                    {
                        pTVar6 = TableManager.Instance;
                        auStack_138 = pTVar6.GetUserLevel(CIOIGNONMFB);
                        pUVar12 = pUVar15.CMAHBDOBENA;
                        if ((auStack_138.mMax_level) == (CIOIGNONMFB))
                        {
                            pUVar12.value = 1.0f;
                            pUVar11 = pUVar15.BCNEHLGKABM;
                            pTVar6 = TableManager.Instance;
                            pSVar8 = pTVar6.GetDescription("common0024");
                        }
                        else
                        {
                            iVar1 = CBHACEAHLBL;
                            iVar2 = LHPGPMCLMFN;
                            fVar16 = UIUtilityClass.CalcUserLevelPercent(iVar2, iVar1, true);
                            pUVar12.value = fVar16;
                            pUVar11 = pUVar15.BCNEHLGKABM;
                            fVar16 = pUVar15.CMAHBDOBENA.value;
                            fStack_54 = Mathf.Max(((fVar16) * (100.0f)) + (-(0.05f)), 0.0f);
                            pOVar9 = Inlined.FUN_0120842c(fStack_54, "0.0");
                            pSVar8 = UtilityClass.StrFormat("{0}%", pOVar9);
                        }
                        if ((pUVar11) != (null))
                        {
                            pUVar11.text = pSVar8;
                            SoundHelper.Stop_1("se_battle_result_gauge_loop");
                            yield break;
                        }
                    }
                }
                pUVar12 = pUVar15.CMAHBDOBENA;
                fVar16 = pUVar12.value;
                fVar17 = Time.deltaTime;
                pUVar12.value = (fVar16) + (((fVar17) * (ECKDOEOAMMP)) / ((float) CBHACEAHLBL));
                pUVar11 = pUVar15.BCNEHLGKABM;
                fVar16 = pUVar15.CMAHBDOBENA.value;
                fStack_54 = Mathf.Max(((fVar16) * (100.0f)) + (-(0.05f)), 0.0f);
                pOVar9 = Inlined.FUN_0120842c(fStack_54, "0.0");
                pSVar8 = UtilityClass.StrFormat("{0}%", pOVar9);
                pUVar11.text = pSVar8;
                if ((KJIFHAJNGMC) == (false))
                {
                    SoundHelper.Play("se_battle_result_gauge_loop", 0.0f);
                    KJIFHAJNGMC = true;
                }
                if ((CIOIGNONMFB) < (IGAGEEJIKNN))
                {
                    fVar16 = pUVar15.CMAHBDOBENA.value;
                    if ((1.0) <= (fVar16))
                    {
                        CIOIGNONMFB = (CIOIGNONMFB) + (1);
                        pUVar11 = pUVar15.DPFHBBJNCLL;
                        pTVar6 = TableManager.Instance;
                        pSVar8 = pTVar6.GetDescription("battleready0021");
                        pSVar8 = UtilityClass.StrFormat(pSVar8, CIOIGNONMFB);
                        pUVar11.text = pSVar8;
                        pTVar6 = TableManager.Instance;
                        auStack_138 = pTVar6.GetUserLevel(CIOIGNONMFB);
                        CBHACEAHLBL = auStack_138.mExp;
                        pUVar15.CMAHBDOBENA.value = 0.0f;
                        pUVar15.AKBPOPMDFAD.Play(true);
                        uVar14 = 0;
                        while (true)
                        {
                            if ((pUVar15.NLCCMGFNOAG.Length) <= (uVar14))
                            {
                                break;
                            }
                            pPVar13 = pUVar15.NLCCMGFNOAG;
                            pPVar13[uVar14].Play();
                            uVar14 = (uVar14) + (1);
                        }
                        pUVar15._IKDFODBMCFJ_k__BackingField = true;
                    }
                }
            }
            else
            {
                if ((DKPPOLODFOJ) != (0))
                {
                    yield break;
                }
                DKPPOLODFOJ = -(1);
                pTVar6 = TableManager.Instance;
                pUVar7 = UserInfo.Instance;
                var auStack_138 = pUVar7.UserInfoObj;
                GStack_150 = pTVar6.GetUserLevel(auStack_138.mLevel);
                CBHACEAHLBL = GStack_150.mExp;
                pUVar7 = UserInfo.Instance;
                GStack_218 = pUVar7.UserInfoObj;
                LHPGPMCLMFN = 0;
                bVar3 = receiveData.ContainsKey("user_exp");
                if (bVar3)
                {
                    value = receiveData["user_exp"];
                    iVar5 = Convert.ToInt32(value);
                    LHPGPMCLMFN = iVar5;
                    pUVar7 = UserInfo.Instance;
                    pUVar7.SetUserExp(LHPGPMCLMFN);
                }
                pUVar7 = UserInfo.Instance;
                auStack_138 = pUVar7.UserInfoObj;
                CIOIGNONMFB = auStack_138.mLevel;
                IGAGEEJIKNN = 0;
                bVar3 = receiveData.ContainsKey("user_level");
                if (bVar3)
                {
                    value = receiveData["user_level"];
                    iVar5 = Convert.ToInt32(value);
                    IGAGEEJIKNN = iVar5;
                    pUVar7 = UserInfo.Instance;
                    pUVar7.SetUserLevel(IGAGEEJIKNN);
                }
                iVar5 = this.GetGainedExp(CIOIGNONMFB, IGAGEEJIKNN, GStack_218.mExp, LHPGPMCLMFN);
                ECKDOEOAMMP = iVar5;
                KJIFHAJNGMC = false;
            }
            HNDLHAEMIJF = null;
            DKPPOLODFOJ = 1;
            yield return HNDLHAEMIJF; continue;
        }
    }

    public int GetGainedExp(int HOBAECHIJCC, int OAHOMMCKAIB, int FCHHGHJKABH, int MJILEADMBMK)
    {
        TableManager this_00;
        int iVar1;
        UserExpStr GStack_68;

        if ((HOBAECHIJCC) < (OAHOMMCKAIB))
        {
            iVar1 = 0;
            do
            {
                this_00 = TableManager.Instance;
                GStack_68 = this_00.GetUserLevel(HOBAECHIJCC);
                HOBAECHIJCC = (HOBAECHIJCC) + (1);
                iVar1 = (GStack_68.mExp) + (iVar1);
            } while ((OAHOMMCKAIB) != (HOBAECHIJCC));
        }
        else
        {
            iVar1 = 0;
        }
        return ((MJILEADMBMK) - (FCHHGHJKABH)) + (iVar1);
    }

    public void ShowLevelUpEffect(Action HCEJIEGCLAG, Action ACNMKHLKKMF)
    {
        UIManager this_00;
        UI_User_Levelup this_01;

        this_00 = UIManager.Instance;
        this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_User_Levelup) as UI_User_Levelup;
        this_01.Init(HCEJIEGCLAG, ACNMKHLKKMF);
        return;
    }

}