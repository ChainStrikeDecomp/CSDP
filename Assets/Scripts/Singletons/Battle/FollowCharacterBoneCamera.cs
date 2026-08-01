using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class FollowCharacterBoneCamera : MonoSingletonT<FollowCharacterBoneCamera>
{
    private Transform PEJONOPCOJM;
    private Transform NJIALGODNHG;
    private Vector3 BJHIKEOFGKP;
    private Vector3 NEAFFGOLGCB;
    private Vector3 ICPOJHDAAJM;
    private Vector3 JIKPKLJCJCH;
    private List<Vector3> LAINIDGJOOJ;
    private float COMHNPCMJDB;
    private float BAJLNEIAJJJ;

    public FollowCharacterBoneCamera()
    {
        List<Vector3> this_00;
        Vector3 VVar1;

        VVar1 = Vector3.zero;
        this.BJHIKEOFGKP = VVar1;
        VVar1 = Vector3.zero;
        this.NEAFFGOLGCB = VVar1;
        VVar1 = Vector3.zero;
        this.ICPOJHDAAJM = VVar1;
        VVar1 = Vector3.zero;
        this.JIKPKLJCJCH = VVar1;
        this_00 = new();
        this.LAINIDGJOOJ = this_00;
        this.COMHNPCMJDB = 1.0f;
        this.BAJLNEIAJJJ = 1.0f;
        return;
    }

    public void Init(Transform GFALMCDENFG, float GAPNNLPGCCG)
    {
        IEnumerator routine;
        routine = this.CoroutineInit(GFALMCDENFG, GAPNNLPGCCG);
        this.StartCoroutine(routine);
        return;
    }

    public new void OnDestroy()
    {
        Vector3 VVar1;

        this.PEJONOPCOJM = null;
        this.NJIALGODNHG = null;
        VVar1 = Vector3.zero;
        this.JIKPKLJCJCH.x = VVar1.x;
        this.JIKPKLJCJCH.y = VVar1.y;
        this.JIKPKLJCJCH.z = VVar1.z;
        return;
    }

    public void LateUpdate()
    {
        bool bVar1;
        int iVar2;
        int index;
        Transform pTVar4;
        List<Vector3> pLVar5;
        float fVar6;
        float fVar8;
        float fVar10;
        Vector3 VVar12;
        Vector3 VVar13;
        Vector3 a;
        float uVar7;
        float uVar9;
        float uVar11;

        pTVar4 = this.PEJONOPCOJM;
        bVar1 = pTVar4 == null;
        if (!(bVar1))
        {
            pTVar4 = this.NJIALGODNHG;
            bVar1 = pTVar4 == null;
            if (!(bVar1))
            {
                VVar13 = this.ICPOJHDAAJM;
                VVar12 = Vector3.zero;
                bVar1 = VVar13 == VVar12;
                if (!(bVar1))
                {
                    pLVar5 = this.LAINIDGJOOJ;
                    VVar13 = this.NJIALGODNHG.localPosition;
                    pLVar5.Add(VVar13);
                    pTVar4 = this.PEJONOPCOJM;
                    VVar12 = pTVar4.localPosition;
                    VVar13 = this.JIKPKLJCJCH;
                    VVar13 = VVar12 - VVar13;
                    pTVar4.localPosition = VVar13;
                    VVar13 = Vector3.zero;
                    fVar10 = VVar13.z;
                    fVar8 = VVar13.y;
                    fVar6 = VVar13.x;
                    index = 0;
                    while (true)
                    {
                        uVar11 = fVar10;
                        uVar9 = fVar8;
                        uVar7 = fVar6;
                        iVar2 = this.LAINIDGJOOJ.Count;
                        pLVar5 = this.LAINIDGJOOJ;
                        if ((iVar2) <= (index))
                        {
                            break;
                        }
                        VVar13 = pLVar5[index];
                        VVar13.y = fVar8;
                        VVar13.x = fVar6;
                        VVar13.z = fVar10;
                        VVar12.x = uVar7;
                        VVar12.y = uVar9;
                        VVar12.z = uVar11;
                        VVar13 = VVar13 + VVar12;
                        fVar10 = VVar13.z;
                        fVar8 = VVar13.y;
                        fVar6 = VVar13.x;
                        index = (index) + (1);
                    }
                    iVar2 = pLVar5.Count;
                    a.y = fVar8;
                    a.x = fVar6;
                    a.z = fVar10;
                    VVar13 = a / iVar2;
                    VVar13 = VVar13 - this.ICPOJHDAAJM;
                    VVar13 = VVar13 * this.COMHNPCMJDB;
                    VVar13 = VVar13 * this.BAJLNEIAJJJ;
                    pLVar5 = this.LAINIDGJOOJ;
                    this.JIKPKLJCJCH.x = VVar13.x;
                    this.JIKPKLJCJCH.y = VVar13.y;
                    this.JIKPKLJCJCH.z = VVar13.z;
                    iVar2 = pLVar5.Count;
                    if ((0x18) < (iVar2))
                    {
                        this.LAINIDGJOOJ.RemoveAt(0);
                    }
                    pTVar4 = this.PEJONOPCOJM;
                    VVar12 = pTVar4.localPosition;
                    VVar13 = this.JIKPKLJCJCH;
                    VVar13 = VVar12 + VVar13;
                    pTVar4.localPosition = VVar13;
                    return;
                }
                pTVar4 = this.NJIALGODNHG.transform;
                VVar13 = pTVar4.localPosition;
                this.ICPOJHDAAJM.x = VVar13.x;
                this.ICPOJHDAAJM.y = VVar13.y;
                this.ICPOJHDAAJM.z = VVar13.z;
            }
        }
        return;
    }

    public IEnumerator CoroutineInit(Transform tfCamera, float moveRatio)
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        bool bVar1;
        Transform pTVar2;
        FollowCharacterBoneCamera pFVar3;
        Vector3 VVar4;

        while (true)
        {
            if ((DKPPOLODFOJ) == (1))
            {
                DKPPOLODFOJ = -(1);
                pTVar2 = tfCamera;
                pFVar3 = this;
                bVar1 = pTVar2 == null;
                if (!(bVar1))
                {
                    pTVar2 = tfCamera;
                    pFVar3.PEJONOPCOJM = pTVar2;
                    pTVar2 = pTVar2.transform;
                    VVar4 = pTVar2.localPosition;
                    pFVar3.NEAFFGOLGCB = VVar4;
                    pTVar2 = pFVar3.PEJONOPCOJM;
                    pTVar2 = pTVar2.transform;
                    VVar4 = pTVar2.localPosition;
                    pFVar3.BJHIKEOFGKP = VVar4;
                    if ((pFVar3) != (null))
                    {
                        pFVar3.COMHNPCMJDB = moveRatio;
                        yield break;
                    }
                }
            }
            else if (DKPPOLODFOJ == 0)
            {
                HNDLHAEMIJF = null;
                DKPPOLODFOJ = 1;
                yield return HNDLHAEMIJF; continue;
            }
            yield break;
        }
    }

    public void SetCharacterBone(Pawn AJJEPFPPHON, bool MDKLBFLKIAG)
    {
        bool bVar1;
        Object x;
        IEnumerator routine;
        bVar1 = AJJEPFPPHON == null;
        if (!(bVar1))
        {
            x = AJJEPFPPHON.GetRootBoneTransform();
            bVar1 = x == null;
            if (!(bVar1))
            {
                routine = this.CoroutineSetCharacterBone(AJJEPFPPHON, MDKLBFLKIAG);
                this.StartCoroutine(routine);
                return;
            }
        }
        this.NJIALGODNHG = null;
        return;
    }

    public IEnumerator CoroutineSetCharacterBone(Pawn pawn, bool initPosition)
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        bool bVar1;
        Transform pTVar2;
        Pawn pPVar3;
        List<Vector3> this_00;
        FollowCharacterBoneCamera pFVar4;
        float fVar5;
        Vector3 VVar6;

        while (true)
        {
            if ((DKPPOLODFOJ) == (1))
            {
                pFVar4 = this;
                DKPPOLODFOJ = -(1);
                pTVar2 = pFVar4.PEJONOPCOJM;
                bVar1 = pTVar2 == null;
                if (!(bVar1))
                {
                    pTVar2 = pFVar4.PEJONOPCOJM.transform;
                    bVar1 = pTVar2 == null;
                    if (!(bVar1))
                    {
                        pPVar3 = pawn;
                        bVar1 = pPVar3 == null;
                        if (!(bVar1))
                        {
                            if ((initPosition) != (false))
                            {
                                pTVar2 = pFVar4.PEJONOPCOJM.transform;
                                pTVar2.localPosition = pFVar4.BJHIKEOFGKP;
                            }
                            pTVar2 = pFVar4.PEJONOPCOJM.transform;
                            VVar6 = pTVar2.localPosition;
                            pTVar2 = pFVar4.PEJONOPCOJM;
                            pFVar4.NEAFFGOLGCB = VVar6;
                            pTVar2 = pTVar2.transform;
                            pTVar2.localPosition = pFVar4.NEAFFGOLGCB;
                            pPVar3 = pawn;
                            pTVar2 = pPVar3.GetRootBoneTransform();
                            pFVar4.NJIALGODNHG = pTVar2;
                            VVar6 = Vector3.zero;
                            pFVar4.ICPOJHDAAJM = VVar6;
                            VVar6 = Vector3.zero;
                            this_00 = pFVar4.LAINIDGJOOJ;
                            pFVar4.JIKPKLJCJCH = VVar6;
                            if ((this_00) != (null))
                            {
                                this_00.Clear();
                                pPVar3 = pawn;
                                if ((pPVar3) != (null))
                                {
                                    fVar5 = pPVar3.GetFollowCharacterBoneCamereRatio();
                                    pFVar4.BAJLNEIAJJJ = fVar5;
                                    yield break;
                                }
                            }
                        }
                    }
                }
            }
            else if (DKPPOLODFOJ == 0)
            {
                HNDLHAEMIJF = null;
                DKPPOLODFOJ = 1;
                yield return HNDLHAEMIJF; continue;
            }
            yield break;
        }
    }
}