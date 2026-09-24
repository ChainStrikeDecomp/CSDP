using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BaseSubUI : MonoBehaviour
{
    public Action DoCloser;
    public IWhisperBadge mWhisper;
    protected Transform LOOBBJGDEEF;

    public virtual void Awake()
    {
        Transform pTVar1;
        this.InitResolution();
        pTVar1 = this.transform;
        this.LOOBBJGDEEF = pTVar1;
        return;
    }

    public void OnDestroy()
    {
        bool bVar1;
        bVar1 = UPSceneManager.IsExclusive;
        if (bVar1)
        {
            return;
        }
        this.DoCloser.Invoke();
        return;
    }

    public void InitResolution()
    {
        UIPanel[] pSVar1;
        UIWidget[] pSVar2;
        UIManager pAVar2;
        Transform FHKGDJFLLPL;
        UIManager pAVar3;
        Transform IBNKMPLPCIK;
        UIManager pUVar2;
        UICamera this_00;
        Camera ABNFLBGGMOM;
        UIRect pUVar4;
        Transform pTVar5;
        uint uVar6;
        GameDefine.DeviceScreenTableDataStr local_c0;
        GameDefine.DeviceScreenTableDataStr local_a0;
        GameDefine.DeviceScreenTableDataStr local_80;

        pSVar1 = this.GetComponentsInChildren<UIPanel>(true);
        pAVar2 = UIManager.Instance;
        FHKGDJFLLPL = pAVar2.mSpFullScreen.transform;
        pAVar3 = UIManager.Instance;
        IBNKMPLPCIK = pAVar3.mSpDeviceScreen.transform;
        pUVar2 = UIManager.Instance;
        this_00 = pUVar2.mUiCamera;
        ABNFLBGGMOM = this_00.cachedCamera;
        uVar6 = 0;
        while (true)
        {
            if ((pSVar1.Length) <= (uVar6))
            {
                break;
            }
            pUVar4 = pSVar1[uVar6].GetComponent<UIRect>();
            pTVar5 = this.transform;
            pUVar2 = UIManager.Instance;
            local_80 = pUVar2.mDeviceScreenTableData;
            local_a0.mDeviceNameList = local_80.mDeviceNameList;
            local_a0.mID = local_80.mID;
            local_a0.mNotch = local_80.mNotch;
            local_a0.mControlString = local_80.mControlString;
            UIUtilityClass.Resolution_1(pUVar4, pTVar5, local_a0, FHKGDJFLLPL, IBNKMPLPCIK, ABNFLBGGMOM);
            uVar6 = (uVar6) + (1);
        }
        pSVar2 = this.GetComponentsInChildren<UIWidget>(true);
        uVar6 = 0;
        while (true)
        {
            if ((pSVar2.Length) <= (uVar6))
            {
                return;
            }
            if ((pSVar2[uVar6]) == (null))
            {
                break;
            }
            pUVar4 = pSVar2[uVar6].GetComponent<UIRect>();
            pTVar5 = this.transform;
            pUVar2 = UIManager.Instance;
            local_80 = pUVar2.mDeviceScreenTableData;
            local_c0.mDeviceNameList = local_80.mDeviceNameList;
            local_c0.mID = local_80.mID;
            local_c0.mNotch = local_80.mNotch;
            local_c0.mControlString = local_80.mControlString;
            UIUtilityClass.Resolution_1(pUVar4, pTVar5, local_c0, FHKGDJFLLPL, IBNKMPLPCIK, ABNFLBGGMOM);
            uVar6 = (uVar6) + (1);
        }
    }

    public virtual void CustomBackFunction() { }
    public virtual void BeginTutorial() { }
    public virtual void EndTutorial() { }
    public virtual void UpdateTarget() { }
    public virtual void OnRefreshMidNight() { }

    public BaseSubUI()
    {
        this.DoCloser = () => { };
        return;
    }

    public void SetIgnoreTimeScaleFalse()
    {
        UITweener[] pSVar1;
        int uVar3;

        pSVar1 = this.GetComponentsInChildren<UITweener>(true);
        uVar3 = 0;
        while (true)
        {
            if ((pSVar1.Length) <= (uVar3))
            {
                return;
            }
            var lVar4 = uVar3;
            if ((pSVar1[lVar4]) == (null))
            {
                break;
            }
            uVar3 = (uVar3) + (1);
            pSVar1[lVar4].ignoreTimeScale = false;
        }
    }
}
