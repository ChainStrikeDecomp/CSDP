using UnityEngine;

public class UI_Battle_SpecialAttack : BaseSubUI
{
    private UIPlayTween KBAIKKALGIM;
    private ParticleSystem[] GLODAFGNEEK;

    public void Init()
    {
        Transform pTVar1;
        UIPlayTween this_00;
        GameObject BGPFPBHEKJL;
        ParticleSystem[] pSVar2;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group/Text_1");
        UIUtilityClass.SetTextImageSprite(pTVar1);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group/Text_2");
        UIUtilityClass.SetTextImageSprite(pTVar1);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group");
        this_00 = pTVar1.GetComponent<UIPlayTween>();
        this.KBAIKKALGIM = this_00;
        BGPFPBHEKJL = this_00.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
        pTVar1 = this.transform;
        pSVar2 = pTVar1.GetComponentsInChildren<ParticleSystem>(true);
        this.GLODAFGNEEK = pSVar2;
        return;
    }

    public void Show(bool ONABENKMFJP)
    {
        GameObject BGPFPBHEKJL;
        ParticleSystem[] pPVar3;
        int uVar4;

        BGPFPBHEKJL = this.KBAIKKALGIM.gameObject;
        if (!(ONABENKMFJP))
        {
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
            return;
        }
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
        this.KBAIKKALGIM.Play(true);
        uVar4 = 0;
        while (true)
        {
            if ((this.GLODAFGNEEK.Length) <= (uVar4))
            {
                return;
            }
            pPVar3 = this.GLODAFGNEEK;
            if ((pPVar3.Length) <= (uVar4))
            {
                break;
            }
            pPVar3[uVar4].Play();
            uVar4 = (uVar4) + (1);
        }
    }
}