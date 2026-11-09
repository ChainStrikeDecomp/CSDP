using Kino;
using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

public class BattleCamera : MonoSingletonT<BattleCamera>
{
    public readonly Vector3 mInitRotation;
    private readonly string BDCJHIGNLBM;
    private readonly string KNFEODOGKGF;
    public Transform CGAPJBPGKGO;
    private CameraShake DCPOOPPJIAE;
    private Camera BAMKKGJFNJE;
    private Camera GOAHOHDKBLB;
    private GameObject LGMEMPDDHLL;
    private Vector3 JIKPKLJCJCH;
    private Vector3 EHGKFKJIGDG;
    private Transform FCDLMHNDHGO;
    private Transform GPICDGDIBDH;
    private Vector2 PFEDCMEJBFF;
    private Vector2 OFMAHHFLNOP;
    private Vector3 EIABCHLKMKN;
    private Vector3 ACFCKNABAJM;
    private TweenTransform NEBJGNMBDDK;
    private Dictionary<int, GameDefine.CameraShakeAssetData> AGHJMKLDHPM;
    private Bloom ECEFEMFHPML;
    private TweenFOV IFDJAEKANBK;
    public float mLastKillInterpolationTime;
    private bool OIKECJAIEJO;
    private bool GNIABFHNKOG;
    private Vector3 KEIAEFOPMNP;
    private float GPPDCAOMAPI;
    public bool mCurFrameExcuteFlict;
    public List<CameraParameterStr> mParams;
    private Dictionary<GameDefine.ESTAGE_TYPE, CameraParameterStr> OOJHBADHOKK;
    private bool _HNNMOHKAPBG_k__BackingField;

    public float DungeonIntroFirstFade_Alpha
    {
        get
        {
            bool bVar1;
            GameInfo pGVar2;
            Dictionary<ESTAGE_TYPE, CameraParameterStr> pDVar3;
            CameraParameterStr BStack_1f8;

            pDVar3 = this.OOJHBADHOKK;
            pGVar2 = GameInfo.Instance;
            var auStack_138 = pGVar2.CurrentStage;
            bVar1 = pDVar3.ContainsKey(auStack_138.mStage_type);
            if (bVar1)
            {
                pDVar3 = this.OOJHBADHOKK;
                pGVar2 = GameInfo.Instance;
                auStack_138 = pGVar2.CurrentStage;
                BStack_1f8 = pDVar3[auStack_138.mStage_type];
                return BStack_1f8.mDungeonIntroFirstFade_Alpha.mValue;
            }
            if ((this.OOJHBADHOKK) != (null))
            {
                var auStack_138_c = this.OOJHBADHOKK[0];
                return auStack_138_c.mDungeonIntroFirstFade_Alpha.mValue;
            }
            return 0;
        }
    }

    public float DungeonIntroSecondFade_Time
    {
        get
        {
            var pDVar3 = OOJHBADHOKK;
            var pGVar2 = GameInfo.Instance;
            var GStack_138 = pGVar2.CurrentStage;
            var bVar1 = pDVar3.ContainsKey(GStack_138.mStage_type);
            if (bVar1)
            {
                var BStack_1f8 = pDVar3[GStack_138.mStage_type];
                if (BStack_1f8.mDungeonIntroSecondFade_Time.mIsOverride != false)
                {
                    return BStack_1f8.mDungeonIntroSecondFade_Time.mValue;
                }
            }
            return OOJHBADHOKK[0].mDungeonIntroSecondFade_Time.mValue;
        }
    }

    public float DungeonIntroFirstFade_Time
    {
        get
        {
            bool bVar1;
            GameInfo pGVar2;
            Dictionary<ESTAGE_TYPE, CameraParameterStr> pDVar3;
            CameraParameterStr BStack_1f8;

            pDVar3 = this.OOJHBADHOKK;
            pGVar2 = GameInfo.Instance;
            var auStack_138 = pGVar2.CurrentStage;
            bVar1 = pDVar3.ContainsKey(auStack_138.mStage_type);
            if (bVar1)
            {
                pDVar3 = this.OOJHBADHOKK;
                pGVar2 = GameInfo.Instance;
                auStack_138 = pGVar2.CurrentStage;
                BStack_1f8 = pDVar3[auStack_138.mStage_type];
                return BStack_1f8.mDungeonIntroFirstFade_Time.mValue;
            }
            if ((this.OOJHBADHOKK) != (null))
            {
                var auStack_138_c = this.OOJHBADHOKK[0];
                return auStack_138_c.mDungeonIntroFirstFade_Time.mValue;
            }
            return 0;
        }
    }

    public float PhaseChangeSpell
    {
        get
        {
            bool bVar1;
            GameInfo pGVar2;
            Dictionary<ESTAGE_TYPE, CameraParameterStr> pDVar3;
            CameraParameterStr BStack_1f8;
            StageStr auStack_138;
            CameraParameterStr auStack_138_cm;

            pDVar3 = this.OOJHBADHOKK;
            pGVar2 = GameInfo.Instance;
            auStack_138 = pGVar2.CurrentStage;
            bVar1 = pDVar3.ContainsKey(auStack_138.mStage_type);
            if (bVar1)
            {
                pDVar3 = this.OOJHBADHOKK;
                pGVar2 = GameInfo.Instance;
                auStack_138 = pGVar2.CurrentStage;
                BStack_1f8 = pDVar3[auStack_138.mStage_type];
                return BStack_1f8.mPhaseChangeSpell.mValue;
            }
            if ((this.OOJHBADHOKK) != (null))
            {
                auStack_138_cm = this.OOJHBADHOKK[0];
                return auStack_138_cm.mPhaseChangeSpell.mValue;
            }
            return 0;
        }
    }

    public enum TargetType
    {
        INIT_MOVE = 0,
        CENTER_ZOOM = 1,
        MOVE_TO_TILE = 2,
        PAWN_ZOOM = 3,
        PAWN_FOLLOW = 4,
        VIEW_TRANSITION_TOP = 5,
        VIEW_TRANSITION_NORMAL = 6
    }

    [Serializable]
    public struct InnerCameraParamInt
    {
        public bool mIsOverride;
        public int mValue;
    }

    [Serializable]
    public struct InnerCameraParamFloat
    {
        public bool mIsOverride;
        public float mValue;
    }

    [Serializable]
    public struct InnerCameraParamVector3
    {
        public bool mIsOverride;
        public Vector3 mValue;
    }

    [Serializable]
    public struct CameraParameterStr
    {
        public GameDefine.ESTAGE_TYPE mStageType;
        public InnerCameraParamInt mDungeonIntroFovFrom;
        public InnerCameraParamInt mDungeonIntroFovTo;
        public InnerCameraParamFloat mDungeonIntroFirstFade_Time;
        public InnerCameraParamFloat mDungeonIntroFirstFade_Alpha;
        public InnerCameraParamFloat mDungeonIntroSecondFade_Time;
        public InnerCameraParamFloat mDungeonIntroEnd_Time;
        public InnerCameraParamVector3 mInitLookAt_Normal;
        public InnerCameraParamVector3 mInitPosition_Normal;
        public InnerCameraParamVector3 mInitLookAtToTopView_Normal;
        public InnerCameraParamVector3 mInitPositionToTopView_Normal;
        public InnerCameraParamVector3 mInitLookAt_Boss;
        public InnerCameraParamVector3 mInitPosition_Boss;
        public InnerCameraParamVector3 mInitLookAtToTopView_Boss;
        public InnerCameraParamVector3 mInitPositionToTopView_Boss;
        public InnerCameraParamFloat mPhaseChangeSpell;
    }

    public float DungeonIntroEnd_Time
    {
        get
        {
            bool bVar1;
            GameInfo pGVar2;
            Dictionary<ESTAGE_TYPE, CameraParameterStr> pDVar3;
            CameraParameterStr BStack_1f8;
            StageStr GStack_138;

            pDVar3 = this.OOJHBADHOKK;
            pGVar2 = GameInfo.Instance;
            GStack_138 = pGVar2.CurrentStage;
            bVar1 = pDVar3.ContainsKey(GStack_138.mStage_type);
            if (bVar1)
            {
                pDVar3 = this.OOJHBADHOKK;
                pGVar2 = GameInfo.Instance;
                GStack_138 = pGVar2.CurrentStage;
                BStack_1f8 = pDVar3[GStack_138.mStage_type];
                if (BStack_1f8.mDungeonIntroEnd_Time.mIsOverride)
                {
                    return BStack_1f8.mDungeonIntroEnd_Time.mValue;
                }
            }
            if ((this.OOJHBADHOKK) != (null))
            {
                var GStack_138_cam = this.OOJHBADHOKK[0];
                return GStack_138_cam.mDungeonIntroEnd_Time.mValue;
            }
            return 0;
        }
    }

    public int DungeonIntroFovFrom
    {
        get
        {
            bool bVar1;
            GameInfo pGVar2;
            Dictionary<ESTAGE_TYPE, CameraParameterStr> pDVar3;
            CameraParameterStr BStack_1f8;
            StageStr auStack_138;
            CameraParameterStr auStack_138_1;

            pDVar3 = this.OOJHBADHOKK;
            pGVar2 = GameInfo.Instance;
            auStack_138 = pGVar2.CurrentStage;
            bVar1 = pDVar3.ContainsKey(auStack_138.mStage_type);
            if (bVar1)
            {
                pDVar3 = this.OOJHBADHOKK;
                pGVar2 = GameInfo.Instance;
                auStack_138 = pGVar2.CurrentStage;
                BStack_1f8 = pDVar3[auStack_138.mStage_type];
                if (BStack_1f8.mDungeonIntroFovFrom.mIsOverride)
                {
                    return BStack_1f8.mDungeonIntroFovFrom.mValue;
                }
            }
            auStack_138_1 = this.OOJHBADHOKK[ESTAGE_TYPE.NONE];
            BStack_1f8.mDungeonIntroFovFrom = auStack_138_1.mDungeonIntroFovFrom;
            return BStack_1f8.mDungeonIntroFovFrom.mValue;
        }
    }

