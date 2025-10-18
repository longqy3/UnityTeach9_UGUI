using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class Le20 : MonoBehaviour, IDragHandler
{
    private Vector2 nowDir;



    void Start()
    {
        //  RetTransformUtility公共类 是一个RectTransform的辅助类
        //  主要用于进行一些坐标的转换等等操作
        //  其中对于我们目前来说最重要的函数是将屏幕空间上的点,转换成UI本地坐标下的点


        
    }
    public void OnDrag(PointerEventData eventData)
    {
        //  方法:
        //  RectTransformUtility.ScreenPointToLocalPointInRectangle
        //  参数一:相对父对象
        //  二:屏幕点
        //  三:摄像机
        //  四:最终得到的点
        //  主要作用是拖拽移动图标,可以直接实现摇杆功能
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            transform.parent as RectTransform,
            eventData.position,
            eventData.enterEventCamera,
            out nowDir
            );
        transform.localPosition = nowDir;
    }
}
