using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraMove : MonoBehaviour
{
    //摄像机 看向的目标
    public Transform targetPlayer;

    private Vector3 pos;
    public float H = 10f;
    // Update is called once per frame
    void LateUpdate()
    {
        if (targetPlayer == null)
        {
            return;
        }
        //x,z和玩家一样 
        pos.x = targetPlayer.position.x;
        pos.z = targetPlayer.position.z;
        pos.y = H;//通过外部调整摄像机的高度
        this.transform.position = pos;

    }
}
