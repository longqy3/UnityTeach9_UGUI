using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ChangePanel : MonoBehaviour
{
    public static ChangePanel instance;

    public InputField input;
    public Button btnSure;

    private void Awake()
    {
        instance = this;
        //  开始隐藏
        gameObject.SetActive(false);
    }

    void Start()
    {
        btnSure.onClick.AddListener(() =>
        {
            GamePanel.instance.textName.text = input.text;
            gameObject.SetActive(false);
        });
    }

    void Update()
    {
        
    }
}
