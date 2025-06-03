using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

[CanBack]
public class UI_Settings_Help : BaseSubUI
{
    private UITable AKEFAOBMOBO;
    private Dictionary<int, ButtonSlot> FDPMPJIDIJN;
    private UIPanel DIPAEFNKOJG;
    private float NIGIPOFIOOH;
    private Action ICEOKCMKBKM;
    private ButtonSlot GEDPAJLAIJM;

    private class ButtonSlot : MonoBehaviour
    {
        private UILabel PLDKKHCGNEL;
        private UITable ODAMIKCNFEE;
        private GameObject CJNGHJODPOM;
        private UIToggle MIKBNPOEIEL;
        private float LKKJGOKPEGI;
        private float LIDJFKEBMGE;
        private GameObject[] HIJFIMFOGDD;
        private GameObject[] EGNPAEIIFJO;
        private GameObject[] MFJCLFCMKKJ;
        private GameObject[] GGKFPPENNDG;

        public void Awake()
        {
            throw new NotImplementedException();
        }

        public void OnDestroy()
        {
            UIManager this_00;

            this_00 = UIManager.Instance;
            this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Settings_Help_Direction);
            return;
        }
    }

    public new void OnDestroy()
    {
        this.FDPMPJIDIJN.Clear();
        if ((this.ICEOKCMKBKM) != (null))
        {
            this.ICEOKCMKBKM.Invoke();
            return;
        }
        return;
    }

    public void Init(int MONNNIMCBIJ, bool MHBLODGLLFL = false, Action PJHADGLDCNE = null)
    {
        throw new NotImplementedException();
    }

    public UI_Settings_Help()
    {
        Dictionary<int, ButtonSlot> this_00;

        this_00 = new();
        this.FDPMPJIDIJN = this_00;
    }
}