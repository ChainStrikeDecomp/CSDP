using static GameDefine;
using System.Collections.Generic;
using System;
using UnityEngine;
using System.Linq;
using MiniJSON;

public class DeckInfo
{
    public void RemoveCharInSaveData(int AEFCJECGPCA)
    {
        bool bVar1;
        int iVar2;
        string pSVar3;
        AllSaveData OFLHNHKBCNO;
        UserInfo this_00;
        object obj;
        List<SaveSlot> this_01;
        int iVar4;
        int index;
        SaveData value;
        SaveSlot GVar5;
        SaveData GVar6;
        AllSaveData local_168;

        pSVar3 = LocalPlayerData.GetString(LocalPlayerData.Type.SLOT_BATCH_NORMAL);
        bVar1 = string.IsNullOrEmpty(pSVar3);
        if (!(bVar1))
        {
            OFLHNHKBCNO = JsonUtility.FromJson<GameDefine.AllSaveData>(pSVar3);
            value = GetMySaveData(OFLHNHKBCNO.mUserDatas);
            this_01 = value.mSlots;
            iVar4 = 0;
            while (true)
            {
                iVar2 = this_01.Count;
                if ((iVar2) <= (iVar4))
                {
                    break;
                }
                index = 0;
                while (true)
                {
                    GVar5 = this_01[iVar4];
                    iVar2 = GVar5.mArrangedChars.Count;
                    if ((iVar2) <= (index))
                    {
                        goto LAB_018c1cc0;
                    }
                    GVar5 = this_01[iVar4];
                    var local_168_1 = GVar5.mArrangedChars[index];
                    if ((local_168_1.mCharUid) == (AEFCJECGPCA))
                    {
                        break;
                    }
                    index = (index) + (1);
                }
                GVar5 = this_01[iVar4];
                GVar5.mArrangedChars.RemoveAt(index);
            LAB_018c1cc0:
                iVar4 = (iVar4) + (1);
            }
            iVar4 = 0;
            while (true)
            {
                iVar2 = OFLHNHKBCNO.mUserDatas.Count;
                if ((iVar2) <= (iVar4))
                {
                    break;
                }
                GVar6 = OFLHNHKBCNO.mUserDatas[iVar4];
                this_00 = UserInfo.Instance;
                var local_168_2 = this_00.UserInfoObj;
                if ((GVar6.mGameUid) == (local_168_2.mUserId))
                {
                    OFLHNHKBCNO.mUserDatas[iVar4] = value;
                }
                iVar4 = (iVar4) + (1);
            }
            local_168 = OFLHNHKBCNO;
            obj = local_168.ToString();
            pSVar3 = JsonUtility.ToJson(obj);
            LocalPlayerData.SetData_2(LocalPlayerData.Type.SLOT_BATCH_NORMAL, pSVar3);
        }
        return;
    }

    public GameDefine.SaveData GetMySaveData(List<SaveData> OFLHNHKBCNO)
    {
        int iVar1;
        UserInfo pUVar2;
        List<SaveSlot> this_00;
        int index;
        SaveData GVar3;
        SaveData item;
        UserInfoObj local_128;

        index = 0;
        while (true)
        {
            iVar1 = OFLHNHKBCNO.Count;
            if ((iVar1) <= (index))
            {
                pUVar2 = UserInfo.Instance;
                if ((pUVar2) != (null))
                {
                    local_128 = pUVar2.UserInfoObj;
                    this_00 = new();
                    GVar3.mSlots = this_00;
                    GVar3.mGameUid = local_128.mUserId;
                    if ((OFLHNHKBCNO) != (null))
                    {
                        item.mSlots = this_00;
                        item.mGameUid = local_128.mUserId;
                        OFLHNHKBCNO.Add(item);
                        return GVar3;
                    }
                }
            }
            GVar3 = OFLHNHKBCNO[index];
            pUVar2 = UserInfo.Instance;
            if ((pUVar2) == (null))
            {
                break;
            }
            local_128 = pUVar2.UserInfoObj;
            if ((GVar3.mGameUid) == (local_128.mUserId))
            {
                if ((OFLHNHKBCNO) != (null))
                {
                    GVar3 = OFLHNHKBCNO[index];
                    return GVar3;
                }
            }
            index = (index) + (1);
        }
        return new();
    }

