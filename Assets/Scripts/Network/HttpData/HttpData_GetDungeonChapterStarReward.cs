using System;
using System.Collections.Generic;

public class HttpData_GetDungeonChapterStarReward : HttpData
{
    private long ABKCOHNDKKG; 
    private int IKPLJFDFNIH; 
    private int BJMPEGGGPEG;

    public HttpData_GetDungeonChapterStarReward(long CHDOKKDHBEI, int AHIJGPBNMEM, int AMINIGLMCIB) : base(true, true, true, 10.0f)
    {
        this.ABKCOHNDKKG = CHDOKKDHBEI;
        this.IKPLJFDFNIH = AHIJGPBNMEM;
        this.BJMPEGGGPEG = AMINIGLMCIB;
        this.Init();
        return;
    }


    protected override void SetSpecificData()
    {
        Dictionary<string, object> pDVar2;
        int iStack_48;
        int iStack_44;
        long iStack_38;

        this.GKKBDGHNDAL["api_name"] = "GetDungeonChapterStarReward";
        pDVar2 = this.PBMMIGPANOB;
        iStack_38 = this.ABKCOHNDKKG;
        pDVar2["user_id"] = iStack_38;
        pDVar2 = this.PBMMIGPANOB;
        iStack_44 = this.IKPLJFDFNIH;
        pDVar2["chapter_id"] = iStack_44;
        iStack_48 = this.BJMPEGGGPEG;
        pDVar2 = this.PBMMIGPANOB;
        pDVar2["clear_rank_count"] = iStack_48;
        return;
    }

}