    public int DungeonIntroFovTo
    {
        get
        {
            bool bVar1;
            GameInfo pGVar2;
            Dictionary<ESTAGE_TYPE, CameraParameterStr> pDVar3;
            CameraParameterStr BStack_1f8;
            StageStr auStack_138;
            CameraParameterStr auStack_138_1;

            pDVar3 = this.OOJHBADHOKK;
            pGVar2 = GameInfo.Instance;
            auStack_138 = pGVar2.CurrentStage;
            bVar1 = pDVar3.ContainsKey(auStack_138.mStage_type);
            if (bVar1)
            {
                pDVar3 = this.OOJHBADHOKK;
                pGVar2 = GameInfo.Instance;
                auStack_138 = pGVar2.CurrentStage;
                BStack_1f8 = pDVar3[auStack_138.mStage_type];
                if ((BStack_1f8.mDungeonIntroFovTo.mIsOverride))
                {
                    return BStack_1f8.mDungeonIntroFovTo.mValue;
                }
            }
            auStack_138_1 = this.OOJHBADHOKK[ESTAGE_TYPE.NONE];
            BStack_1f8.mDungeonIntroFovTo = auStack_138_1.mDungeonIntroFovTo;
            return BStack_1f8.mDungeonIntroFovTo.mValue;
        }
    }

    public Vector3 StandardLookAt
    {
        get
        {
            bool bVar1;
            Vector3 VVar2;
            bVar1 = this.IsTopView;
            if (!(bVar1))
            {
                if ((this.GNIABFHNKOG) != (false))
                {
                    VVar2 = this.InitLookAt_Boss;
                    return VVar2;
                }
                VVar2 = this.InitLookAt_Normal;
                return VVar2;
            }
            if ((this.GNIABFHNKOG) != (false))
            {
                VVar2 = this.InitLookAtToTopView_Boss;
                return VVar2;
            }
            VVar2 = this.InitLookAtToTopView_Normal;
            return VVar2;
        }
    }

    public Vector3 StandardPosition
    {
        get
        {
            bool bVar1;
            Vector3 VVar2;
            bVar1 = this.IsTopView;
            if (!(bVar1))
            {
                if ((this.GNIABFHNKOG) != (false))
                {
                    VVar2 = this.InitPosition_Boss;
                    return VVar2;
                }
                VVar2 = this.InitPosition_Normal;
                return VVar2;
            }
            if ((this.GNIABFHNKOG) != (false))
            {
                VVar2 = this.InitPositionToTopView_Boss;
                return VVar2;
            }
            VVar2 = this.InitPositionToTopView_Normal;
            return VVar2;
        }
    }

    public bool IsTopView
    {
        get
        {
            bool bVar1;
            GameDefine.ESTAGE_TYPE GVar2;
            GameInfo this_00;

            this_00 = GameInfo.Instance;
            GVar2 = this_00.GetStageType();
            if (GVar2 == ESTAGE_TYPE.GUILD_WAR_BOSS)
            {
                return this.OIKECJAIEJO;
            }
            bVar1 = LocalPlayerData.GetBool(LocalPlayerData.Type.GAME_TOP_VIEW);
            return bVar1;
        }
        set
        {
            var this_00 = GameInfo.Instance;
            var GVar1 = this_00.GetStageType();
            if (GVar1 == ESTAGE_TYPE.GUILD_WAR_BOSS)
            {
                OIKECJAIEJO = value;
                return;
            }
            LocalPlayerData.SetData_1(LocalPlayerData.Type.GAME_TOP_VIEW, value);
        }
    }

    public Vector3 InitLookAtToTopView_Boss
    {
        get
        {
            bool bVar1;
            GameInfo pGVar2;
            Dictionary<ESTAGE_TYPE, CameraParameterStr> pDVar3;
            CameraParameterStr BStack_1f8;
            StageStr GStack_138;

            pDVar3 = this.OOJHBADHOKK;
            pGVar2 = GameInfo.Instance;
            GStack_138 = pGVar2.CurrentStage;
            bVar1 = pDVar3.ContainsKey(GStack_138.mStage_type);
            if (bVar1)
            {
                pDVar3 = this.OOJHBADHOKK;
                pGVar2 = GameInfo.Instance;
                GStack_138 = pGVar2.CurrentStage;
                BStack_1f8 = pDVar3[GStack_138.mStage_type];
                if (BStack_1f8.mInitLookAtToTopView_Boss.mIsOverride)
                {
                    return BStack_1f8.mInitLookAtToTopView_Boss.mValue;
                }
            }
            BStack_1f8 = this.OOJHBADHOKK[ESTAGE_TYPE.NONE];
            return BStack_1f8.mInitLookAtToTopView_Boss.mValue;
        }
    }

    public Vector3 InitLookAtToTopView_Normal
    {
        get
        {
            bool bVar1;
            GameInfo pGVar2;
            Dictionary<ESTAGE_TYPE, CameraParameterStr> pDVar3;
            CameraParameterStr BStack_1f8;
            StageStr GStack_138;

            pDVar3 = this.OOJHBADHOKK;
            pGVar2 = GameInfo.Instance;
            GStack_138 = pGVar2.CurrentStage;
            bVar1 = pDVar3.ContainsKey(GStack_138.mStage_type);
            if (bVar1)
            {
                pDVar3 = this.OOJHBADHOKK;
                pGVar2 = GameInfo.Instance;
                GStack_138 = pGVar2.CurrentStage;
                BStack_1f8 = pDVar3[GStack_138.mStage_type];
                if (BStack_1f8.mInitLookAtToTopView_Normal.mIsOverride)
                {
                    return BStack_1f8.mInitLookAtToTopView_Normal.mValue;
                }
            }
            BStack_1f8 = this.OOJHBADHOKK[ESTAGE_TYPE.NONE];
            return BStack_1f8.mInitLookAtToTopView_Normal.mValue;
        }
    }

    public Vector3 InitLookAt_Boss
    {
        get
        {
            bool bVar1;
            GameInfo pGVar2;
            Dictionary<ESTAGE_TYPE, CameraParameterStr> pDVar3;
            CameraParameterStr BStack_1f8;
            StageStr GStack_138;

            pDVar3 = this.OOJHBADHOKK;
            pGVar2 = GameInfo.Instance;
            GStack_138 = pGVar2.CurrentStage;
            bVar1 = pDVar3.ContainsKey(GStack_138.mStage_type);
            if (bVar1)
            {
                pDVar3 = this.OOJHBADHOKK;
                pGVar2 = GameInfo.Instance;
                GStack_138 = pGVar2.CurrentStage;
                BStack_1f8 = pDVar3[GStack_138.mStage_type];
                if (BStack_1f8.mInitLookAt_Boss.mIsOverride)
                {
                    return BStack_1f8.mInitLookAt_Boss.mValue;
                }
            }
            BStack_1f8 = this.OOJHBADHOKK[ESTAGE_TYPE.NONE];
            return BStack_1f8.mInitLookAt_Boss.mValue;
        }
    }

    public Vector3 InitLookAt_Normal
    {
        get
        {
            bool bVar1;
            GameInfo pGVar2;
            Dictionary<ESTAGE_TYPE, CameraParameterStr> pDVar3;
            CameraParameterStr BStack_1f8;
            StageStr GStack_138;

            pDVar3 = this.OOJHBADHOKK;
            pGVar2 = GameInfo.Instance;
            GStack_138 = pGVar2.CurrentStage;
            bVar1 = pDVar3.ContainsKey(GStack_138.mStage_type);
            if (bVar1)
            {
                pDVar3 = this.OOJHBADHOKK;
                pGVar2 = GameInfo.Instance;
                GStack_138 = pGVar2.CurrentStage;
                BStack_1f8 = pDVar3[GStack_138.mStage_type];
                if (BStack_1f8.mInitLookAt_Normal.mIsOverride)
                {
                    return BStack_1f8.mInitLookAt_Normal.mValue;
                }
            }
            BStack_1f8 = this.OOJHBADHOKK[ESTAGE_TYPE.NONE];
            return BStack_1f8.mInitLookAt_Normal.mValue;
        }
    }

    public Vector3 InitPositionToTopView_Boss
    {
        get
        {
            bool bVar1;
            GameInfo pGVar2;
            Dictionary<ESTAGE_TYPE, CameraParameterStr> pDVar3;
            CameraParameterStr BStack_1f8;
            StageStr GStack_138;

            pDVar3 = this.OOJHBADHOKK;
            pGVar2 = GameInfo.Instance;
            GStack_138 = pGVar2.CurrentStage;
            bVar1 = pDVar3.ContainsKey(GStack_138.mStage_type);
            if (bVar1)
            {
                pDVar3 = this.OOJHBADHOKK;
                pGVar2 = GameInfo.Instance;
                GStack_138 = pGVar2.CurrentStage;
                BStack_1f8 = pDVar3[GStack_138.mStage_type];
                if (BStack_1f8.mInitPositionToTopView_Boss.mIsOverride)
                {
                    return BStack_1f8.mInitPositionToTopView_Boss.mValue;
                }
            }
            BStack_1f8 = this.OOJHBADHOKK[ESTAGE_TYPE.NONE];
            return BStack_1f8.mInitPositionToTopView_Boss.mValue;
        }
    }

