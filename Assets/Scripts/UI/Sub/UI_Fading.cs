using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

public class UI_Fading : BaseSubUI
{
    private TweenAlpha CJFHKOCHLFA;
    private GameObject IOACHGEGEEF;
    private List<Action> GHHIEHKAMLF;
    private List<Action> CJIHFNIOINJ;
    private eDIRECTION PBGDDFMMMGK;
    private UIPlayTween JMIAMFFECDP;
    private UISprite NPHHEELFMDP;
    private UILabel MPAEICNKMAH;
    private readonly string[] LGABECNCPEL;
    private readonly string[] EJAMBFAOBNJ;
    private readonly string[] CCOFEPPNLDG;
    private readonly string[] AOKNNCOFNGP;
    private readonly string[] CLLKBNOFKJB;
    private readonly string[] CCBHCLOBMMP;

    public enum eDIRECTION
    {
        FORWARD = 0,
        BACKWARD = 1
    }

    public bool IsRunning
    {
        get
        {
            return 0.0f < this.NPHHEELFMDP.color.a;
        }
    }

    public override void Awake()
    {
        Transform pTVar1;
        TweenAlpha pTVar2;
        GameObject this_00;
        UILabel pUVar3;
        UISprite pUVar4;
        UIPlayTween pUVar5;

        base.Awake();
        pTVar1 = this.LOOBBJGDEEF.Find("Back");
        pTVar2 = pTVar1.GetComponent<TweenAlpha>();
        this.CJFHKOCHLFA = pTVar2;
        pTVar1 = this.LOOBBJGDEEF.Find("Back/Group_Icon");
        this_00 = pTVar1.gameObject;
        this.IOACHGEGEEF = this_00;
        this_00.SetActive(false);
        pTVar1 = this.LOOBBJGDEEF.Find("Back/Group_Icon/Label_Description");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.MPAEICNKMAH = pUVar3;
        pTVar1 = this.LOOBBJGDEEF.Find("Back");
        pUVar4 = pTVar1.GetComponent<UISprite>();
        this.NPHHEELFMDP = pUVar4;
        pUVar5 = this.IOACHGEGEEF.GetComponent<UIPlayTween>();
        this.JMIAMFFECDP = pUVar5;
        this.GHHIEHKAMLF = new();
        this.CJIHFNIOINJ = new();
        return;
    }

