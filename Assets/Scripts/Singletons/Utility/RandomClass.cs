using System;

public class RandomClass : SingletonT<RandomClass>
{
    public Random EKPHGOBFGHH;
    public Random EKMBJMEIONP;
    public int INJKMNLFELG;

    public int GetRandomSeed_Battle()
    {
        return this.INJKMNLFELG;
    }

    public void SetRandomSeed_Battle(int IAAMHMIECDO)
    {
        Random this_00;
        this.INJKMNLFELG = IAAMHMIECDO;
        this_00 = new(IAAMHMIECDO);
        this.EKMBJMEIONP = this_00;
        return;
    }


    public int Random_BaseInt(int KPAAPOHHKEJ, int ONPGFEFNHOP, bool GJADKECKGFA)
    {
        Random pRVar2;

        if (GJADKECKGFA)
        {
            pRVar2 = this.EKMBJMEIONP;
        }
        else
        {
            pRVar2 = this.EKPHGOBFGHH;
        }

        return pRVar2.Next(KPAAPOHHKEJ, ONPGFEFNHOP);
    }

    public float Random_BaseFloat(float KPAAPOHHKEJ, float ONPGFEFNHOP, bool GJADKECKGFA)
    {
        int iVar1;
        int ONPGFEFNHOP_00;
        iVar1 = UnityEngine.Mathf.FloorToInt((KPAAPOHHKEJ) * (1000.0f));
        ONPGFEFNHOP_00 = UnityEngine.Mathf.FloorToInt((ONPGFEFNHOP) * (1000.0f));
        iVar1 = this.Random_BaseInt(iVar1, ONPGFEFNHOP_00, GJADKECKGFA);
        return (iVar1) * (0.001f);
    }

    public RandomClass()
    {
        Random pRVar1;
        pRVar1 = new();
        this.EKPHGOBFGHH = pRVar1;
        pRVar1 = new();
        this.EKMBJMEIONP = pRVar1;
        return;
    }

}