using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GamePanel : BasePanel<GamePanel>
{
    //获取控件  关联场景上的  控件对象  之后好控制
    public CustomGUILabel labScore; //分数
    public CustomGUILabel labTime; //时间
    public CustomGUIButton btnQuit; //退出按钮
    public CustomGUIButton btnSetting; //设置按钮
    public CustomGUITexture texHP; //血量图


    //用于记录玩家的当前分数
    [HideInInspector]
    public int nowScore = 0;
    
    //默认血条控件宽度为350
    public float hpW = 350;

    //用于记录玩家的游玩时间
    [HideInInspector]
    public float nowTime = 0f;


    // Start is called before the first frame update
    void Start()
    {
        //监听界面上的一些控件操作事件
        btnSetting.clickEvent += () =>
        {
            //目前没有设置面板  先空着

            //打开设置面板
            SettingPanel.Instance.ShowMe();

            //改变时间缩放值，进行时停
            Time.timeScale = 0;

        };

        btnQuit.clickEvent += () =>
        {
            //返回到游戏界面
            //弹出一个确认退出的选项
            QuitPanel.Instance.ShowMe();

            //同样时停
            Time.timeScale = 0;

        };

        //测试数据
       // AddScore(100);
       // UpdateHP(100,30);


    }

    // Update is called once per frame
    void Update()
    {
        //通过帧间隔时间来进行累加  比较准确
        nowTime += Time.deltaTime;

        //之后再进行时分秒的转换 
        //把秒数 转换成 时 分 秒
        int time = (int)nowTime;
        labTime.content.text = "";
        if (time / 3600 > 0)
        {
            labTime.content.text += time / 3600 + "时";
        }
        if (time % 3600 / 60 > 0 || labTime.content.text != "")
        {
            labTime.content.text += time % 3600 / 60 + "分";
        }
        labTime.content.text += time % 60 + "秒";

    }


    //提供给外部的加分方法
    public void AddScore(int score)
    {
        nowScore += score;

        labScore.content.text = nowScore.ToString(); 
    }

    //提供血条更新方式
    public void UpdateHP(int maxHP, int HP)
    {
        texHP.guiPos.width = (float) HP/maxHP * hpW;

    }
}
