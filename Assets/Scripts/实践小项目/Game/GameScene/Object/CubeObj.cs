using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CubeObj : MonoBehaviour
{
    //申明一个奖励数组
    public GameObject[] rewardObjects;

    //死亡特效 预设体 关联
    public GameObject deadEff;
    private void OnTriggerEnter(Collider other)
    {
        //1.打到自己的子弹 应该销毁
        //直接把cube的tag改成cube就行  子弹代码逻辑即可实现

        //2.打到自己 应该处理  随机创建奖励的逻辑

        //随机一个数 来决定爆不爆出奖励
        int rangeInt = Random.Range(0,100);
        //50%的几率  创建一个奖励
        if(rangeInt < 50)
        {
            //随机创建一个 奖励预设体  在当前位置
            rangeInt = Random.Range(0,rewardObjects.Length);
            //放在当前箱子的位置
            Instantiate(rewardObjects[rangeInt],this.transform.position,this.transform.rotation);

        }
        //创建特效预设体
        GameObject effObj = Instantiate(deadEff,this.transform.position,this.transform.rotation);
        //控制音效
        AudioSource audios = effObj.GetComponent<AudioSource>();
        audios.volume = GameDataMgr.Instance.musicData.soundValue;
        audios.mute = !GameDataMgr.Instance.musicData.isOpenSound;

        Destroy(this.gameObject);
    }

}
