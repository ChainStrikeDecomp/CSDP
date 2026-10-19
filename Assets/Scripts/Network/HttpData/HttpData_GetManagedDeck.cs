using System.Collections.Generic;

public class HttpData_GetManagedDeck : HttpData
{
    private int IKPLJFDFNIH;

    public HttpData_GetManagedDeck(int FDJEJFOMFOA) : base(true, true, true, 10.0f)
    {
        this.IKPLJFDFNIH = FDJEJFOMFOA;
        this.Init();
        return;
    }

    protected override void SetSpecificData()
    {
        Dictionary<string, object> this_00;
        int iStack_24;

        this.GKKBDGHNDAL["api_name"] = "GetManagedDeck";
        this_00 = this.PBMMIGPANOB;
        iStack_24 = this.IKPLJFDFNIH;
        this_00["chapter_id"] = iStack_24;
        return;
    }

}