    public Vector3 InitPositionToTopView_Normal
    {
        get
        {
            bool bVar1;
            GameInfo pGVar2;
            Dictionary<ESTAGE_TYPE, CameraParameterStr> pDVar3;
            CameraParameterStr BStack_1f8;
            StageStr GStack_138;

            pDVar3 = this.OOJHBADHOKK;
            pGVar2 = GameInfo.Instance;
            GStack_138 = pGVar2.CurrentStage;
            bVar1 = pDVar3.ContainsKey(GStack_138.mStage_type);
            if (bVar1)
            {
                pDVar3 = this.OOJHBADHOKK;
                pGVar2 = GameInfo.Instance;
                GStack_138 = pGVar2.CurrentStage;
                BStack_1f8 = pDVar3[GStack_138.mStage_type];
                if (BStack_1f8.mInitPositionToTopView_Normal.mIsOverride)
                {
                    return BStack_1f8.mInitPositionToTopView_Normal.mValue;
                }
            }
            BStack_1f8 = this.OOJHBADHOKK[ESTAGE_TYPE.NONE];
            return BStack_1f8.mInitPositionToTopView_Normal.mValue;
        }
    }

    public Vector3 InitPosition_Boss
    {
        get
        {
            bool bVar1;
            GameInfo pGVar2;
            Dictionary<ESTAGE_TYPE, CameraParameterStr> pDVar3;
            CameraParameterStr BStack_1f8;
            StageStr GStack_138;

            pDVar3 = this.OOJHBADHOKK;
            pGVar2 = GameInfo.Instance;
            GStack_138 = pGVar2.CurrentStage;
            bVar1 = pDVar3.ContainsKey(GStack_138.mStage_type);
            if (bVar1)
            {
                pDVar3 = this.OOJHBADHOKK;
                pGVar2 = GameInfo.Instance;
                GStack_138 = pGVar2.CurrentStage;
                BStack_1f8 = pDVar3[GStack_138.mStage_type];
                if (BStack_1f8.mInitPosition_Boss.mIsOverride)
                {
                    return BStack_1f8.mInitPosition_Boss.mValue;
                }
            }
            BStack_1f8 = this.OOJHBADHOKK[ESTAGE_TYPE.NONE];
            return BStack_1f8.mInitPosition_Boss.mValue;
        }
    }

    public Vector3 InitPosition_Normal
    {
        get
        {
            bool bVar1;
            GameInfo pGVar2;
            Dictionary<ESTAGE_TYPE, CameraParameterStr> pDVar3;
            CameraParameterStr BStack_1f8;
            StageStr GStack_138;

            pDVar3 = this.OOJHBADHOKK;
            pGVar2 = GameInfo.Instance;
            GStack_138 = pGVar2.CurrentStage;
            bVar1 = pDVar3.ContainsKey(GStack_138.mStage_type);
            if (bVar1)
            {
                pDVar3 = this.OOJHBADHOKK;
                pGVar2 = GameInfo.Instance;
                GStack_138 = pGVar2.CurrentStage;
                BStack_1f8 = pDVar3[GStack_138.mStage_type];
                if (BStack_1f8.mInitPosition_Normal.mIsOverride)
                {
                    return BStack_1f8.mInitPosition_Normal.mValue;
                }
            }
            BStack_1f8 = this.OOJHBADHOKK[ESTAGE_TYPE.NONE];
            return BStack_1f8.mInitPosition_Normal.mValue;
        }
    }

    public TweenTransform TweenTrans
    {
        get
        {
            GameObject KPABBBGBLAP;
            Transform ELLGKJNGLGF;
            TweenTransform pTVar2;

            pTVar2 = this.NEBJGNMBDDK;
            if (pTVar2 == null)
            {
                KPABBBGBLAP = gameObject;
                ELLGKJNGLGF = transform;
                pTVar2 = TweenTransform.Begin(KPABBBGBLAP, 1.0f, ELLGKJNGLGF);
                NEBJGNMBDDK = pTVar2;
            }
            return pTVar2;
        }
    }

    public void Release()
    {
        AGHJMKLDHPM.Clear();
        Destroy(this.gameObject);
    }

    public void OnLeftMouse(Vector3 AOBHAHKJLNJ)
    {
        int iVar2;
        GameDefine.ESTAGE_TYPE GVar3;
        UserInfo this_00;
        GameInfo this_01;
        float fVar4;
        float fVar5;
        float uVar6;
        float fVar7;
        Vector3 VVar8;
        float fStack_44;

        fVar5 = AOBHAHKJLNJ.z;
        uVar6 = AOBHAHKJLNJ.y;
        fVar4 = AOBHAHKJLNJ.x;
        VVar8.y = uVar6;
        VVar8.x = fVar4;
        VVar8.z = fVar5;
        fStack_44 = VVar8.magnitude;
        if (!float.IsNaN(fStack_44))
        {
            iVar2 = Screen.height;
            fVar4 = this.KEIAEFOPMNP.y;
            this_00 = UserInfo.Instance;
            fVar5 = this_00.Drag_Check_Gap;
            if ((fVar5) < ((iVar2) - (fVar4)))
            {
                this_01 = GameInfo.Instance;
                GVar3 = this_01.GetStageType();
                if (GVar3 != ESTAGE_TYPE.GUILD_WAR_BOSS)
                {
                    fVar4 = (AOBHAHKJLNJ.y) - (this.KEIAEFOPMNP.y);
                    fVar5 = Time.realtimeSinceStartup;
                    fVar7 = this.GPPDCAOMAPI;
                    UIUtilityClass.CheckFlickMotion((fVar5) - (fVar7), Mathf.Abs(fVar4), () =>
                    {
                        mCurFrameExcuteFlict = TransformView(fVar4 < 0.0f);
                    });
                }
            }
        }
        return;
    }

    public Transform GetTransform() => CGAPJBPGKGO;

    public bool TransformView(bool PMBBIECNAAL)
    {
        bool uVar1;
        string ppSVar2;
        bool bVar3;
        string pSVar5;
        string IPJKHGDPJFJ;
        int uStack_48;
        float uStack_44;

        bVar3 = this.IsTopView;
        pSVar5 = "{0}_{1}_{2}";
        bVar3 = (bVar3) != (PMBBIECNAAL);
        if (bVar3)
        {
            ppSVar2 = "cameraviewtop";
            if (!(PMBBIECNAAL))
            {
                ppSVar2 = "cameraviewnormal";
            }
            IPJKHGDPJFJ = ppSVar2;
            uStack_44 = 100f;
            uVar1 = PMBBIECNAAL;
            if (!(PMBBIECNAAL))
            {
                uVar1 = bVar3;
            }
            bVar3 = uVar1;
            uStack_48 = PMBBIECNAAL ? 1 : 0;
            pSVar5 = UtilityClass.StrFormat(pSVar5, IPJKHGDPJFJ, uStack_44, uStack_48);
            this.PlayAnimation(pSVar5);
        }
        return bVar3;
    }

