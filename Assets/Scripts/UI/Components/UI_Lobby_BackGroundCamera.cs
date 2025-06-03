using UnityEngine;

public class UI_Lobby_BackGroundCamera : MonoBehaviour
{
    public Camera camera_3d;
    public Camera copy_camera;
    public UI_Lobby_BackGroundCameraScroll.DragEffect mCameraDragEffect;
    public float mCameraScrollRate;
    public float mCameraMomentumRate;

    public void Start()
    {
        Update();
    }

    public void Update()
    {
        Camera this_00;
        float fVar1;
        float fVar2;

        fVar1 = this.camera_3d.fieldOfView;
        fVar2 = this.copy_camera.fieldOfView;
        if ((fVar1) == (fVar2))
        {
            return;
        }
        this_00 = this.camera_3d;
        fVar1 = this.copy_camera.fieldOfView;
        this_00.fieldOfView = fVar1;
        return;
    }
}