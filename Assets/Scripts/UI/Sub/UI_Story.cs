using System;

[CanBack]
public class UI_Story : BaseSubUI
{
    private const int JFPNLDGAKHI = 315;
    private BaseStoryUI BIHLBHMCMDL;
    private UIPanel DIPAEFNKOJG;

    public int PanelDepth
    {
        get
        {
            if (DIPAEFNKOJG != null)
            {
                return DIPAEFNKOJG.depth;
            }
            return 315;
        }
    }

    public override void CustomBackFunction()
    {
        CommonMessageBox this_00;
        TableManager this_01;
        string NIALLLEJJJA;
        string AACDGMKJPIM;

        this_00 = CommonMessageBox.Instance;
        this_01 = TableManager.Instance;
        NIALLLEJJJA = this_01.GetDescription("common_msg0026");
        AACDGMKJPIM = String.Empty;
        this_00.ShowYesNo_1(NIALLLEJJJA, AACDGMKJPIM, AACDGMKJPIM, "common0011", "common0012", (IHDIMAPMCNH) =>
        {
            if (IHDIMAPMCNH != UI_MessageBox.Action.Yes) return;
            BIHLBHMCMDL.Skip();
        });
        return;
    }

}