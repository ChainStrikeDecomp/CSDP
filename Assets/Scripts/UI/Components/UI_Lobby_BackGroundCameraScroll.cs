using System;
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
}