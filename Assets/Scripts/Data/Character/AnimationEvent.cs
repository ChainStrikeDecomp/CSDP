using System;
using System.Collections;
using UnityEngine;

public class AnimationEvent : MonoBehaviour
{
    private Pawn JHGMMLLPKOE;
    private XArgParser BJJLFFPEGPJ;
    public EventFunc mEventFunc;

    public delegate void EventFunc(string BJEFENJMLAH);

    public AnimationEvent()
    {
        this.BJJLFFPEGPJ = new();
    }

    public void Start()
    {
        bool bVar2;
        int iVar3;
        GameObject pGVar4;
        Pawn pPVar5;
        Transform pTVar6;
        BattleToolManager this_00;
        BattlePawn IGBLBAECHJP;

        pGVar4 = this.gameObject;
        pPVar5 = pGVar4.GetComponentInParent<Pawn>();
        this.JHGMMLLPKOE = pPVar5;
        bVar2 = pPVar5 == null;
        if (bVar2)
        {
            pGVar4 = this.gameObject;
            pPVar5 = pGVar4.GetComponentInParent<BattlePawn>();
            this.JHGMMLLPKOE = pPVar5;
        }
        bVar2 = EditorGameOption.IsBattleToolMode;
        if (bVar2)
        {
            pPVar5 = this.JHGMMLLPKOE;
            bVar2 = pPVar5 == null;
            if (bVar2)
            {
                pGVar4 = this.gameObject;
                iVar3 = pGVar4.layer;
                if ((iVar3) == (8))
                {
                    pGVar4 = this.gameObject;
                    pTVar6 = pGVar4.transform;
                    pTVar6 = pTVar6.root;
                    pGVar4 = pTVar6.gameObject;
                    pPVar5 = pGVar4.AddComponent<BattlePawn>();
                    this.JHGMMLLPKOE = pPVar5;
                    this_00 = BattleToolManager.Instance;
                    IGBLBAECHJP = this.JHGMMLLPKOE as BattlePawn;
                    this_00.CreateBattleToolSceneCharacter(IGBLBAECHJP);
                }
            }
        }
        return;
    }

    public void ReceiveAnimEvent(string DOHKEPLHLIO)
    {
        bool bVar1;
        char[] separator;
        string[] pSVar3;
        Pawn pPVar4;

        pPVar4 = this.JHGMMLLPKOE;
        bVar1 = pPVar4 != null;
        if (bVar1)
        {
            pPVar4 = this.JHGMMLLPKOE;
            pPVar4.OnReceiveAnimEvent(DOHKEPLHLIO);
            return;
        }
        separator = new char[1];
        separator[0] = '_';
        pSVar3 = DOHKEPLHLIO.Split(separator);
        bVar1 = pSVar3[0] == "gamespeed";
        if (bVar1)
        {
            this.GameSpeed(DOHKEPLHLIO);
            return;
        }
        if ((this.mEventFunc) != (null))
        {
            this.mEventFunc.Invoke(DOHKEPLHLIO);
            return;
        }
        return;
    }

    public void PlaySound(string IKDDFLFAMGN)
    {
        bool bVar2;
        BattlePawn this_00;
        BattlePawn x;

        x = this.JHGMMLLPKOE as BattlePawn;
        bVar2 = x != null;
        if (bVar2)
        {
            this_00 = this.JHGMMLLPKOE as BattlePawn;
            bVar2 = this_00.IsReturnToPosForCoopAttackRunSound();
            if (bVar2)
            {
                return;
            }
        }
        SoundHelper.Play(IKDDFLFAMGN, 0.0f);
        return;
    }

