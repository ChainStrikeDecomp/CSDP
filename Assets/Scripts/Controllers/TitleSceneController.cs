using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TitleSceneController : MonoBehaviour
{
    public void Awake()
    {
        SystemOption this_00;
        UIManager pUVar1;

        this_00 = SystemOption.Instance;
        this_00.Init();
        pUVar1 = UIManager.Instance;
        pUVar1.CreateMainUI(UIManager.eMAIN_UI.UI_Title);
        pUVar1 = UIManager.Instance;
        pUVar1.DeleteSubUI(UIManager.eSUB_UI.UI_Block);
        return;
    }

    public void Start()
    {
        bool bVar1;
        UIManager this_00;

        bVar1 = EditorGameOption.IsProfile;
        if (bVar1)
        {
            this_00 = UIManager.Instance;
            this_00.CreateSubUI(UIManager.eSUB_UI.UI_Profiler_Memory);
        }
        this.Invoke("SetPreviousRun", 0.1f);
        UICamera.ignoreAllEvents = false;
        return;
    }

    public void OnApplicationFocus(bool HNLHGCAEGMH)
    {
        if (HNLHGCAEGMH)
        {
            ScreenRatioManager.DisableNavUI();
            return;
        }
        return;
    }

    public void SetPreviousRun()
    {
        Screen.sleepTimeout = -(1);
        return;
    }
}
