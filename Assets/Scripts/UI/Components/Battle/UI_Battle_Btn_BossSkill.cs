using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

public class UI_Battle_Btn_BossSkill : MonoBehaviour
{
    private Vector3 MMBBEKOKEMB;
    private Transform KJPMOLLOMMC;
    private Transform LNNHKFAIMLO;
    private UISprite DHEFPFENOCP;
    private int NMBHBDKBNGN;

    public UI_Battle_Btn_BossSkill()
    {
        MMBBEKOKEMB = new(1.1f, 1.1f, 1.1f);
    }

    public void Init()
    {
        Transform pTVar1;
        UISprite pUVar2;
        UIEventTrigger pUVar3;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Main");
        this.KJPMOLLOMMC = pTVar1;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Main/Tooltip_position");
        this.LNNHKFAIMLO = pTVar1;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Main/GroupSkill/Icon");
        pUVar2 = pTVar1.GetComponent<UISprite>();
        this.DHEFPFENOCP = pUVar2;
        pUVar3 = this.GetComponent<UIEventTrigger>();
        EventDelegate.Set(pUVar3.onPress, ShowSkillInfo);
        this.NMBHBDKBNGN = -(1);
        return;
    }

    public void Show(bool EHBAEIFKANF)
    {
        GameObject this_00;

        this_00 = this.KJPMOLLOMMC.gameObject;
        this_00.SetActive(EHBAEIFKANF);
        if (EHBAEIFKANF)
        {
            this.Refresh();
            return;
        }
        return;
    }

    public void Refresh()
    {
        bool bVar1;
        int IDMNGAEOCBB;
        BattlePartyManager this_00;
        BattlePawn this_01;
        GameObject pGVar2;
        GameObject this_02;
        UISprite AFGHGGHIJIN;
        BattlePawnSkillStr GStack_d8;

        if ((0) < (this.NMBHBDKBNGN))
        {
            this_00 = BattlePartyManager.Instance;
            this_01 = this_00.GetPawnByUID(this.NMBHBDKBNGN, false);
            bVar1 = this_01.IsExistSkillPattern();
            if (!(bVar1))
            {
                this.Show(false);
                return;
            }
            pGVar2 = this.gameObject;
            bVar1 = pGVar2.activeSelf;
            if (!(bVar1))
            {
                pGVar2 = this.gameObject;
                pGVar2.SetActive(true);
            }
            pGVar2 = this.KJPMOLLOMMC.gameObject;
            bVar1 = pGVar2.activeSelf;
            if (!(bVar1))
            {
                this_02 = this.KJPMOLLOMMC.gameObject;
                this_02.SetActive(true);
            }
            IDMNGAEOCBB = GetSkillIndex(this_01);
            GStack_d8 = this_01.GetNormalSkill(IDMNGAEOCBB, GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
            AFGHGGHIJIN = this.DHEFPFENOCP;
            UIUtilityClass.SetSprite(GStack_d8.mIconNameStr, AFGHGGHIJIN);
        }
        return;
    }

    public int GetSkillIndex(BattlePawn AJJEPFPPHON)
    {
        bool bVar1;
        int iVar2;
        bVar1 = AJJEPFPPHON.IsActiveWaitingCoolSkill();
        if (bVar1)
        {
            iVar2 = AJJEPFPPHON.GetActiveWaitingCoolSkillIndex();
            return iVar2;
        }
        iVar2 = AJJEPFPPHON.GetCurrentSkillPattern();
        return (iVar2) + (-(1));
    }


    public void ShowSkillInfo()
    {
        bool bVar1;
        GameObject pGVar2;
        IEnumerator routine;

        pGVar2 = this.gameObject;
        bVar1 = pGVar2.activeSelf;
        if (bVar1)
        {
            pGVar2 = this.KJPMOLLOMMC.gameObject;
            bVar1 = pGVar2.activeSelf;
            if (bVar1)
            {
                routine = this.StartShowSKillInfo();
                this.StartCoroutine(routine);
                return;
            }
        }
        return;
    }

    public IEnumerator StartShowSKillInfo()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;
        UI_Popup_Skill_Tooltip IOMKFNNJCEB = null;

        bool bVar2;
        int IDMNGAEOCBB;
        BattlePartyManager this_00;
        BattlePawn AJJEPFPPHON;
        UIManager this_01;
        UI_Popup_Skill_Tooltip pUVar3;
        Transform pTVar5;
        Collider this_02;
        UI_Battle_Btn_BossSkill x;
        UI_Battle_Btn_BossSkill this_03;
        UI_Popup_Skill_Tooltip ppUVar7;
        Vector3 VVar8;
        BattlePawnSkillStr GStack_300;
        BattlePawnSkillStr auStack_258;
        BattlePawnSkillStr GStack_1b0;
        BattlePawnSkillStr auStack_108;

        while (true)
        {
            auStack_108 = new();
            this_03 = this;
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
                this_00 = BattlePartyManager.Instance;
                AJJEPFPPHON = this_00.GetPawnByUID(this_03.NMBHBDKBNGN, false);
                IDMNGAEOCBB = GetSkillIndex(AJJEPFPPHON);
                GStack_1b0 = AJJEPFPPHON.GetNormalSkill(IDMNGAEOCBB, GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
                auStack_108 = GStack_1b0;
                this_01 = UIManager.Instance;
                pUVar3 = this_01.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Skill_Tooltip) as UI_Popup_Skill_Tooltip;
                if ((pUVar3) == (null))
                {
                    IOMKFNNJCEB = null;
                }
                ppUVar7 = IOMKFNNJCEB;
                ppUVar7 = pUVar3;
                pUVar3.Init();
                pUVar3 = ppUVar7;
                auStack_258 = auStack_108;
                GStack_300 = auStack_258;
                pUVar3.SetData(AJJEPFPPHON, GStack_300);
                pTVar5 = ppUVar7.transform;
                VVar8 = this_03.LNNHKFAIMLO.position;
                pTVar5.position = VVar8;
                pTVar5 = this_03.transform;
                pTVar5.localScale = this_03.MMBBEKOKEMB;
            }
            this_02 = UICamera.lastHit.collider;
            x = this_02.GetComponent<UI_Battle_Btn_BossSkill>();
            bVar2 = x == null;
            if (!(bVar2))
            {
                bVar2 = UtilityClass.GetMouseButtonUp();
                if (!(bVar2))
                {
                    HNDLHAEMIJF = null;
                    DKPPOLODFOJ = 1;
                    yield return HNDLHAEMIJF; continue;
                }
            }
            IOMKFNNJCEB.FadeOut();
            if ((this_03) != (null))
            {
                pTVar5 = this_03.transform;
                VVar8 = Vector3.one;
                if ((pTVar5) != (null))
                {
                    pTVar5.localScale = VVar8;
                    yield break;
                }
            }
        }
    }

    public void SetBossPawn(BattlePawn NNLFILHJENA)
    {
        int iVar1;
        iVar1 = NNLFILHJENA.GetUID();
        this.NMBHBDKBNGN = iVar1;
        return;
    }
}