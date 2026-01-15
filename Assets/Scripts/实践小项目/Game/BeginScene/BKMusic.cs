using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BKMusic : MonoBehaviour
{
    private static BKMusic instance;

    public static BKMusic Instance => instance;//两个静态 变成单例模式（？）

    private AudioSource audioSOurce;

    private void Awake()
    {
        instance = this;
        audioSOurce = this.GetComponent<AudioSource>();
        //初始化时，把大小和开关 根据数据 进行设置
        ChangeValue(GameDataMgr.Instance.musicData.bkValue);
        ChangeOpen(GameDataMgr.Instance.musicData.isOpenBK);
    }

   public void ChangeValue(float value) 
   {
        audioSOurce.volume = value;
   }

    public void ChangeOpen(bool isOpen)
    {
        //如果开启  就是不静音  
        //没有开启  就是静音
        audioSOurce.mute = !isOpen;
    }
}
