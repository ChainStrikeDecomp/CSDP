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

    public void SetActiveCamera(int IDMNGAEOCBB)
    {
        int iVar1;
        Camera pDVar2;
        GameObject pGVar3;
        int index;
        List<Camera> this_00;

        index = 0;
        while (true)
        {
            iVar1 = this.GGPFOLKPGPE.Count;
            this_00 = this.GGPFOLKPGPE;
            if ((iVar1) <= (index))
            {
                break;
            }
            pDVar2 = this_00[index];
            pGVar3 = pDVar2.gameObject;
            pGVar3.SetActive(false);
            index = (index) + (1);
        }
        iVar1 = this_00.Count;
        if ((iVar1) <= (IDMNGAEOCBB))
        {
            return;
        }
        pDVar2 = this.GGPFOLKPGPE[IDMNGAEOCBB];
        pGVar3 = pDVar2.gameObject;
        pGVar3.SetActive(true);
        return;
    }

    public int GetRandom(int IDMNGAEOCBB)
    {
        int iVar1;
        RandomClass this_00;

        do
        {
            this_00 = RandomClass.Instance;
            iVar1 = this.GGPFOLKPGPE.Count;
            iVar1 = this_00.Random_BaseInt(0, iVar1, false);
        } while ((iVar1) == (IDMNGAEOCBB));
        return iVar1;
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

    public void Show()
    {
        bool bVar1;
        GameDefine.ESTAGE_TYPE GVar2;
        GameInfo this_00;
        Transform pTVar3;
        GameObject pGVar4;

        this.LAKCHBIFDOA = 0;
        this.SetActiveCamera(0);
        this.MDBHEJDOKFK.Rewind();
        this_00 = GameInfo.Instance;
        GVar2 = this_00.GetStageType();
        if (GVar2 == GameDefine.ESTAGE_TYPE.WORLD_BOSS_ATTACK)
        {
            pTVar3 = this.transform;
            pTVar3 = pTVar3.Find("3dmesh/Point light");
            bVar1 = pTVar3 != null;
            if (bVar1)
            {
                pTVar3 = this.transform;
                pTVar3 = pTVar3.Find("3dmesh/Point light");
                pGVar4 = pTVar3.gameObject;
                pGVar4.SetActive(false);
                pTVar3 = this.transform;
                pTVar3 = pTVar3.Find("3dmesh/Point light02");
                pGVar4 = pTVar3.gameObject;
                pGVar4.SetActive(true);
                pTVar3 = this.transform;
                pTVar3 = pTVar3.Find("3dmesh/Point light_a");
                bVar1 = pTVar3 != null;
                if (bVar1)
                {
                    pTVar3 = this.transform;
                    pTVar3 = pTVar3.Find("3dmesh/Point light_a");
                    pGVar4 = pTVar3.gameObject;
                    pGVar4.SetActive(false);
                    pTVar3 = this.transform;
                    pTVar3 = pTVar3.Find("3dmesh/Point light_a02");
                    pGVar4 = pTVar3.gameObject;
                    pGVar4.SetActive(true);
                    return;
                }
            }
        }
        return;
    }
}