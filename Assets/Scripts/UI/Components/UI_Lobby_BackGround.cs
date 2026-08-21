using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class UI_Lobby_BackGround : MonoBehaviour
{
    public List<ScrollGameObject> mListScrollGameObject;
    private Transform JENGFPHGACE;

    [Serializable]
    public class ScrollGameObject
    {
        public GameObject mGoScroll;
        public float mScrollValueMax;
        public Vector3 mVecStartPosition;
    }

    public void Awake()
    {
        int iVar1;
        ScrollGameObject pDVar2;
        ScrollGameObject pDVar3;
        Transform this_00;
        int index;
        Vector3 VVar4;

        index = 0;
        while (true)
        {
            iVar1 = this.mListScrollGameObject.Count;
            if ((iVar1) <= (index))
            {
                return;
            }
            pDVar2 = this.mListScrollGameObject[index];
            pDVar3 = this.mListScrollGameObject[index];
            this_00 = pDVar3.mGoScroll.transform;
            VVar4 = this_00.localPosition;
            if ((pDVar2) == (null))
            {
                break;
            }
            index = (index) + (1);
            pDVar2.mVecStartPosition = VVar4;
        }
    }

    public void Update()
    {
        bool bVar1;
        int iVar2;
        ScrollGameObject pDVar3;
        ScrollGameObject pDVar4;
        ScrollGameObject pDVar5;
        ScrollGameObject pDVar6;
        int index;
        Transform pTVar3;
        float fVar12;
        float fVar13;
        Vector3 VVar14;
        Vector3 VVar15;

        pTVar3 = this.JENGFPHGACE;
        bVar1 = pTVar3 == null;
        if (!(bVar1))
        {
            index = 0;
            while (true)
            {
                iVar2 = this.mListScrollGameObject.Count;
                if ((iVar2) <= (index))
                {
                    break;
                }
                pDVar3 = this.mListScrollGameObject[index];
                pTVar3 = pDVar3.mGoScroll.transform;
                VVar14 = pTVar3.localPosition;
                pDVar4 = this.mListScrollGameObject[index];
                fVar12 = pDVar4.mVecStartPosition.z;
                VVar15 = this.JENGFPHGACE.localPosition;
                pDVar5 = this.mListScrollGameObject[index];
                fVar13 = pDVar5.mScrollValueMax;
                pDVar6 = this.mListScrollGameObject[index];
                pTVar3 = pDVar6.mGoScroll.transform;
                VVar15.z = (fVar12) + (((VVar15.y) / (-(1280.0f))) * (fVar13));
                VVar15.x = VVar14.x;
                VVar15.y = VVar14.y;
                pTVar3.localPosition = VVar15;
                index = (index) + (1);
            }
        }
        return;
    }

    public void Init(Transform HBPPIHCOOHD)
    {
        this.JENGFPHGACE = HBPPIHCOOHD;
        return;
    }

    public UI_Lobby_BackGround()
    {
        List<ScrollGameObject> this_00;

        this_00 = new();
        this.mListScrollGameObject = this_00;
    }
}