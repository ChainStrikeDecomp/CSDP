using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BaseMainUI : MonoBehaviour
{
    public IWhisperBadge mIWhisper;
    public ICheckUITabType mIUiTabType;

    public void InitResolution()
    {
        UIPanel[] pSVar1;
        UIWidget[] pSVar2;
        UIManager pAVar2;
        Transform FHKGDJFLLPL;
        Transform IBNKMPLPCIK;
        UIManager pUVar3;
        UICamera this_00;
        Camera ABNFLBGGMOM;
        UIRect pUVar5;
        Transform pTVar6;
        uint uVar7;
        GameDefine.DeviceScreenTableDataStr auStack_c0;
        GameDefine.DeviceScreenTableDataStr auStack_a0;
        GameDefine.DeviceScreenTableDataStr auStack_80;

        pSVar1 = GetComponentsInChildren<UIPanel>(true);
        pAVar2 = UIManager.Instance;
        FHKGDJFLLPL = pAVar2.mSpFullScreen.transform;
        pAVar2 = UIManager.Instance;
        IBNKMPLPCIK = pAVar2.mSpDeviceScreen.transform;
        pUVar3 = UIManager.Instance;
        this_00 = pUVar3.mUiCamera;
        ABNFLBGGMOM = this_00.cachedCamera;
        uVar7 = 0;
        while (true)
        {
            if ((pSVar1.Length) <= (uVar7))
            {
                break;
            }
            pUVar5 = pSVar1[uVar7].GetComponent<UIRect>();
            pTVar6 = this.transform;
            pUVar3 = UIManager.Instance;
            auStack_80 = pUVar3.mDeviceScreenTableData;
            auStack_a0.mDeviceNameList = auStack_80.mDeviceNameList;
            auStack_a0.mID = auStack_80.mID;
            auStack_a0.mNotch = auStack_80.mNotch;
            auStack_a0.mControlString = auStack_80.mControlString;
            UIUtilityClass.Resolution_1(pUVar5, pTVar6, auStack_a0, FHKGDJFLLPL, IBNKMPLPCIK, ABNFLBGGMOM);
            uVar7 = (uVar7) + (1);
        }
        pSVar2 = this.GetComponentsInChildren<UIWidget>(true);
        uVar7 = 0;
        while (true)
        {
            if ((pSVar2.Length) <= (uVar7))
            {
                return;
            }
            if ((pSVar2[uVar7]) == (null))
            {
                break;
            }
            pUVar5 = pSVar2[uVar7].GetComponent<UIRect>();
            pTVar6 = this.transform;
            pUVar3 = UIManager.Instance;
            auStack_80 = pUVar3.mDeviceScreenTableData;
            auStack_c0.mDeviceNameList = auStack_80.mDeviceNameList;
            auStack_c0.mID = auStack_80.mID;
            auStack_c0.mNotch = auStack_80.mNotch;
            auStack_c0.mControlString = auStack_80.mControlString;
            UIUtilityClass.Resolution_1(pUVar5, pTVar6, auStack_c0, FHKGDJFLLPL, IBNKMPLPCIK, ABNFLBGGMOM);
            uVar7 = (uVar7) + (1);
        }
    }

    public virtual void CustomBackFunction() { }
    public virtual void BeginTutorial() { }
    public virtual void EndTutorial() { }
    public virtual void UpdateTarget() { }
    public virtual void OnRefreshMidNight() { }
    public virtual int GetTabType() { return -100; }

    public virtual void Awake()
    {
        InitResolution();
    }
}
