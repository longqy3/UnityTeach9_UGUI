using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BagPanel : MonoBehaviour
{
    public static BagPanel instance;

    public ScrollRect svItems;
    public Button btnClose;

    private void Awake()
    {
        instance = this;
    }
    void Start()
    {
        //  第一步:动态创建格子,设置格子的位置
        for (int i = 0; i < 30; i++)
        {
            GameObject obj = Instantiate(Resources.Load<GameObject>("Item"));
            obj.transform.SetParent(svItems.content, false);
            obj.transform.localPosition = new Vector3(15, -15, 0) + new Vector3(i % 4 * 120, -i / 4 * 110, 0);
        }
        //  第二步:设置Content的大小
        svItems.content.sizeDelta = new Vector2(0, Mathf.CeilToInt(30 / 4f) * 110 + 20);

        btnClose.onClick.AddListener(() =>
        {
            gameObject.SetActive(false);
        });

        gameObject.SetActive(false);
    }

}
