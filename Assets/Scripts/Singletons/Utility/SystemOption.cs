using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static GameDefine;

public class SystemOption : MonoSingletonT<SystemOption>
{
    private int KJCNIHHDHIO; // 0x18
    private int GMAHONKCOJD; // 0x1C
    private EGRAPHIC_QUALITY_TYPE GNKMINHLNOA; // 0x20
    private bool OOBCKFINHJL; // 0x24

    private Delegate_OnEnableBloom OnEnableBloom;

    public delegate void Delegate_OnEnableBloom(bool IDHCILCCKBE);

    public void Init()
    {
        EGRAPHIC_QUALITY_TYPE EODEHPPLFGM;
        Resolution[] pRVar1;
        object arg1;
        string message;
        uint uVar3;

        EODEHPPLFGM = (EGRAPHIC_QUALITY_TYPE) LocalPlayerData.GetInt(LocalPlayerData.Type.GRAPHIC_QUALITY);
        this.SetGraphicQuality(EODEHPPLFGM);
        pRVar1 = Screen.resolutions;
        uVar3 = 0;
        while (true)
        {
            if ((pRVar1.Length) <= (uVar3))
            {
                break;
            }
            arg1 = pRVar1[uVar3].ToString();
            message = string.Concat("resolution = ", arg1);
            LogClass.DebugLog(message, LogClass.EDEBUG_CATEGORY.DEBUG_NONE, 0, null);
            uVar3 = (uVar3) + (1);
        }
        return;
    }

    public void InitResolution_Once()
    {
        int iVar1;
        if (((this.KJCNIHHDHIO) == (0)) || ((this.GMAHONKCOJD) == (0)))
        {
            iVar1 = Screen.width;
            this.KJCNIHHDHIO = iVar1;
            iVar1 = Screen.height;
            this.GMAHONKCOJD = iVar1;
        }
        return;
    }

    public void SetScreenResolution(EGRAPHIC_QUALITY_TYPE EODEHPPLFGM)
    {
        int iVar1;
        int height;
        int iVar2;
        bool bVar3;
        int iVar4;
        int iVar5;
        int iVar6;

        iVar2 = this.GMAHONKCOJD;
        if (((EODEHPPLFGM) == EGRAPHIC_QUALITY_TYPE.NONE))
        {
            iVar6 = this.KJCNIHHDHIO;
            bVar3 = iVar2 < 0x780;
            iVar1 = (iVar2) + (-(0x780));
            iVar5 = 0x780;
        }
        else
        {
            iVar6 = this.KJCNIHHDHIO;
            bVar3 = iVar2 < 0x500;
            iVar1 = (iVar2) + (-(0x500));
            iVar5 = 0x500;
        }
        height = iVar2;
        if (((iVar1) < (0)) == (bVar3))
        {
            height = iVar5;
        }
        iVar4 = Mathf.FloorToInt(((height) / (iVar2)) * (iVar6));
        iVar6 = this.KJCNIHHDHIO;
        if ((iVar4) <= (this.KJCNIHHDHIO))
        {
            iVar6 = iVar4;
        }
        Screen.SetResolution(iVar6, height, true);
        return;
    }


    public void SetGraphicQuality(EGRAPHIC_QUALITY_TYPE EODEHPPLFGM)
    {
        EGRAPHIC_QUALITY_TYPE EODEHPPLFGM_00;
        bool bVar1;
        TableManager this_00;
        EGRAPHIC_QUALITY_TYPE EODEHPPLFGM_01;

        this_00 = TableManager.Instance;
        bVar1 = this_00.IsBlockedFunctionControl("option_GraphicQuality");
        EODEHPPLFGM_00 = EGRAPHIC_QUALITY_TYPE.LOW;
        if (!(bVar1))
        {
            EODEHPPLFGM_00 = EODEHPPLFGM;
        }
        LocalPlayerData.SetData_3(LocalPlayerData.Type.GRAPHIC_QUALITY, (int) EODEHPPLFGM_00);
        EODEHPPLFGM_01 = EODEHPPLFGM_00;
        SetGraphicQualityShader(EODEHPPLFGM_00, -(1));
        SetGraphicQualityPrefab(EODEHPPLFGM_01, false);
        QualityData.SetGraphicQuality(EODEHPPLFGM_00);
        return;
    }

