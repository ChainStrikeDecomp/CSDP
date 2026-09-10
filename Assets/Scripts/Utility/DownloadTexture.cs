using System;
using System.Collections;
using UnityEngine;
using static GameDefine;

public class DownloadTexture : MonoBehaviour
{
    private string DMJCIPCJBGL;
    private Texture2D JDEKDICNLLM;
    private UITexture NOMJNAINGHP;

    public DownloadTexture()
    {
        this.DMJCIPCJBGL = string.Empty;
    }

    public void OnDestroy() 
    {
        bool bVar1;
        Texture2D pTVar2;

        pTVar2 = this.JDEKDICNLLM;
        bVar1 = pTVar2 != null;
        if (bVar1)
        {
            pTVar2 = this.JDEKDICNLLM;
            Object.Destroy(pTVar2);
            return;
        }
        return;
    }

    public void Load(string NEDBIDMHJIO)
    {
        bool bVar1;
        UITexture pUVar2;
        UPResourceManager this_00;
        TableManager this_01;
        Texture2D pMVar3;
        string value;
        Texture x;
        CommonRscEnumData.Data pCVar4;
        CommonRscStr GStack_50;

        pUVar2 = this.GetComponent<UITexture>();
        this.NOMJNAINGHP = pUVar2;
        bVar1 = string.IsNullOrEmpty(NEDBIDMHJIO);
        if (!(bVar1))
        {
            bVar1 = NEDBIDMHJIO.Equals("unknown");
            if (!(bVar1))
            {
                value = NEDBIDMHJIO.Replace("\\", string.Empty);
                pUVar2 = this.NOMJNAINGHP;
                x = pUVar2.mainTexture;
                bVar1 = x == null;
                if (!(bVar1))
                {
                    bVar1 = this.DMJCIPCJBGL.Equals(value);
                    if (bVar1)
                    {
                        return;
                    }
                }
                this.DMJCIPCJBGL = value;
                this.StopAllCoroutines();
                this.StartCoroutine("LoadCoroutine");
                return;
            }
        }
        pUVar2 = this.NOMJNAINGHP;
        this_00 = UPResourceManager.Instance;
        this_01 = TableManager.Instance;
        pCVar4 = CommonRscEnumData.mResourceName_DefaultProfileImage;
        GStack_50 = this_01.GetCommonRscInfo(pCVar4.mId);
        if ((this_00) != (null))
        {
            pMVar3 = this_00.LoadResource<Texture2D>(GStack_50.mRscInfoStr, null, -(1), null, UPSoundManager.Type.None);
            if ((pUVar2) != (null))
            {
                pUVar2.mainTexture = pMVar3;
                return;
            }
        }
    }

    public IEnumerator LoadCoroutine()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        int iVar1;
        bool bVar2;
        WWW this_00;
        UPResourceManager pUVar3;
        TableManager pTVar4;
        Texture2D pMVar5;
        string url;
        Texture2D pTVar6;
        UITexture pUVar7;
        CommonRscEnumData.Data pCVar8;
        DownloadTexture pDVar9;
        CommonRscStr GStack_70;

        WWW JHIOLEAGGEG = null;

        while (true)
        {
            iVar1 = DKPPOLODFOJ;
            pDVar9 = this;
            if ((iVar1) == (2))
            {
                DKPPOLODFOJ = -(1);
            }
            else
            {
                if ((iVar1) != (1))
                {
                    if ((iVar1) != (0))
                    {
                        yield break;
                    }
                    DKPPOLODFOJ = -(1);
                    url = pDVar9.DMJCIPCJBGL;
                    this_00 = new(url);
                    JHIOLEAGGEG = this_00;
                    HNDLHAEMIJF = this_00;
                    DKPPOLODFOJ = 1;
                    yield return HNDLHAEMIJF; continue;
                }
                DKPPOLODFOJ = -(1);
                pTVar6 = pDVar9.JDEKDICNLLM;
                bVar2 = pTVar6 != null;
                if (bVar2)
                {
                    pUVar7 = pDVar9.NOMJNAINGHP;
                    pUVar3 = UPResourceManager.Instance;
                    pTVar4 = TableManager.Instance;
                    pCVar8 = CommonRscEnumData.mResourceName_DefaultProfileImage;
                    GStack_70 = pTVar4.GetCommonRscInfo(pCVar8.mId);
                    pMVar5 = pUVar3.LoadResource<Texture2D>(GStack_70.mRscInfoStr, null, -(1), null, UPSoundManager.Type.None);
                    pUVar7.mainTexture = pMVar5;
                    pTVar6 = pDVar9.JDEKDICNLLM;
                    DestroyImmediate(pTVar6);
                    HNDLHAEMIJF = null;
                    DKPPOLODFOJ = 2;
                    yield return HNDLHAEMIJF; continue;
                }
            }
            pTVar6 = JHIOLEAGGEG.texture;
            pDVar9.JDEKDICNLLM = pTVar6;
            bVar2 = pTVar6 != null;
            pUVar7 = pDVar9.NOMJNAINGHP;
            if (bVar2)
            {
                pTVar6 = pDVar9.JDEKDICNLLM;
            }
            else
            {
                pUVar3 = UPResourceManager.Instance;
                pTVar4 = TableManager.Instance;
                pCVar8 = CommonRscEnumData.mResourceName_DefaultProfileImage;
                GStack_70 = pTVar4.GetCommonRscInfo(pCVar8.mId);
                pTVar6 = pUVar3.LoadResource<Texture2D>(GStack_70.mRscInfoStr, null, -(1), null, UPSoundManager.Type.None);
            }
            pUVar7.mainTexture = (pTVar6);
            if ((JHIOLEAGGEG) != (null))
            {
                JHIOLEAGGEG.Dispose();
                yield break;
            }
        }
    }
}