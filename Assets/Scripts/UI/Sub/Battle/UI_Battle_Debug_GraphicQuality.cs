using static EventDelegate;
using System.Collections.Generic;
using UnityEngine;
using static GameDefine;

public class UI_Battle_Debug_GraphicQuality : BaseSubUI
{
    private UILabel OHEDFNFLDOL;
    private TweenScale PKKAHLJFOJB;

    public void Init()
    {
        GameObject pGVar1;
        Transform pTVar2;
        UIButton pUVar3;
        UILabel pUVar5;
        TweenScale pTVar6;

        pGVar1 = this.gameObject;
        pTVar2 = pGVar1.transform;
        pTVar2 = UtilityClass.FindRecursiveChildTransform(pTVar2, "Button_Close");
        pUVar3 = pTVar2.GetComponent<UIButton>();
        EventDelegate.Set(pUVar3.onClick, _Init_b__2_0);
        pGVar1 = this.gameObject;
        pTVar2 = pGVar1.transform;
        pTVar2 = UtilityClass.FindRecursiveChildTransform(pTVar2, "Button_Shader_Low");
        pUVar3 = pTVar2.GetComponent<UIButton>();
        EventDelegate.Set(pUVar3.onClick, _Init_b__2_1);
        pGVar1 = this.gameObject;
        pTVar2 = pGVar1.transform;
        pTVar2 = UtilityClass.FindRecursiveChildTransform(pTVar2, "Button_Shader_Normal");
        pUVar3 = pTVar2.GetComponent<UIButton>();
        EventDelegate.Set(pUVar3.onClick, _Init_b__2_2);
        pGVar1 = this.gameObject;
        pTVar2 = pGVar1.transform;
        pTVar2 = UtilityClass.FindRecursiveChildTransform(pTVar2, "Button_Shader_High");
        pUVar3 = pTVar2.GetComponent<UIButton>();
        EventDelegate.Set(pUVar3.onClick, _Init_b__2_3);
        pGVar1 = this.gameObject;
        pTVar2 = pGVar1.transform;
        pTVar2 = UtilityClass.FindRecursiveChildTransform(pTVar2, "Button_Prefab_Low");
        pUVar3 = pTVar2.GetComponent<UIButton>();
        EventDelegate.Set(pUVar3.onClick, _Init_b__2_4);
        pGVar1 = this.gameObject;
        pTVar2 = pGVar1.transform;
        pTVar2 = UtilityClass.FindRecursiveChildTransform(pTVar2, "Button_Prefab_Normal");
        pUVar3 = pTVar2.GetComponent<UIButton>();
        EventDelegate.Set(pUVar3.onClick, _Init_b__2_5);
        pGVar1 = this.gameObject;
        pTVar2 = pGVar1.transform;
        pTVar2 = UtilityClass.FindRecursiveChildTransform(pTVar2, "Button_Prefab_High");
        pUVar3 = pTVar2.GetComponent<UIButton>();
        EventDelegate.Set(pUVar3.onClick, _Init_b__2_6);
        pGVar1 = this.gameObject;
        pTVar2 = pGVar1.transform;
        pTVar2 = UtilityClass.FindRecursiveChildTransform(pTVar2, "Button_Character_Hide");
        pUVar3 = pTVar2.GetComponent<UIButton>();
        EventDelegate.Set(pUVar3.onClick, _Init_b__2_7);
        pGVar1 = this.gameObject;
        pTVar2 = pGVar1.transform;
        pTVar2 = UtilityClass.FindRecursiveChildTransform(pTVar2, "Button_Character_Show");
        pUVar3 = pTVar2.GetComponent<UIButton>();
        EventDelegate.Set(pUVar3.onClick, _Init_b__2_8);
        pGVar1 = this.gameObject;
        pTVar2 = pGVar1.transform;
        pTVar2 = UtilityClass.FindRecursiveChildTransform(pTVar2, "Button_BackGround_Hide");
        pUVar3 = pTVar2.GetComponent<UIButton>();
        EventDelegate.Set(pUVar3.onClick, _Init_b__2_9);
        pGVar1 = this.gameObject;
        pTVar2 = pGVar1.transform;
        pTVar2 = UtilityClass.FindRecursiveChildTransform(pTVar2, "Button_BackGround_Show");
        pUVar3 = pTVar2.GetComponent<UIButton>();
        EventDelegate.Set(pUVar3.onClick, _Init_b__2_10);
        pGVar1 = this.gameObject;
        pTVar2 = pGVar1.transform;
        pTVar2 = UtilityClass.FindRecursiveChildTransform(pTVar2, "Button_TextureQuality_Low");
        pUVar3 = pTVar2.GetComponent<UIButton>();
        EventDelegate.Set(pUVar3.onClick, _Init_b__2_11);
        pGVar1 = this.gameObject;
        pTVar2 = pGVar1.transform;
        pTVar2 = UtilityClass.FindRecursiveChildTransform(pTVar2, "Button_TextureQuality_Normal");
        pUVar3 = pTVar2.GetComponent<UIButton>();
        EventDelegate.Set(pUVar3.onClick, _Init_b__2_12);
        pGVar1 = this.gameObject;
        pTVar2 = pGVar1.transform;
        pTVar2 = UtilityClass.FindRecursiveChildTransform(pTVar2, "Button_TextureQuality_High");
        pUVar3 = pTVar2.GetComponent<UIButton>();
        EventDelegate.Set(pUVar3.onClick, _Init_b__2_13);
        pGVar1 = this.gameObject;
        pTVar2 = pGVar1.transform;
        pTVar2 = UtilityClass.FindRecursiveChildTransform(pTVar2, "Label_Info");
        pUVar5 = pTVar2.GetComponent<UILabel>();
        this.OHEDFNFLDOL = pUVar5;
        pGVar1 = this.gameObject;
        pTVar2 = pGVar1.transform;
        pTVar2 = UtilityClass.FindRecursiveChildTransform(pTVar2, "Label_Info");
        pTVar6 = pTVar2.GetComponent<TweenScale>();
        this.PKKAHLJFOJB = pTVar6;
        return;
    }

