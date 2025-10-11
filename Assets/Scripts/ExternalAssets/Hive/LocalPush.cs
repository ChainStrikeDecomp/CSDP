namespace hive
{
    public class LocalPush
    {
        public int noticeId;
        public string title;
        public string msg;
        public long after;
        public string bigmsg;
        public string ticker;
        public string type;
        public string icon;
        public string sound;
        public string active;
        public string broadcastAction;
        public int buckettype;
        public int bucketsize;
        public string bigpicture;
        public string icon_color;

        public LocalPush() { }

        public LocalPush(int BLKCABCKDDB, string AHFAENKFOJE, string MOBPMGIGFHI, long EPKGFILJLCC)
        {
            noticeId = BLKCABCKDDB;
            title = AHFAENKFOJE;
            msg = MOBPMGIGFHI;
            after = EPKGFILJLCC;
        }

        public string toString()
        {
            return $"notice={noticeId} title={title} msg={msg} after={after}";
        }
    }
}