using static hive.Push;

namespace hive
{
    public class Push
    {
        public delegate void onRemotePush(ResultAPI NOOCCCJJMLB, RemotePush HDGJPFFKADE);
        public delegate void onLocalPush(ResultAPI NOOCCCJJMLB, LocalPush FHCDDEEFOHP);
        public delegate void onPushSetting(ResultAPI NOOCCCJJMLB, PushSetting LEHJNPDKKOB);

        public static void getRemotePush(onRemotePush EDOCOAAIJMP)
        {
            ResultAPI dummy = new();
            dummy.code = ResultAPI.Code.Success;
            dummy.errorCode = ResultAPI.ErrorCode.SUCCESS;
            EDOCOAAIJMP(dummy, new());
        }

        public static void unregisterLocalPush(int KPNHJODGDBP)
        {

        }

        public static void registerLocalPush(LocalPush FHCDDEEFOHP, onLocalPush EDOCOAAIJMP)
        {
            ResultAPI dummy = new();
            dummy.code = ResultAPI.Code.Success;
            dummy.errorCode = ResultAPI.ErrorCode.SUCCESS;
            EDOCOAAIJMP(dummy, new());
        }
    }
}