using System.Collections.Generic;
using UnityEngine;

/**
 * This class is a PLACEHOLDER. DO NOT ATTEMPT TO DECOMP THIS CLASS.
 * This class belongs to a paid asset (Thinksquirrel CameraShake) so the class here is a placeholder
 * without functionality to facilitate prefab decomps. At some point in the future I might purchase the asset.
 */
public class CameraShake : MonoBehaviour
{
    private List<Camera> m_Cameras;
    private ShakeType m_ShakeType;
    private int m_NumberOfShakes;
    private Vector3 m_ShakeAmount;
    private Vector3 m_RotationAmount;
    private float m_Distance;
    private float m_Speed;
    private float m_Decay;
    private float m_UiShakeModifier;
    private bool m_MultiplyByTimeScale;

    public enum ShakeType
    {
        CameraMatrix = 0,
        LocalPosition = 1
    }
}
