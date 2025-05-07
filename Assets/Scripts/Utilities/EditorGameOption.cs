using UnityEngine;

public class EditorGameOption : MonoBehaviour
{
    public NetworkManager.ServerType mServerType;
    public bool mIsValidTutorial;
    public int mTutorialCustomNumberMin;
    public int mTutorialCustomNumberMax;
    public bool mTutorialDontClear;
    public bool mUse3DMapTest;
    public bool mIsBattleToolMode;
    public bool mIsShowDevButton;
    public bool mIsHiveDevelopment;
    public bool mIsMemoryProfile;
    public bool mIsEnableReporter;
    public bool mIsMiniProfiler;
    public bool mShowIngameCharUid;
    public bool mUseCrashReport;
    public UnityEngine.Object mReplayFile;
    public bool mReplayAI;
    public bool mProtoBufRealTimePvp;
    public string mReplayRealTimePvpUserID;
    public string mReplayRealTimePvpMatchKey;
    public bool mUseHive;
    public bool mIsAbiMode;
    public bool mIsShowLog;
    public RealTimePvPManager.ArenaConnectType mArenaConnectType;
    public bool mIsDetailProfile;
    public GameDefine.EDevicePerformanceType mDevicePerformanceType;
    public GameObject mHockeyAppObject_Android;
    public GameObject mHockeyAppObject_iOS;
    public GameObject mHockeyAppObject_iOS_Universal;
    public bool mIsForceHttp;
    public bool mIsValidHockeyApp;
    public bool mIsIOSUniversal;
    public bool mIsSeason2Story;
    public bool mIsSeason2;
    public ZoneType mHiveServerZoneType;
    public GameDefine.EditorRuntimePlatform mCDNPlatformForEditor;
    public NetworkManager.ServerType mCDNServerTypeForEditor;
    public string mCDNVersionForEditor;
    public bool mIsValidAccountSimulatorInEditor;
    public bool mIsLoginChina;
    public string mServerAppVersion;
    public bool mIsForceGuildWar;
    public bool mIsTempDungeonWeek;
}
