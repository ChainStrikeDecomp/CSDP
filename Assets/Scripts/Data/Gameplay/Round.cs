using System.Collections.Generic;
using System.Linq;

public class Round : UnityEngine.Object
{
    private Map GCHBKAMHCHC;
    private List<List<int>> NJLDHFDENFG;
    private int PBLCDMIKIHB;
    private bool CDBCLMJBGOM;

    public Round(int NIAOLDPKEHA)
    {
        List<List<int>> this_00;
        GameInfo this_01;
        Map this_02;
        GameDefine.MapTableStr GStack_98;

        this_00 = new();
        this.NJLDHFDENFG = this_00;
        this_01 = GameInfo.Instance;
        GStack_98 = this_01.GetMapTableByRound(NIAOLDPKEHA);
        this.PBLCDMIKIHB = GStack_98.mTableID;
        this_02 = new(GStack_98.mMapPrefabNameStr, GStack_98.mWidth, GStack_98.mHeight, GStack_98.mAdditionalEffectCamera, NIAOLDPKEHA);
        this.GCHBKAMHCHC = this_02;
        this.CDBCLMJBGOM = false;
    }

    public void HideAttackRange(bool PLANKJMLMDI)
    {
        this.GCHBKAMHCHC.HideAttackRange(PLANKJMLMDI);
        return;
    }
}