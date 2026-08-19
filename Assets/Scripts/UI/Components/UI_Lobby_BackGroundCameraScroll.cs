using System;
using System.ComponentModel;
using UnityEngine;

public class UI_Lobby_BackGroundCameraScroll : MonoBehaviour
{
    public const float MAGIC_NUMBER = -999f;
    private static Vector3 HGPMCBFANHG;
    public DragEffect mDragEffect;
    public float mScrollRate;
    public float mMomentumRate;
    public float maxPosY;
    public float mContentScrollRate;
    private UI_Lobby JJHHHBGJMKH;
    private TweenPosition IFLJDLBEDIM;
    private Vector3 EKJHABHFJLN;
    private Transform JPFDKGINIJN;
    private UI_Lobby_BackGroundCamera FFPPNIJMMIB;
    private XMomentumVector3 MKDIDEDABEH;
    private float FGKLLPAKHIJ;

    public enum DragEffect
    {
        None = 0,
        Offset = 1,
        Momentum = 2,
        MomentumAndOffset = 3
    }

    public float CurrentViewPositionRate
    {
        get
        {
            var this_00 = transform;
            var VVar1 = this_00.localPosition;
            return VVar1.y / this.maxPosY;
        }
    }

    public void Update()
    {
        bool bVar1;

        this.UpdateScroll();
        bVar1 = this.IFLJDLBEDIM.enabled;
        if (bVar1)
        {
            this.UpdateGroupContents();
            return;
        }
        return;
    }

    private void UpdateScroll()
    {
        throw new NotImplementedException();
    }

    private void UpdateGroupContents()
    {
        throw new NotImplementedException();
    }

    internal void Init(UI_Lobby DKELMICGHPC)
    {
        throw new NotImplementedException();
    }

    public UI_Lobby_BackGroundCameraScroll()
    {
        XMomentumVector3 this_00;

        this.mDragEffect = DragEffect.MomentumAndOffset;
        this.maxPosY = 5.0f;
        this.mContentScrollRate = -(0.09f);
        this.mScrollRate = -(0.01f);
        this.mMomentumRate = -(2.0f);
        this_00 = new();
        this.MKDIDEDABEH = this_00;
        this.FGKLLPAKHIJ = 1.0f;
    }

    static UI_Lobby_BackGroundCameraScroll()
    {
        Vector3 VVar2;
        VVar2 = Vector3.zero;
        HGPMCBFANHG = VVar2;
    }

    public void UpdateScrollPosition(float IPPGFNMFNIL)
    {
        Transform pTVar1;
        float fVar3;
        float fVar4;
        float max;
        Vector3 VVar5;

        pTVar1 = this.transform;
        VVar5 = pTVar1.localPosition;
        fVar3 = this.mScrollRate;
        fVar4 = this.FGKLLPAKHIJ;
        max = this.maxPosY;
        fVar3 = Mathf.Clamp((VVar5.y) + ((fVar3) * ((IPPGFNMFNIL) * (fVar4))), 0.0f, max);
        pTVar1 = this.transform;
        VVar5.y = fVar3;
        pTVar1.localPosition = VVar5;
        HGPMCBFANHG.x = VVar5.x;
        HGPMCBFANHG.y = fVar3;
        HGPMCBFANHG.z = VVar5.z;
        this.UpdateGroupContents();
        return;
    }

    public static void ResetCachedScrollPos()
    {
        Vector3 VVar2;
        VVar2 = Vector3.zero;
        HGPMCBFANHG.x = VVar2.x;
        HGPMCBFANHG.y = VVar2.y;
        HGPMCBFANHG.z = VVar2.z;
        return;
    }

    public void SetPositionTopAndBottom(float LNENGBAHBKI)
    {
        Transform pTVar1;
        float fVar3;
        Vector3 VVar4;

        fVar3 = Mathf.Clamp(LNENGBAHBKI, 0.0f, 1.0f);
        pTVar1 = this.transform;
        VVar4 = pTVar1.localPosition;
        fVar3 = Mathf.Clamp((VVar4.y) + ((fVar3) * (this.maxPosY)), 0.0f, this.maxPosY);
        pTVar1 = this.transform;
        VVar4.y = fVar3;
        pTVar1.localPosition = VVar4;
        HGPMCBFANHG.x = VVar4.x;
        HGPMCBFANHG.y = fVar3;
        HGPMCBFANHG.z = VVar4.z;
        this.UpdateGroupContents();
        return;
    }

}