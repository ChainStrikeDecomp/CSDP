using MiniJSON;
using System;
using System.Collections.Generic;
using static GameDefine;

public class HttpData
{
    private const float HBMAKIAJBPK = 10f;
    private static int BHNDLJFGJGM;
    public Action<Dictionary<string, object>> OnReceiveDataEvent;
    protected Dictionary<string, object> GKKBDGHNDAL;
    protected Dictionary<string, object> PBMMIGPANOB;
    protected Dictionary<string, object> GPGCBFFNLCO;
    protected int ODIFKDAMDOO;
    private bool _GPGBMIAKJKO_k__BackingField;
    private bool _DGOCCPECIKK_k__BackingField;
    private float _GLMDKPJJBOO_k__BackingField;
    private bool _FEEFEHOCOBK_k__BackingField;

    public string API_Name
    {
        get
        {
            object value = this.GKKBDGHNDAL["api_name"];
            string pSVar1 = Convert.ToString(value);
            return pSVar1;
        }
    }

    public bool IsRetryPacket { get => _GPGBMIAKJKO_k__BackingField; }
    public bool IsShowIndicator { get => _DGOCCPECIKK_k__BackingField; }
    public float TimeOutSecond { get => _GLMDKPJJBOO_k__BackingField; }
    public bool IsUpdateUI { get => _FEEFEHOCOBK_k__BackingField; }

    public string ToJson()
    {
        return Json.Serialize(GKKBDGHNDAL);
    }

    public void Init()
    {
        object value;
        Dictionary<string, object> this_00;
        this.SetSpecificData();
        this.SetAllData();
        this.SetSpecificData_AfterAllData();
        this.GKKBDGHNDAL["params"] = this.PBMMIGPANOB;
        this_00 = this.GPGCBFFNLCO;
        value = NetworkManager.SessionKey;
        this_00["key"] = value;
        return;
    }

    protected virtual void SetSpecificData() { }

    private void SetAllData() 
    {
        UserInfo this_00;
        Dictionary<string, object> pDVar2;
        long local_118;
        UserInfoObj local_110;
        long local_48;

        pDVar2 = this.GKKBDGHNDAL;
        local_48 = ServerTimeInfo.TempGetUnixTimeStamp();
        pDVar2["client_tick"] = local_48;
        pDVar2 = this.GKKBDGHNDAL;
        this_00 = UserInfo.Instance;
        local_110 = this_00.UserInfoObj;
        local_118 = local_110.mUserId;
        pDVar2["user_id"] = local_118;
        return;
    }

    protected virtual void SetSpecificData_AfterAllData() { }

    public HttpData(bool EIMBECPODHA, bool FHLDLPNDPJN, bool CDKCCEEKDMC, float GJMLPHNGFAM)
    {
        Dictionary<string, object> pDVar1;
        pDVar1 = new();
        this.GKKBDGHNDAL = pDVar1;
        pDVar1 = new();
        this.PBMMIGPANOB = pDVar1;
        pDVar1 = new();
        this.GPGCBFFNLCO = pDVar1;
        this._GLMDKPJJBOO_k__BackingField = GJMLPHNGFAM;
        this._GPGBMIAKJKO_k__BackingField = EIMBECPODHA;
        this._DGOCCPECIKK_k__BackingField = FHLDLPNDPJN;
        this._FEEFEHOCOBK_k__BackingField = CDKCCEEKDMC;
        this.ODIFKDAMDOO = 0;
    }

    public void OnDestroy()
    {
        if ((this.GKKBDGHNDAL) != (null))
        {
            this.GKKBDGHNDAL.Clear();
            this.GKKBDGHNDAL = null;
        }
        if ((this.PBMMIGPANOB) != (null))
        {
            this.PBMMIGPANOB.Clear();
            this.PBMMIGPANOB = null;
        }
        if ((this.GPGCBFFNLCO) != (null))
        {
            this.GPGCBFFNLCO.Clear();
            this.GPGCBFFNLCO = null;
        }
        return;
    }

    static HttpData()
    {
        BHNDLJFGJGM = -(1);
    }

    public Dictionary<string, object> JsonToData(string IHAILAEAGNN)
    {
        Dictionary<string, object> pDVar2;
        pDVar2 = Json.Deserialize(IHAILAEAGNN) as Dictionary<string, object>;
        return pDVar2;
    }

    public void SetHeaderValue<T>(string LHMIFGOPIPP, T LNENGBAHBKI)
    {
        this.GPGCBFFNLCO[LHMIFGOPIPP] = LNENGBAHBKI;
        return;
    }

    public String ToJsonHeader()
    {
        string pSVar1;
        pSVar1 = Json.Serialize(this.GPGCBFFNLCO);
        return pSVar1;
    }

    public bool IsAbleResend()
    {
        int iVar1;
        TableManager this_00;
        GameDefine.GameTableDataStr GVar3;

        if ((HttpData.BHNDLJFGJGM) < (0))
        {
            this_00 = TableManager.Instance;
            GVar3 = this_00.GetGameInfo(0xdbba1, 0);
            HttpData.BHNDLJFGJGM = GVar3.mValue01;
        }
        iVar1 = this.ODIFKDAMDOO;
        return (iVar1) < (HttpData.BHNDLJFGJGM);
    }

    public void OnResended()
    {
        this.ODIFKDAMDOO = (this.ODIFKDAMDOO) + (1);
        return;
    }
}