    public void _Init_b__2_0()
    {
        GameObject BGPFPBHEKJL;
        BGPFPBHEKJL = this.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
        return;
    }

    public void _Init_b__2_1()
    {
        this.SetGraphicQualityShader(GameDefine.EGRAPHIC_QUALITY_TYPE.LOW);
        return;
    }

    public void _Init_b__2_2()
    {
        this.SetGraphicQualityShader(GameDefine.EGRAPHIC_QUALITY_TYPE.LOW);
        return;
    }

    public void _Init_b__2_3()
    {
        this.SetGraphicQualityShader(GameDefine.EGRAPHIC_QUALITY_TYPE.HIGH);
        return;
    }

    public void _Init_b__2_4()
    {
        this.SetGraphicQualityPrefab(GameDefine.EGRAPHIC_QUALITY_TYPE.LOW);
        return;
    }

    public void _Init_b__2_5()
    {
        this.SetGraphicQualityPrefab(GameDefine.EGRAPHIC_QUALITY_TYPE.LOW);
        return;
    }

    public void _Init_b__2_6()
    {
        this.SetGraphicQualityPrefab(GameDefine.EGRAPHIC_QUALITY_TYPE.HIGH);
        return;
    }

    public void _Init_b__2_7()
    {
        this.SetActiveCharacter(false);
        return;
    }

    public void _Init_b__2_8()
    {
        this.SetActiveCharacter(true);
        return;
    }

    public void _Init_b__2_9()
    {
        this.SetActiveBackGround(false);
        return;
    }

    public void _Init_b__2_10()
    {
        this.SetActiveBackGround(true);
        return;
    }

    public void _Init_b__2_11()
    {
        this.SetGraphicQualityTextureQuality(GameDefine.EGRAPHIC_QUALITY_TYPE.LOW);
        return;
    }

    public void _Init_b__2_12()
    {
        this.SetGraphicQualityTextureQuality(GameDefine.EGRAPHIC_QUALITY_TYPE.LOW);
        return;
    }

    public void _Init_b__2_13()
    {
        this.SetGraphicQualityTextureQuality(GameDefine.EGRAPHIC_QUALITY_TYPE.HIGH);
        return;
    }

    public void SetGraphicQualityPrefab(EGRAPHIC_QUALITY_TYPE EODEHPPLFGM)
    {
        SystemOption this_00;
        string BGJPPJGAGKJ;

        this_00 = SystemOption.Instance;
        this_00.SetGraphicQualityPrefab(EODEHPPLFGM, true);
        BGJPPJGAGKJ = UtilityClass.StrFormat("graphic quality: {0}", EODEHPPLFGM.ToString());
        this.SetDebugInfo(BGJPPJGAGKJ);
        return;
    }

    public void SetGraphicQualityTextureQuality(EGRAPHIC_QUALITY_TYPE EODEHPPLFGM)
    {
        SystemOption this_00;
        string BGJPPJGAGKJ;

        this_00 = SystemOption.Instance;
        this_00.SetGraphicQualityTextureQuality(EODEHPPLFGM);
        BGJPPJGAGKJ = UtilityClass.StrFormat("TextureQuality: {0}", EODEHPPLFGM.ToString());
        this.SetDebugInfo(BGJPPJGAGKJ);
        return;
    }

    public void SetActiveBackGround(bool POCNBNHDDBG)
    {
        EffectDataManager this_00;
        string BGJPPJGAGKJ;

        this_00 = EffectDataManager.Instance;
        this_00.SetActiveBackGround(POCNBNHDDBG);
        BGJPPJGAGKJ = UtilityClass.StrFormat("active background: {0}", POCNBNHDDBG.ToString());
        this.SetDebugInfo(BGJPPJGAGKJ);
        return;
    }

    public void SetActiveCharacter(bool POCNBNHDDBG)
    {
        SystemOption this_00;
        string BGJPPJGAGKJ;

        this_00 = SystemOption.Instance;
        this_00.SetActiveCharacter(POCNBNHDDBG);
        BGJPPJGAGKJ = UtilityClass.StrFormat("active character: {0}", POCNBNHDDBG.ToString());
        this.SetDebugInfo(BGJPPJGAGKJ);
        return;
    }

    public void SetGraphicQualityShader(EGRAPHIC_QUALITY_TYPE EODEHPPLFGM)
    {
        SystemOption this_00;
        string BGJPPJGAGKJ;

        this_00 = SystemOption.Instance;
        this_00.SetGraphicQualityShader(EODEHPPLFGM, -(1));
        BGJPPJGAGKJ = UtilityClass.StrFormat("shader quality: {0}", EODEHPPLFGM.ToString());
        this.SetDebugInfo(BGJPPJGAGKJ);
        return;
    }

    public void SetDebugInfo(string BGJPPJGAGKJ)
    {
        this.OHEDFNFLDOL.text = BGJPPJGAGKJ;
        this.PKKAHLJFOJB.ResetToBeginning();
        this.PKKAHLJFOJB.PlayForward();
        return;
    }

}