    public void SetGraphicQualityShader(EGRAPHIC_QUALITY_TYPE EODEHPPLFGM, int EKPOFPIBAKA)
    {
        bool bVar1;
        TableManager this_00;

        this_00 = TableManager.Instance;
        if ((this_00) != (null))
        {
            bVar1 = this_00.IsBlockedFunctionControl("shader");
            if (bVar1)
            {
                EKPOFPIBAKA = 500;
            }
            else if (EKPOFPIBAKA == -1)
            {
                if (EODEHPPLFGM == EGRAPHIC_QUALITY_TYPE.LOW)
                {
                    EKPOFPIBAKA = 999;
                }
                else
                {
                    if (EODEHPPLFGM != EGRAPHIC_QUALITY_TYPE.HIGH)
                    {
                        return;
                    }
                    EKPOFPIBAKA = 1000;
                }
            }
            Shader.globalMaximumLOD = EKPOFPIBAKA;
            return;
        }
    }

    public void SetGraphicQualityPrefab(EGRAPHIC_QUALITY_TYPE EODEHPPLFGM, bool DOBFMMNCNDE)
    {
        bool bVar2;
        UPSceneManager.SceneType UVar3;
        int iVar4;
        UPSceneManager pUVar5;
        UIManager this_00;
        UI_Lobby this_01;
        BattlePartyManager this_02;
        List<BattlePawn> this_03;
        Pawn this_04;
        int index;

        pUVar5 = UPSceneManager.Instance;
        UVar3 = pUVar5.CurrentSceneType;
        if ((UVar3) != (UPSceneManager.SceneType.Lobby))
        {
            pUVar5 = UPSceneManager.Instance;
            UVar3 = pUVar5.CurrentSceneType;
            if ((UVar3) != (UPSceneManager.SceneType.Battle))
            {
                return;
            }
            this_02 = BattlePartyManager.Instance;
            if ((this_02) != (null))
            {
                this_03 = this_02.GetAllRoundAllPawnList(false);
                index = 0;
                while (true)
                {
                    iVar4 = this_03.Count;
                    if ((iVar4) <= (index))
                    {
                        return;
                    }
                    this_04 = this_03[index];
                    if ((this_04) == (null))
                    {
                        break;
                    }
                    this_04.ResetBottomShadow();
                    index = (index) + (1);
                }
            }
        }
        this_00 = UIManager.Instance;
        this_01 = this_00.GetCurrentMainUI() as UI_Lobby;
        bVar2 = this_01 != null;
        if (!(bVar2))
        {
            return;
        }
        this_01.RefreshPawnBottomShadow();
        return;
    }

    public void ChangeGraphicResolution(EGRAPHIC_QUALITY_TYPE ADLPCDMADGD, bool NEGGNPDOLKN)
    {
        IEnumerator routine;
        routine = this.ChangeGraphicResolution_Inner(ADLPCDMADGD, NEGGNPDOLKN);
        this.StartCoroutine(routine);
        return;
    }

    private IEnumerator ChangeGraphicResolution_Inner(EGRAPHIC_QUALITY_TYPE ADLPCDMADGD, bool NEGGNPDOLKN)
    {
        bool bVar1;
        TableManager this_01;
        UPSceneManager this_02;
        SystemOption pSVar2;

        pSVar2 = this;
        this_01 = TableManager.Instance;
        bVar1 = this_01.IsBlockedFunctionControl("option_Resolution");
        if (bVar1)
        {
            ADLPCDMADGD = EGRAPHIC_QUALITY_TYPE.LOW;
        }
        if (((pSVar2.GNKMINHLNOA) != ADLPCDMADGD) && (NEGGNPDOLKN != false))
        {
            this_02 = UPSceneManager.Instance;
            this_02.BeginFade(() => SystemOption_c_DisplayClass20_0__ChangeGraphicResolution_Inner_b__0(ADLPCDMADGD, NEGGNPDOLKN), 0.1f, false, GameDefine.ELOADING_DESCRIPTION_TYPE.NONE);
        }
        yield return null;
    }