    public void PlayAnimation(string MOIMOPLJOOJ)
    {
        Vector3 b;
        Vector3 b_00;
        Vector3 b_01;
        bool bVar1;
        int iVar3;
        int iVar4;
        string pSVar5;
        char[] separator;
        string[] pSVar7;
        bool uVar9;
        Stage pSVar10;
        BattlePartyManager pBVar11;
        BattlePawn pBVar12 = null;
        BattleCamera.TargetType BVar13;
        UPTweenHelper.EasingType IFADMMDOCOM;
        int iVar16;
        float fVar18 = 0;
        float fVar19 = 0;
        float fVar20 = 0;
        float fVar21;
        Vector3 VVar22;
        Vector3 other;
        Vector3 VVar23;
        Vector3 other_00;
        Vector3 OBINPDIHABL;
        Vector3 OPJNNAHODAA;
        Vector2 VVar24;
        Vector3 local_b0;
        Vector2 local_a0;
        Vector2 local_98;
        Vector2 local_90;
        Vector2 local_88;
        float local_74 = 0;
        float local_78 = 0;
        float local_7c = 0;
        int iVar17;

        pSVar5 = string.Concat("Camera Effect Exec : ", MOIMOPLJOOJ);
        LogClass.DebugLog(pSVar5, LogClass.EDEBUG_CATEGORY.DEBUG_CAMERA, 0, null);
        separator = new char[1];
        separator[0] = '_';
        pSVar7 = MOIMOPLJOOJ.Split(separator);
        if ((pSVar7) == (null))
        {
            return;
        }
        iVar17 = pSVar7.Length;
        if ((iVar17) == (0))
        {
            return;
        }
        pSVar5 = pSVar7[0];
        if ((1) < (iVar17))
        {
            float.TryParse(pSVar7[1], NumberStyles.Any, CultureInfo.InvariantCulture, out local_74);
            iVar17 = pSVar7.Length;
        }
        iVar16 = iVar17;
        if ((2) < (iVar16))
        {
            float.TryParse(pSVar7[2], NumberStyles.Any, CultureInfo.InvariantCulture, out local_78);
            iVar16 = pSVar7.Length;
        }
        local_7c = 3.0f;
        if ((3) < (iVar16))
        {
            float.TryParse(pSVar7[3], NumberStyles.Any, CultureInfo.InvariantCulture, out local_7c);
        }

        if (pSVar5 == "zoomstartcenter")
        {
            VVar22 = this.StandardLookAt;
            VVar23 = this.GPICDGDIBDH.localPosition;
            fVar18 = Vector3.Distance(VVar22, VVar23);
            VVar22 = this.GPICDGDIBDH.localPosition;
            VVar23 = this.StandardLookAt;
            VVar22 = Vector3.MoveTowards(VVar22, VVar23, (fVar18) * ((local_78) * (0.01f)));
            fVar20 = VVar22.z;
            fVar19 = VVar22.y;
            fVar18 = VVar22.x;
            BVar13 = BattleCamera.TargetType.CENTER_ZOOM;
            fVar21 = (local_74) * (0.01f);
            IFADMMDOCOM = (UPTweenHelper.EasingType)(int)local_7c;
            OBINPDIHABL.y = fVar19;
            OBINPDIHABL.x = fVar18;
            OBINPDIHABL.z = fVar20;
            OPJNNAHODAA = Vector3.zero;
            this.ApplyDestination(BVar13, OBINPDIHABL, OPJNNAHODAA, fVar21, IFADMMDOCOM);
            return;
        }
        else if (pSVar5 == "cameramovebytile")
        {
            local_98 = new(local_78, local_7c);
            local_b0 = this.OFMAHHFLNOP;
            uVar9 = Inlined.FUN_012082a4(local_98.x, local_b0.x);
            if (uVar9)
            {
                return;
            }
            pSVar10 = Stage.Instance;
            iVar3 = pSVar10.GetCurrentMapWidth();
            pSVar10 = Stage.Instance;
            iVar4 = pSVar10.GetCurrentMapHeight();
            local_a0 = new((iVar3) * (0.5f), (iVar4) * (0.5f));
            fVar20 = this.PFEDCMEJBFF.x;
            fVar21 = this.PFEDCMEJBFF.y;
            this.OFMAHHFLNOP = local_98;
            fVar18 = (local_98.x) - (local_a0.x);
            fVar19 = (local_98.y) - (local_a0.y);
            VVar22 = this.StandardPosition;
            local_b0 = Vector3.zero;
            other = new((fVar18) * (fVar20), 0, (fVar19) * (fVar21));
            local_b0 = new(other.x, other.y, other.z);
            b = local_b0;
            VVar22 = VVar22 + b;
            fVar20 = VVar22.z;
            fVar19 = VVar22.y;
            fVar18 = VVar22.x;
            BVar13 = BattleCamera.TargetType.MOVE_TO_TILE;
            IFADMMDOCOM = UPTweenHelper.EasingType.EaseOut;
            fVar21 = (local_74) * (0.01f);
            OBINPDIHABL.y = fVar19;
            OBINPDIHABL.x = fVar18;
            OBINPDIHABL.z = fVar20;
            OPJNNAHODAA = this.StandardLookAt;
            this.ApplyDestination(BVar13, OBINPDIHABL, OPJNNAHODAA, fVar21, IFADMMDOCOM);
            return;
        }
        else if (pSVar5 == "cameraup")
        {
            VVar22 = this.GPICDGDIBDH.localPosition;
            local_b0 = Vector3.zero;
            local_b0 = new(0, local_78, 0);
            b_00 = local_b0;
            VVar22 = VVar22 + b_00;
            fVar20 = VVar22.z;
            fVar19 = VVar22.y;
            fVar18 = VVar22.x;
            BVar13 = BattleCamera.TargetType.CENTER_ZOOM;
            fVar21 = (local_74) * (0.01f);
            IFADMMDOCOM = (UPTweenHelper.EasingType)(int)local_7c;
            OBINPDIHABL.y = fVar19;
            OBINPDIHABL.x = fVar18;
            OBINPDIHABL.z = fVar20;
            OPJNNAHODAA = this.StandardLookAt;
            this.ApplyDestination(BVar13, OBINPDIHABL, OPJNNAHODAA, fVar21, IFADMMDOCOM);
            return;
        }
        else if (pSVar5 == "cameraviewtop")
        {
            fVar18 = local_78;
            bVar1 = Convert.ToBoolean(fVar18);
            this.IsTopView = bVar1;
            VVar22 = Vector3.zero;
            fVar20 = VVar22.z;
            fVar19 = VVar22.y;
            fVar18 = VVar22.x;
            BVar13 = BattleCamera.TargetType.VIEW_TRANSITION_TOP;
            VVar22.y = fVar19;
            VVar22.x = fVar18;
            VVar22.z = fVar20;
            VVar23 = Vector3.zero;
            this.ApplyDestination(BVar13, VVar22, VVar23, (local_74) * (0.01f), UPTweenHelper.EasingType.EaseOut);
            this._HNNMOHKAPBG_k__BackingField = false;
            return;
        }
        else if (pSVar5 == "zoomtarget")
        {
            pBVar11 = BattlePartyManager.Instance;
            iVar3 = pBVar11.GetCurrentTurnActionPawnUID();
            pBVar11 = BattlePartyManager.Instance;
            pBVar12 = pBVar11.GetPawnByUID(iVar3, false);
            bVar1 = pBVar12 == null;
            if (bVar1)
            {
                return;
            }
            iVar3 = pBVar12.GetSelectTargetUID();
            pBVar11 = BattlePartyManager.Instance;
            pBVar12 = pBVar11.GetPawnByUID(iVar3, false);
            bVar1 = pBVar12 == null;
            if (bVar1)
            {
                return;
            }
            pSVar10 = Stage.Instance;
            iVar3 = pSVar10.GetCurrentMapWidth();
            pSVar10 = Stage.Instance;
            iVar4 = pSVar10.GetCurrentMapHeight();
            local_90 = new((iVar3) * (0.5f), (iVar4) * (0.5f));
            VVar24 = pBVar12.GetStandTile();
            fVar20 = ((VVar24.x) - (local_90.x)) * ((this.PFEDCMEJBFF.x) * (5.0f));
            VVar24 = pBVar12.GetStandTile();
            fVar19 = VVar24.y;
            fVar18 = local_90.y;
        }
        else if (pSVar5 == "cameraviewnormal")
        {
            fVar18 = local_78;
            bVar1 = Convert.ToBoolean(fVar18);
            this.IsTopView = bVar1;
            VVar22 = Vector3.zero;
            fVar20 = VVar22.z;
            fVar19 = VVar22.y;
            fVar18 = VVar22.x;
            BVar13 = BattleCamera.TargetType.VIEW_TRANSITION_NORMAL;
            VVar22.y = fVar19;
            VVar22.x = fVar18;
            VVar22.z = fVar20;
            VVar23 = Vector3.zero;
            this.ApplyDestination(BVar13, VVar22, VVar23, (local_74) * (0.01f), UPTweenHelper.EasingType.EaseOut);
            this._HNNMOHKAPBG_k__BackingField = false;
            return;
        }
        else if (pSVar5 == "zoomend")
        {
            fVar20 = 0.0f;
            IFADMMDOCOM = UPTweenHelper.EasingType.EaseOut;
            fVar21 = (local_74) * (0.01f);
            fVar18 = 0.0f;
            fVar19 = 0.0f;
            BVar13 = BattleCamera.TargetType.INIT_MOVE;
            OBINPDIHABL.y = fVar19;
            OBINPDIHABL.x = fVar18;
            OBINPDIHABL.z = fVar20;
            OPJNNAHODAA = Vector3.zero;
            this.ApplyDestination(BVar13, OBINPDIHABL, OPJNNAHODAA, fVar21, IFADMMDOCOM);
            return;
        }
        else if (pSVar5 == "zoomfollow")
        {
            pBVar11 = BattlePartyManager.Instance;
            iVar3 = pBVar11.GetCurrentTurnActionPawnUID();
            pBVar11 = BattlePartyManager.Instance;
            pBVar12 = pBVar11.GetPawnByUID(iVar3, false);
            bVar1 = pBVar12 == null;
            if (bVar1)
            {
                return;
            }
            if ((pBVar12) != (null))
            {
                VVar22 = pBVar12.GetCurrentPosition();
                this.EIABCHLKMKN.x = VVar22.x;
                this.EIABCHLKMKN.y = VVar22.y;
                this.EIABCHLKMKN.z = VVar22.z;
                this._HNNMOHKAPBG_k__BackingField = true;
                return;
            }
        }
        else if (pSVar5 == "camerashake")
        {
            fVar18 = local_74;
            iVar3 = Convert.ToInt32(fVar18);
            this.Shake(iVar3);
            return;
        }
        else if (pSVar5 == "zoomstartpos")
        {
            pBVar11 = BattlePartyManager.Instance;
            iVar3 = pBVar11.GetCurrentTurnActionPawnUID();
            pBVar11 = BattlePartyManager.Instance;
            pBVar12 = pBVar11.GetPawnByUID(iVar3, false);
            bVar1 = pBVar12 == null;
            if (bVar1)
            {
                return;
            }
            pSVar10 = Stage.Instance;
            iVar3 = pSVar10.GetCurrentMapWidth();
            pSVar10 = Stage.Instance;
            iVar4 = pSVar10.GetCurrentMapHeight();
            local_88 = new((iVar3) * (0.5f), (iVar4) * (0.5f));
            VVar24 = pBVar12.GetStandTile();
            fVar20 = ((VVar24.x) - (local_88.x)) * ((this.PFEDCMEJBFF.x) * (5.0f));
            VVar24 = pBVar12.GetStandTile();
            fVar19 = VVar24.y;
            fVar18 = local_88.y;
        }
        fVar19 = ((fVar19) - (fVar18)) * ((this.PFEDCMEJBFF.y) * (5.0f));
        fVar18 = (fVar19) + (fVar19);
        if ((0.0f) <= (fVar19))
        {
            fVar18 = fVar19;
        }
        VVar22 = pBVar12.GetCurrentPosition();
        local_b0 = Vector3.zero;
        other_00 = new(fVar20, 0, fVar18);
        local_b0 = new(other_00.x, other_00.y, other_00.z);
        b_01 = local_b0;
        VVar22 = VVar22 + b_01;
        VVar23 = this.GPICDGDIBDH.localPosition;
        fVar18 = Vector3.Distance(VVar23, VVar22);
        VVar23 = this.GPICDGDIBDH.localPosition;
        VVar22 = Vector3.MoveTowards(VVar23, VVar22, (fVar18) * ((local_78) * (0.01f)));
        fVar20 = VVar22.z;
        fVar19 = VVar22.y;
        fVar18 = VVar22.x;
        BVar13 = BattleCamera.TargetType.PAWN_ZOOM;
        fVar21 = (local_74) * (0.01f);
        IFADMMDOCOM = (UPTweenHelper.EasingType)(int)local_7c;
        OBINPDIHABL.y = fVar19;
        OBINPDIHABL.x = fVar18;
        OBINPDIHABL.z = fVar20;
        OPJNNAHODAA = Vector3.zero;
        this.ApplyDestination(BVar13, OBINPDIHABL, OPJNNAHODAA, fVar21, IFADMMDOCOM);
        return;
    }

