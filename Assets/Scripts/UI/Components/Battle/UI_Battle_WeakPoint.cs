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

    private void InitResolution()
    {
        throw new NotImplementedException();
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

}