    public void GameSpeed(string DOHKEPLHLIO)
    {
        bool bVar1;
        int iVar2;
        string this_00;
        char[] separator;
        string[] pSVar4;
        int iVar5;
        string value;
        float HEHNOGJAGJD;
        float NDJCGBPNBFM;
        float MFNPGDNGJEN;
        float LDKCHIGCKMO;

        iVar2 = "gamespeed".Length;
        this_00 = DOHKEPLHLIO.Substring((iVar2) + (1));
        bVar1 = this_00.Contains("_");
        if (bVar1)
        {
            separator = new char[1];
            separator[0] = '_';
            pSVar4 = this_00.Split(separator);
            value = pSVar4[0];
            HEHNOGJAGJD = Convert.ToSingle(value);
            this_00 = pSVar4[1];
            NDJCGBPNBFM = Convert.ToSingle(this_00);
            MFNPGDNGJEN = -(1.0f);
            iVar5 = pSVar4.Length;
            if ((2) < (iVar5))
            {
                this_00 = pSVar4[2];
                MFNPGDNGJEN = Convert.ToSingle(this_00);
                iVar5 = pSVar4.Length;
            }
            LDKCHIGCKMO = -(1.0f);
            if ((3) < (iVar5))
            {
                this_00 = pSVar4[3];
                LDKCHIGCKMO = Convert.ToSingle(this_00);
            }
        }
        else
        {
            HEHNOGJAGJD = Convert.ToSingle(this_00);
            MFNPGDNGJEN = -(1.0f);
            NDJCGBPNBFM = -(1.0f);
            LDKCHIGCKMO = MFNPGDNGJEN;
        }
        this.StartCoroutine(CoroutineGameSpeedEvent(HEHNOGJAGJD, NDJCGBPNBFM, MFNPGDNGJEN, LDKCHIGCKMO));
        return;
    }

    public IEnumerator CoroutineGameSpeedEvent(float HEHNOGJAGJD, float NDJCGBPNBFM, float MFNPGDNGJEN, float LDKCHIGCKMO)
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;
        float fInterpolationTimeOut = LDKCHIGCKMO;
        float fSpeed = HEHNOGJAGJD;
        float fRollBackTime = NDJCGBPNBFM;
        float fInterpolationTimeIn = MFNPGDNGJEN;

        float IAOKOODDCDA = 0;
        float HBIFEFEHPEJ = 0;

        WaitForSeconds this_00;
        TimeController pTVar1;
        int iVar2;
        float fVar3;
        float fVar4;
        float fVar5;

