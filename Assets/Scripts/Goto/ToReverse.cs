using System;

namespace Goto
{
    public class ToReverse : SingletonT<ToReverse>
    {
        private Goto.Type JFNGPHLLBLD;
        private Goto.Type AJIOGNNPGFB;
        private object MBGDGCPMPCG;
        private object CJJBNGNGBBM;
        private bool GFIPGJGPHMN;
        private int CPGIPDHKKKG;
        private int IKLMOHDBMEA;
        private bool _KJGFPCJKOAM_k__BackingField;
        private bool _LEPDFMDEALJ_k__BackingField;

        public static bool ReverseToBeginnig()
        {
            bool bVar1;
            ToReverse pAVar2;
            UPSceneManager this_01;

            pAVar2 = ToReverse.Instance;
            if ((pAVar2.AJIOGNNPGFB) == Goto.Type.MAX)
            {
                bVar1 = false;
            }
            else
            {
                this_01 = UPSceneManager.Instance;
                this_01.BeginFade(ToReverse_c__ReverseToBeginnig_b__17_0, 0.1f, false, GameDefine.ELOADING_DESCRIPTION_TYPE.NONE);
                bVar1 = true;
            }
            return bVar1;
        }

        private static void ToReverse_c__ReverseToBeginnig_b__17_0()
        {
            throw new NotImplementedException();
        }
    }
}