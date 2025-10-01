using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class UI_WorldBoss_BossObject : MonoBehaviour
{
    private List<Camera> GGPFOLKPGPE;
    private int LAKCHBIFDOA;
    private Animation MDBHEJDOKFK;

    public void Awake()
    {
        List<Camera> pLVar1;
        Transform pTVar2;
        UIAnimationEvent pUVar3;

        pLVar1 = this.GetCameras();
        this.GGPFOLKPGPE = pLVar1;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("camera");
        pUVar3 = pTVar2.GetComponent<UIAnimationEvent>();
        if ((pUVar3) != (null))
        {
            pUVar3.SetEvent("change", () =>
            {
                int IDMNGAEOCBB;

                IDMNGAEOCBB = this.GetRandom(this.LAKCHBIFDOA);
                this.LAKCHBIFDOA = IDMNGAEOCBB;
                this.SetActiveCamera(IDMNGAEOCBB);
                return;
            });
            var pUVar3_an = pUVar3.GetComponent<Animation>();
            this.MDBHEJDOKFK = pUVar3_an;
            return;
        }
    }

    private void SetActiveCamera(int IDMNGAEOCBB)
    {
        throw new NotImplementedException();
    }

    private int GetRandom(int IDMNGAEOCBB)
    {
        throw new NotImplementedException();
    }

    public List<Camera> GetCameras()
    {
        List<Camera> this_00;
        Transform pTVar1;
        string n;
        Camera item;
        int iVar2;
        int iStack_64;

        this_00 = new();
        iVar2 = 0;
        while (true)
        {
            pTVar1 = this.transform;
            iStack_64 = iVar2;
            n = UtilityClass.StrFormat("camera/Camera_{0}", iStack_64.ToString());
            pTVar1 = pTVar1.Find(n);
            item = pTVar1.GetComponent<Camera>();
            if ((this_00) == (null))
            {
                break;
            }
            this_00.Add(item);
            iVar2 = (iVar2) + (1);
            if ((iVar2) == (3))
            {
                return this_00;
            }
        }
        return this_00;
    }

}