    public void Shake(int DACPJPKFMAG)
    {
        bool bVar1;
        UPResourceManager this_00;
        TableManager this_01;
        string pSVar2;
        CameraShakeAssetSettingData x;
        BattlePartyManager pBVar3;
        Camera pCVar4;
        CameraShake this_02;
        CameraShakeAssetData local_88;
        int local_34;

        local_34 = DACPJPKFMAG;
        local_88 = null;
        bVar1 = this.AGHJMKLDHPM.ContainsKey(DACPJPKFMAG);
        if (!(bVar1))
        {
            this_00 = UPResourceManager.Instance;
            this_01 = TableManager.Instance;
            pSVar2 = this_01.GetCameraShakeAssetSettingDataFileName(DACPJPKFMAG);
            x = this_00.LoadResource<CameraShakeAssetSettingData>(pSVar2, null, -(1), null, UPSoundManager.Type.None);
            bVar1 = x == null;
            if (bVar1)
            {
                pSVar2 = Inlined.FUN_024e61d4(local_34);
                pSVar2 = string.Concat("BattleCamera.Shake. asset is null!!!  ", pSVar2);
                LogClass.DebugLogWarning(pSVar2, null);
                return;
            }
            if (x.mCameraShakeAssetData != (null))
            {
                this.AGHJMKLDHPM[DACPJPKFMAG] = x.mCameraShakeAssetData;
            }
        }
        this.AGHJMKLDHPM.TryGetValue(DACPJPKFMAG, out local_88);
        if ((local_88) != (null))
        {
            pBVar3 = BattlePartyManager.Instance;
            pCVar4 = pBVar3.GetCurSkillCamera();
            bVar1 = pCVar4 == null;
            if (bVar1)
            {
                this_02 = this.DCPOOPPJIAE;
            }
            else
            {
                pBVar3 = BattlePartyManager.Instance;
                pCVar4 = pBVar3.GetCurSkillCamera();
                this_02 = pCVar4.GetComponent<CameraShake>();
            }
            this_02.Shake_1(local_88.shakeType, local_88.numberOfShakes, local_88.shakeAmount, (local_88.rotationAmount), local_88.distance, (local_88.speed), local_88.decay, local_88.uiShakeModifier, (local_88.multiplyByTimeScale));
        }
        return;
    }

    public void OnLeftMouseDown(Vector3 AOBHAHKJLNJ)
    {
        bool bVar1;
        UPTutorialManager this_00;
        float fVar2;

        this_00 = UPTutorialManager.Instance;
        bVar1 = this_00.IsRunning;
        if (!(bVar1))
        {
            this.KEIAEFOPMNP.x = AOBHAHKJLNJ.x;
            this.KEIAEFOPMNP.y = AOBHAHKJLNJ.y;
            this.KEIAEFOPMNP.z = AOBHAHKJLNJ.z;
            fVar2 = Time.realtimeSinceStartup;
            this.GPPDCAOMAPI = fVar2;
        }
        return;
    }


    public void Update()
    {
        bool bVar1;
        Vector3 VVar3;
        Vector3 VVar4;

        bVar1 = UtilityClass.GetMouseButtonDown();
        if (bVar1)
        {
            bVar1 = UICamera.isOverUI;
            if (!(bVar1))
            {
                VVar3 = UtilityClass.GetMousePosition();
                this.OnLeftMouseDown(VVar3);
                return;
            }
        }
        else
        {
            bVar1 = UtilityClass.GetMouseButton();
            if (bVar1)
            {
                bVar1 = UICamera.isOverUI;
                if (!(bVar1))
                {
                    VVar4 = UtilityClass.GetMousePosition();
                    this.OnLeftMouse(VVar4);
                    return;
                }
            }
        }
        return;
    }

    public void LateUpdate()
    {
        bool bVar1;
        int LAGADCPBHJG;
        BattlePartyManager pBVar2;
        BattlePawn this_00;
        Transform pTVar3;
        Transform pTVar4;
        UnityEngine.Object x;
        GameObject this_01;
        float uVar1;
        float uVar9;
        float uVar10;
        float fVar11;
        float fVar12;
        float fVar13;
        Vector3 VVar14;
        Vector3 value;
        Vector3 VVar15;
        Vector3 euler;
        Vector3 value_00;
        Vector3 euler_00;
        Quaternion QVar16;
        Quaternion QStack_70;

        QStack_70 = new();
        if ((this._HNNMOHKAPBG_k__BackingField) != (false))
        {
            pBVar2 = BattlePartyManager.Instance;
            LAGADCPBHJG = pBVar2.GetCurrentTurnActionPawnUID();
            if ((LAGADCPBHJG) < (1))
            {
                this._HNNMOHKAPBG_k__BackingField = false;
            }
            else
            {
                pBVar2 = BattlePartyManager.Instance;
                this_00 = pBVar2.GetPawnByUID(LAGADCPBHJG, false);
                VVar14 = this_00.GetCurrentPosition();
                fVar13 = this.EIABCHLKMKN.x;
                fVar12 = this.EIABCHLKMKN.y;
                fVar11 = this.EIABCHLKMKN.z;
                VVar15 = this.EIABCHLKMKN;
                fVar11 = VVar14.z;
                fVar12 = VVar14.y;
                fVar13 = VVar14.x;
                uVar10 = fVar11;
                uVar9 = fVar12;
                uVar1 = fVar13;
                VVar14 -= VVar15;
                this.EIABCHLKMKN.x = VVar14.x;
                this.EIABCHLKMKN.y = VVar14.y;
                this.EIABCHLKMKN.z = VVar14.z;
                VVar15.x = fVar13;
                VVar15.y = fVar12;
                VVar15.z = fVar11;
                VVar14.x = uVar1;
                VVar14.y = uVar9;
                VVar14.z = uVar10;
                this.ApplyDestination(BattleCamera.TargetType.PAWN_FOLLOW, VVar15, VVar14, 1.0f, UPTweenHelper.EasingType.EaseOut);
            }
        }
        x = this.LGMEMPDDHLL;
        bVar1 = x != null;
        if (bVar1)
        {
            pTVar3 = this.CGAPJBPGKGO.transform;
            VVar14 = pTVar3.localPosition;
            VVar15 = this.JIKPKLJCJCH;
            uVar1 = VVar14.z;
            uVar10 = VVar14.y;
            uVar9 = VVar14.x;
            VVar14 -= VVar15;
            value.x = uVar9;
            value.y = uVar10;
            value.z = uVar1;
            pTVar3.localPosition = (value);
            pTVar3 = this.CGAPJBPGKGO.transform;
            pTVar4 = this.CGAPJBPGKGO.transform;
            QVar16 = pTVar4.localRotation;
            QStack_70 = QVar16;
            VVar15 = QStack_70.eulerAngles;
            uVar1 = VVar15.z;
            uVar10 = VVar15.y;
            uVar9 = VVar15.x;
            VVar15 -= this.EHGKFKJIGDG;
            euler.x = uVar9;
            euler.y = uVar10;
            euler.z = uVar1;
            QVar16 = Quaternion.Euler(euler);
            pTVar3.localRotation = (QVar16);
            pTVar3 = this.LGMEMPDDHLL.transform;
            VVar15 = pTVar3.localPosition;
            this_01 = this.LGMEMPDDHLL;
            this.JIKPKLJCJCH.x = VVar15.x;
            this.JIKPKLJCJCH.y = VVar15.y;
            this.JIKPKLJCJCH.z = VVar15.z;
            pTVar3 = this_01.transform;
            QVar16 = pTVar3.localRotation;
            QStack_70 = QVar16;
            VVar15 = QStack_70.eulerAngles;
            pTVar3 = this.CGAPJBPGKGO;
            this.EHGKFKJIGDG.x = VVar15.x;
            this.EHGKFKJIGDG.y = VVar15.y;
            this.EHGKFKJIGDG.z = VVar15.z;
            pTVar3 = pTVar3.transform;
            VVar15 = pTVar3.localPosition;
            pTVar4 = this.LGMEMPDDHLL.transform;
            VVar14 = pTVar4.localPosition;
            uVar1 = VVar15.z;
            uVar10 = VVar15.y;
            uVar9 = VVar15.x;
            VVar15 += VVar14;
            value_00.x = uVar9;
            value_00.y = uVar10;
            value_00.z = uVar1;
            pTVar3.localPosition = (value_00);
            pTVar3 = this.CGAPJBPGKGO.transform;
            pTVar4 = this.CGAPJBPGKGO.transform;
            QVar16 = pTVar4.localRotation;
            QStack_70 = QVar16;
            VVar15 = QStack_70.eulerAngles;
            pTVar4 = this.LGMEMPDDHLL.transform;
            QVar16 = pTVar4.localRotation;
            QStack_70 = QVar16;
            VVar14 = QStack_70.eulerAngles;
            uVar1 = VVar15.z;
            uVar10 = VVar15.y;
            uVar9 = VVar15.x;
            VVar15 += VVar14;
            euler_00.x = uVar9;
            euler_00.y = uVar10;
            euler_00.z = uVar1;
            QVar16 = Quaternion.Euler(euler_00);
            pTVar3.localRotation = (QVar16);
        }
        this.mCurFrameExcuteFlict = false;
        return;
    }

