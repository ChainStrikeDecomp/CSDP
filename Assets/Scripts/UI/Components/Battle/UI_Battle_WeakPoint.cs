using System;
using UnityEngine;
using static GameDefine;

public class UI_Battle_WeakPoint : MonoBehaviour
{
    private UIPlayTween JMIAMFFECDP;
    private UILabel HMGCLOLDDJD;
    private BattlePawn PODKGCPKEGF;
    private int HJBAKMCLLNM;
    private string PDDCFLLLGBN;

    public virtual void Awake()
    {
        InitResolution();
    }

    public void InitResolution()
    {
        UIPanel[] pSVar1;
        UIManager pAVar2;
        Transform FHKGDJFLLPL;
        Transform IBNKMPLPCIK;
        UIManager pUVar3;
        UICamera this_00;
        Camera ABNFLBGGMOM;
        UIRect pUVar5;
        Transform pTVar6;
        int uVar7;

        pSVar1 = this.GetComponentsInChildren<UIPanel>(true);
        pAVar2 = UIManager.Instance;
        FHKGDJFLLPL = pAVar2.mSpFullScreen.transform;
        pAVar2 = UIManager.Instance;
        IBNKMPLPCIK = pAVar2.mSpDeviceScreen.transform;
        pUVar3 = UIManager.Instance;
        this_00 = pUVar3.mUiCamera;
        ABNFLBGGMOM = this_00.cachedCamera;
        uVar7 = 0;
        while (true)
        {
            if ((pSVar1.Length) <= (uVar7))
            {
                break;
            }
            pUVar5 = pSVar1[uVar7].GetComponent<UIRect>();
            pTVar6 = this.transform;
            pUVar3 = UIManager.Instance;
            var auStack_80 = pUVar3.mDeviceScreenTableData;
            var auStack_a0 = auStack_80;
            UIUtilityClass.Resolution_1(pUVar5, pTVar6, auStack_a0, FHKGDJFLLPL, IBNKMPLPCIK, ABNFLBGGMOM);
            uVar7 = (uVar7) + (1);
        }
        var pSVar1_00 = this.GetComponentsInChildren<UIWidget>(true);
        uVar7 = 0;
        while (true)
        {
            if ((pSVar1_00.Length) <= (uVar7))
            {
                return;
            }
            if ((pSVar1_00[uVar7]) == (null))
            {
                break;
            }
            pUVar5 = pSVar1_00[uVar7].GetComponent<UIRect>();
            pTVar6 = this.transform;
            pUVar3 = UIManager.Instance;
            var auStack_80 = pUVar3.mDeviceScreenTableData;
            var auStack_c0 = auStack_80;
            UIUtilityClass.Resolution_1(pUVar5, pTVar6, auStack_c0, FHKGDJFLLPL, IBNKMPLPCIK, ABNFLBGGMOM);
            uVar7 = (uVar7) + (1);
        }
    }

    public void Update()
    {
        bool bVar1;
        string pSVar3;
        BattlePawn x;
        UILabel this_00;
        AppliedSpellStr local_1e8;

        x = this.PODKGCPKEGF;
        bVar1 = x == null;
        if (!(bVar1))
        {
            bVar1 = this.PODKGCPKEGF.IsDead();
            if (!(bVar1))
            {
                local_1e8 = this.PODKGCPKEGF.GetAppliedSpellBySpellType(GameDefine.ESPELL_TYPE.WEAK_NAKEDNESS);
                if ((local_1e8.mSpellInfo.mTableID) < (1))
                {
                    this.Hide();
                }
                else if (this.HJBAKMCLLNM != local_1e8.mKeepTurn_Current)
                {
                    this.HJBAKMCLLNM = local_1e8.mKeepTurn_Current;
                    this_00 = this.HMGCLOLDDJD;
                    pSVar3 = this.PDDCFLLLGBN;
                    local_1e8.mUID = local_1e8.mKeepTurn_Current;
                    pSVar3 = string.Format(pSVar3, local_1e8.ToString());
                    this_00.text = pSVar3;
                }
                return;
            }
        }
        this.Hide();
        return;
    }

    public void Hide()
    {
        GameObject BGPFPBHEKJL;
        BGPFPBHEKJL = this.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
        return;
    }

    public void Init()
    {
        Transform pTVar1;
        UIPlayTween pUVar2;
        UILabel pUVar3;
        TableManager pTVar4;
        string pSVar5;
        string arg1;

        pTVar1 = this.transform;
        pUVar2 = pTVar1.GetComponent<UIPlayTween>();
        this.JMIAMFFECDP = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_WeakPoint/Label_Text");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.HMGCLOLDDJD = pUVar3;
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("skill_51201");
        pTVar4 = TableManager.Instance;
        arg1 = pTVar4.GetDescription("battleready0069");
        pSVar5 = string.Format("{0} [ffff00]{1}", pSVar5, arg1);
        this.PDDCFLLLGBN = pSVar5;
        return;
    }

    public void Show(BattlePawn JOLNENHDAAN)
    {
        GameObject BGPFPBHEKJL;

        this.PODKGCPKEGF = JOLNENHDAAN;
        BGPFPBHEKJL = this.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
        this.JMIAMFFECDP.Play(true);
        this.HJBAKMCLLNM = -(1);
        this.Update();
        return;
    }
}