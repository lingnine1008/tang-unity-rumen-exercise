using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// 这个是游戏数据 是一个单例模式对象
/// </summary>
public class GameDataMgr
{
    private static GameDataMgr instance = new GameDataMgr();
    public static GameDataMgr Instance { get => instance; }

    //音乐数据对象
    public MusicData musicData;
    //排行榜数据对象
    public RankList rankData;

    public GameDataMgr() //通过构造函数初始化数据
    {
        //将存储的音乐数据加载到内存中
        musicData = PlayerPrefsDataMgr.Instance.LoadData(typeof(MusicData), "Music") as MusicData;
        //但是如果第一次进入游戏  没有音效数据  那么所有的数据要么是false 要么是0
        if (!musicData.notFirst) //判断 如果为！（false）
        {
            musicData.notFirst = true;
            musicData.isOpenBK = true;
            musicData.isOpenSound = true;
            musicData.bkValue = 1;
            musicData.soundValue = 1;
            PlayerPrefsDataMgr.Instance.SaveData(musicData, "Music");


        }

        //初始化  读取  排行榜数据
        rankData = PlayerPrefsDataMgr.Instance.LoadData(typeof(RankList), "Rank") as RankList;

    }


    //提供一些api给外部  方便数据的改变存储

    //提供一个 在排行榜中添加数据的方法
    public void AddRankInfo(string name, int score, float time)
    {
        rankData.list.Add(new RankInfo(name, score, time));
        //排序
        rankData.list.Sort((a,b) => a.time < b.time ? -1 : 1);
        //排序过后，移除10条以外的数据
        for(int i= rankData.list.Count -1;i>=10;i--)
        {
            rankData.list.RemoveAt(i);
        }
        //存储
        PlayerPrefsDataMgr.Instance.SaveData(rankData,"Rank");
    }

    //开启或者关闭音乐
    public void OpenOrCloseBK(bool isOpen)
    {
        musicData.isOpenBK = isOpen;

        //在这里控制场景上的背景音乐的开关
        BKMusic.Instance.ChangeOpen(isOpen);

        //存储改变后的数据
        PlayerPrefsDataMgr.Instance.SaveData(musicData, "Music");

    }

    //开启或者关闭音效
    public void OpenOrCloseSound(bool isOpen)
    {
        musicData.isOpenSound = isOpen;
        //存储改变后的数据
        PlayerPrefsDataMgr.Instance.SaveData(musicData, "Music");

    }

    //改变背景音乐音量
    public void ChangeBKValue(float value)
    {
        musicData.bkValue = value;

        //在这里控制场景上的背景音乐大小
        BKMusic.Instance.ChangeValue(value);


        //存储改变后的数据
        PlayerPrefsDataMgr.Instance.SaveData(musicData, "Music");


    }
    //改变音效音量
    public void ChangeSoundValue(float value)
    {
        musicData.soundValue = value;
        //存储改变后的数据
        PlayerPrefsDataMgr.Instance.SaveData(musicData, "Music");

    }
}
