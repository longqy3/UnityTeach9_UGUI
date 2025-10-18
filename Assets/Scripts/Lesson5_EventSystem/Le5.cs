using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Le5 : MonoBehaviour
{
    void Start()
    {
        //  EventSystem是事件系统,用于管理玩家的输入书剑并分发给各UI控件
        //  它是事件逻辑处理模块,所有的UI事件都通过EventSystem组件中轮询检测并做相应的执行
        //  它类似一个中转站,和许多模块一起共同协作

        /*Standa loneInput Module是独立输入模块
        它主要针对处理鼠标/键盘/控制器/触屏(新版Unity)的输入
        输入的事件通过EventSystem进行分发
        它依赖于EventSystem组件，他们两缺一不可*/
    }

    void Update()
    {
        
    }
}
