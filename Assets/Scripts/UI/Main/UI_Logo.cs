using System;
using System.Collections;
using UnityEngine;
using static EventDelegate;

public class UI_Logo : BaseMainUI
{
    private const float BDLGBABJCJI = 0.8f;
    private WaitForSeconds KDMFJOENAKA;
    private UISprite JJGJFBPCPGP;
    private UISprite CBPGLPPJNOK;

    public override void Awake()
    {
        float iVar1;
        float iVar2;
        Transform pTVar3;
        UISprite pUVar4;
        GameObject BGPFPBHEKJL;

        base.Awake();
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Bg");
        pUVar4 = pTVar3.GetComponent<UISprite>();
        this.JJGJFBPCPGP = pUVar4;
        BGPFPBHEKJL = pUVar4.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Com2us");
        pUVar4 = pTVar3.GetComponent<UISprite>();
        this.CBPGLPPJNOK = pUVar4;
        pUVar4.alpha = 0;
        iVar1 = Screen.width;
        iVar2 = Screen.height;
        this.CBPGLPPJNOK.width = (int) (((iVar1 / iVar2 / 0.5625f) * (720.0f * 0.5f)) + 0.5f);
        return;
    }

    public void Start()
    {
        bool bVar1;
        IEnumerator routine;
        UISprite x;

        x = this.CBPGLPPJNOK;
        bVar1 = x != null;
        if (bVar1)
        {
            routine = this.BeginFadeInOut();
            this.StartCoroutine(routine);
            return;
        }
        DoNext();
        return;
    }

    private IEnumerator BeginFadeInOut()
    {
        GameObject BGPFPBHEKJL;
        IEnumerator pIVar1;
        Coroutine pCVar2;
        int iVar3 = 0;
        WaitForSeconds pWVar4;
        UI_Logo this_00;
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        while (true)
        {
            if ((4) < (DKPPOLODFOJ))
            {
                yield break;
            }
            this_00 = this;
            switch (DKPPOLODFOJ)
            {
                case 0:
                    DKPPOLODFOJ = -(1);
                    BGPFPBHEKJL = this_00.JJGJFBPCPGP.gameObject;
                    UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
                    pWVar4 = this_00.KDMFJOENAKA;
                    DKPPOLODFOJ = 1;
                    HNDLHAEMIJF = pWVar4;
                    yield return HNDLHAEMIJF;
                    continue;
                case 1:
                    DKPPOLODFOJ = -(1);
                    pIVar1 = this_00.FadeIn();
                    pCVar2 = this_00.StartCoroutine(pIVar1);
                    iVar3 = 2;
                    HNDLHAEMIJF = pCVar2;
                    break;
                case 2:
                    DKPPOLODFOJ = -(1);
                    pWVar4 = this_00.KDMFJOENAKA;
                    DKPPOLODFOJ = 3;
                    HNDLHAEMIJF = pWVar4;
                    yield return HNDLHAEMIJF;
                    continue;
                case 3:
                    DKPPOLODFOJ = -(1);
                    pIVar1 = this_00.FadeOut();
                    pCVar2 = this_00.StartCoroutine(pIVar1);
                    HNDLHAEMIJF = pCVar2;
                    iVar3 = 4;
                    break;
                case 4:
                    DKPPOLODFOJ = -(1);
                    if ((this_00) != (null))
                    {
                        DoNext();
                        yield break;
                    }
                    break;
            }
            DKPPOLODFOJ = iVar3;
            yield return HNDLHAEMIJF;
        }
    }

    private IEnumerator FadeOut()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;
        GameObject KPABBBGBLAP;
        TweenAlpha this_00;
        UISprite this_02;
        UI_Logo pUVar2;

        bool isExist = false;

        while (true)
        {
            if ((DKPPOLODFOJ) == (1))
            {
                DKPPOLODFOJ = -(1);
            }
            else
            {
                if ((DKPPOLODFOJ) != (0))
                {
                    yield break;
                }
                DKPPOLODFOJ = -(1);
                pUVar2 = this;
                isExist = true;
                this_02 = pUVar2.CBPGLPPJNOK;
                KPABBBGBLAP = this_02.gameObject;
                this_00 = TweenAlpha.Begin(KPABBBGBLAP, 0.8f, 0.0f, 0.0f);
                this_00.AddOnFinished(() => { isExist = false; });
            }
            if ((isExist) == (false))
            {
                yield break;
            }
            HNDLHAEMIJF = null;
            DKPPOLODFOJ = 1;
            yield return HNDLHAEMIJF;
            continue;
        }
    }

    private IEnumerator FadeIn()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;
        GameObject KPABBBGBLAP;
        TweenAlpha this_00;
        UISprite this_02;
        UI_Logo pUVar2;

        bool isExist = false;

        while(true)
        {
            if ((DKPPOLODFOJ) == (1))
            {
                DKPPOLODFOJ = -(1);
            }
            else
            {
                if ((DKPPOLODFOJ) != (0))
                {
                    yield break;
                }
                DKPPOLODFOJ = -(1);
                pUVar2 = this;
                this_02 = pUVar2.CBPGLPPJNOK;
                KPABBBGBLAP = this_02.gameObject;
                this_00 = TweenAlpha.Begin(KPABBBGBLAP, 0.8f, 1.0f, 0.0f);
                isExist = true;
                this_00.AddOnFinished(() => { isExist = false; });
            }
            if ((isExist) == (false))
            {
                yield break;
            }
            HNDLHAEMIJF = null;
            DKPPOLODFOJ = 1;
            yield return HNDLHAEMIJF;
            continue;
        }
    }

    public UI_Logo()
    {
        WaitForSeconds this_00;

        this_00 = new(0.2f);
        this.KDMFJOENAKA = this_00;
    }

    public void DoNext()
    {
        UPSceneManager this_00;

        this_00 = UPSceneManager.Instance;
        this_00.ChangeScene(UPSceneManager.SceneType.Title, false, null);
        return;
    }

}