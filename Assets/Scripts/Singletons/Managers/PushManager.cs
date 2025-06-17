using hive;
using System;

public class PushManager : SingletonT<PushManager>
{
    private const int MAHLOIENONC = 1002;
    private bool _FNMJCEEDFLP_k__BackingField;
    private bool _BBBGCKBJJAI_k__BackingField;
    private bool _FBLFEEKJBIO_k__BackingField;

    public enum GAME_PUSH_FLAG
    {
        Use = 1,
        NotUse = 2
    }

    public enum IDs
    {
        PVE_PUSH_ID = 10100,
        PVP_PUSH_ID = 20200,
        FREE_SPECIAL_SUMMON_PUSH_ID = 30301
    }

    public void Init(PushManager.GAME_PUSH_FLAG CIAAJGKPOAP)
    {
        bool bVar1;

        bVar1 = EditorGameOption.IsValid_HiveModule;
        if (bVar1)
        {
            bVar1 = EditorGameOption.IsValid_HiveModule;
            if (bVar1)
            {
                Push.unregisterLocalPush(0x2774);
            }
            bVar1 = EditorGameOption.IsValid_HiveModule;
            if (bVar1)
            {
                Push.unregisterLocalPush(0x4ee8);
            }
            bVar1 = EditorGameOption.IsValid_HiveModule;
            if (bVar1)
            {
                Push.unregisterLocalPush(0x765d);
            }
            this._FNMJCEEDFLP_k__BackingField = (CIAAJGKPOAP) == (PushManager.GAME_PUSH_FLAG.Use);
            Push.getRemotePush((NOOCCCJJMLB, MADOLJBFOCC) =>
            {
                bool bVar1;
                string pSVar2;
                bool auStack_34;

                auStack_34 = false;
                pSVar2 = NOOCCCJJMLB.toString();
                UtilityClass.DeviceTestLogger("ë¦¬ëª¨í?¸ í?¸ì?? ì??í?? ì¡°í?? ê²°ê³¼", pSVar2);
                bVar1 = NOOCCCJJMLB.isSuccess();
                if (bVar1)
                {
                    this._BBBGCKBJJAI_k__BackingField = MADOLJBFOCC.isAgreeNotice;
                    auStack_34 = this._FNMJCEEDFLP_k__BackingField;
                    this._FBLFEEKJBIO_k__BackingField = MADOLJBFOCC.isAgreeNight;
                    pSVar2 = auStack_34.ToString();
                    UtilityClass.DeviceTestLogger("[Init] PushManager backing 1", pSVar2);
                    auStack_34 = this._BBBGCKBJJAI_k__BackingField;
                    pSVar2 = auStack_34.ToString();
                    UtilityClass.DeviceTestLogger("[Init] PushManager isAgreeNotice", pSVar2);
                    auStack_34 = this._FBLFEEKJBIO_k__BackingField;
                    pSVar2 = auStack_34.ToString();
                    UtilityClass.DeviceTestLogger("[Init] PushManager isAgreeNight", pSVar2);
                }
                else
                {
                    this._BBBGCKBJJAI_k__BackingField = false;
                    this._FBLFEEKJBIO_k__BackingField = false;
                }
                return;
            });
            return;
        }
        this._FBLFEEKJBIO_k__BackingField = false;
        this._FNMJCEEDFLP_k__BackingField = false;
        this._BBBGCKBJJAI_k__BackingField = false;
        return;
    }

    internal void UpdateLocalPush()
    {
        throw new NotImplementedException();
    }
}