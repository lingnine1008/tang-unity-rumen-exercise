using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class QuitPanel : BasePanel<QuitPanel>
{
    public CustomGUIButton btnQuit;
    public CustomGUIButton btnGoOn;
    public CustomGUIButton btnClose;
    // Start is called before the first frame update
    void Start()
    {
        btnQuit.clickEvent += () =>
        {
            //回到主界面
            SceneManager.LoadScene("BeginScene");
        };

        //继续游戏和 close 都是关闭当前面板
        btnGoOn.clickEvent += () =>
        {
            HideMe();

        };
        btnClose.clickEvent += () =>
        {
            HideMe(); 

        };

        //别忘了这步！
        //一开始就隐藏自己
        HideMe();
    }

    public override void HideMe()
    {
        base.HideMe();
        Time.timeScale = 1;
    }
}