    public List<GameDefine.ArrangedChar> Load(bool IGPDFGDPEKF)
    {
        bool bVar1;
        string value;
        List<ArrangedChar> pLVar2;
        AllSaveData OFLHNHKBCNO;
        SaveData MDDAJLPGJNB;

        value = LocalPlayerData.GetString(LocalPlayerData.Type.SLOT_BATCH_NORMAL);
        bVar1 = string.IsNullOrEmpty(value);
        if (bVar1)
        {
            pLVar2 = new();
            return pLVar2;
        }
        OFLHNHKBCNO = JsonUtility.FromJson<AllSaveData>(value);
        MDDAJLPGJNB = GetMySaveData(OFLHNHKBCNO.mUserDatas);
        if (IGPDFGDPEKF)
        {
            pLVar2 = this.GetLastSlot(MDDAJLPGJNB);
            return pLVar2;
        }
        pLVar2 = this.GetCurrentSlot(MDDAJLPGJNB);
        return pLVar2;
    }

    private List<ArrangedChar> GetCurrentSlot(SaveData MDDAJLPGJNB)
    {
        int iVar2;
        int iVar4;
        bool bVar8;
        int iVar9;
        int uVar10;
        GameInfo pGVar11;
        List<ArrangedChar> this_00;
        List<ArrangedChar> this_01;
        UserInfo pUVar12;
        bool uVar15;
        TableManager this_02;
        ArrangedChar item;
        List<SaveSlot> this_03;
        int iVar18;
        int iVar19;
        SaveSlot GVar20;
        NexusObj local_590;
        ArrangedChar local_3c0_1;
        CharacterObj local_3c0_2;
        FriendRepresentativeObj local_3c0_3;

        this_03 = MDDAJLPGJNB.mSlots;
        pGVar11 = GameInfo.Instance;
        var local_3c0 = pGVar11.CurrentStage;
        iVar19 = 0x98967e;
        if ((EditorGameOption._MLPPGBJPKGB_k__BackingField) == (false))
        {
            iVar19 = local_3c0.mSave_slot;
        }
        this_00 = new();
        iVar18 = 0;
        while (true)
        {
            iVar9 = this_03.Count;
            if ((iVar9) <= (iVar18))
            {
                break;
            }
            GVar20 = this_03[iVar18];
            if ((iVar19) == (GVar20.mSlotNum))
            {
                GVar20 = this_03[iVar18];
                this_00 = GVar20.mArrangedChars;
                break;
            }
            iVar18 = (iVar18) + (1);
        }
        this_01 = new();
        iVar19 = 0;
        do
        {
            uVar10 = this_00.Count;
            if ((uVar10) <= (iVar19))
            {
                bVar8 = IsInLeader(this_01);
                if (!(bVar8))
                {
                    SetLeader(this_01);
                }
                iVar18 = 0;
                iVar19 = 0;
                while (true)
                {
                    iVar9 = this_01.Count;
                    if ((iVar9) <= (iVar18))
                    {
                        break;
                    }
                    local_3c0_1 = this_01[iVar18];
                    iVar18 = (iVar18) + (1);
                    iVar19 = (iVar19) + (local_3c0_1.mIsNexus ? 0 : 1);
                }
                pGVar11 = GameInfo.Instance;
                if ((pGVar11) != (null))
                {
                    local_3c0 = pGVar11.CurrentStage;
                    if ((local_3c0.mUser_character) < (iVar19))
                    {
                        if ((EditorGameOption._MLPPGBJPKGB_k__BackingField) == (false))
                        {
                            this_01 = new();
                        }
                    }
                    return this_01;
                }
            }
            local_3c0_1 = this_00[iVar19];
            iVar9 = local_3c0_1.mCharUid;
            if ((local_3c0_1.mIsFriend) == (false))
            {
                if ((local_3c0_1.mIsNexus) != (false))
                {
                    pUVar12 = UserInfo.Instance;
                    local_590 = pUVar12.mNexusObj;
                    local_3c0_1.mNexusObj = local_590;
                    item = local_3c0_1;
                    this_01.Add(item);
                    iVar19 = (iVar19) + (1);
                    continue;
                }
                pUVar12 = UserInfo.Instance;
                bVar8 = pUVar12.HasChar(iVar9);
                if (bVar8)
                {
                    pUVar12 = UserInfo.Instance;
                    local_3c0_2 = pUVar12.GetCharObj(iVar9);
                    iVar2 = local_3c0_2.mUID;
                    iVar4 = local_3c0_2.mID;
                    this_02 = TableManager.Instance;
                    var local_4d8 = this_02.GetCharacterTable(iVar4);
                    if (local_4d8.mMaterial_type != EMATERIAL_TYPE.NORMAL)
                    {
                        iVar19 = (iVar19) + (1);
                        continue;
                    }
                    local_3c0_1.mCharObj = local_3c0_2;
                    local_3c0_1.mNexusObj = new();
                    local_3c0_1.mIsNexus = false;
                    local_3c0_1.mIsFriend = false;
                    item = local_3c0_1;
                    this_01.Add(item);
                    iVar19 = (iVar19) + (1);
                    continue;
                }
            }
            else
            {
                pUVar12 = UserInfo.Instance;
                local_3c0_3 = pUVar12.mFriendRepObj;
                uVar15 = local_3c0_3.Equals(new FriendRepresentativeObj());
                if (uVar15)
                {
                    iVar19 = (iVar19) + (1);
                    continue;
                }
                pUVar12 = UserInfo.Instance;
                local_3c0_3 = pUVar12.mFriendRepObj;
                var iVar17 = local_3c0_3.mCharObj.mID;
                var iVar14 = local_3c0_3.mCharObj.mUID;
                local_3c0_1.mCharObj = local_3c0_3.mCharObj;
                local_3c0_1.mNexusObj = new();
                local_3c0_1.mIsNexus = false;
                local_3c0_1.mIsFriend = true;
                item = local_3c0_1;
                this_01.Add(item);
            }
            iVar19 = (iVar19) + (1);
        } while (true);
    }