    public void Awake()
    {
        ESTAGE_TYPE bVar1;
        bool bVar2;
        int iVar3;
        int iVar4;
        UnityEngine.Object target;
        Transform pTVar5;
        CameraShake pCVar6;
        Dictionary<ESTAGE_TYPE, CameraParameterStr> pDVar7;
        TweenFOV pTVar8;
        AnimationCurve pAVar9;
        Camera pUVar10;
        int index;
        float pfVar12;
        float fVar13;
        Vector3 VVar14;
        CameraParameterStr BStack_2c0;
        CameraParameterStr BStack_200;
        CameraParameterStr BStack_140;

        target = this.gameObject;
        DontDestroyOnLoad(target);
        pTVar5 = this.transform;
        this.CGAPJBPGKGO = pTVar5;
        pTVar5 = this.transform;
        bVar2 = pTVar5 != null;
        if (bVar2)
        {
            pTVar5 = this.transform;
            pCVar6 = pTVar5.GetComponentInChildren<CameraShake>();
            this.DCPOOPPJIAE = pCVar6;
        }
        if ((this.mParams) != (null))
        {
            pDVar7 = new();
            this.OOJHBADHOKK = pDVar7;
            index = 0;
            while (true)
            {
                iVar3 = this.mParams.Count;
                if ((iVar3) <= (index))
                {
                    break;
                }
                BStack_140 = this.mParams[index];
                pDVar7 = this.OOJHBADHOKK;
                BStack_200 = this.mParams[index];
                bVar1 = BStack_200.mStageType;
                BStack_2c0 = this.mParams[index];
                pDVar7.Add(bVar1, BStack_140);
                BStack_140 = this.mParams[index];
                if ((BStack_140.mStageType) == ESTAGE_TYPE.WORLD_BOSS)
                {
                    pDVar7 = this.OOJHBADHOKK;
                    BStack_200 = this.mParams[index];
                    pDVar7.Add(ESTAGE_TYPE.WORLD_BOSS_ATTACK, BStack_140);
                }
                index = (index) + (1);
            }
        }
        pTVar8 = this.GetComponent<TweenFOV>();
        this.IFDJAEKANBK = pTVar8;
        bVar2 = pTVar8 != null;
        if (!(bVar2))
        {
            pTVar5 = this.CGAPJBPGKGO;
            bVar2 = pTVar5 != null;
            if (bVar2)
            {
                pTVar5 = this.CGAPJBPGKGO.Find("IgnoreBlurCamera");
                pUVar10 = pTVar5.GetComponent<Camera>();
                this.BAMKKGJFNJE = pUVar10;
                pTVar5 = this.CGAPJBPGKGO.Find("DecoCamera");
                pUVar10 = pTVar5.GetComponent<Camera>();
                pTVar5 = this.CGAPJBPGKGO;
                this.GOAHOHDKBLB = pUVar10;
                VVar14 = this.StandardPosition;
                pTVar5.localPosition = (VVar14);
                pTVar5 = this.CGAPJBPGKGO;
                VVar14 = this.StandardLookAt;
                pTVar5.LookAt(VVar14);
            }
            return;
        }
        pTVar8 = this.IFDJAEKANBK;
        iVar3 = this.DungeonIntroFovFrom;
        pTVar8.from = iVar3;
        pTVar8 = this.IFDJAEKANBK;
        iVar3 = this.DungeonIntroFovTo;
        pTVar8.to = iVar3;
        iVar3 = Screen.height;
        iVar4 = Screen.width;
        fVar13 = (iVar3) / (iVar4);
        if ((fVar13) < (1.33332f) || (1.33334) < (fVar13))
        {
            if ((fVar13) <= (1.77f))
            {
                pTVar5 = this.CGAPJBPGKGO;
                bVar2 = pTVar5 != null;
                if (bVar2)
                {
                    pTVar5 = this.CGAPJBPGKGO.Find("IgnoreBlurCamera");
                    pUVar10 = pTVar5.GetComponent<Camera>();
                    this.BAMKKGJFNJE = pUVar10;
                    pTVar5 = this.CGAPJBPGKGO.Find("DecoCamera");
                    pUVar10 = pTVar5.GetComponent<Camera>();
                    pTVar5 = this.CGAPJBPGKGO;
                    this.GOAHOHDKBLB = pUVar10;
                    VVar14 = this.StandardPosition;
                    pTVar5.localPosition = (VVar14);
                    pTVar5 = this.CGAPJBPGKGO;
                    VVar14 = this.StandardLookAt;
                    pTVar5.LookAt(VVar14);
                }
                return;
            }
            pTVar8 = this.IFDJAEKANBK;
            iVar3 = Screen.height;
            iVar4 = Screen.width;
            pTVar8.from = (((iVar3) / (iVar4)) * (this.IFDJAEKANBK.from)) / (1.77f);
            pTVar8 = this.IFDJAEKANBK;
            iVar3 = Screen.height;
            iVar4 = Screen.width;
            pTVar8.to = (((iVar3) / (iVar4)) * (this.IFDJAEKANBK.to)) / (1.77f);
        }
        else
        {
            pfVar12 = this.IFDJAEKANBK.from;
            pfVar12 = (pfVar12) + (-(2.0f));
        }
        this.IFDJAEKANBK.duration = 1.2f;
        pTVar8 = this.IFDJAEKANBK;
        pAVar9 = UPTweenHelper.Get(UPTweenHelper.EasingType.EaseOut);
        pTVar8.animationCurve = pAVar9;
        pTVar5 = this.CGAPJBPGKGO;
        bVar2 = pTVar5 != null;
        if (bVar2)
        {
            pTVar5 = this.CGAPJBPGKGO.Find("IgnoreBlurCamera");
            pUVar10 = pTVar5.GetComponent<Camera>();
            this.BAMKKGJFNJE = pUVar10;
            pTVar5 = this.CGAPJBPGKGO.Find("DecoCamera");
            pUVar10 = pTVar5.GetComponent<Camera>();
            pTVar5 = this.CGAPJBPGKGO;
            this.GOAHOHDKBLB = pUVar10;
            VVar14 = this.StandardPosition;
            pTVar5.localPosition = (VVar14);
            pTVar5 = this.CGAPJBPGKGO;
            VVar14 = this.StandardLookAt;
            pTVar5.LookAt(VVar14);
        }
        return;
    }

    public void OnDrawGizmos()
    {
        bool bVar1;
        Transform pTVar2;
        Vector3 VVar3;
        Vector3 other;
        Vector3 VVar4;
        Color CVar5;
        Vector3 uStack_70;

        pTVar2 = this.CGAPJBPGKGO;
        bVar1 = pTVar2 != null;
        if (bVar1)
        {
            CVar5 = Color.green;
            Gizmos.color = (CVar5);
            VVar3 = this.CGAPJBPGKGO.position;
            uStack_70 = new();
            other = new(0.4f, 0.4f, 0.4f);
            uStack_70 = other;
            VVar4.z = uStack_70.z;
            VVar4.x = uStack_70.x;
            VVar4.y = uStack_70.y;
            Gizmos.DrawCube(VVar3, VVar4);
            VVar4 = this.CGAPJBPGKGO.position;
            VVar3 = this.StandardLookAt;
            Gizmos.DrawLine(VVar4, VVar3);
            CVar5 = Color.white;
            Gizmos.color = (CVar5);
            VVar4 = this.CGAPJBPGKGO.position;
            pTVar2 = this.CGAPJBPGKGO;
            VVar3 = Vector3.forward;
            VVar3 = pTVar2.InverseTransformDirection(VVar3);
            Gizmos.DrawLine(VVar4, VVar3);
            CVar5 = Color.black;
            Gizmos.color = (CVar5);
            pTVar2 = this.FCDLMHNDHGO;
            bVar1 = pTVar2 != null;
            if (bVar1)
            {
                VVar4 = this.FCDLMHNDHGO.position;
                Gizmos.DrawSphere(VVar4, 0.2f);
            }
            CVar5 = Color.yellow;
            Gizmos.color = (CVar5);
            pTVar2 = this.GPICDGDIBDH;
            bVar1 = pTVar2 != null;
            if (bVar1)
            {
                VVar4 = this.GPICDGDIBDH.position;
                Gizmos.DrawSphere(VVar4, 0.2f);
            }
            CVar5 = Color.white;
            Gizmos.color = (CVar5);
        }
        return;
    }

    public new void OnDestroy()
    {
        if ((this.OOJHBADHOKK) != (null))
        {
            this.OOJHBADHOKK.Clear();
            this.OOJHBADHOKK = null;
        }
        return;
    }

