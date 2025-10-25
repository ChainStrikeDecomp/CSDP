using System;
using UnityEngine;

public class UI_Battle_MidBoss_Appear : MonoBehaviour
{
    private UIPlayTween KBAIKKALGIM;
    private ParticleSystem[] GLODAFGNEEK;
    private UILabel LJGPIBIDCMC;

    public void Init()
    {
        Transform pTVar1;
        UIPlayTween pUVar2;
        ParticleSystem[] pUVar3;
        UILabel pUVar4;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Stage-Middleboss");
        pUVar2 = pTVar1.GetComponent<UIPlayTween>();
        this.KBAIKKALGIM = pUVar2;
        pUVar3 = this.GetComponentsInChildren<ParticleSystem>();
        this.GLODAFGNEEK = pUVar3;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Stage-Middleboss/Label-Middlebossname");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        this.LJGPIBIDCMC = pUVar4;
        return;
    }

    public void Show(BattlePawn HLIPFBEGJFP, Action IFPABIPOPIC)
    {
        GameObject BGPFPBHEKJL;
        string LNENGBAHBKI;
        UILabel this_02;
        ParticleSystem[] pPVar2;
        uint uVar3;

        BGPFPBHEKJL = this.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
        this.KBAIKKALGIM.Play(true);
        // binds: IFPABIPOPIC
        EventDelegate.Set(this.KBAIKKALGIM.onFinished, () => IFPABIPOPIC.Invoke());
        uVar3 = 0;
        while (true)
        {
            if ((this.GLODAFGNEEK.Length) <= (uVar3))
            {
                break;
            }
            pPVar2 = this.GLODAFGNEEK;
            pPVar2[uVar3].Play();
            uVar3 = (uVar3) + (1);
        }
        this_02 = this.LJGPIBIDCMC;
        LNENGBAHBKI = HLIPFBEGJFP.GetName();
        this_02.text = LNENGBAHBKI;
        SoundHelper.Play("se_ui_adventure_mid_boss", 0.0f);
        return;
    }
}