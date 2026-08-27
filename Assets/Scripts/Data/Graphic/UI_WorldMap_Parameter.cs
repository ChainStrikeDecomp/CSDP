using System;
using UnityEngine;
using static GameDefine;

public class UI_WorldMap_Parameter : MonoBehaviour
{
    public Vector3 mLight_LookAt;
    public ComplexValue Easy = new();
    public ComplexValue Normal = new();
    public ComplexValue Hard = new();

    [Serializable]
    public class ComplexValue
    {
        public float intensity;
        public Color color;

        public ComplexValue()
        {
            intensity = 1;
            color = Color.white;
        }
    }

    public ComplexValue GetValue(ComplexType JFJENMNBEAN)
    {
        ComplexValue ppUVar1;
        if ((JFJENMNBEAN) == (GameDefine.ComplexType.HELL))
        {
            ppUVar1 = this.Hard;
        }
        else if (JFJENMNBEAN == GameDefine.ComplexType.HARD)
        {
            ppUVar1 = this.Normal;
        }
        else
        {
            if ((JFJENMNBEAN) != (GameDefine.ComplexType.NORMAL))
            {
                return null;
            }
            ppUVar1 = this.Easy;
        }
        return ppUVar1;
    }

}