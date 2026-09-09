using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;

public class UI_CrystalRotation : MonoBehaviour
{
    public float mfIncreaseAcceleration;
    public float mfIncreaseAccelerationMax;
    public float mfAcceleration;
    public float mfAccelerationMax;
    public Transform mtfRotationTarget;
    public float mfDecelerate;
    private Vector3 NJCBHINMCCI;
    public UIEventTrigger mEventTrigger;
    private bool GFAECFHFCMH;
    private float LALAGJGEHPC;
    private float ACDODFKIJFA;
    private bool GKGOJJCOJFG;
    public MeshRenderer mLight;
    public float mFAddLightValue;
    public float mFPowerValue;
    public float mFValue;
    private bool OCHLIONKMIK;
    private bool JFCDOHBNMJL;
    private bool IEICCEGHFAD;

    public void Awake()
    {
        bool bVar1;
        UIEventTrigger pUVar2;
        MeshRenderer pUVar3;
        Transform pTVar5;
        List<EventDelegate> pLVar6;

        pTVar5 = this.mtfRotationTarget;
        bVar1 = pTVar5 == null;
        if (bVar1)
        {
            pTVar5 = this.transform;
            pTVar5 = pTVar5.Find("UI_Summon_3D_Model(Clone)/UI_Summon_Effect/model_root/summon_tower/summon_mesh");
            this.mtfRotationTarget = pTVar5;
            pTVar5 = this.transform;
            pTVar5 = pTVar5.Find("Group_Base/Back");
            pUVar2 = pTVar5.GetComponent<UIEventTrigger>();
            this.mEventTrigger = pUVar2;
            pTVar5 = this.transform;
            pTVar5 = pTVar5.Find("UI_Summon_3D_Model(Clone)/UI_Summon_Effect/model_root/bg_summons_01/fx/ani_glow");
            pUVar3 = pTVar5.GetComponent<MeshRenderer>();
            this.mLight = pUVar3;
        }
        pUVar2 = this.mEventTrigger;
        pLVar6 = pUVar2.onDragOver;
        EventDelegate.Set(pLVar6, () =>
        {
            JFCDOHBNMJL = true;
            GFAECFHFCMH = true;
            GKGOJJCOJFG = true;
        });
        pUVar2 = this.mEventTrigger;
        if ((pUVar2) != (null))
        {
            pLVar6 = pUVar2.onDragOut;
            EventDelegate.Set(pLVar6, () =>
            {
                GFAECFHFCMH = true;
                GKGOJJCOJFG = true;
            });
            return;
        }
    }

    public void Update()
    {
        float fVar1;
        float fVar2;
        float fVar3;
        Vector3 VVar4;

        if ((this.GFAECFHFCMH) != (false))
        {
            VVar4 = UtilityClass.GetMousePosition();
            fVar1 = VVar4.x;
            this.LALAGJGEHPC = fVar1;
            if ((this.GKGOJJCOJFG) == (false))
            {
                fVar2 = this.mfIncreaseAccelerationMax;
                fVar3 = (this.mfIncreaseAcceleration) + (((this.ACDODFKIJFA) - (fVar1)) * (this.mFPowerValue));
                this.mfIncreaseAcceleration = fVar3;
                if (((fVar2) < (fVar3)))
                {
                    this.mfIncreaseAcceleration = fVar2;
                } else if (fVar3 < -fVar2)
                {
                    this.mfIncreaseAcceleration = -fVar2;
                }
            }
            else
            {
                this.ACDODFKIJFA = fVar1;
                this.GKGOJJCOJFG = false;
            }
            this.ACDODFKIJFA = fVar1;
        }
        return;
    }

