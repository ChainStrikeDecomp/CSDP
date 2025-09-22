using UnityEngine;

public class UI_Battle_Target_Boss : BaseSubUI
{
    private BattlePawn MIOAPOCFEDA;
    private Camera GFFKHJCBHBL;
    private UIPlayTween NKDIDAHDNDM;
    private UIPlayTween NAONMMMGDIM;

    public enum eCOLOR
    {
        NONE = 0,
        RED = 1,
        GREEN = 2
    }

    public void Update()
    {
        CheckPosition();
    }

    public void Show(BattlePawn IGBLBAECHJP, UI_Battle_Target_Boss.eCOLOR NHIGPGMIFJA)
    {
        bool bVar2;
        GameObject pGVar3;
        UIPlayTween this_00;

        this.MIOAPOCFEDA = IGBLBAECHJP;
        bVar2 = IGBLBAECHJP == null;
        pGVar3 = this.gameObject;
        if (bVar2)
        {
            UtilityClass.SetActiveSafe(pGVar3, false);
            return;
        }
        UtilityClass.SetActiveSafe(pGVar3, true);
        this.CheckPosition();
        if ((NHIGPGMIFJA) == (UI_Battle_Target_Boss.eCOLOR.GREEN))
        {
            pGVar3 = this.NKDIDAHDNDM.gameObject;
            UtilityClass.SetActiveSafe(pGVar3, false);
            pGVar3 = this.NAONMMMGDIM.gameObject;
            UtilityClass.SetActiveSafe(pGVar3, true);
            this_00 = this.NAONMMMGDIM;
        }
        else
        {
            if ((NHIGPGMIFJA) != (UI_Battle_Target_Boss.eCOLOR.RED))
            {
                if ((NHIGPGMIFJA) != (UI_Battle_Target_Boss.eCOLOR.NONE))
                {
                    return;
                }
                pGVar3 = this.NKDIDAHDNDM.gameObject;
                UtilityClass.SetActiveSafe(pGVar3, false);
                pGVar3 = this.NAONMMMGDIM.gameObject;
                UtilityClass.SetActiveSafe(pGVar3, false);
                return;
            }
            pGVar3 = this.NKDIDAHDNDM.gameObject;
            UtilityClass.SetActiveSafe(pGVar3, true);
            pGVar3 = this.NAONMMMGDIM.gameObject;
            UtilityClass.SetActiveSafe(pGVar3, false);
            this_00 = this.NKDIDAHDNDM;
        }
        this_00.Play(true);
        return;
    }

    public void CheckPosition()
    {
        bool bVar1;
        Transform this_00;
        BattlePawn x;
        Camera pCVar2;
        Camera this_01;
        float fVar3;
        float fVar4;
        Vector3 VVar5;
        Vector3 position;
        Vector3 value;

        x = this.MIOAPOCFEDA;
        bVar1 = x != null;
        if (bVar1)
        {
            pCVar2 = this.GFFKHJCBHBL;
            bVar1 = pCVar2 != null;
            if (bVar1)
            {
                VVar5 = this.MIOAPOCFEDA.GetCurrentPosition();
                position.z = VVar5.z;
                fVar3 = VVar5.x;
                fVar4 = VVar5.y;
                this.MIOAPOCFEDA.GetBossTargetMarkUIOffset();
                this_01 = this.GFFKHJCBHBL;
                pCVar2 = Camera.main;
                position.y = (VVar5.y) + (fVar4);
                position.x = (VVar5.x) + (fVar3);
                VVar5 = pCVar2.WorldToViewportPoint(position);
                VVar5 = this_01.ViewportToWorldPoint(VVar5);
                this_00 = this.transform;
                VVar5.z = 0.0f;
                this_00.position = VVar5;
                return;
            }
        }
        return;
    }

    public void Init(Camera EDFMKGIEDHA)
    {
        Transform pTVar1;
        UIPlayTween pUVar2;

        this.GFFKHJCBHBL = EDFMKGIEDHA;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Position");
        pUVar2 = pTVar1.GetComponent<UIPlayTween>();
        this.NKDIDAHDNDM = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Position_Green");
        pUVar2 = pTVar1.GetComponent<UIPlayTween>();
        this.NAONMMMGDIM = pUVar2;
        return;
    }

}