using System;
using System.Collections.Generic;

public class HttpData_SetTutorial : HttpData
{
    private long ABKCOHNDKKG;
    private int DBOFCOHIKDJ;
    private List<int> CNOFLMPPFFB;

    public HttpData_SetTutorial(long LACPDNMMLBI, List<int> LADIDIKMGBF, int KAGLLNMMLAM) : base(true, true, true, 10.0f)
    {
        this.ABKCOHNDKKG = LACPDNMMLBI;
        this.CNOFLMPPFFB = LADIDIKMGBF;
        this.DBOFCOHIKDJ = KAGLLNMMLAM;
        base.Init();
        return;
    }

    public HttpData_SetTutorial(long LACPDNMMLBI, int GOMAJNBMHGC, int KAGLLNMMLAM) : base(true, true, true, 10.0f)
    {
        this.ABKCOHNDKKG = LACPDNMMLBI;
        this.CNOFLMPPFFB = new();
        this.CNOFLMPPFFB.Add(GOMAJNBMHGC);
        this.DBOFCOHIKDJ = KAGLLNMMLAM;
        base.Init();
        return;
    }

    protected override void SetSpecificData()
    {
        int iVar1;
        string message;
        int index;
        Dictionary<string, object> pDVar3;
        List<int> this_00;

        this.GKKBDGHNDAL["api_name"] = "SetTutorial";
        pDVar3 = this.PBMMIGPANOB;
        var uStack_68 = this.ABKCOHNDKKG;
        pDVar3["user_id"] = uStack_68;
        if ((this.CNOFLMPPFFB) == (null))
        {
            LogClass.DebugLogError("tutorial ID list was null", null);
            pDVar3 = this.PBMMIGPANOB;
            pDVar3["tutorial_id_list"] = new List<int>(0);
        }
        else
        {
            this.PBMMIGPANOB["tutorial_id_list"] = this.CNOFLMPPFFB;
            index = 0;
            while (true)
            {
                iVar1 = this.CNOFLMPPFFB.Count;
                this_00 = this.CNOFLMPPFFB;
                if ((iVar1) <= (index))
                {
                    break;
                }
                iVar1 = this_00[index];
                message = string.Concat("sending completed tutorial­ id : ", iVar1);
                LogClass.DebugLog(message, LogClass.EDEBUG_CATEGORY.DEBUG_TUTORIAL, 0, null);
                index = (index) + (1);
            }
            iVar1 = this_00.Count;
            if (((1) < (iVar1)) && ((this.DBOFCOHIKDJ) != (0)))
            {
                LogClass.DebugLogError("issue with order parameter in SetTutorial", null);
            }
        }
        pDVar3 = this.PBMMIGPANOB;
        pDVar3["order"] = DBOFCOHIKDJ;
        return;
    }

}