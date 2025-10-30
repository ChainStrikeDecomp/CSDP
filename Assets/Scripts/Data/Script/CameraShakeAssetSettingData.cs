using System;
using UnityEngine;
using static GameDefine;

[Serializable]
public class CameraShakeAssetSettingData : ScriptableObject
{
    [SerializeField]
    public GameDefine.CameraShakeAssetData mCameraShakeAssetData;

    public CameraShakeAssetSettingData()
    {
        CameraShakeAssetData pGVar1;
        Vector3 VVar2;

        pGVar1 = new();
        this.mCameraShakeAssetData = pGVar1;
        this.mCameraShakeAssetData.shakeType = 0;
        this.mCameraShakeAssetData.numberOfShakes = 2;
        VVar2 = Vector3.one;
        this.mCameraShakeAssetData.shakeAmount = VVar2;
        VVar2 = Vector3.one;
        this.mCameraShakeAssetData.rotationAmount = VVar2;
        this.mCameraShakeAssetData.distance = 0.1f;
        this.mCameraShakeAssetData.speed = 50.0f;
        this.mCameraShakeAssetData.decay = 0.2f;
        this.mCameraShakeAssetData.uiShakeModifier = 1.0f;
        this.mCameraShakeAssetData.multiplyByTimeScale = true;
        return;
    }
}