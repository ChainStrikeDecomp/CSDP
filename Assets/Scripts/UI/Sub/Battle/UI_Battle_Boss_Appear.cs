using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using static GameDefine;

public class UI_Battle_Boss_Appear : BaseSubUI
{
    private UIPlayTween DHIKBNDNDID;
    private Action MCFJIPGEHJB;
    private UILabel OICLKFIGOJL;
    private Transform IODMOAHIIGM;
    private Material CBPFOBOBICF;
    private Animation BGFNHFJKCBK;
    private float EEPALJEHMPP;
    private ParticleSystem[] GLODAFGNEEK;
    private WaitForSeconds IOGJAPNPEBD;
    private WaitForSeconds CGHIBKNHPKD;

    public override void Awake()
    {
        UIManager this_00;
        Transform OHJPMCMDAFE;
        GameDefine.DeviceScreenTableDataStr GStack_40;

        this_00 = UIManager.Instance;
        GStack_40 = this_00.mDeviceScreenTableData;
        if ((GStack_40.mNotch) != (false))
        {
            OHJPMCMDAFE = this.transform;
            UIUtilityClass.SetScale(OHJPMCMDAFE);
        }
        base.Awake();
        return;
    }

    public UI_Battle_Boss_Appear()
    {
        this.IOGJAPNPEBD = new(0.35f);
    }

