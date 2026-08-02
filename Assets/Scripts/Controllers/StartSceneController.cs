using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class StartSceneController : MonoBehaviour
{
    public void Start()
    {
        bool bVar1;
        UPResourceManager this_00;
        GameObject pOVar2;
        GameObject pGVar2;
        UnityEngine.Object pOVar3;
        AntiCheatManager this_01;
        HerculesManager pHVar4;
        UPSceneManager this_02;
        // TEMP REMOVE LATER
        Application.targetFrameRate = 60;
        bVar1 = EditorGameOption.IsShowLog;
        if (bVar1)
        {
            this_00 = (UPResourceManager)UPResourceManager.Instance;
            this_00.CreateReportObject();
        }
        bVar1 = EditorGameOption.IsValidHockeyApp;
        if (bVar1)
        {
            pOVar2 = EditorGameOption.HockeyAppObject_Android;
            bVar1 = (UnityEngine.Object)pOVar2 != null;
            if (bVar1)
            {
                pGVar2 = EditorGameOption.HockeyAppObject_Android;
                UtilityClass.SetActiveSafe(pGVar2, true);
            }
        }
        pOVar3 = (UnityEngine.Object)EditorGameOption.HockeyAppObject_Android;
        bVar1 = pOVar3 != null;
        if (bVar1)
        {
            pGVar2 = EditorGameOption.HockeyAppObject_Android;
            UtilityClass.SetActiveSafe(pGVar2, false);
        }
        pOVar3 = (UnityEngine.Object)EditorGameOption.HockeyAppObject_iOS;
        bVar1 = pOVar3 != null;
        if (bVar1)
        {
            pGVar2 = EditorGameOption.HockeyAppObject_iOS;
            UtilityClass.SetActiveSafe(pGVar2, false);
        }
        this_01 = AntiCheatManager.Instance;
        this_01.Init();
        pHVar4 = HerculesManager.Instance;
        pHVar4.Init();
        LocalPlayerData.Init();
        bVar1 = EditorGameOption.IsSeason2;
        LocalPlayerData.mSeason2 = bVar1;
        bVar1 = EditorGameOption.IsValid_HiveModule;
        if (bVar1)
        {
            HIVEUnityPlugin.InitPlugin();
        }
        LogClass.Init(true);
        bVar1 = EditorGameOption.IsShowLog;
        if (bVar1)
        {
            LogClass.SetForceShowLog(true);
            foreach(LogClass.EDEBUG_CATEGORY log in Enum.GetValues(typeof(LogClass.EDEBUG_CATEGORY)))
            {
                LogClass.AddShowLogDebugCategory(log);
            }
        }
        this_02 = UPSceneManager.Instance;
        this_02.GameStart(false);
        return;
    }
}
