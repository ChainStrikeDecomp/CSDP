using System;
using UnityEngine;

public class UPTweenHelper
{
    private static AnimationCurve FEKKOHBEFOE;

    public enum EasingType
    {
        Linear = 1,
        EaseIn = 2,
        EaseOut = 3
    }

    public static AnimationCurve Get(UPTweenHelper.EasingType OMFLOJFMKNO)
    {
        AnimationCurve pAVar2;

        if ((OMFLOJFMKNO) != (UPTweenHelper.EasingType.EaseOut))
        {
            if ((OMFLOJFMKNO) != (UPTweenHelper.EasingType.EaseIn))
            {
                pAVar2 = UPTweenHelper.CreateLinearCurve();
                return pAVar2;
            }
            pAVar2 = UPTweenHelper.CreateEaseInCurve();
            return pAVar2;
        }
        pAVar2 = UPTweenHelper.CreateEaseOutCurve();
        return pAVar2;
    }

    public static AnimationCurve CreateLinearCurve()
    {
        Keyframe[] BHHJNHCDMPF;
        AnimationCurve pAVar2;

        BHHJNHCDMPF = new Keyframe[2];
        BHHJNHCDMPF[0] = new(0, 0, 0, 1);
        BHHJNHCDMPF[1] = new(1, 1, 1, 0);
        pAVar2 = UPTweenHelper.Set(BHHJNHCDMPF);
        return pAVar2;
    }

    public static AnimationCurve CreateEaseOutCurve()
    {
        Keyframe[] BHHJNHCDMPF;
        AnimationCurve pAVar2;

        BHHJNHCDMPF = new Keyframe[2];
        BHHJNHCDMPF[0] = new(0, 0, 0, 2);
        BHHJNHCDMPF[1] = new(1, 1, 0, 0);
        pAVar2 = UPTweenHelper.Set(BHHJNHCDMPF);
        return pAVar2;
    }

    public static AnimationCurve CreateEaseInCurve()
    {
        Keyframe[] BHHJNHCDMPF;
        AnimationCurve pAVar2;

        BHHJNHCDMPF = new Keyframe[2];
        BHHJNHCDMPF[0] = new(0, 0, 0, 0);
        BHHJNHCDMPF[1] = new(1, 1, 2, 0);
        pAVar2 = UPTweenHelper.Set(BHHJNHCDMPF);
        return pAVar2;
    }

    public static void Release()
    {
        UPTweenHelper.FEKKOHBEFOE = null;
        return;
    }

    public static AnimationCurve Set(Keyframe[] BHHJNHCDMPF)
    {
        AnimationCurve pAVar2;
        int uVar4;
        int uVar5;

        UPTweenHelper.Release();
        pAVar2 = new();
        uVar5 = 0;
        UPTweenHelper.FEKKOHBEFOE = pAVar2;
        while (true)
        {
            uVar4 = BHHJNHCDMPF.Length;
            if ((uVar4) <= (uVar5))
            {
                break;
            }
            pAVar2 = UPTweenHelper.FEKKOHBEFOE;
            pAVar2.AddKey(BHHJNHCDMPF[uVar5]);
            uVar5 = (uVar5) + (1);
        }
        return UPTweenHelper.FEKKOHBEFOE;
    }

}