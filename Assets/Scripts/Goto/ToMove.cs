using System;

namespace Goto
{
    public class ToMove : SingletonT<ToMove>
    {
        private ActionPack HAJFLIPGIGM;
        private static bool _KJGFPCJKOAM_k__BackingField;
        private static bool _FCJPNGBHKLG_k__BackingField;
        private static bool _MGABOHBFIAK_k__BackingField;
        private static bool _HDPHDCOGCID_k__BackingField;

        public struct ActionPack
        {
            public Type mType;
            public int mValue1;
            public int mValue2;
        }

        public static void Clear()
        {
            ToMove pPVar1;
            pPVar1 = ToMove.Instance;
            pPVar1.HAJFLIPGIGM.mValue2 = 0;
            pPVar1.HAJFLIPGIGM.mType = 0;
            pPVar1.HAJFLIPGIGM.mValue1 = 0;
            ToMove._MGABOHBFIAK_k__BackingField = false;
            ToMove._FCJPNGBHKLG_k__BackingField = false;
            return;
        }

        public static ActionPack GetData()
        {
            ToMove pPVar2;
            ActionPack pIVar3;

            if ((ToMove._HDPHDCOGCID_k__BackingField) == (false))
            {
                pPVar2 = ToMove.Instance;
                pIVar3 = pPVar2.HAJFLIPGIGM;
            }
            else
            {
                pPVar2 = ToMove.Instance;
                pIVar3 = pPVar2.HAJFLIPGIGM;
                ToMove.Clear();
            }
            return pIVar3;
        }


    }
}