    public bool IsInLeader(List<ArrangedChar> AOKBDPHONBO)
    {
        int iVar1;
        int index;
        ArrangedChar GStack_148;

        index = 0;
        do
        {
            iVar1 = AOKBDPHONBO.Count;
            if ((iVar1) <= (index))
            {
                return false;
            }
            GStack_148 = AOKBDPHONBO[index];
            index = (index) + (1);
        } while ((GStack_148.mIsLeader) == (false));
        return true;
    }

    public void SetLeader(List<ArrangedChar> AOKBDPHONBO)
    {
        int iVar1;
        int index;

        index = 0;
        do
        {
            iVar1 = AOKBDPHONBO.Count;
            if ((iVar1) <= (index))
            {
                return;
            }
            var auStack_148 = AOKBDPHONBO[index];
            if (auStack_148.mIsFriend == (false))
            {
                auStack_148 = AOKBDPHONBO[index];
                if ((auStack_148.mIsNexus) == (false))
                {
                    var auStack_250 = AOKBDPHONBO[index];
                    var auStack_358 = auStack_250;
                    if ((AOKBDPHONBO) != (null))
                    {
                        auStack_148 = auStack_358;
                        auStack_148.mIsLeader = true;
                        AOKBDPHONBO[index] = auStack_148;
                        return;
                    }
                }
            }
            index = (index) + (1);
        } while (true);
    }


    private List<ArrangedChar> GetLastSlot(SaveData MDDAJLPGJNB)
    {
        throw new NotImplementedException();
    }