    public void ApplyDestination(BattleCamera.TargetType OMFLOJFMKNO, Vector3 OBINPDIHABL, Vector3 OPJNNAHODAA, float ILGMIIKMHBL, UPTweenHelper.EasingType IFADMMDOCOM)
    {
        bool bVar1;
        Transform pTVar2;
        TimeController this_00;
        Transform pTVar3;
        float fVar5;
        float fVar6;
        float fVar9;
        float fVar12;
        float uVar13;
        float fVar15;
        Vector3 VVar16;
        Vector3 VVar17;
        Vector3 VVar18;
        Quaternion value;
        Vector3 local_90;
        float uVar7;
        float uVar10;


        fVar12 = OBINPDIHABL.z;
        fVar9 = OBINPDIHABL.y;
        uVar10 = fVar9;
        fVar5 = OBINPDIHABL.x;
        uVar7 = fVar5;
        pTVar2 = this.transform;
        bVar1 = pTVar2 == null;
        if (bVar1)
        {
            return;
        }
        pTVar2 = this.GPICDGDIBDH;
        bVar1 = pTVar2 == null;
        if (bVar1)
        {
            return;
        }
        this_00 = TimeController.Instance;
        fVar6 = this_00.GetCurrentGameSpeed();
        pTVar2 = this.FCDLMHNDHGO;
        fVar15 = 1.0f;
        if ((fVar6) != (0.0))
        {
            fVar15 = fVar6;
        }
        pTVar3 = this.transform;
        VVar16 = pTVar3.localPosition;
        pTVar2.localPosition = (VVar16);
        pTVar3 = this.FCDLMHNDHGO;
        pTVar2 = this.transform;
        value = pTVar2.localRotation;
        pTVar3.localRotation = (value);
        if ((BattleCamera.TargetType.VIEW_TRANSITION_NORMAL) < (OMFLOJFMKNO))
        {
            LogClass.DebugLog("Not Find Camera Dest Info.", LogClass.EDEBUG_CATEGORY.DEBUG_NONE, 0, null);
            return;
        }
        switch (OMFLOJFMKNO)
        {
            case BattleCamera.TargetType.INIT_MOVE:
                this._HNNMOHKAPBG_k__BackingField = false;
                VVar16 = Vector3.zero;
                pTVar2 = this.GPICDGDIBDH;
                this.ACFCKNABAJM.x = VVar16.x;
                this.ACFCKNABAJM.y = VVar16.y;
                this.ACFCKNABAJM.z = VVar16.z;
                VVar16 = this.StandardPosition;
                pTVar2.localPosition = (VVar16);
                pTVar2 = this.GPICDGDIBDH;
                VVar16 = this.StandardLookAt;
                pTVar2.LookAt(VVar16);
                this.Play(this.GPICDGDIBDH, (ILGMIIKMHBL) / (fVar15), IFADMMDOCOM, null);
                return;
            default:
                pTVar2 = this.GPICDGDIBDH;
                uVar13 = fVar12;
                break;
            case BattleCamera.TargetType.MOVE_TO_TILE:
                this.GPICDGDIBDH.localPosition = (OBINPDIHABL);
                VVar16 = this.StandardPosition;
                OBINPDIHABL -= VVar16;
                this.ACFCKNABAJM.x = fVar5;
                this.ACFCKNABAJM.y = fVar9;
                this.ACFCKNABAJM.z = fVar12;
                this.Play(this.GPICDGDIBDH, (ILGMIIKMHBL) / (fVar15), IFADMMDOCOM, null);
                return;
            case BattleCamera.TargetType.PAWN_FOLLOW:
                pTVar2 = this.GPICDGDIBDH;
                VVar16 = pTVar2.localPosition;
                VVar17 = this.GPICDGDIBDH.localPosition;
                VVar18 = this.GPICDGDIBDH.localPosition;
                VVar17.x = (fVar5) + (VVar16.x);
                VVar17.z = (fVar12) + (VVar18.z);
                local_90 = VVar17;
                uVar13 = local_90.z;
                break;
            case BattleCamera.TargetType.VIEW_TRANSITION_TOP:
            case BattleCamera.TargetType.VIEW_TRANSITION_NORMAL:
                pTVar2 = this.GPICDGDIBDH;
                VVar16 = this.StandardPosition;
                pTVar2.localPosition = (VVar16);
                pTVar2 = this.GPICDGDIBDH;
                VVar16 = this.StandardLookAt;
                pTVar2.LookAt(VVar16);
                pTVar2 = this.GPICDGDIBDH;
                VVar17 = pTVar2.localPosition;
                VVar16 = this.ACFCKNABAJM;
                uVar13 = VVar17.z;
                uVar10 = VVar17.y;
                uVar7 = VVar17.x;
                VVar17 += VVar16;
                break;
        }
        VVar16.x = uVar7;
        VVar16.y = uVar10;
        VVar16.z = uVar13;
        pTVar2.localPosition = (VVar16);
        this.Play(this.GPICDGDIBDH, (ILGMIIKMHBL) / (fVar15), IFADMMDOCOM, null);
        return;
    }

    public void Play(Transform JKGLKJNPHNO, float ILGMIIKMHBL, UPTweenHelper.EasingType IFADMMDOCOM, Callback CLMJEMIFADL)
    {
        TweenTransform pTVar1;
        AnimationCurve pAVar2;

        pTVar1 = this.TweenTrans;
        pTVar1.duration = ILGMIIKMHBL;
        pTVar1 = this.TweenTrans;
        pAVar2 = UPTweenHelper.Get(IFADMMDOCOM);
        pTVar1.animationCurve = pAVar2;
        pTVar1 = this.TweenTrans;
        pTVar1.from = this.FCDLMHNDHGO;
        pTVar1 = this.TweenTrans;
        pTVar1.to = JKGLKJNPHNO;
        pTVar1 = this.TweenTrans;
        pTVar1.ignoreTimeScale = false;
        pTVar1 = this.TweenTrans;
        if ((pTVar1) != (null))
        {
            if ((CLMJEMIFADL) == (null))
            {
                pTVar1.onFinished.Clear();
            }
            else
            {
                pTVar1.AddOnFinished(CLMJEMIFADL);
            }
            pTVar1 = this.TweenTrans;
            pTVar1.ResetToBeginning();
            pTVar1 = this.TweenTrans;
            pTVar1.PlayForward();
            return;
        }
    }

    public void MoveToTile(Vector2 KPAPICPDMGK)
    {
        string MOIMOPLJOOJ;
        float local_4c;
        float local_48;

        var local_44 = 100.0f;
        local_48 = KPAPICPDMGK.x;
        local_4c = KPAPICPDMGK.y;
        MOIMOPLJOOJ = UtilityClass.StrFormat("{0}_{1}_{2}_{3}", "cameramovebytile", local_44, local_48, local_4c);
        this.PlayAnimation(MOIMOPLJOOJ);
        return;
    }


    public BattleCamera()
    {
        Dictionary<int, CameraShakeAssetData> this_00;
        List<CameraParameterStr> this_01;
        Vector3 VVar1;
        Vector2 VVar2;

        VVar1 = Vector3.zero;
        this.mInitRotation.x = VVar1.x;
        this.mInitRotation.y = VVar1.y;
        this.mInitRotation.z = VVar1.z;
        this.BDCJHIGNLBM = "BattleCamera_Position_Current";
        this.KNFEODOGKGF = "BattleCamera_Position_Target";
        VVar1 = Vector3.zero;
        this.JIKPKLJCJCH.x = VVar1.x;
        this.JIKPKLJCJCH.y = VVar1.y;
        this.JIKPKLJCJCH.z = VVar1.z;
        VVar1 = Vector3.zero;
        this.EHGKFKJIGDG.x = VVar1.x;
        this.EHGKFKJIGDG.y = VVar1.y;
        this.EHGKFKJIGDG.z = VVar1.z;
        VVar2 = Vector2.zero;
        this.PFEDCMEJBFF = VVar2;
        VVar2 = Vector2.zero;
        this.OFMAHHFLNOP = VVar2;
        VVar1 = Vector3.zero;
        this.EIABCHLKMKN.x = VVar1.x;
        this.EIABCHLKMKN.y = VVar1.y;
        this.EIABCHLKMKN.z = VVar1.z;
        VVar1 = Vector3.zero;
        this.ACFCKNABAJM.x = VVar1.x;
        this.ACFCKNABAJM.y = VVar1.y;
        this.ACFCKNABAJM.z = VVar1.z;
        this_00 = new();
        this.AGHJMKLDHPM = this_00;
        this.mLastKillInterpolationTime = 0.1f;
        VVar1 = Vector3.zero;
        this.KEIAEFOPMNP.x = VVar1.x;
        this.KEIAEFOPMNP.y = VVar1.y;
        this.KEIAEFOPMNP.z = VVar1.z;
        this_01 = new();
        this.mParams = this_01;
        return;
    }

    public Camera GetDecoCamera()
    {
        return this.GOAHOHDKBLB;
    }

    public void ResetAdditionalEffectObject(GameObject KPABBBGBLAP)
    {
        bool bVar1;
        GameObject BGPFPBHEKJL;
        this.LGMEMPDDHLL = KPABBBGBLAP;
        bVar1 = KPABBBGBLAP != null;
        if (bVar1)
        {
            BGPFPBHEKJL = this.LGMEMPDDHLL;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
            return;
        }
        return;
    }

    public void NotifyPrepareRound(int LILCPCEJMAP)
    {
        int iVar1;
        int iVar2;
        Stage pSVar3;
        Vector2 local_48;
        Vector2 local_28;

        pSVar3 = Stage.Instance;
        iVar1 = pSVar3.GetCurrentMapWidth();
        pSVar3 = Stage.Instance;
        iVar2 = pSVar3.GetCurrentMapHeight();
        local_28 = new((iVar1) * (0.5f), (iVar2) * (0.5f));
        this.OFMAHHFLNOP = local_28;
        local_48 = new((0.75f) / (iVar1), (0.75f) / (iVar2));
        this.PFEDCMEJBFF = local_48;
        this.Init();
        return;
    }

