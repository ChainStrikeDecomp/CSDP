namespace Patch
{
    public struct Enum
    {
        public enum State
        {
            Error = -1,
            Init = 0,
            Check = 1,
            Ready = 2,
            Download = 3,
            UpdateVersion = 4,
            CheckVoice = 5,
            PrepareGameData = 6,
            MakeInfo = 7,
            Complete = 8
        }
    }
}