    public void AddNewChar(int AHJAPNIPEPO)
    {
        UserInfo this_00;
        string HHHAAPFAKPI;
        NewCharInfo local_108;
        UserInfoObj local_f8;

        this_00 = UserInfo.Instance;
        local_f8 = this_00.UserInfoObj;
        local_108.mNewChars = this_00.GetNewChars();
        local_108.mNewChars.Add(AHJAPNIPEPO);
        local_108.mGameUid = local_f8.mUserId;
        HHHAAPFAKPI = JsonUtility.ToJson(local_108);
        LocalPlayerData.SetData_2(LocalPlayerData.Type.NEW_CHAR, HHHAAPFAKPI);
        return;
    }

    public void AddNewEquip(int AHJAPNIPEPO)
    {
        UserInfo this_00;
        string HHHAAPFAKPI;
        NewEquipInfo local_108;
        UserInfoObj local_f8;

        this_00 = UserInfo.Instance;
        local_f8 = this_00.UserInfoObj;
        local_108.mNewEquips = this_00.GetNewEquips();
        local_108.mNewEquips.Add(AHJAPNIPEPO);
        local_108.mGameUid = local_f8.mUserId;
        HHHAAPFAKPI = JsonUtility.ToJson(local_108);
        LocalPlayerData.SetData_2(LocalPlayerData.Type.NEW_EQUIP, HHHAAPFAKPI);
        return;
    }

    public List<int> GetNewEquips()
    {
        bool bVar1;
        string value;
        UserInfo this_00;
        List<int> this_01;
        NewEquipInfo GVar2;
        UserInfoObj local_f8;

        value = LocalPlayerData.GetString(LocalPlayerData.Type.NEW_EQUIP);
        bVar1 = string.IsNullOrEmpty(value);
        if (!(bVar1))
        {
            GVar2 = JsonUtility.FromJson<NewEquipInfo>(value);
            this_00 = UserInfo.Instance;
            local_f8 = this_00.UserInfoObj;
            if ((GVar2.mGameUid) == (local_f8.mUserId))
            {
                return GVar2.mNewEquips;
            }
        }
        this_01 = new();
        return this_01;
    }

    public List<int> GetNewChars()
    {
        bool bVar1;
        string value;
        UserInfo this_00;
        List<int> this_01;
        NewCharInfo GVar2;
        UserInfoObj local_f8;

        value = LocalPlayerData.GetString(LocalPlayerData.Type.NEW_CHAR);
        bVar1 = string.IsNullOrEmpty(value);
        if (!(bVar1))
        {
            GVar2 = JsonUtility.FromJson<NewCharInfo>(value);
            this_00 = UserInfo.Instance;
            local_f8 = this_00.UserInfoObj;
            if ((GVar2.mGameUid) == (local_f8.mUserId))
            {
                return GVar2.mNewChars;
            }
        }
        this_01 = new();
        return this_01;
    }

    public void ClearAllNewChar()
    {
        LocalPlayerData.SetData_2(LocalPlayerData.Type.NEW_CHAR, string.Empty);
        return;
    }

    public void ClearAllNewEquip()
    {
        LocalPlayerData.SetData_2(LocalPlayerData.Type.NEW_EQUIP, string.Empty);
        return;
    }

    public void ClearAllNewCostume()
    {
        LocalPlayerData.SetData_2(LocalPlayerData.Type.NEW_COSTUME, string.Empty);
        return;
    }

    public void Save(List<ArrangedChar> AOKBDPHONBO)
    {
        bool bVar1;
        string pSVar2;
        AllSaveData this_00;
        AllSaveData this_01;
        SaveData MDDAJLPGJNB;

        pSVar2 = LocalPlayerData.GetString(LocalPlayerData.Type.SLOT_BATCH_NORMAL);
        bVar1 = string.IsNullOrEmpty(pSVar2);
        if (bVar1)
        {
            this_00.mUserDatas = new();
            this_01.mUserDatas = this_00.mUserDatas;
        }
        else
        {
            this_01 = JsonUtility.FromJson<AllSaveData>(pSVar2);
            this_00 = this_01;
        }
        MDDAJLPGJNB = GetMySaveData(this_00.mUserDatas);
        AddToSaveData(MDDAJLPGJNB, AOKBDPHONBO);
        pSVar2 = JsonUtility.ToJson(this_00);
        LocalPlayerData.SetData_2(LocalPlayerData.Type.SLOT_BATCH_NORMAL, pSVar2);
        return;
    }

