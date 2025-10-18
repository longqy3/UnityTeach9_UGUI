using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Le18 : MonoBehaviour
{
    void Start()
    {
        //  常用事件接口:
        //IPointerEnterHandler -OnPointerEnter -当指针进入对象时调用 （鼠标进入）
        //IPointerExitHandler －OnPointerExit－当指针退出对象时调用 （鼠标离开）
        //IPointerDownHandler-OnPointerDown -在对象上按下指针时调用 （按下）
        //IPointerUpHandler-OnPointerUp－松开指针时调用（在指针正在点击的游戏对象上调用）(抬起)
        //IPointerclickHandler-OnPointerclick－在同一对象上按下再松开指针时调用（点击）
        //IBeginDragHandler -OnBeginDrag-即将开始拖动时在拖动对象上调用（开始拖拽）
        //IDragHandler－OnDrag－发生拖动时在拖动对象上调用（拖拽中）
        //IEndDragHandler －OnEndDrag-拖动完成时在拖动对象上调用 （结束拖拽）

        //导航相关
        //IMoveHandler－OnMove－发生移动事件（上、下、左、右等）时调用
        //ISubmitHandler -OnSubmit -按下 Submit 按钮时调用
        //ICancelHandler -OnCancel -按下 Cancel 按钮时调用


        //  使用步骤:
        //  1.继承MonoBehaviour的脚本继承对应的事件接口,引用命名空间
        //  2.实现接口中的内容
        //  3.将该脚本挂载到想要监听自定义事件的UI控件上
        //  非常简单


        //  PointEventData参数的关键内容
        //  父类:BaseEventData
        //  painterId：鼠标左右中键点击鼠标的rD通过它可以判断右键点击
        //  position：当前指针位置（屏幕坐标系）
        //  pressPosition：按下的时候指针的位置
        //  delta：指针移动增量
        //  olickCount：连击次数
        //  elickTime：点击时间
        //  pressEventCamera最后一个onPointerPress按下事件关联的摄像机
        //  enterEvetnCamera：最后一个onPointerEnter进入事件关联的摄像机
    }

    void Update()
    {
        
    }
}
