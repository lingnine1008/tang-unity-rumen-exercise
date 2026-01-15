using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MonsterTower : TankBaseObj
{
    //自动旋转已经挂载脚本实现了 

    //间隔开火
    //应该有一个间隔时间
    public float fireOffsetTime = 1;
    //发射位置
    public Transform[] shootPos;
    //子弹预设体关联
    public GameObject bulletObj;

    //记录当前时间
    private float nowTime = 0;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //不停地累加时间 并记录下来
        nowTime += Time.deltaTime;
        //当超过开火时间时就开火
        if (nowTime > fireOffsetTime)
        {
            Fire();
            nowTime = 0;
        
        }

    }


    public override void Fire()
    {
        for (int i = 0; i < shootPos.Length; i++)
        {
            //实例化几个子弹
            GameObject obj = Instantiate(bulletObj, shootPos[i].position, shootPos[i].rotation);
            //设置子弹发射者
            BulletObj bullet = obj.GetComponent<BulletObj>();
            bullet.SetFather(this);

        
        }


    }

    public override void Wound(TankBaseObj other)
    {
        //什么也不写
        //让固定不动的炮台不会受伤 从而不会被摧毁
    }
}
