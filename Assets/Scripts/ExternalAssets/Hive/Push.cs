using System;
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
            EDOCOAAIJMP(AuthV4.GetDummyResponse(), new(false, false));
        }

        public static void unregisterLocalPush(int KPNHJODGDBP)
        {

        }

        public static void registerLocalPush(LocalPush FHCDDEEFOHP, onLocalPush EDOCOAAIJMP)
        {
            EDOCOAAIJMP(AuthV4.GetDummyResponse(), new());
        }

        public static void setRemotePush(RemotePush push, Action<ResultAPI, RemotePush> callback)
        {
            AuthV4.GenericNotSupported("Set Push Notifications", () => callback.Invoke(AuthV4.GetDummyResponse(), new(false, false)));
        }
    }
}