    public void FixedUpdate()
    {
        bool bVar1;
        Material pMVar2;
        Transform this_00;
        float fVar3;
        float fVar4;
        float fVar5;
        Vector3 eulers;

        if ((this.JFCDOHBNMJL) != (false))
        {
            fVar5 = this.mfIncreaseAcceleration;
            if (Mathf.Abs(fVar5) <= (12.0f))
            {
                fVar5 = this.mfAcceleration;
                this.IEICCEGHFAD = false;
                this.mfIncreaseAcceleration = 0.0f;
            }
            else
            {
                fVar3 = this.mfIncreaseAcceleration;
                this.IEICCEGHFAD = true;
                fVar4 = (this.mfDecelerate) + (this.mfDecelerate);
                fVar5 = -(fVar4);
                if ((fVar3) <= (0.0))
                {
                    fVar5 = fVar4;
                }
                this.OCHLIONKMIK = (0.0) < (fVar3);
                this.mfIncreaseAcceleration = (fVar3) + (fVar5);
                fVar4 = this.mfAcceleration;
                fVar5 = Mathf.Lerp(fVar4, (fVar3) + (fVar5), 0.1f);
                this.mfAcceleration = fVar5;
            }
            if ((6.0) < Mathf.Abs(fVar5))
            {
                fVar5 = this.mfAcceleration;
                this.OCHLIONKMIK = (0.0) < (fVar5);
                if ((this.IEICCEGHFAD) == (false))
                {
                    fVar3 = -(this.mfDecelerate);
                    if ((fVar5) <= (0.0))
                    {
                        fVar3 = this.mfDecelerate;
                    }
                    fVar5 = (fVar5) + (fVar3);
                    this.mfAcceleration = fVar5;
                }
                fVar3 = Time.smoothDeltaTime;
                this_00 = this.mtfRotationTarget;
                this.NJCBHINMCCI.y = (fVar5) * (fVar3);
                eulers.y = (fVar5) * (fVar3);
                eulers.x = this.NJCBHINMCCI.x;
                eulers.z = this.NJCBHINMCCI.z;
                this_00.Rotate(eulers);
                bVar1 = this.OCHLIONKMIK;
                pMVar2 = this.mLight.material;
                fVar5 = ((this.mfAcceleration) / (this.mfAccelerationMax)) * (this.mFValue);
                if ((bVar1) == (false))
                {
                    fVar5 = (this.mFAddLightValue) - (fVar5);
                }
                else
                {
                    fVar5 = (fVar5) + (this.mFAddLightValue);
                }
                pMVar2.SetFloat("_ColorStrength", fVar5);
                return;
            }
            pMVar2 = this.mLight.material;
            fVar5 = pMVar2.GetFloat("_ColorStrength");
            if ((fVar5) != (0.0))
            {
                pMVar2 = this.mLight.material;
                pMVar2.SetFloat("_ColorStrength", 0.0f);
                this.JFCDOHBNMJL = false;
            }
        }
        return;
    }

    public UI_CrystalRotation()
    {
        Vector3 VVar1;

        this.mfIncreaseAccelerationMax = 1500.0f;
        this.mfAccelerationMax = 1500.0f;
        this.mfDecelerate = 5.0f;
        VVar1 = Vector3.zero;
        this.NJCBHINMCCI = VVar1;
        this.mFAddLightValue = 0.1f;
        this.mFPowerValue = 2.0f;
        this.mFValue = 0.7f;
    }

    public void CrystalSetting()
    {
        Transform this_00;
        GameObject this_01;
        this.enabled = true;
        this_00 = this.mEventTrigger.transform;
        this_01 = this_00.gameObject;
        this_01.SetActive(true);
        return;
    }

    public void CrystalStop()
    {
        Material this_00;
        GameObject this_01;
        Transform pTVar1;
        Vector3 value;

        this.JFCDOHBNMJL = false;
        this.GFAECFHFCMH = false;
        this.mfAcceleration = 0.0f;
        this.mfIncreaseAcceleration = 0.0f;
        this_00 = this.mLight.material;
        this_00.SetFloat("_ColorStrength", 0.0f);
        pTVar1 = this.mtfRotationTarget;
        value = Vector3.zero;
        pTVar1.localEulerAngles = value;
        this.enabled = false;
        pTVar1 = this.mEventTrigger.transform;
        this_01 = pTVar1.gameObject;
        this_01.SetActive(false);
        return;
    }
}