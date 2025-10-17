using Goto;
using System;
using UnityEngine;

public class BattleLoadingSceneController : MonoBehaviour
{
    public void Awake()
    {
        UIManager this_00;

        this_00 = UIManager.Instance;
        this_00.CreateSubUI(UIManager.eSUB_UI.UI_Loading);
        return;
    }

    public void Start()
    {
        ReplayManager this_00;

        this_00 = ReplayManager.Instance;
        this_00.InitReplay();
        Quest.Manager.InitCounter();
        BattleComponents.Init();
        ToMove.Clear();
        OnLoading_BattleScene();
        return;
    }

    public void OnDestroy()
    {
        this.StopAllCoroutines();
        return;
    }

    public void OnLoading_BattleScene()
    {
        bool bVar1;
        Stage this_00;
        UPResourceManager this_01;
        object[] BHHJNHCDMPF;
        string HCHAAJELBLG;

        bVar1 = BattleComponents.IsExist<Stage>();
        if (bVar1)
        {
            BattleComponents.Remove<Stage>();
            LogClass.DebugLogError("already exist componet!!!", null);
            Debug.Break();
        }
        this_00 = BattleComponents.Regist<Stage>();
        bVar1 = this_00 != null;
        if (bVar1)
        {
            this_00.StartLoading();
        }
        this_01 = UPResourceManager.Instance;
        BHHJNHCDMPF = Array.Empty<object>();
        HCHAAJELBLG = UtilityClass.StrFormat("Camera/BattleCamera", BHHJNHCDMPF);
        this_01.LoadResource<GameObject>(HCHAAJELBLG, null, -(1), null, UPSoundManager.Type.None);
        return;
    }

}