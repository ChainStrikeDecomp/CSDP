using System;
using UnityEngine;

public class UI_WorldMap_Parameter : MonoBehaviour
{
    public Vector3 mLight_LookAt;
    public ComplexValue Easy;
    public ComplexValue Normal;
    public ComplexValue Hard;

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
}