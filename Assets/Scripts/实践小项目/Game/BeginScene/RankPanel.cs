using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RankPanel : BasePanel<RankPanel>
{
    //关联public 的 控件对象
    public CustomGUIButton btnClose;
    //因为排行榜上要拖拽的话 信息很多 所以选择另外一种方式 通过代码找
    //公共的直接拖拽  私有的需要初始化 
    private List<CustomGUILabel> labPM = new List<CustomGUILabel>();
    private List<CustomGUILabel> labName = new List<CustomGUILabel>();
    private List<CustomGUILabel> labScore = new List<CustomGUILabel>();
    private List<CustomGUILabel> labTime = new List<CustomGUILabel>();

    // Start is called before the first frame update
    void Start()
    {
        for (int i = 1; i <= 10; i++)
        {
            //比较讨巧的找法
            labPM.Add(this.transform.Find("PM/labPM" + i).GetComponent<CustomGUILabel>());
            labName.Add(this.transform.Find("Name/labName" + i).GetComponent<CustomGUILabel>());
            labScore.Add(this.transform.Find("Score/labScore" + i).GetComponent<CustomGUILabel>());
            labTime.Add(this.transform.Find("Time/labTime" + i).GetComponent<CustomGUILabel>());

        } 


        btnClose.clickEvent += () => 
        {
            HideMe();
            BeginPanel.Instance.ShowMe();
        };

        GameDataMgr.Instance.AddRankInfo("测试数据",100,8432);
        //UpdatePanelInfo();

        HideMe();
    }

      public override void ShowMe()
      {
            base.ShowMe();
            UpdatePanelInfo();
      }

       public void UpdatePanelInfo()
     {
        //根据排行榜数据 更新面板
        //获取 GameObjectMgr 中的 排行榜列表  用于在这里更新
        List<RankInfo> list = GameDataMgr.Instance.rankData.list;

        for(int i=0;i<list.Count;i++)
        {
            //名字
            labName[i].content.text = list[i].name;
            //分数
            labScore[i].content.text = list[i].score.ToString();

            //时间 存储的单位是s
            //把秒数 转换成 时 分 秒
            int time = (int)list[i].time;
            labTime[i].content.text = "";
            //得到 几个小时
            // 8432s 
            // 8432 / 3600 = 2  时
            //8432 - 2*3600 = 1232
            //1232 / 60 = 20 分
            //1232 - 20*60 = 32 秒
            if (time / 3600 > 0)
            {
                labTime[i].content.text += time / 3600 + "时";
            }
            if(time % 3600 / 60 > 0 || labTime[i].content.text != "")
            {
                labTime[i].content.text += time % 3600 / 60 + "分";
            }
            labTime[i].content.text += time % 60 + "秒";
            

        }

     }


 }


    