    public void AddToSaveData(SaveData MDDAJLPGJNB, List<ArrangedChar> AOKBDPHONBO)
    {
        int uVar1;
        int iVar2;
        GameInfo this_00;
        List<SaveSlot> this_01;
        int index;
        SaveSlot GVar3;
        StageStr GStack_148;

        this_01 = MDDAJLPGJNB.mSlots;
        this_00 = GameInfo.Instance;
        GStack_148 = this_00.CurrentStage;
        index = 0;
        uVar1 = 0x98967e;
        if ((EditorGameOption._MLPPGBJPKGB_k__BackingField) == (false))
        {
            uVar1 = GStack_148.mSave_slot;
        }
        do
        {
            iVar2 = this_01.Count;
            if ((iVar2) <= (index))
            {
                GVar3.mSlotNum = uVar1;
                if ((this_01) != (null))
                {
                    GVar3.mArrangedChars = AOKBDPHONBO;
                    this_01.Add(GVar3);
                    return;
                }
            }
            GVar3 = this_01[index];
            if ((uVar1) == (GVar3.mSlotNum))
            {
                this_01.RemoveAt(index);
                GVar3.mSlotNum = uVar1;
                if ((this_01) != (null))
                {
                    GVar3.mArrangedChars = AOKBDPHONBO;
                    this_01.Add(GVar3);
                    return;
                }
            }
            index = (index) + (1);
        } while (true);
    }

    public bool IsInFriendAtSaveSlot()
    {
        int iVar1;
        string json;
        AllSaveData OFLHNHKBCNO;
        GameInfo this_00;
        List<ArrangedChar> this_01;
        List<SaveSlot> this_02;
        int iVar2;
        SaveData GVar3;
        SaveSlot GVar4;
        ArrangedChar GStack_158;

        json = LocalPlayerData.GetString(LocalPlayerData.Type.SLOT_BATCH_NORMAL);
        OFLHNHKBCNO = JsonUtility.FromJson<GameDefine.AllSaveData>(json);
        GVar3 = this.GetMySaveData(OFLHNHKBCNO.mUserDatas);
        this_02 = GVar3.mSlots;
        this_00 = GameInfo.Instance;
        var GStack_158_1 = this_00.CurrentStage;
        this_01 = new();
        iVar2 = 0;
        do
        {
            iVar1 = this_02.Count;
            if ((iVar1) <= (iVar2))
            {
                iVar2 = 0;
                do
                {
                    iVar1 = this_01.Count;
                    if ((iVar1) <= (iVar2))
                    {
                        return false;
                    }
                    GStack_158 = this_01[iVar2];
                    iVar2 = (iVar2) + (1);
                } while ((GStack_158.mIsFriend) == (false));
                return true;
            }
            GVar4 = this_02[iVar2];
            if ((GStack_158_1.mSave_slot) == (GVar4.mSlotNum))
            {
                GVar4 = this_02[iVar2];
                this_01 = GVar4.mArrangedChars;
                iVar2 = 0;
                do
                {
                    iVar1 = this_01.Count;
                    if ((iVar1) <= (iVar2))
                    {
                        return false;
                    }
                    GStack_158 = this_01[iVar2];
                    iVar2 = (iVar2) + (1);
                } while ((GStack_158.mIsFriend) == (false));
                return true;
            }
            iVar2 = (iVar2) + (1);
        } while (true);
    }

