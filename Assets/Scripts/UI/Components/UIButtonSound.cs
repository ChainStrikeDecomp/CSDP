using UnityEngine;

public class UIButtonSound : MonoBehaviour
{
    public string mSoundTableID;

    public void OnClick()
    {
        SoundHelper.Play(this.mSoundTableID, 0.0f);
        return;
    }
}