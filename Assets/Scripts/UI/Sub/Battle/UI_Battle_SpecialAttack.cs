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

}