    public void Init()
    {
        bool bVar1;
        GameObject pGVar2;
        UPResourceManager pUVar3;
        Bloom x;
        Stage pSVar4;
        Transform pTVar5;
        Bloom pBVar6;
        string pSVar7;
        float fVar8;
        Vector3 VVar9;

        VVar9 = Vector3.zero;
        this.ACFCKNABAJM = VVar9;
        pTVar5 = this.GPICDGDIBDH;
        bVar1 = pTVar5 == null;
        if (bVar1)
        {
            pSVar7 = this.KNFEODOGKGF;
            pGVar2 = new(pSVar7);
            pTVar5 = pGVar2.transform;
            this.GPICDGDIBDH = pTVar5;
            pUVar3 = UPResourceManager.Instance;
            pUVar3.RequestManaged(this.GPICDGDIBDH);
        }
        pTVar5 = this.FCDLMHNDHGO;
        bVar1 = pTVar5 == null;
        if (bVar1)
        {
            pSVar7 = this.BDCJHIGNLBM;
            pGVar2 = new(pSVar7);
            pTVar5 = pGVar2.transform;
            this.FCDLMHNDHGO = pTVar5;
            pUVar3 = UPResourceManager.Instance;
            pUVar3.RequestManaged(this.FCDLMHNDHGO);
        }
        this.MoveToDefault();
        pTVar5 = this.CGAPJBPGKGO;
        bVar1 = pTVar5 != null;
        if (bVar1)
        {
            x = this.CGAPJBPGKGO.GetComponent<Bloom>();
            this.ECEFEMFHPML = x;
            bVar1 = x != null;
            if (bVar1)
            {
                pBVar6 = this.ECEFEMFHPML;
                pSVar4 = Stage.Instance;
                fVar8 = pSVar4.GetMapBloom_ThresholdGamma();
                pBVar6.thresholdGamma = fVar8;
                pBVar6 = this.ECEFEMFHPML;
                pSVar4 = Stage.Instance;
                fVar8 = pSVar4.GetMapBloom_SoftKnee();
                pBVar6.softKnee = fVar8;
                pBVar6 = this.ECEFEMFHPML;
                pSVar4 = Stage.Instance;
                fVar8 = pSVar4.GetMapBloom_Intensity();
                pBVar6.intensity = fVar8;
                pBVar6 = this.ECEFEMFHPML;
                pSVar4 = Stage.Instance;
                fVar8 = pSVar4.GetMapBloom_Radius();
                pBVar6.radius = fVar8;
                pBVar6 = this.ECEFEMFHPML;
                pSVar4 = Stage.Instance;
                bVar1 = pSVar4.IsMapBloom_AntiFlicker();
                pBVar6.antiFlicker = bVar1;
                return;
            }
        }
        return;
    }

    public void MoveToDefault()
    {
        string MOIMOPLJOOJ;
        int local_24;

        local_24 = 30;
        MOIMOPLJOOJ = UtilityClass.StrFormat("{0}_{1}", "zoomend", local_24);
        this.PlayAnimation(MOIMOPLJOOJ);
        return;
    }

    public void DungeonIntroEffect()
    {
        bool bVar1;
        GameDefine.ESTAGE_TYPE GVar2;
        UI_Battle this_00;
        GameInfo this_01;
        FollowCharacterBoneCamera this_02;
        TweenFOV x;
        Transform x_00;
        float MJAFHDDBMID;
        float BEJJHEMFKDB;
        Color EBABLLOEBML;

        x = this.IFDJAEKANBK;
        bVar1 = x != null;
        if (bVar1)
        {
            this.IFDJAEKANBK.ResetToBeginning();
            this.IFDJAEKANBK.PlayForward();
        }
        this_00 = UI_Battle.Instance;
        MJAFHDDBMID = this.DungeonIntroFirstFade_Alpha;
        BEJJHEMFKDB = this.DungeonIntroFirstFade_Time;
        EBABLLOEBML = Color.black;
        this_00.SetScreenFlash(1.0f, MJAFHDDBMID, BEJJHEMFKDB, EBABLLOEBML, string.Empty);
        this_01 = GameInfo.Instance;
        GVar2 = this_01.GetStageType();
        if (GVar2 == ESTAGE_TYPE.GUILD_WAR_BOSS)
        {
            x_00 = this.CGAPJBPGKGO;
            bVar1 = x_00 != null;
            if (bVar1)
            {
                this_02 = FollowCharacterBoneCamera.Instance;
                this_02.Init(this.CGAPJBPGKGO, 0.3f);
                return;
            }
        }
        return;
    }

    public void SetScreenEffect(Color LIJIGIIHPAI)
    {
        Camera this_00;
        this_00 = Camera.main;
        this_00.backgroundColor = LIJIGIIHPAI;
        return;
    }

    public void BlendingGuildBossCameraFov()
    {
        bool bVar1;
        GameDefine.ESTAGE_TYPE GVar2;
        GameInfo this_00;
        BattlePartyManager pBVar3;
        Camera pCVar4;
        TweenFOV pTVar5;
        float fVar6;

        pTVar5 = this.IFDJAEKANBK;
        bVar1 = pTVar5 == null;
        if (!(bVar1))
        {
            this_00 = GameInfo.Instance;
            GVar2 = this_00.GetStageType();
            if (GVar2 == ESTAGE_TYPE.GUILD_WAR_BOSS)
            {
                pBVar3 = BattlePartyManager.Instance;
                pCVar4 = pBVar3.GetCurSkillCamera();
                bVar1 = pCVar4 == null;
                if (!(bVar1))
                {
                    pTVar5 = this.IFDJAEKANBK;
                    pBVar3 = BattlePartyManager.Instance;
                    pCVar4 = pBVar3.GetCurSkillCamera();
                    fVar6 = pCVar4.fieldOfView;
                    pTVar5.from = fVar6;
                    this.IFDJAEKANBK.duration = 1.0f;
                    this.IFDJAEKANBK.ResetToBeginning();
                    this.IFDJAEKANBK.PlayForward();
                    return;
                }
            }
        }
        return;
    }

    public void TransformViewGuildBossPhaseChange()
    {
        string ppSVar1;
        bool bVar2;
        string pSVar3;
        string IPJKHGDPJFJ;
        float local_34;

        this.OIKECJAIEJO = true;
        bVar2 = this.IsTopView;
        pSVar3 = "{0}_{1}_{2}";
        ppSVar1 = "cameraviewtop";
        if (!(bVar2))
        {
            ppSVar1 = "cameraviewnormal";
        }
        IPJKHGDPJFJ = ppSVar1;
        local_34 = this.PhaseChangeSpell;
        local_34 = (local_34) * (100.0f);
        bVar2 = this.IsTopView;
        pSVar3 = UtilityClass.StrFormat(pSVar3, IPJKHGDPJFJ, this.PhaseChangeSpell, bVar2 ? 1 : 0);
        this.PlayAnimation(pSVar3);
        return;
    }

    public void StopShake(int DACPJPKFMAG)
    {
        bool bVar1;
        UPResourceManager this_00;
        TableManager this_01;
        string HCHAAJELBLG;
        CameraShakeAssetSettingData pMVar2;
        CameraShakeAssetData local_78;

        local_78 = null;
        bVar1 = this.AGHJMKLDHPM.ContainsKey(DACPJPKFMAG);
        if (!(bVar1))
        {
            this_00 = UPResourceManager.Instance;
            this_01 = TableManager.Instance;
            HCHAAJELBLG = this_01.GetCameraShakeAssetSettingDataFileName(DACPJPKFMAG);
            pMVar2 = this_00.LoadResource<CameraShakeAssetSettingData>(HCHAAJELBLG, null, -(1), null, UPSoundManager.Type.None);
            if (pMVar2.mCameraShakeAssetData != (null))
            {
                this.AGHJMKLDHPM[DACPJPKFMAG] = pMVar2.mCameraShakeAssetData;
            }
        }
        this.AGHJMKLDHPM.TryGetValue(DACPJPKFMAG, out local_78);
        if ((local_78) != (null))
        {
            this.DCPOOPPJIAE.Shake_1(local_78.shakeType, local_78.numberOfShakes, local_78.shakeAmount, local_78.rotationAmount, local_78.distance, local_78.speed, 1000.0f, local_78.uiShakeModifier, local_78.multiplyByTimeScale != false);
        }
        return;
    }

    public bool GetCurFrameExcuteFlict()
    {
        return this.mCurFrameExcuteFlict;
    }

    public void TransformViewGuildBossTurn(bool GINEAKGLDBL)
    {
        string ppSVar1;
        bool bVar2;
        string pSVar3;
        string IPJKHGDPJFJ;
        int local_38;

        this.GNIABFHNKOG = GINEAKGLDBL;
        bVar2 = this.IsTopView;
        pSVar3 = "{0}_{1}_{2}";
        ppSVar1 = "cameraviewtop";
        if (!(bVar2))
        {
            ppSVar1 = "cameraviewnormal";
        }
        IPJKHGDPJFJ = ppSVar1;
        var local_34 = 100.0f;
        bVar2 = this.IsTopView;
        local_38 = bVar2 ? 1 : 0;
        pSVar3 = UtilityClass.StrFormat(pSVar3, IPJKHGDPJFJ, local_34, local_38);
        this.PlayAnimation(pSVar3);
        return;
    }

}
