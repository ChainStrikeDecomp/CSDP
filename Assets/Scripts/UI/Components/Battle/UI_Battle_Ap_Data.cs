using UnityEngine;

public class UI_Battle_Ap_Data : MonoBehaviour
{
    private Effect GEJFCIDANIL;
    private Effect KGMBECFNGPF;
    private Effect PIIHDOKJAAD;
    private Effect HFAGAPLLIBF;
    private Effect BLMOEJGGPNP;
    private int LAKCHBIFDOA;
    private WaitForSeconds MBINCOOHNBI;
    private Coroutine INJOOEHKFPO;
    private WaitForSeconds LBCJPBPFFAD;
    private WaitForSeconds BDHLDFMPDPA;

    public struct Effect
    {
        public ParticleSystem[] mPss;
        public UIPlayTween mPt;
        public GameObject mGo;
    }

    public UI_Battle_Ap_Data()
    {
        LBCJPBPFFAD = new(0.2f);
        BDHLDFMPDPA = new(1.5f);
    }

    public void Init(int FGNBLEPEEJI)
    {
        WaitForSeconds this_00;
        Transform pTVar1;
        GameObject pGVar2;
        ParticleSystem[] pUVar3;
        UIPlayTween pUVar4;

        this.LAKCHBIFDOA = FGNBLEPEEJI;
        this_00 = new((FGNBLEPEEJI) * (0.1f));
        this.MBINCOOHNBI = this_00;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Loop");
        pGVar2 = pTVar1.gameObject;
        this.GEJFCIDANIL.mGo = pGVar2;
        pUVar3 = pGVar2.GetComponentsInChildren<ParticleSystem>(true);
        pGVar2 = this.GEJFCIDANIL.mGo;
        this.GEJFCIDANIL.mPss = pUVar3;
        pUVar4 = pGVar2.GetComponent<UIPlayTween>();
        this.GEJFCIDANIL.mPt = pUVar4;
        pGVar2 = this.GEJFCIDANIL.mGo;
        UtilityClass.SetActiveSafe(pGVar2, false);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Start");
        pGVar2 = pTVar1.gameObject;
        this.KGMBECFNGPF.mGo = pGVar2;
        pUVar3 = pGVar2.GetComponentsInChildren<ParticleSystem>(true);
        pGVar2 = this.KGMBECFNGPF.mGo;
        this.KGMBECFNGPF.mPss = pUVar3;
        pUVar4 = pGVar2.GetComponent<UIPlayTween>();
        this.KGMBECFNGPF.mPt = pUVar4;
        UtilityClass.SetActiveSafe(this.KGMBECFNGPF.mGo, false);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Restart");
        pGVar2 = pTVar1.gameObject;
        this.PIIHDOKJAAD.mGo = pGVar2;
        pUVar3 = pGVar2.GetComponentsInChildren<ParticleSystem>(true);
        pGVar2 = this.PIIHDOKJAAD.mGo;
        this.PIIHDOKJAAD.mPss = pUVar3;
        pUVar4 = pGVar2.GetComponent<UIPlayTween>();
        this.PIIHDOKJAAD.mPt = pUVar4;
        UtilityClass.SetActiveSafe(this.PIIHDOKJAAD.mGo, false);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_End");
        pGVar2 = pTVar1.gameObject;
        this.HFAGAPLLIBF.mGo = pGVar2;
        pUVar3 = pGVar2.GetComponentsInChildren<ParticleSystem>(true);
        pGVar2 = this.HFAGAPLLIBF.mGo;
        this.HFAGAPLLIBF.mPss = pUVar3;
        pUVar4 = pGVar2.GetComponent<UIPlayTween>();
        this.HFAGAPLLIBF.mPt = pUVar4;
        UtilityClass.SetActiveSafe(this.HFAGAPLLIBF.mGo, false);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Break");
        pGVar2 = pTVar1.gameObject;
        this.BLMOEJGGPNP.mGo = pGVar2;
        pUVar3 = pGVar2.GetComponentsInChildren<ParticleSystem>(true);
        this.BLMOEJGGPNP.mPss = pUVar3;
        UtilityClass.SetActiveSafe(this.BLMOEJGGPNP.mGo, false);
        return;
    }

}