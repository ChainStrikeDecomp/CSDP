public class HttpData_MagicShopSlotExpansion : HttpData
{
    public HttpData_MagicShopSlotExpansion() : base(true, true, true, 10.0f)
    {
        this.Init();
        return;
    }

    protected override void SetSpecificData()
    {
        this.GKKBDGHNDAL["api_name"] = "MagicShopSlotExpansion";
        return;
    }

}