using static hive.Push;

namespace hive
{
    public class Push
    {
        public delegate void onRemotePush(ResultAPI NOOCCCJJMLB, RemotePush HDGJPFFKADE);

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
    }
}