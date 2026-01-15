using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerObj : TankBaseObj
{
    //记录当前装备的武器
    public WeaponObj nowWeapon;
    //武器父对象位置
    public Transform weaponPos;


    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //1.ws键 控制 前进后退
        //知识点
        //1.Transform位移
        //2.Input轴向输入检测  
        this.transform.Translate(Input.GetAxis("Vertical") * Vector3.forward * moveSpeed * Time.deltaTime);

        //2.ad键 控制 旋转
        //知识点
        //1.Transform旋转
        //2.Input 轴向输入检测
        this.transform.Rotate(Input.GetAxis("Horizontal") * Vector3.up * roundSpeed * Time.deltaTime);

        //3.鼠标左右移动 控制 炮台旋转
        //知识点
        //1.Transform旋转
        //2.Input 鼠标轴向输入检测
        tankHead.transform.Rotate(Input.GetAxis("Mouse X") * Vector3.up * headRoundSpeed * Time.deltaTime);


        //4.开火 
        //Input
        if(Input.GetMouseButtonDown(0))
        {
            Fire();
        }


    }

    public override void Fire()
    {
        if(nowWeapon != null)
        {
            nowWeapon.Fire(); 
        }

    }

    public override void Dead()
    {
        //这里不能执行父类的直接死亡  因为玩家坦克中 摄像机是它的子对象  如果执行父类死亡 会把摄像机间接移除了
        //base.Dead();
        //应该直接显示失败面板即可
        Time.timeScale = 0;
        LosePanel.Instance.ShowMe();
    }

    public override void Wound(TankBaseObj other)   //子类实现的独特行为
    {
        base.Wound(other);
        //更新主面板 血条
        GamePanel.Instance.UpdateHP(this.maxHp,this.hp);
    }

    /// <summary>
    /// 切换武器
    /// </summary>
    /// <param name="other"></param>
    public void ChangeWeapon(GameObject weapon)
    {
        if(nowWeapon != null)
        {
            Destroy(nowWeapon.gameObject);
            nowWeapon = null;
        }

        //切换武器
        //创建出武器  设置它的父对象 并且保证缩放没有什么问题
        //GameObject weaponObj = Instantiate(weapon,weaponPos.position,weaponPos.rotation);
        GameObject weaponObj = Instantiate(weapon, weaponPos,false);
        nowWeapon = weaponObj.GetComponent<WeaponObj>();
        //设置武器拥有者
        nowWeapon.SetFather(this);
    }
}