    public void BeginFade(UI_Fading.eDIRECTION GFOIJOCPIHG, float OJGPLCECPJI, bool AFDKOAIAINK, GameDefine.ELOADING_DESCRIPTION_TYPE JBJAIONCGEF, Action CLMJEMIFADL)
    {
        bool bVar2;
        int uVar3;
        RandomClass pRVar4;
        TableManager this_00;
        string ppSVar6;
        TweenAlpha pTVar7;
        UILabel this_02;
        string[] pSVar8;
        string pSVar9;
        GameObject BGPFPBHEKJL;

        bVar2 = this.IsRunning;
        if ((bVar2) && ((this.PBGDDFMMMGK) == (GFOIJOCPIHG)))
        {
            if ((CLMJEMIFADL) == (null))
            {
                return;
            }
            CLMJEMIFADL.Invoke();
            return;
        }
        BGPFPBHEKJL = this.IOACHGEGEEF;
        if ((GFOIJOCPIHG) != (eDIRECTION.FORWARD))
        {
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
            if (CLMJEMIFADL != null)
            {
                this.GHHIEHKAMLF.Add(CLMJEMIFADL);
            }
            this.PBGDDFMMMGK = GFOIJOCPIHG;
            this.CJFHKOCHLFA.duration = OJGPLCECPJI;
            pTVar7 = this.CJFHKOCHLFA;
            pTVar7.SetOnFinished(_BeginFade_b__18_0);
            pTVar7 = this.CJFHKOCHLFA;
            if ((this.PBGDDFMMMGK) == (0))
            {
                pTVar7.PlayForward();
                return;
            }
            if ((pTVar7.duration) < (0.01f))
            {
                this.CJFHKOCHLFA.duration = 0.1f;
            }
            if ((this.CJFHKOCHLFA) != (null))
            {
                this.CJFHKOCHLFA.PlayReverse();
                return;
            }
            return;
        }
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, AFDKOAIAINK);
        if (!(AFDKOAIAINK))
        {
            if (CLMJEMIFADL != null)
            {
                this.GHHIEHKAMLF.Add(CLMJEMIFADL);
            }
            this.PBGDDFMMMGK = GFOIJOCPIHG;
            this.CJFHKOCHLFA.duration = OJGPLCECPJI;
            pTVar7 = this.CJFHKOCHLFA;
            pTVar7.SetOnFinished(_BeginFade_b__18_0);
            pTVar7 = this.CJFHKOCHLFA;
            if ((this.PBGDDFMMMGK) == (0))
            {
                pTVar7.PlayForward();
                return;
            }
            if ((pTVar7.duration) < (0.01f))
            {
                this.CJFHKOCHLFA.duration = 0.1f;
            }
            if ((this.CJFHKOCHLFA) != (null))
            {
                this.CJFHKOCHLFA.PlayReverse();
                return;
            }
            return;
        }
        this.JMIAMFFECDP.Play(true);
        switch (JBJAIONCGEF)
        {
            case GameDefine.ELOADING_DESCRIPTION_TYPE.NONE:
                pRVar4 = RandomClass.Instance;
                uVar3 = pRVar4.Random_BaseInt(0, this.LGABECNCPEL.Length, false);
                pSVar8 = this.LGABECNCPEL;
                ppSVar6 = pSVar8[uVar3];
                break;
            case GameDefine.ELOADING_DESCRIPTION_TYPE.COLLECTION:
                pRVar4 = RandomClass.Instance;
                uVar3 = pRVar4.Random_BaseInt(0, this.EJAMBFAOBNJ.Length, false);
                pSVar8 = this.EJAMBFAOBNJ;
                ppSVar6 = pSVar8[uVar3];
                break;
            case GameDefine.ELOADING_DESCRIPTION_TYPE.SUMMON:
                pRVar4 = RandomClass.Instance;
                uVar3 = pRVar4.Random_BaseInt(0, this.CCOFEPPNLDG.Length, false);
                pSVar8 = this.CCOFEPPNLDG;
                ppSVar6 = pSVar8[uVar3];
                break;
            case GameDefine.ELOADING_DESCRIPTION_TYPE.WORLD_MAP:
                pRVar4 = RandomClass.Instance;
                uVar3 = pRVar4.Random_BaseInt(0, this.AOKNNCOFNGP.Length, false);
                pSVar8 = this.AOKNNCOFNGP;
                ppSVar6 = pSVar8[uVar3];
                break;
            case GameDefine.ELOADING_DESCRIPTION_TYPE.NEXT_STAGE:
                pRVar4 = RandomClass.Instance;
                uVar3 = pRVar4.Random_BaseInt(0, this.CLLKBNOFKJB.Length, false);
                pSVar8 = this.CLLKBNOFKJB;
                ppSVar6 = pSVar8[uVar3];
                break;
            case GameDefine.ELOADING_DESCRIPTION_TYPE.GUILD_WAR:
                pRVar4 = RandomClass.Instance;
                uVar3 = pRVar4.Random_BaseInt(0, this.CCBHCLOBMMP.Length, false);
                pSVar8 = this.CCBHCLOBMMP;
                ppSVar6 = pSVar8[uVar3];
                break;
            default:
                ppSVar6 = "crystal_loading_050";
                break;
        }
        pSVar9 = ppSVar6;
        this_02 = this.MPAEICNKMAH;
        this_00 = TableManager.Instance;
        pSVar9 = this_00.GetDescription(pSVar9);
        this_02.text = pSVar9; 
        if (CLMJEMIFADL != null)
        {
            this.GHHIEHKAMLF.Add(CLMJEMIFADL);
        }
        this.PBGDDFMMMGK = GFOIJOCPIHG;
        this.CJFHKOCHLFA.duration = OJGPLCECPJI;
        pTVar7 = this.CJFHKOCHLFA;
        pTVar7.SetOnFinished(_BeginFade_b__18_0);
        pTVar7 = this.CJFHKOCHLFA;
        if ((this.PBGDDFMMMGK) == (0))
        {
            pTVar7.PlayForward();
            return;
        }
        if ((pTVar7.duration) < (0.01f))
        {
            this.CJFHKOCHLFA.duration = 0.1f;
        }
        if ((this.CJFHKOCHLFA) != (null))
        {
            this.CJFHKOCHLFA.PlayReverse();
            return;
        }
        return;
    }

    public IEnumerator FadeFinished()
    {
        int iVar1;
        Action item;
        Action this_00;
        int iVar2;
        List<Action> pLVar3;
        UI_Fading pUVar4;

        yield return null;
        pUVar4 = this;
        iVar1 = pUVar4.GHHIEHKAMLF.Count;
        if ((0) < (iVar1))
        {
            iVar2 = 0;
            while (true)
            {
                iVar1 = pUVar4.GHHIEHKAMLF.Count;
                if ((iVar1) <= (iVar2))
                {
                    break;
                }
                pLVar3 = pUVar4.CJIHFNIOINJ;
                item = pUVar4.GHHIEHKAMLF[iVar2];
                pLVar3.Add(item);
                iVar2 = (iVar2) + (1);
            }
            pUVar4.GHHIEHKAMLF.Clear();
            iVar2 = 0;
            while (true)
            {
                iVar1 = pUVar4.CJIHFNIOINJ.Count;
                pLVar3 = pUVar4.CJIHFNIOINJ;
                if ((iVar1) <= (iVar2))
                {
                    break;
                }
                this_00 = pLVar3[iVar2];
                this_00.Invoke();
                iVar2 = (iVar2) + (1);
            }
            pLVar3.Clear();
        }
    }

    public void _BeginFade_b__18_0()
    {
        this.StartCoroutine(FadeFinished());
        return;
    }

    public UI_Fading()
    {
        string[] pSVar1;
        pSVar1 = new string[5];
        pSVar1[0] = "loading_tip_012";
        pSVar1[1] = "loading_tip_014";
        pSVar1[2] = "crystal_loading_063";
        pSVar1[3] = "loading_tip_072";
        pSVar1[4] = "loading_tip_093";
        this.LGABECNCPEL = pSVar1;
        pSVar1 = new string[7];
        pSVar1[0] = "loading_tip_012";
        pSVar1[1] = "loading_tip_014";
        pSVar1[2] = "crystal_loading_063";
        pSVar1[3] = "loading_tip_072";
        pSVar1[4] = "loading_tip_093";
        pSVar1[5] = "crystal_loading_064";
        pSVar1[6] = "crystal_loading_065";
        this.EJAMBFAOBNJ = pSVar1;
        pSVar1 = new string[7];
        pSVar1[0] = "loading_tip_012";
        pSVar1[1] = "loading_tip_014";
        pSVar1[2] = "crystal_loading_063";
        pSVar1[3] = "loading_tip_072";
        pSVar1[4] = "loading_tip_093";
        pSVar1[5] = "loading_tip_023";
        pSVar1[6] = "crystal_loading_066";
        this.CCOFEPPNLDG = pSVar1;
        pSVar1 = new string[7];
        pSVar1[0] = "loading_tip_012";
        pSVar1[1] = "loading_tip_014";
        pSVar1[2] = "crystal_loading_063";
        pSVar1[3] = "loading_tip_072";
        pSVar1[4] = "loading_tip_093";
        pSVar1[5] = "crystal_loading_067";
        pSVar1[6] = "crystal_loading_068";
        this.AOKNNCOFNGP = pSVar1;
        pSVar1 = new string[7];
        pSVar1[0] = "loading_tip_012";
        pSVar1[1] = "loading_tip_014";
        pSVar1[2] = "crystal_loading_063";
        pSVar1[3] = "loading_tip_072";
        pSVar1[4] = "loading_tip_093";
        pSVar1[5] = "crystal_loading_069";
        pSVar1[6] = "crystal_loading_070";
        this.CLLKBNOFKJB = pSVar1;
        pSVar1 = new string[12];
        pSVar1[0] = "loading_tip_094";
        pSVar1[1] = "loading_tip_095";
        pSVar1[2] = "loading_tip_096";
        pSVar1[3] = "loading_tip_097";
        pSVar1[4] = "loading_tip_099";
        pSVar1[5] = "loading_tip_100";
        pSVar1[6] = "loading_tip_101";
        pSVar1[7] = "loading_tip_102";
        pSVar1[8] = "loading_tip_103";
        pSVar1[9] = "loading_tip_104";
        pSVar1[10] = "loading_tip_105";
        pSVar1[0xb] = "loading_tip_106";
        this.CCBHCLOBMMP = pSVar1;
    }
}