        while (true)
        {
            switch (DKPPOLODFOJ)
            {
                case 0:
                    DKPPOLODFOJ = -(1);
                    IAOKOODDCDA = 0.0f;
                    fVar3 = Time.timeScale;
                    HBIFEFEHPEJ = fVar3;
                    break;
                case 1:
                    DKPPOLODFOJ = -(1);
                    break;
                case 2:
                    fVar3 = fInterpolationTimeOut;
                    DKPPOLODFOJ = -(1);
                    if ((0.0) < (fVar3))
                    {
                        IAOKOODDCDA = 0.0f;
                        fVar4 = 0.0f;
                        if ((fVar4) < (fVar3))
                        {
                            fVar3 = Time.timeScale;
                            fVar3 = Mathf.Max(1e-06f, fVar3);
                            fVar5 = IAOKOODDCDA;
                            fVar4 = Time.deltaTime;
                            fVar5 = (fVar5) + ((fVar4) / (fVar3));
                            IAOKOODDCDA = fVar5;
                            fVar3 = Mathf.Lerp(fSpeed, 1.0f, (fVar5) / (fInterpolationTimeOut));
                            pTVar1 = TimeController.Instance;
                            pTVar1.NotifyChangeSlow(fVar3);
                            iVar2 = 3;
                            HNDLHAEMIJF = null;
                            DKPPOLODFOJ = iVar2;
                            yield return HNDLHAEMIJF; continue;
                        }
                        pTVar1 = TimeController.Instance;
                        pTVar1.NotifyChangeSlow(1.0f);
                        yield break;
                    }
                    pTVar1 = TimeController.Instance;
                    pTVar1.NotifyChangeSlow(1.0f);
                    yield break;
                case 3:
                    fVar3 = fInterpolationTimeOut;
                    fVar4 = IAOKOODDCDA;
                    DKPPOLODFOJ = -(1);
                    if ((fVar4) < (fVar3))
                    {
                        fVar3 = Time.timeScale;
                        fVar3 = Mathf.Max(1e-06f, fVar3);
                        fVar5 = IAOKOODDCDA;
                        fVar4 = Time.deltaTime;
                        fVar5 = (fVar5) + ((fVar4) / (fVar3));
                        IAOKOODDCDA = fVar5;
                        fVar3 = Mathf.Lerp(fSpeed, 1.0f, (fVar5) / (fInterpolationTimeOut));
                        pTVar1 = TimeController.Instance;
                        pTVar1.NotifyChangeSlow(fVar3);
                        iVar2 = 3;
                        HNDLHAEMIJF = null;
                        DKPPOLODFOJ = iVar2;
                        yield return HNDLHAEMIJF; continue;
                    }
                    pTVar1 = TimeController.Instance;
                    pTVar1.NotifyChangeSlow(1.0f);
                    yield break;
                default:
                    yield break;
            }
            if ((IAOKOODDCDA) < (fInterpolationTimeIn))
            {
                fVar3 = Time.timeScale;
                fVar3 = Mathf.Max(1e-06f, fVar3);
                fVar5 = IAOKOODDCDA;
                fVar4 = Time.deltaTime;
                fVar5 = (fVar5) + ((fVar4) / (fVar3));
                IAOKOODDCDA = fVar5;
                fVar3 = Mathf.Lerp(HBIFEFEHPEJ, fSpeed, (fVar5) / (fInterpolationTimeIn));
                pTVar1 = TimeController.Instance;
                pTVar1.NotifyChangeSlow(fVar3);
                HNDLHAEMIJF = null;
                DKPPOLODFOJ = 1;
                yield return HNDLHAEMIJF; continue;
            }
            pTVar1 = TimeController.Instance;
            pTVar1.NotifyChangeSlow(fSpeed);
            fVar3 = fRollBackTime;
            if ((0.0) < (fVar3))
            {
                this_00 = new(fVar3);
                HNDLHAEMIJF = this_00;
                iVar2 = 2;
                DKPPOLODFOJ = iVar2;
                yield return HNDLHAEMIJF; continue;
            }
            yield break;
        }
    }

    public void HideStart(string LIONCDHNHCF)
    {
        bool bVar2;
        BattlePawn this_00;
        Pawn x;

        x = this.JHGMMLLPKOE as BattlePawn;
        bVar2 = x != null;
        if (!(bVar2))
        {
            return;
        }
        this_00 = this.JHGMMLLPKOE as BattlePawn;
        this_00.OnReceiveAnimEvent_HideEvent(LIONCDHNHCF);
        return;
    }

    public void StopEffect(string DOHKEPLHLIO)
    {
        bool bVar1;
        string pSVar2;
        string pSVar3;
        Pawn pPVar4;

        pPVar4 = this.JHGMMLLPKOE;
        bVar1 = pPVar4 == null;
        if (!(bVar1))
        {
            this.BJJLFFPEGPJ.DoParse(DOHKEPLHLIO);
            bVar1 = this.BJJLFFPEGPJ.ContainsKey("res");
            if (!(bVar1))
            {
                pPVar4 = this.JHGMMLLPKOE;
                pPVar4.OnStopEffect(DOHKEPLHLIO);
                return;
            }
            pSVar2 = this.BJJLFFPEGPJ.GetString("res", null);
            pSVar3 = this.BJJLFFPEGPJ.GetString("effect", null);
            if (((pSVar2) != (null)) && ((pSVar3) != (null)))
            {
                pPVar4 = this.JHGMMLLPKOE;
                pPVar4.OnStopEffect_1(pSVar2, pSVar3);
                return;
            }
        }
        return;
    }
}