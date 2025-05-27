using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using static UIManager;

public class PvPManager : MonoSingletonT<PvPManager>
{
    private GameDefine.BattleListData _JGMOBEGCIAD_k__BackingField;
    private int _DIAMFJCEPBC_k__BackingField;
    private GameDefine.BattleInfo _JJICOIFNMMB_k__BackingField;
    private GameDefine.BattleRankInfo _BDCFGGBCFOA_k__BackingField;
    private List<GameDefine.BattleDeckObj> NKENIOAGGJJ;
    private List<GameDefine.BattleDeckObj> NIFECDLEBCN;
    private bool FCFJIFLCMHN;
    private int _AMAPHILEEOC_k__BackingField;
    private GameDefine.EPVP_STATE _EJANINIIPCL_k__BackingField;
    private bool _JJKCBPJAFNH_k__BackingField;
    private List<GameDefine.SeasonObj> FECJONMKAJJ;
    public bool mIsLobbyMenuNexus;

    public GameDefine.BattleInfo mBattleInfo { get => _JJICOIFNMMB_k__BackingField; }

    public void Awake()
    {
        GameObject target;
        target = this.gameObject;
        DontDestroyOnLoad(target);
        return;
    }

    public void ShowPvpUI(bool CAAEMJPJKCJ)
    {
        eMAIN_UI UVar1;
        UIManager pUVar2;
        NetworkManager this_00;
        HttpData_GetBattleRankInfo BMNGCPCMGPJ;
        this.FCFJIFLCMHN = CAAEMJPJKCJ;

        pUVar2 = UIManager.Instance;
        UVar1 = pUVar2.GetCurrentMainUiType();
        if ((UVar1) != (UIManager.eMAIN_UI.UI_Pvp))
        {
            pUVar2 = UIManager.Instance;
            pUVar2.CreateMainUI(UIManager.eMAIN_UI.UI_Pvp);
        }
        pUVar2 = UIManager.Instance;
        pUVar2.CreateSubUI(UIManager.eSUB_UI.UI_Loading_Server);
        this_00 = NetworkManager.Instance;
        BMNGCPCMGPJ = new();
        this_00.SendPacket<HttpData_GetBattleRankInfo>(BMNGCPCMGPJ, PvPManager__ShowPvpUI_b__37_0, true);
        return;
    }

    private void PvPManager__ShowPvpUI_b__37_0(Dictionary<string, object> dictionary)
    {
        throw new NotImplementedException();
    }
}