    public void Init()
    {
        Animator pUVar1;
        Transform pTVar2;
        UILabel pUVar3;
        TableManager this_00;
        string LNENGBAHBKI;
        WaitForSeconds this_01;
        ParticleSystem[] pSVar4;
        float seconds;
        AnimatorStateInfo local_88;

        var pUVar1_Tween = this.GetComponent<UIPlayTween>();
        this.DHIKBNDNDID = pUVar1_Tween;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Appear_namebase/Main");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        this.OICLKFIGOJL = pUVar3;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Appear_portrait/PortraitPos");
        this.IODMOAHIIGM = pTVar2;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Appear_namebase/Sub");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        this_00 = TableManager.Instance;
        LNENGBAHBKI = this_00.GetDescription("selectstage_0018");
        pUVar3.text = LNENGBAHBKI;
        pUVar1 = this.GetComponent<Animator>();
        local_88 = pUVar1.GetCurrentAnimatorStateInfo(0);
        seconds = local_88.length;
        this.EEPALJEHMPP = seconds;
        this_01 = new(seconds);
        this.CGHIBKNHPKD = this_01;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Light/Particle_Spark 3");
        pSVar4 = pTVar2.GetComponentsInChildren<ParticleSystem>(true);
        this.GLODAFGNEEK = pSVar4;
        return;
    }

    public void Show(BattlePawn IGBLBAECHJP, Action IFPABIPOPIC)
    {
        bool bVar1;
        int EEMBMICGNJJ;
        GameObject BGPFPBHEKJL;
        TableManager this_00;
        UPResourceManager this_01;
        GameObject this_02;
        Transform this_03;
        IEnumerator routine;
        SkinnedMeshRenderer pMVar2;
        Animation pMVar2_a;
        Material this_04;
        string pSVar3;
        ParticleSystem[] pPVar5;
        uint uVar6;
        UILabel this_05;
        CharRscTableStr GStack_c8;

        BGPFPBHEKJL = this.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
        this.MCFJIPGEHJB = IFPABIPOPIC;
        this_00 = TableManager.Instance;
        EEMBMICGNJJ = IGBLBAECHJP.GetCharacterTableID();
        GStack_c8 = this_00.GetCharRscTable(EEMBMICGNJJ);
        bVar1 = GStack_c8.mPortraitDirection != "0";
        if ((bVar1) && GStack_c8.mPortraitDirection != string.Empty)
        {
            this_01 = UPResourceManager.Instance;
            this_02 = this_01.LoadResource<GameObject>(GStack_c8.mPortraitDirection, null, -(1), null, UPSoundManager.Type.None);
            this_03 = this_02.transform;
            this_03.parent = this.IODMOAHIIGM;
            routine = this.SetBossActive(this_02);
            this.StartCoroutine(routine);
            pMVar2 = this_02.GetComponentInChildren<SkinnedMeshRenderer>();
            bVar1 = pMVar2 != null;
            if (bVar1)
            {
                this_04 = pMVar2.material;
                this.CBPFOBOBICF = this_04;
                this_04.SetFloat("_Brightness", 0.0f);
            }
            pMVar2_a = this_02.GetComponentInChildren<Animation>();
            this.BGFNHFJKCBK = pMVar2_a;
            bVar1 = pMVar2_a != null;
            if (bVar1)
            {
                this.BGFNHFJKCBK.playAutomatically = false;
            }
        }
        else
        {
            pSVar3 = string.Concat("No portrait direction provided for table! ", GStack_c8.mTableIDStr);
            LogClass.DebugLogError(pSVar3, null);
        }
        this_05 = this.OICLKFIGOJL;
        pSVar3 = IGBLBAECHJP.GetName();
        this_05.text = pSVar3;
        this.DHIKBNDNDID.Play(true);
        uVar6 = 0;
        while (true)
        {
            if ((this.GLODAFGNEEK.Length) <= (uVar6))
            {
                SoundHelper.Play("se_ui_adventure_boss", 0.0f);
                return;
            }
            pPVar5 = this.GLODAFGNEEK;
            if ((pPVar5.Length) <= (uVar6))
            {
                break;
            }
            pPVar5[uVar6].Play(false);
            uVar6 = (uVar6) + (1);
        }
    }

    public IEnumerator SetBossActive(GameObject goBoss)
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        WaitForSeconds pWVar1;
        UI_Battle_Boss_Appear this_00;
        GameObject pGVar2;

        while (true)
        {
            this_00 = this;
            if ((DKPPOLODFOJ) == (1))
            {
                DKPPOLODFOJ = -(1);
                pGVar2 = goBoss;
                UtilityClass.SetActiveSafe(pGVar2, true);
                this_00.ShowBoss();
            }
            else if (DKPPOLODFOJ == 0)
            {
                DKPPOLODFOJ = -(1);
                pGVar2 = goBoss;
                UtilityClass.SetActiveSafe(pGVar2, false);
                if ((this_00) != (null))
                {
                    pWVar1 = this_00.IOGJAPNPEBD;
                    DKPPOLODFOJ = 1;
                    HNDLHAEMIJF = pWVar1;
                    yield return HNDLHAEMIJF; continue;
                }
            }
            yield break;
        }
    }

    public void ShowBoss()
    {
        bool bVar1;
        IEnumerator routine;
        Material x;
 
        x = this.CBPFOBOBICF;
        bVar1 = x != null;
        if (bVar1)
        {
            var method_00 = this.StartBright();
            this.StartCoroutine(method_00);
        }
        routine = this.EndAni();
        this.StartCoroutine(routine);
        return;
    }

    public IEnumerator EndAni()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        GameObject BGPFPBHEKJL;
        WaitForSeconds pWVar1;
        UI_Battle_Boss_Appear this_00;

        this_00 = this;
        while (true)
        {
            if ((DKPPOLODFOJ) == (1))
            {
                DKPPOLODFOJ = -(1);
                this_00.MCFJIPGEHJB.Invoke();
                BGPFPBHEKJL = this_00.gameObject;
                UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
            }
            else if (DKPPOLODFOJ == 0)
            {
                DKPPOLODFOJ = -(1);
                if ((this_00) != (null))
                {
                    pWVar1 = this_00.CGHIBKNHPKD;
                    DKPPOLODFOJ = 1;
                    HNDLHAEMIJF = pWVar1;
                    yield return HNDLHAEMIJF; continue;
                }
            }
            yield break;
        }
    }

    public IEnumerator StartBright()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;
        float BCLFKKDDFOJ = 0;

        UI_Battle_Boss_Appear this_00;
        float fVar1;
        float fVar2;

        while (true)
        {
            if ((DKPPOLODFOJ) == (1))
            {
                this_00 = this;
                fVar2 = BCLFKKDDFOJ;
                DKPPOLODFOJ = -(1);
                fVar1 = Time.fixedDeltaTime;
                fVar2 = (fVar2) + ((fVar1) + (fVar1));
                BCLFKKDDFOJ = fVar2;
                this_00.CBPFOBOBICF.SetFloat("_Brightness", fVar2);
                if ((1.0) < (BCLFKKDDFOJ))
                {
                    this_00.StartBossAni();
                    yield break;
                }
            }
            else
            {
                if ((DKPPOLODFOJ) != (0))
                {
                    yield break;
                }
                DKPPOLODFOJ = -(1);
                BCLFKKDDFOJ = 0.0f;
            }
            HNDLHAEMIJF = null;
            DKPPOLODFOJ = 1;
            yield return HNDLHAEMIJF; continue;
        }
    }

    public void StartBossAni()
    {
        bool bVar1;
        Animation x;

        x = this.BGFNHFJKCBK;
        bVar1 = x != null;
        if (bVar1)
        {
            this.BGFNHFJKCBK.Play();
            return;
        }
        return;
    }

    private void OnDisable()
    {
        Debug.Log("aaa");
    }
}