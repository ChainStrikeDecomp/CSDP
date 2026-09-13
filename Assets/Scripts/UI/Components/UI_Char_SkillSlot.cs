using System;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

public class UI_Char_SkillSlot : MonoBehaviour
{
    private GameObject BBMIHHJDODE;
    private GameObject AJFHKKHAJKB;
    private Action OOEDPDKLLFK;
    private UISprite PHLKOKIHKLC;
    private GameObject HEOJHMCJJBL;

    public void Awake()
    {
        Transform pTVar1;
        GameObject pGVar2;
        UIButton pUVar3;
        UISprite pUVar4;
        List<EventDelegate> GKMEFHBPPKM;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Lock");
        pGVar2 = pTVar1.gameObject;
        this.BBMIHHJDODE = pGVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Select");
        pGVar2 = pTVar1.gameObject;
        this.AJFHKKHAJKB = pGVar2;
        pUVar3 = this.GetComponent<UIButton>();
        GKMEFHBPPKM = pUVar3.onClick;
        EventDelegate.Set(GKMEFHBPPKM, () => this.SetSelected(true));
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Icon");
        pUVar4 = pTVar1.GetComponent<UISprite>();
        this.PHLKOKIHKLC = pUVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Effect_passive");
        pGVar2 = pTVar1.gameObject;
        this.HEOJHMCJJBL = pGVar2;
        return;
    }

    public void SetData(SkillTableStr MJKPKLFIFEJ, bool MOOOJNKCGEJ, CharacterTableStr HPFPEOIINDC, int HKPGBJCOHHF, EquipmentCostumeStr CDFDNGMFLDD, Action NNKJNLIBJIB)
    {
        string BGJPPJGAGKJ;
        UISprite AFGHGGHIJIN;
        GameObject BGPFPBHEKJL;

        BGPFPBHEKJL = this.BBMIHHJDODE;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, !MOOOJNKCGEJ);
        this.OOEDPDKLLFK = NNKJNLIBJIB;
        var local_70 = CDFDNGMFLDD;
        BGJPPJGAGKJ = Inlined.FUN_01b28a60(MJKPKLFIFEJ, local_70);
        AFGHGGHIJIN = this.PHLKOKIHKLC;
        UIUtilityClass.SetSprite(BGJPPJGAGKJ, AFGHGGHIJIN);
        this.SetSelected(false);
        UtilityClass.SetActiveSafe(this.HEOJHMCJJBL, (MJKPKLFIFEJ.mIsPassive) != (false));
        return;
    }

    public void SetSelected(bool POCNBNHDDBG)
    {
        GameObject BGPFPBHEKJL;
        if ((POCNBNHDDBG) && ((this.OOEDPDKLLFK) != (null)))
        {
            this.OOEDPDKLLFK.Invoke();
        }
        BGPFPBHEKJL = this.AJFHKKHAJKB;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, POCNBNHDDBG);
        return;
    }
}