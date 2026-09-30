using Unity.Services.Core;

public class DecompDefine : SingletonT<DecompDefine>
{
    public string AuthUrl { get; set; }
    public string PromotionUrl { get; set; }
    public string ServiceUrl { get; set; }
    public string CdnUrl { get; set; }
    public string ReportUrl { get; set; }
    public string ChatWebUrl { get; set; }

    public string GetPromotionUrl(string endpoint)
    {
        if (!string.IsNullOrEmpty(PromotionUrl))
        {
            return $"{PromotionUrl}/{endpoint}";
        }
        return $"https://promotion.qpyou.cn/api/{endpoint}";
    }

    public string GetReportUrl()
    {
        if (!string.IsNullOrEmpty(ReportUrl))
        {
            return ReportUrl;
        }
        return "http://localhost:8080/reports/create";
    }
}