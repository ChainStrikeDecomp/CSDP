using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class UI_Dimension_Shift_Effect : MonoBehaviour
{
    public UI_Dimension_Shift OFNAAPICEEA;
    private Dictionary<ECAMERA_STATE, int> EHDOPGELKAO;
    private EffectData HHAHMAOBOCE;
    private EffectData FKBOLDHLBCM;
    private SummonEffectInfo INEHJEPDAEC;
    private UI_Video OEADJOCHJCB;
    private MediaPlayerCtrl BNPMJJJFEOC;
    private Material NACAENKFPKE;
    private bool BGKEAMMPHAH;
    private const float NKKJEJPOPLK = 0.02f;
    public float mShaderDimmed;
    private List<MeshRenderer> GAGCKIAGDDJ;
    private Camera NPOOICPFOPE;
    private GameObject JBPCEEGAAJF;

    public struct SummonEffectInfo
    {
        public EffectData mFX;
        public EffectData mBG;
    }

    public enum ECAMERA_STATE
    {
        STAND = 0,
        START = 1,
        PLAY = 2,
        RESTART = 3,
        END = 4,
        READY = 5
    }

    public enum ETOWER_STATE
    {
        STAND = 0,
        RESTART = 1,
        START = 2,
        PLAY = 3
    }

    public void Awake()
    {
        bool bVar1;
        int iVar2;
        Transform pTVar3;
        Dictionary<ECAMERA_STATE, int> pDVar4;
        Transform pTVar5;
        EffectData pEVar6;
        Camera pUVar7;
        UIManager pUVar8;
        GameObject pGVar9;
        List<MeshRenderer> this_00;
        MeshRenderer[] pUVar10;
        UI_Video this_01;
        MediaPlayerCtrl pMVar12;
        MeshRenderer item;
        uint uVar13;

        pTVar3 = this.transform;
        pDVar4 = new();
        this.EHDOPGELKAO = pDVar4;
        iVar2 = Animator.StringToHash("Base Layer.stand");
        pDVar4.Add(ECAMERA_STATE.STAND, iVar2);
        pDVar4 = this.EHDOPGELKAO;
        iVar2 = Animator.StringToHash("Base Layer.start");
        pDVar4.Add(ECAMERA_STATE.START, iVar2);
        pDVar4 = this.EHDOPGELKAO;
        iVar2 = Animator.StringToHash("Base Layer.play_0");
        pDVar4.Add(ECAMERA_STATE.PLAY, iVar2);
        pDVar4 = this.EHDOPGELKAO;
        iVar2 = Animator.StringToHash("Base Layer.restart");
        pDVar4.Add(ECAMERA_STATE.RESTART, iVar2);
        pDVar4 = this.EHDOPGELKAO;
        iVar2 = Animator.StringToHash("Base Layer.end");
        pDVar4.Add(ECAMERA_STATE.END, iVar2);
        pDVar4 = this.EHDOPGELKAO;
        iVar2 = Animator.StringToHash("Base Layer.ready");
        pDVar4.Add(ECAMERA_STATE.READY, iVar2);
        pTVar5 = pTVar3.Find("effect_root/end/bg_root");
        pEVar6 = pTVar5.GetComponent<EffectData>();
        this.HHAHMAOBOCE = pEVar6;
        pTVar5 = pTVar3.Find("effect_root/end/fx_root");
        pEVar6 = pTVar5.GetComponent<EffectData>();
        this.INEHJEPDAEC.mFX = null;
        this.FKBOLDHLBCM = pEVar6;
        this.INEHJEPDAEC.mBG = null;
        pTVar5 = pTVar3.Find("effect_root/end/fx_root");
        pEVar6 = pTVar5.GetComponent<EffectData>();
        this.INEHJEPDAEC.mFX = pEVar6;
        pTVar5 = pTVar3.Find("effect_root/end/bg_root");
        pEVar6 = pTVar5.GetComponent<EffectData>();
        this.INEHJEPDAEC.mBG = pEVar6;
        pTVar5 = pTVar3.Find("Camera_0");
        pUVar7 = pTVar5.GetComponent<Camera>();
        this.NPOOICPFOPE = pUVar7;
        pUVar8 = UIManager.Instance;
        pUVar8.SetFovForMoreRatio(this.NPOOICPFOPE);
        pTVar3 = pTVar3.Find("model_root");
        pGVar9 = pTVar3.gameObject;
        this.JBPCEEGAAJF = pGVar9;
        pGVar9 = this.NPOOICPFOPE.gameObject;
        pGVar9.SetActive(false);
        this.JBPCEEGAAJF.SetActive(false);
        this_00 = new();
        this.GAGCKIAGDDJ = this_00;
        pTVar3 = this.JBPCEEGAAJF.transform;
        pUVar10 = pTVar3.GetComponentsInChildren<MeshRenderer>();
        uVar13 = 0;
        while (true)
        {
            if ((pUVar10.Length) <= (uVar13))
            {
                break;
            }
            item = pUVar10[uVar13];
            bVar1 = item != null;
            if (bVar1)
            {
                this.GAGCKIAGDDJ.Add(item);
            }
            uVar13 = (uVar13) + (1);
        }
        pTVar3 = this.JBPCEEGAAJF.transform;
        pTVar3 = pTVar3.Find("combination_gem");
        pGVar9 = pTVar3.gameObject;
        pGVar9.SetActive(false);
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("video_root/video_01");
        this_01 = pTVar3.GetComponent<UI_Video>();
        this.OEADJOCHJCB = this_01;
        pTVar3 = this_01.transform;
        pTVar3 = pTVar3.Find("VideoManager");
        pMVar12 = pTVar3.GetComponent<MediaPlayerCtrl>();
        this.BNPMJJJFEOC = pMVar12;
        pUVar8 = UIManager.Instance;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("video_root/Camera");
        pUVar7 = pTVar3.GetComponent<Camera>();
        pUVar8.SetDimensionFovForMoreRatio(pUVar7);
        this.InitVideo(true);
        return;
    }

    private void InitVideo(bool v)
    {
        throw new NotImplementedException();
    }

    internal void EffectInit()
    {
        throw new NotImplementedException();
    }

    public UI_Dimension_Shift_Effect()
    {
        this.mShaderDimmed = 1.0f;
        return;
    }
}