using System;

namespace hive
{
    public class Promotion
    {
        public delegate void onPromotionView(ResultAPI NOOCCCJJMLB, PromotionEventType PLILONFOCFF);

        public static void showPromotion(PromotionType HCGJEKMIGLK, bool DFBBNBKAJEN, onPromotionView EDOCOAAIJMP)
        {
            ResultAPI dummy = new();
            dummy.code = ResultAPI.Code.Success;
            dummy.errorCode = ResultAPI.ErrorCode.SUCCESS;
            EDOCOAAIJMP(dummy, PromotionEventType.EXIT);
        }

        public static void showNativeReview()
        {
        }
    }
}