using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SettingPanel : BasePanel<SettingPanel> 
{
    //声明成员变量 关联控件
    public CustomGUISlider sliderMusic;
    public CustomGUISlider sliderSound;

    public CustomGUIToggle togMusic;
    public CustomGUIToggle togSound;

    public CustomGUIButton btnClose;  
    // Start is called before the first frame update
    void Start()
    {
        //监听对应时间  处理逻辑
        
        //处理音乐的变化
        sliderMusic.changeValue += (value) => GameDataMgr.Instance.ChangeBKValue(value);

        //处理音效的变化
        sliderSound.changeValue += (value) => GameDataMgr.Instance.ChangeSoundValue(value);

        //处理音乐开关
        togMusic.changeValue += (value) => GameDataMgr.Instance.OpenOrCloseBK(value);

        //处理音效开关
        togSound.changeValue += (value) => GameDataMgr.Instance.OpenOrCloseSound(value);

        btnClose.clickEvent += () =>
        {
            HideMe();

            //多场景应用时的优化
            //判断当前所在的场景
            if(SceneManager.GetActiveScene().name == "BeginScene")
            {
                 //让开始面板重新显示出来
                 BeginPanel.Instance.ShowMe();

            }

          
        };


        HideMe();

    }

    public void UpdatePanelInfo()
    { 
        //面板上的信息 需要根据 音效数据 进行更新
        MusicData data = GameDataMgr.Instance.musicData;

        //设置面板内容
        sliderMusic.nowValue = data.bkValue;
        sliderSound.nowValue = data.soundValue;
        togMusic.isSel = data.isOpenBK;
        togSound.isSel = data.isOpenSound;


    }


    public override void ShowMe() //改写显示方法 
    {
        base.ShowMe();
        //每次显示面板时，顺便把面板上的信息更新
        UpdatePanelInfo();
    }

    public override void HideMe()
    {
        base.HideMe();
        Time.timeScale = 1;
    }

}
