using System;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

public class UI_Char_InfoSkill : MonoBehaviour
{
    private GameDefine.SkillTableStr _JIMNHDDIBMN_k__BackingField;
    private int _PMEJBLEBCOK_k__BackingField;
    private UISprite PHLKOKIHKLC;
    private UILabel JNOCGLGJCKH;
    private UILabel IDGPIDGNFGG;
    private GameObject IHPNBPGIAAP;
    private GameObject BBMIHHJDODE;
    private Action EOEAMHCBKNC;

    public SkillTableStr mTableSkill { get => _JIMNHDDIBMN_k__BackingField; }
    public int mSkillLevel { get => _PMEJBLEBCOK_k__BackingField; }

    public void Awake()
    {
        bool bVar1;
        Transform pTVar2;
        UISprite pUVar3;
        UILabel pUVar4;
        GameObject pGVar5;
        UIEventTrigger pUVar6;
        List<EventDelegate> GKMEFHBPPKM;

        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Icon");
        pUVar3 = pTVar2.GetComponent<UISprite>();
        this.PHLKOKIHKLC = pUVar3;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Label_Lv");
        bVar1 = pTVar2 != null;
        if (bVar1)
        {
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Label_Lv");
            pUVar4 = pTVar2.GetComponent<UILabel>();
            this.JNOCGLGJCKH = pUVar4;
        }
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Effect_passive");
        pGVar5 = pTVar2.gameObject;
        this.IHPNBPGIAAP = pGVar5;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Lb_Ap");
        bVar1 = pTVar2 != null;
        if (bVar1)
        {
            pUVar4 = pTVar2.GetComponent<UILabel>();
            this.IDGPIDGNFGG = pUVar4;
        }
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Lock");
        bVar1 = pTVar2 != null;
        if (bVar1)
        {
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Lock");
            pGVar5 = pTVar2.gameObject;
            this.BBMIHHJDODE = pGVar5;
        }
        pUVar6 = this.GetComponent<UIEventTrigger>();
        GKMEFHBPPKM = pUVar6.onPress;
        EventDelegate.Set(GKMEFHBPPKM, DoPress);
        return;
    }

    public void DoPress()
    {
        if ((this.EOEAMHCBKNC) != (null))
        {
            this.EOEAMHCBKNC.Invoke();
            return;
        }
        return;
    }

    public void SetData(SkillTableStr EOOGBFIKHKM, int ABHFMFJJJKM, Action MCHAIMBOCLG, bool OAEBEAEAGNJ, EquipmentCostumeStr CDFDNGMFLDD, bool DJICOKMEOIH)
    {
        bool bVar1;
        string pSVar2;
        GameObject pGVar3;
        GameObject x;
        UISprite AFGHGGHIJIN;
        UILabel pUVar4;
        int iStack_54;

        iStack_54 = ABHFMFJJJKM;
        this._JIMNHDDIBMN_k__BackingField = EOOGBFIKHKM;
        this._PMEJBLEBCOK_k__BackingField = ABHFMFJJJKM;
        var uStack_80 = CDFDNGMFLDD;
        pSVar2 = Inlined.FUN_01b28a60(EOOGBFIKHKM, uStack_80);
        AFGHGGHIJIN = this.PHLKOKIHKLC;
        UIUtilityClass.SetSprite(pSVar2, AFGHGGHIJIN);
        pUVar4 = this.JNOCGLGJCKH;
        bVar1 = pUVar4 != null;
        if (bVar1)
        {
            pUVar4 = this.JNOCGLGJCKH;
            pSVar2 = Inlined.FUN_024e61d4(iStack_54);
            pUVar4.text = pSVar2;
            pGVar3 = this.JNOCGLGJCKH.gameObject;
            UtilityClass.SetActiveSafe(pGVar3, OAEBEAEAGNJ);
        }
        pUVar4 = this.IDGPIDGNFGG;
        bVar1 = pUVar4 != null;
        if (bVar1)
        {
            if (((EOOGBFIKHKM.mIsPassive) == (false)) && ((EOOGBFIKHKM.mIsLeaderSkill) == (false)))
            {
                bVar1 = true;
            }
            else
            {
                bVar1 = false;
            }
            pUVar4 = this.IDGPIDGNFGG;
            pSVar2 = Inlined.FUN_01241c68(EOOGBFIKHKM.mUseAP);
            pUVar4.text = pSVar2;
            pGVar3 = this.IDGPIDGNFGG.gameObject;
            UtilityClass.SetActiveSafe(pGVar3, bVar1);
        }
        x = this.BBMIHHJDODE;
        bVar1 = x != null;
        if (bVar1)
        {
            this.BBMIHHJDODE.SetActive(DJICOKMEOIH);
        }
        this.EOEAMHCBKNC = MCHAIMBOCLG;
        pGVar3 = this.IHPNBPGIAAP;
        bVar1 = EOOGBFIKHKM.mIsPassive;
        UtilityClass.SetActiveSafe(pGVar3, (bVar1) != (false));
        return;
    }
}