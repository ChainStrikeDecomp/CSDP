using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static GameDefine;

public class SystemOption : MonoSingletonT<SystemOption>
{
    private int KJCNIHHDHIO; // 0x18
    private int GMAHONKCOJD; // 0x1C
    private int GNKMINHLNOA; // 0x20
    private bool OOBCKFINHJL; // 0x24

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

    public void Awake()
    {
        GameObject pGVar1;

        pGVar1 = this.gameObject;
        DontDestroyOnLoad(pGVar1);
        return;
    }

    public SystemOption()
    {
        this.GNKMINHLNOA = -1;
        return;
    }
}
