using System;
using UnityEngine;
using static GameDefine;

public class TimeController : MonoSingletonT<TimeController>
{
    private const string HHNGKMEHNPH = "key_GameSpeed";
    private const float JGIPFEECEIF = 10f;
    private const float MLALIOMBCJB = 0.3f;
    private float[] ODCEFGJAEJD;
    private GameDefine.EGAME_SPEED GIFKKLOKOIJ;
    private float ONCKOLBDBCM;
    private float CLNLKKFFEAB;
    private bool KHFAPLJOENG;
    private bool CNJFHHJJKHC;
    private float LEGINCDCEIL;
    private bool OACGMMMCHIP;
    private bool NBFHIAPAPKF;

    public void Awake()
    {
        this.KHFAPLJOENG = false;
        this.CNJFHHJJKHC = false;
        this.LEGINCDCEIL = 0.0f;
        this.OACGMMMCHIP = false;
        this.NBFHIAPAPKF = false;
        return;
    }

    public new void OnDestroy()
    {
        this.ONCKOLBDBCM = 1.0f;
        this.ApplyGameSpeed();
        return;
    }

    public TimeController()
    {
        float[] array;
        array = new float[3] { 1.2f, 1.7f, 3f };
        this.ODCEFGJAEJD = array;
        this.ONCKOLBDBCM = 1.0f;
        this.CLNLKKFFEAB = 1.0f;
        return;
    }

    public void ApplyGameSpeed()
    {
        float fVar1;
        Time.timeScale = this.ONCKOLBDBCM;
        fVar1 = Time.timeScale;
        Time.fixedDeltaTime = (fVar1) * (0.02f);
        return;
    }

    public float GetCurrentGameSpeed()
    {
        GameDefine.ESTAGE_TYPE GVar1;
        GameInfo this_00;
        float[] pSVar3;
        float fVar4;
        float fVar5;

        pSVar3 = this.ODCEFGJAEJD;
        fVar5 = pSVar3[(int)this.GIFKKLOKOIJ];
        this_00 = GameInfo.Instance;
        GVar1 = this_00.GetStageType();
        if (GVar1 == GameDefine.ESTAGE_TYPE.REALTIME_PVP_STAGE)
        {
            pSVar3 = this.ODCEFGJAEJD;
            fVar5 = pSVar3[1];
        }
        if ((this.OACGMMMCHIP) == (false))
        {
            fVar4 = (fVar5) * (0.3f);
            if ((this.NBFHIAPAPKF) == (false))
            {
                fVar4 = fVar5;
            }
        }
        else
        {
            fVar4 = 10.0f;
        }
        return (fVar4) * (this.CLNLKKFFEAB);
    }

    public void NotifyGameStop(bool FMJCFGCIJNH, float GCJMCGHGPNC)
    {
        float fVar1;

        if (FMJCFGCIJNH)
        {
            this.ONCKOLBDBCM = GCJMCGHGPNC;
            this.LEGINCDCEIL = GCJMCGHGPNC;
        }
        else
        {
            if ((this.KHFAPLJOENG) != (false))
            {
                this.CNJFHHJJKHC = FMJCFGCIJNH;
                return;
            }
            fVar1 = this.GetCurrentGameSpeed();
            this.ONCKOLBDBCM = fVar1;
        }
        this.ApplyGameSpeed();
        this.CNJFHHJJKHC = FMJCFGCIJNH;
        return;
    }

    public void NotifyGamePause(bool KNHHCMKEKDO)
    {
        float fVar1;

        fVar1 = 0.0f;
        if (!(KNHHCMKEKDO))
        {
            if ((this.CNJFHHJJKHC) == (false))
            {
                fVar1 = this.GetCurrentGameSpeed();
            }
            else
            {
                fVar1 = this.LEGINCDCEIL;
            }
        }
        this.ONCKOLBDBCM = fVar1;
        this.KHFAPLJOENG = KNHHCMKEKDO;
        this.ApplyGameSpeed();
        return;
    }

    public void NotifyChangeGameSpeedFromUI(GameDefine.EGAME_SPEED GHCINLAPGAK)
    {
        float fVar1;

        this.GIFKKLOKOIJ = GHCINLAPGAK;
        LocalPlayerData.SetData_3(LocalPlayerData.Type.GAME_SPEED_TYPE, (int) GHCINLAPGAK);
        fVar1 = this.GetCurrentGameSpeed();
        this.ONCKOLBDBCM = fVar1;
        this.ApplyGameSpeed();
        return;
    }

    public void Init()
    {
        int iVar1;
        float fVar2;

        iVar1 = LocalPlayerData.GetInt(LocalPlayerData.Type.GAME_SPEED_TYPE);
        this.GIFKKLOKOIJ = (EGAME_SPEED) iVar1;
        fVar2 = this.GetCurrentGameSpeed();
        this.ONCKOLBDBCM = fVar2;
        this.ApplyGameSpeed();
        return;
    }

    public void SetFastMode(bool MIBJGLBGPCC)
    {
        float fVar1;

        this.OACGMMMCHIP = MIBJGLBGPCC;
        fVar1 = this.GetCurrentGameSpeed();
        this.ONCKOLBDBCM = fVar1;
        this.ApplyGameSpeed();
        return;
    }

    public void NotifyChangeSlow(float AKJBMEFCMLL)
    {
        float fVar1;
        this.CLNLKKFFEAB = AKJBMEFCMLL;
        fVar1 = this.GetCurrentGameSpeed();
        this.ONCKOLBDBCM = fVar1;
        if ((this.CNJFHHJJKHC) != (false))
        {
            return;
        }
        this.ApplyGameSpeed();
        return;
    }
}