    private void SystemOption_c_DisplayClass20_0__ChangeGraphicResolution_Inner_b__0(EGRAPHIC_QUALITY_TYPE ADLPCDMADGD, bool NEGGNPDOLKN)
    {
        EGRAPHIC_QUALITY_TYPE HHHAAPFAKPI;
        SystemOption this_00;
        UPSceneManager this_01;

        HHHAAPFAKPI = ADLPCDMADGD;
        LocalPlayerData.SetData_3(LocalPlayerData.Type.GRAPHIC_RESOLUTION, (int) HHHAAPFAKPI);
        this_00 = SystemOption.Instance;
        this_00.SetScreenResolution(ADLPCDMADGD);
        if (NEGGNPDOLKN == (false))
        {
            return;
        }
        this_01 = UPSceneManager.Instance;
        this_01.EndFade(null, 0.1f);
    }

    public void SetTargetFrame(bool EDINCBBDHJH)
    {
        if (EDINCBBDHJH)
        {
            Application.targetFrameRate = 0x3c;
            return;
        }
        Application.targetFrameRate = 0x1e;
        return;
    }


    public void SetEnableBloom(bool IDHCILCCKBE)
    {
        this.OOBCKFINHJL = IDHCILCCKBE;
        if ((this.OnEnableBloom) != (null))
        {
            this.OnEnableBloom.Invoke(IDHCILCCKBE);
            return;
        }
        return;
    }


    public void Awake()
    {
        GameObject pGVar1;

        pGVar1 = this.gameObject;
        DontDestroyOnLoad(pGVar1);
        return;
    }

    public SystemOption()
    {
        this.GNKMINHLNOA = EGRAPHIC_QUALITY_TYPE.NONE;
        return;
    }

    public void SetGraphicQualityTextureQuality(EGRAPHIC_QUALITY_TYPE EODEHPPLFGM)
    {
        if (EODEHPPLFGM == EGRAPHIC_QUALITY_TYPE.LOW)
        {
            QualitySettings.globalTextureMipmapLimit = 1;
            return;
        }
        if (EODEHPPLFGM == EGRAPHIC_QUALITY_TYPE.HIGH)
        {
            QualitySettings.globalTextureMipmapLimit = 0;
            return;
        }
        return;
    }

    public void SetActiveCharacter(bool POCNBNHDDBG)
    {
        int iVar1;
        BattlePartyManager this_00;
        List<BattlePawn> this_01;
        BattlePawn this_02;
        GameObject BGPFPBHEKJL;
        int index;

        this_00 = BattlePartyManager.Instance;
        this_01 = this_00.GetCurrentRoundAllPawnList(false);
        index = 0;
        while (true)
        {
            iVar1 = this_01.Count;
            if ((iVar1) <= (index))
            {
                return;
            }
            this_02 = this_01[index];
            if ((this_02) == (null))
            {
                break;
            }
            BGPFPBHEKJL = this_02.gameObject;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, POCNBNHDDBG);
            index = (index) + (1);
        }
    }

    internal bool IsEnableBloom()
    {
        throw new NotImplementedException();
    }

    public void SetGraphicQuality_Effect(EGRAPHIC_QUALITY_TYPE EODEHPPLFGM)
    {
        EGRAPHIC_QUALITY_TYPE EODEHPPLFGM_00;
        bool bVar1;
        TableManager this_00;
        EffectDataManager this_01;
        this_00 = TableManager.Instance;

        bVar1 = this_00.IsBlockedFunctionControl("option_GraphicQuality");
        EODEHPPLFGM_00 = GameDefine.EGRAPHIC_QUALITY_TYPE.LOW;
        if (!(bVar1))
        {
            EODEHPPLFGM_00 = EODEHPPLFGM;
        }
        LocalPlayerData.SetData_3(LocalPlayerData.Type.GRAPHIC_QUALITY_EFFECT, (int)EODEHPPLFGM_00);
        this_01 = EffectDataManager.Instance;
        this_01.SetGraphicQualityPrefab(EODEHPPLFGM_00, false);
        return;
    }

}
