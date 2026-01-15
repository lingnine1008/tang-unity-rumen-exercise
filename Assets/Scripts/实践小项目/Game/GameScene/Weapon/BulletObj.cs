using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletObj : MonoBehaviour
{
    //移动速度
    public float moveSpeed = 50;
    //谁发射的我
    public TankBaseObj fatherObj;

    //特效对象
    public GameObject effobj;


    public void SetFather(TankBaseObj obj) //记录发射者 
    {
        fatherObj = obj;
    }


    // Start is called before the first frame update
    void Start()
    {
        

    }

    // Update is called once per frame
    void Update()
    {
        this.transform.Translate(Vector3.forward * moveSpeed * Time.deltaTime);
    }

    //触发监听函数
    //和别人碰撞触发时
    private void OnTriggerEnter(Collider other)
    {
        //子弹射击到除了cube 还有其他阵营的对象 也会爆炸

        if(other.CompareTag("Cube") ||
            other.CompareTag("Player")&&fatherObj.CompareTag("Monster") ||
            other.CompareTag("Monster")&&fatherObj.CompareTag("Player"))
        {
            //判断是否受伤
            //得到碰撞到的对象上 是否有坦克相关脚本  我们用里氏替换原则
            //通过父类去获取
            TankBaseObj obj = other.GetComponent<TankBaseObj>();
            if (obj != null)
            {
                obj.Wound(fatherObj);
            }


            if (effobj != null)
            {
                //创建爆炸特效
                GameObject eff = Instantiate(effobj, this.transform.position, this.transform.rotation);
                //改音效的音量和开启状态
                AudioSource audios = eff.GetComponent<AudioSource>();
                //设置大小
                audios.volume = GameDataMgr.Instance.musicData.soundValue;
                //设置是否开启
                audios.mute = !GameDataMgr.Instance.musicData.isOpenSound;
            } 
            Destroy(this.gameObject);
        }
        
     }


}
