public class HttpData_ShopInfo : HttpData
{
	public HttpData_ShopInfo() : base(true, true, true, 10.0f)
	{
		this.Init();
		return;
	}


	protected override void SetSpecificData()
	{
		this.GKKBDGHNDAL["api_name"] = "ShopInfo";
		return;
	}

}