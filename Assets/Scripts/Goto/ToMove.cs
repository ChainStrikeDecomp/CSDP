using System;
using static UPSceneManager;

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

        public static bool IsRunning { get => _KJGFPCJKOAM_k__BackingField; }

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

        public static void Excute(Type OMFLOJFMKNO, bool IDKLHBJGALF, int IGAGNHKLIIK, int MCMPKOODPEA)
        {
            SceneType UVar2;
            ToMove pPVar4;
            UPSceneManager pUVar3;

            ToMove._KJGFPCJKOAM_k__BackingField = true;
            pPVar4 = ToMove.Instance;
            pPVar4.HAJFLIPGIGM.mValue2 = MCMPKOODPEA;
            pPVar4.HAJFLIPGIGM.mType = OMFLOJFMKNO;
            pPVar4.HAJFLIPGIGM.mValue1 = IGAGNHKLIIK;
            ToMove._HDPHDCOGCID_k__BackingField = IDKLHBJGALF;
            pUVar3 = UPSceneManager.Instance;
            if ((pUVar3) != (null))
            {
                UVar2 = pUVar3.CurrentSceneType;
                if ((UVar2) == (UPSceneManager.SceneType.Battle))
                {
                    pUVar3 = UPSceneManager.Instance;
                    pUVar3.ChangeScene(UPSceneManager.SceneType.Lobby, false, null);
                    return;
                }
                pUVar3 = UPSceneManager.Instance;
                if ((pUVar3) != (null))
                {
                    UVar2 = pUVar3.CurrentSceneType;
                    if ((UVar2) != (UPSceneManager.SceneType.Lobby))
                    {
                        return;
                    }
                    pUVar3 = UPSceneManager.Instance;
                    pUVar3.BeginFade(ToMove.TryExcute, 0.1f, false, GameDefine.ELOADING_DESCRIPTION_TYPE.NONE);
                    return;
                }
            }
        }

        private static void TryExcute()
        {
            throw new NotImplementedException();
        }
    }
}