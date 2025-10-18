using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class Le19 : MonoBehaviour
{
    public EventTrigger et;
    void Start()
    {
        //  就是上一节课那些接口的集合,可以很方便的使用

        //  1.拖拽添加事件:要执行的逻辑挂载到Panel上,然后子控件添加EventTrigger组件,然后组件上关联Panel的方法

        //2.代码添加, 有点复杂
        //申明一个希望监听的事件对象
        EventTrigger.Entry entry = new EventTrigger.Entry();
        //申明事件的类型
        entry.eventID = EventTriggerType.PointerUp;
        //监听函数关联
        entry.callback.AddListener((data) =>
        {
            print("抬起");
        });
        //把申明好的 事件对象加入到 EventTrigger当中
        et.triggers.Add(entry);
    }

    void Update()
    {
        
    }
}
