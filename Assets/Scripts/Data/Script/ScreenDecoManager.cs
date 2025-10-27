using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ScreenDecoManager : ScriptableObject
{
    private List<GameObject> mScreenEffect;

    public ScreenDecoManager()
    {
        List<GameObject> this_00;

        this_00 = new();
        this.mScreenEffect = this_00;
    }

    public void NotifyLoading(int PKHHJLDHBED)
    {
        Vector3 value;
        string HCHAAJELBLG;
        bool bVar1;
        TableManager this_00;
        UPResourceManager this_01;
        GameObject item;
        Transform this_02;
        BattleCamera this_03;
        Camera this_04;
        Transform value_00;
        int LILCPCEJMAP;
        Quaternion value_01;
        Vector3 auStack_d8_v;

        if ((0) < (PKHHJLDHBED))
        {
            LILCPCEJMAP = 0;
            do
            {
                this_00 = TableManager.Instance;
                var auStack_d8 = this_00.GetMapTableByRound(LILCPCEJMAP);
                HCHAAJELBLG = auStack_d8.mScreenDecoEffectNameStr;
                this_01 = UPResourceManager.Instance;
                item = this_01.LoadResource<GameObject>(HCHAAJELBLG, null, -(1), null, UPSoundManager.Type.None);
                bVar1 = item != null;
                if (bVar1)
                {
                    this_02 = item.transform;
                    this_03 = BattleCamera.Instance;
                    this_04 = this_03.GetDecoCamera();
                    value_00 = this_04.transform;
                    this_02.parent = value_00;
                    auStack_d8_v = new(0, 2.83f, 6.93f);
                    value = auStack_d8_v;
                    this_02.localPosition = value;
                    value_01 = Quaternion.identity;
                    this_02.localRotation = value_01;
                    UtilityClass.SetActiveSafe(item, false);
                    this.mScreenEffect.Add(item);
                }
                LILCPCEJMAP = (LILCPCEJMAP) + (1);
            } while ((PKHHJLDHBED) != (LILCPCEJMAP));
        }
        return;
    }

    public void NotifyPrepareRound(int LILCPCEJMAP, int IDHGKKFODNL)
    {
        bool bVar1;
        GameObject x;
        BattleCamera this_00;
        Camera this_01;
        GameObject BGPFPBHEKJL;
        int NIAOLDPKEHA;

        if ((0) < (IDHGKKFODNL))
        {
            NIAOLDPKEHA = 0;
            do
            {
                x = this.GetEffect(NIAOLDPKEHA);
                bVar1 = x == null;
                if (!(bVar1))
                {
                    UtilityClass.SetActiveSafe(x, (LILCPCEJMAP) == (NIAOLDPKEHA));
                    this_00 = BattleCamera.Instance;
                    this_01 = this_00.GetDecoCamera();
                    BGPFPBHEKJL = this_01.gameObject;
                    UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
                }
                NIAOLDPKEHA = (NIAOLDPKEHA) + (1);
            } while ((IDHGKKFODNL) != (NIAOLDPKEHA));
        }
        return;
    }

    public GameObject GetEffect(int NIAOLDPKEHA)
    {
        int iVar1;
        GameObject pDVar2;

        if ((-(1)) < (NIAOLDPKEHA))
        {
            iVar1 = this.mScreenEffect.Count;
            if ((NIAOLDPKEHA) < (iVar1))
            {
                if ((this.mScreenEffect) != (null))
                {
                    pDVar2 = this.mScreenEffect[NIAOLDPKEHA];
                    return pDVar2;
                }
            }
        }
        return null;
    }

    public void EndHide()
    {
        int LNOKEIINEIP;
        Stage this_00;

        this_00 = Stage.Instance;
        LNOKEIINEIP = this_00.CurrentRoundIndex;
        this.SetVisible(LNOKEIINEIP, true);
        return;
    }

    public void SetVisible(int LNOKEIINEIP, bool POCNBNHDDBG)
    {
        bool bVar1;
        GameObject x;
        BattleCamera this_00;
        Camera this_01;
        GameObject BGPFPBHEKJL;

        x = this.GetEffect(LNOKEIINEIP);
        bVar1 = x == null;
        if (bVar1)
        {
            return;
        }
        UtilityClass.SetActiveSafe(x, POCNBNHDDBG);
        this_00 = BattleCamera.Instance;
        this_01 = this_00.GetDecoCamera();
        BGPFPBHEKJL = this_01.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, POCNBNHDDBG);
        return;
    }

    public void StartHide()
    {
        int LNOKEIINEIP;
        Stage this_00;

        this_00 = Stage.Instance;
        LNOKEIINEIP = this_00.CurrentRoundIndex;
        this.SetVisible(LNOKEIINEIP, false);
        return;
    }
}