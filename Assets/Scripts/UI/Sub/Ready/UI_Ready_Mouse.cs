using System;
using System.ComponentModel;
using Tutorial;
using UnityEngine;
using static GameDefine;

public class UI_Ready_Mouse : BaseSubUI
{
    private readonly Vector3 JCBNCEPFAEL;
    private UI_PortraitInfo LHALJGKIHAE;
    private GameDefine.CharacterObj FNFGNLGLPEC;
    private Base_UI_Ready FPBBBCOEIGP;
    private bool KOFFKDBDGND;
    private UI_Ready_Arrangement_Slot_MyCharacter PBIFGGMDNCC;

    public void Init(Base_UI_Ready GOGJNHKEJCM, bool HJKKDMJDNGO)
    {
        Transform pTVar1;
        GameObject pGVar2;
        UI_PortraitInfo this_00;

        this.KOFFKDBDGND = HJKKDMJDNGO;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Object");
        pGVar2 = pTVar1.gameObject;
        this_00 = pGVar2.AddComponent<UI_PortraitInfo>();
        this.LHALJGKIHAE = this_00;
        this_00.Init();
        pGVar2 = this.LHALJGKIHAE.gameObject;
        UtilityClass.SetActiveSafe(pGVar2, false);
        this.FPBBBCOEIGP = GOGJNHKEJCM;
        return;
    }

    public void Update()
    {
        this.FallowMouse();
        this.CheckRange();
        return;
    }

    public UI_Ready_Mouse()
    {
        JCBNCEPFAEL = new(0, 0.05f, 0);
    }

    public void CheckRange()
    {
        CharacterObj pGVar1;
        bool bVar2;
        bool uVar5;
        Collider this_00;
        UI_Ready_Arrangement_Slot_MyCharacter pUVar7;
        CharacterObj GStack_1c0;
        CharacterObj aEStack_100;

        pGVar1 = this.FNFGNLGLPEC;
        aEStack_100 = new();
        uVar5 = pGVar1.Equals(aEStack_100);
        if (!uVar5)
        {
            pUVar7 = this.PBIFGGMDNCC;
            bVar2 = pUVar7 != null;
            if (bVar2)
            {
                this.PBIFGGMDNCC.OffRange();
            }
            this_00 = UICamera.lastHit.collider;
            pUVar7 = this_00.GetComponent<UI_Ready_Arrangement_Slot_MyCharacter>();
            this.PBIFGGMDNCC = pUVar7;
            bVar2 = pUVar7 != null;
            if (bVar2)
            {
                pUVar7 = this.PBIFGGMDNCC;
                aEStack_100 = pGVar1;
                GStack_1c0 = aEStack_100;
                pUVar7.ShowRange(GStack_1c0);
            }
        }
        return;
    }

    public void FallowMouse()
    {
        bool bVar1;
        Transform this_00;
        Camera pCVar2;
        Vector3 VVar9;
        Vector3 VVar10;

        pCVar2 = UICamera.currentCamera;
        bVar1 = pCVar2 != null;
        if (!(bVar1))
        {
            return;
        }
        VVar9 = UtilityClass.GetMousePosition();
        pCVar2 = UICamera.currentCamera;
        VVar10 = new(VVar9.x, VVar9.y, 0);
        VVar10 = pCVar2.ScreenToWorldPoint(VVar10);
        VVar9 = this.JCBNCEPFAEL;
        VVar9 += VVar10;
        this_00 = this.transform;
        this_00.position = VVar9;
        return;
    }

    public void ReleaseChar()
    {
        bool bVar2;
        UI_Ready_Arrangement_Slot_MyCharacter this_00;
        GameObject BGPFPBHEKJL;
        GameInfo this_01;
        UPTutorialManager this_02;
        CharacterObj EANLOPNHBIE;
        Base_UI_Ready pBVar4;
        CharacterObj GStack_388;
        StageStr GStack_208;
        CharacterObj GStack_110;

        var pCVar3 = Inlined.FUN_0161ee04(UICamera.lastHit);
        this_00 = pCVar3.GetComponent<UI_Ready_Arrangement_Slot_MyCharacter>();
        pCVar3 = Inlined.FUN_0161ee04(UICamera.lastHit);
        var x = pCVar3.GetComponent<UI_Ready_LeaderSlot>();
        bVar2 = this_00 != null;
        if (bVar2)
        {
            GStack_110 = this.FNFGNLGLPEC;
            EANLOPNHBIE = GStack_110;
        }
        else
        {
            bVar2 = x != null;
            if (bVar2)
            {
                this_01 = GameInfo.Instance;
                GStack_208 = this_01.CurrentStage;
                pBVar4 = this.FPBBBCOEIGP;
                if ((GStack_208.mBattle_mode) == ESTAGE_BATTLE_TYPE.WAVE)
                {
                    pBVar4.SetLeader(this.FNFGNLGLPEC, x.mTeam);
                }
                else
                {
                    pBVar4.SetLeader(this.FNFGNLGLPEC);
                }
                this.FNFGNLGLPEC = new();
                BGPFPBHEKJL = this.LHALJGKIHAE.gameObject;
                UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
                return;
            }
            this_02 = UPTutorialManager.Instance;
            bVar2 = this_02.IsRunning;
            if (bVar2)
            {
                Flag.IsStepSuccess = false;
                pBVar4 = this.FPBBBCOEIGP;
                pBVar4.ClearSeletedChar();
                this.FNFGNLGLPEC = new();
                BGPFPBHEKJL = this.LHALJGKIHAE.gameObject;
                UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
                return;
            }
            pBVar4 = this.FPBBBCOEIGP;
            var auStack_2c8 = this.FNFGNLGLPEC;
            this_00 = pBVar4.GetArrangedSlot(auStack_2c8);
            EANLOPNHBIE = new();
        }
        this_00.ReleaseMouse(EANLOPNHBIE);
        this.FNFGNLGLPEC = new();
        BGPFPBHEKJL = this.LHALJGKIHAE.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
        return;
    }

    public void PickCharObj(CharacterObj EANLOPNHBIE)
    {
        GameObject BGPFPBHEKJL;
        UI_PortraitInfo this_00;
        CharacterObj GStack_1b0;

        if (((this.KOFFKDBDGND) != (false)) || ((EANLOPNHBIE.mChar_type) == (0)))
        {
            this.FNFGNLGLPEC = EANLOPNHBIE;
            this_00 = this.LHALJGKIHAE;
            var auStack_f0 = EANLOPNHBIE;
            GStack_1b0 = auStack_f0;
            this_00.SetData(GStack_1b0, GameDefine.EPARTY_TYPE.USER, null);
            BGPFPBHEKJL = this.LHALJGKIHAE.gameObject;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
        }
        return;
    }
}