    public bool CheckNewChar(int AHJAPNIPEPO)
    {
        bool bVar1;
        List<int> this_00;
        UserInfo this_01;
        string HHHAAPFAKPI;
        List<int> pLStack_100;
        UserInfoObj local_f8;

        this_00 = this.GetNewChars();
        this_01 = UserInfo.Instance;
        local_f8 = this_01.UserInfoObj;
        bVar1 = this_00.Remove(AHJAPNIPEPO);
        var local_108 = local_f8.mUserId;
        pLStack_100 = this_00;
        HHHAAPFAKPI = JsonUtility.ToJson(new NewCharInfo() { mGameUid = local_108, mNewChars = pLStack_100 });
        LocalPlayerData.SetData_2(LocalPlayerData.Type.NEW_CHAR, HHHAAPFAKPI);
        return bVar1;
    }

    public void AddNewCostume(int AHJAPNIPEPO)
    {
        UserInfo this_00;
        string HHHAAPFAKPI;
        long local_108;
        List<int> pLStack_100;
        UserInfoObj local_f8;

        this_00 = UserInfo.Instance;
        local_f8 = this_00.UserInfoObj;
        pLStack_100 = this_00.GetNewCostumes();
        pLStack_100.Add(AHJAPNIPEPO);
        local_108 = local_f8.mUserId;
        var local_108_1 = new NewCostumeInfo()
        {
            mGameUid = local_108,
            mNewCostumes = pLStack_100
        };
        HHHAAPFAKPI = JsonUtility.ToJson(local_108_1);
        LocalPlayerData.SetData_2(LocalPlayerData.Type.NEW_COSTUME, HHHAAPFAKPI);
        return;
    }

    public List<int> GetNewCostumes()
    {
        bool bVar1;
        string value;
        UserInfo this_00;
        List<int> this_01;
        NewCostumeInfo GVar2;
        UserInfoObj local_f8;

        value = LocalPlayerData.GetString(LocalPlayerData.Type.NEW_COSTUME);
        bVar1 = string.IsNullOrEmpty(value);
        if (!(bVar1))
        {
            GVar2 = JsonUtility.FromJson<NewCostumeInfo>(value);
            this_00 = UserInfo.Instance;
            local_f8 = this_00.UserInfoObj;
            if ((GVar2.mGameUid) == (local_f8.mUserId))
            {
                return GVar2.mNewCostumes;
            }
        }
        this_01 = new();
        return this_01;
    }

    public bool CheckNewEquip(int AHJAPNIPEPO)
    {
        bool bVar1;
        List<int> this_00;
        UserInfo this_01;
        string HHHAAPFAKPI;
        long iStack_108;
        List<int> pLStack_100;
        UserInfoObj GStack_f8;

        this_00 = this.GetNewEquips();
        this_01 = UserInfo.Instance;
        GStack_f8 = this_01.UserInfoObj;
        bVar1 = this_00.Remove(AHJAPNIPEPO);
        iStack_108 = GStack_f8.mUserId;
        pLStack_100 = this_00;
        HHHAAPFAKPI = JsonUtility.ToJson(new NewEquipInfo() { mGameUid = iStack_108, mNewEquips = pLStack_100 });
        LocalPlayerData.SetData_2(LocalPlayerData.Type.NEW_EQUIP, HHHAAPFAKPI);
        return bVar1;
    }

    public bool CheckNewCostume(int AHJAPNIPEPO)
    {
        bool bVar1;
        List<int> this_00;
        UserInfo this_01;
        string HHHAAPFAKPI;
        List<int> pLStack_100;
        UserInfoObj GStack_f8;

        this_00 = this.GetNewCostumes();
        this_01 = UserInfo.Instance;
        GStack_f8 = this_01.UserInfoObj;
        bVar1 = this_00.Remove(AHJAPNIPEPO);
        var iStack_108 = GStack_f8.mUserId;
        pLStack_100 = this_00;
        HHHAAPFAKPI = JsonUtility.ToJson(new NewCostumeInfo() { mGameUid = iStack_108, mNewCostumes = pLStack_100 });
        LocalPlayerData.SetData_2(LocalPlayerData.Type.NEW_COSTUME, HHHAAPFAKPI);
        return bVar1;
    }
}