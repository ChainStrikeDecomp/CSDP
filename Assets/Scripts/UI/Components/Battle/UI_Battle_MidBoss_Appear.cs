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

}