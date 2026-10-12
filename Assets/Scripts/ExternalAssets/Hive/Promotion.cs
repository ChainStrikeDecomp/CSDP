using System;
using static hive.Promotion;

namespace hive
{
    public class Promotion
    {
        public delegate void onPromotionView(ResultAPI NOOCCCJJMLB, PromotionEventType PLILONFOCFF);
        public delegate void onAppInvitationData(ResultAPI NOOCCCJJMLB, object FGKKHENIPNA);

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

        internal static void getAppInvitationData(onAppInvitationData param)
        {
            ResultAPI dummy = new();
            dummy.code = ResultAPI.Code.Success;
            dummy.errorCode = ResultAPI.ErrorCode.SUCCESS;
            param(dummy, null);
        }

        // disabled intentionally for now.
        public static OfferwallState getOfferwallState()
        {
            return OfferwallState.DISABLED;
        }

        public static void showOfferwall(onPromotionView EDOCOAAIJMP)
        {
            ResultAPI dummy = new();
            dummy.code = ResultAPI.Code.Success;
            dummy.errorCode = ResultAPI.ErrorCode.SUCCESS;
            EDOCOAAIJMP(dummy, PromotionEventType.EXIT);
        }
    }
}