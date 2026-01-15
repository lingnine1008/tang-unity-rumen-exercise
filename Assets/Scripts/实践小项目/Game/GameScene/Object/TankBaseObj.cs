using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class TankBaseObj : MonoBehaviour
//利用面向对象思想 把基类变成抽象类 这样能在子类对抽象类进行继承 并单独改写使用
{
    //攻击力  防御力  最大及当前血量相关
    public int atk;
    public int def;
    public int maxHp; 
    public int hp;

    //移动 旋转速度相关 
    public float moveSpeed = 10;
    public float roundSpeed = 100;
    public float headRoundSpeed = 100;

    //所有坦克 都有炮台相关
    public Transform tankHead;


    //死亡特效 关联对应预设体 死亡的时候  动态创建出来 设置位置即可
    public GameObject deadEff;

    //public virtual void Fire()
    //{

    //}
    //这里就直接fire变成抽象类 方便子类继承改写使用
    public abstract void Fire();

    /// <summary>
    /// 我被别人攻击 造成我自己受伤的逻辑 
    /// </summary>
    /// <param name="other"></param>
    //受伤就不用抽象类 直接基类写出
    public virtual void Wound(TankBaseObj other)
    {
        int dmg = other.atk - this.def;
        if (dmg <= 0)
        {
            return;
        }
        //如果伤害大于0 就应该减血
        this.hp -= dmg;
        //再判断死亡与否
        if (this.hp <= 0)
        {
            this.hp = 0;
            this.Dead();
        }
    }

    //死亡行为 当自己血量<=0时，就应该触发死亡机制
    //
    public virtual void Dead()
    {
        //对象死亡 就是在场景中移除该对象
        Destroy(this.gameObject);

        //死亡的时候 所有的坦克对象都应该播放一个死亡特效
        if(deadEff != null)
        {
            //实例化对象  顺带一块把 位置和角度 都一起设置了
            GameObject effObj = Instantiate(deadEff,this.transform.position,this.transform.rotation);
            //关联 该特效对象上的 音效  并进行相关控制
            AudioSource audioSource = effObj.GetComponent<AudioSource>();
            //根据音乐数据 设置音效大小和是否播放
            //设置音效大小
            audioSource.volume = GameDataMgr.Instance.musicData.soundValue;
            //音效是否播放
            audioSource.mute = !GameDataMgr.Instance.musicData.isOpenSound;
            //避免没有勾选 Play on Awake
            audioSource.Play();
        }



    }     



}
