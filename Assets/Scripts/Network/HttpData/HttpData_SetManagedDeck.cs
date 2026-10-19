using System.Collections.Generic;
using System.Linq;
using static GameDefine;
using static UPResourceManager;

public class HttpData_SetManagedDeck : HttpData
{
    private int IKPLJFDFNIH;
    private List<List<GameDefine.BattleDeckObj>> BELGMGGENPF;

    public HttpData_SetManagedDeck(int FDJEJFOMFOA, List<List<BattleDeckObj>> HBDFEHNOJCF) : base(true, true, true, 10.0f)
    {
        int iVar1;
        List<List<BattleDeckObj>> this_00;
        List<BattleDeckObj> this_01;
        List<BattleDeckObj> pLVar2;
        int index;
        int index_00;

        this.IKPLJFDFNIH = FDJEJFOMFOA;
        this_00 = new();
        this.BELGMGGENPF = this_00;
        index = 0;
        do
        {
            iVar1 = HBDFEHNOJCF.Count;
            if ((iVar1) <= (index))
            {
                this.Init();
                return;
            }
            this_01 = new();
            index_00 = 0;
            while (true)
            {
                pLVar2 = HBDFEHNOJCF[index];
                iVar1 = pLVar2.Count;
                if ((iVar1) <= (index_00))
                {
                    break;
                }
                pLVar2 = HBDFEHNOJCF[index];
                var auStack_98 = pLVar2[index_00];
                var auStack_80 = auStack_98;
                this_01.Add(auStack_80);
                index_00 = (index_00) + (1);
            }
            this.BELGMGGENPF.Add(this_01);
            index = (index) + (1);
        } while (true);
    }

    protected override void SetSpecificData()
    {
        string key;
        int iVar1;
        List<object> this_00;
        Dictionary<string, object> this_01;
        List<BattleDeckObj> pLVar4;
        Dictionary<string, object> this_02;
        int index;
        int index_00;
        BattleDeckObj GStack_d8;
        BattleDeckObj GStack_c0;
        BattleDeckObj GStack_a8;
        int iStack_94;
        BattleDeckObj GStack_90;
        int iStack_7c;
        BattleDeckObj GStack_78;

        this.GKKBDGHNDAL["api_name"] = "SetManagedDeck";
        this_02 = this.PBMMIGPANOB;
        this_02["chapter_id"] = this.IKPLJFDFNIH;
        var pUVar2 = new List<List<object>>();
        index = 0;
        do
        {
            iVar1 = this.BELGMGGENPF.Count;
            if ((iVar1) <= (index))
            {
                this.PBMMIGPANOB["deck_list"] = pUVar2;
                return;
            }
            this_00 = new();
            index_00 = 0;
            while (true)
            {
                pLVar4 = this.BELGMGGENPF[index];
                iVar1 = pLVar4.Count;
                if ((iVar1) <= (index_00))
                {
                    break;
                }
                this_01 = new();
                pLVar4 = this.BELGMGGENPF[index];
                GStack_78 = pLVar4[index_00];
                iStack_7c = (int)GStack_78.mType;
                this_01.Add("type", iStack_7c);
                pLVar4 = this.BELGMGGENPF[index];
                GStack_90 = pLVar4[index_00];
                iStack_94 = GStack_90.mCharUID;
                this_01.Add("uid", iStack_94);
                pLVar4 = this.BELGMGGENPF[index];
                GStack_a8 = pLVar4[index_00];
                this_01.Add("x_location", (int)GStack_a8.mLocation.x);
                pLVar4 = this.BELGMGGENPF[index];
                GStack_c0 = pLVar4[index_00];
                this_01.Add("y_location", (int)GStack_c0.mLocation.y);
                pLVar4 = this.BELGMGGENPF[index];
                GStack_d8 = pLVar4[index_00];
                key = "is_leader";
                this_01.Add(key, GStack_d8.mIsLeader ? 1 : 0);
                this_00.Add(this_01);
                index_00 = (index_00) + (1);
            }
            pUVar2.Add(this_00);
            index = (index) + (1);
        } while (true);
    }
}