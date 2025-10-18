using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class GamePanel : MonoBehaviour
{
    public static GamePanel instance;

    public PlayerObject player;
    public Button btn;

    //  音效
    public Toggle togOn;
    public Toggle togOff;
    public ToggleGroup tg;
    public Slider slider;

    //  改名
    public Button btnChangeName;
    public Text textName;

    //  背包
    public Button btnBag;

    //  下拉列表控制光强
    public Dropdown ddChange;
    public Light light;

    //  蓄能
    public LongPress longPress;
    public Button btnPow;
    public Image imgRoot;
    public Image imgBk;
    private bool isDown = false;
    private float nowTime = 0;
    public int addSpeed = 100;
    public int hp = 10;

    //  拖拽移动
    public RectTransform imgJoy;
    public EventTrigger et;

    private void Awake()
    {
        instance = this;
    }
    void Start()
    {
        btn.onClick.AddListener(player.Fire);

        togOn.onValueChanged.AddListener(ChangeValue);
        togOff.onValueChanged.AddListener(ChangeValue);

        //  改名
        btnChangeName.onClick.AddListener(()  =>
        {
            ChangePanel.instance.gameObject.SetActive(true);
        });

        slider.value = MusicData.soundValue;
        slider.onValueChanged.AddListener((v) =>
        {
            MusicData.soundValue = v;
        });

        //  背包
        btnBag.onClick.AddListener(() =>
        {
            BagPanel.instance.gameObject.SetActive(true);
        });

        ddChange.onValueChanged.AddListener((index) =>
        {
            switch (index)
            {
                case 0:
                    light.transform.rotation = Quaternion.Euler(30f, -30f, 0);
                    break;
                case 1:
                    light.transform.rotation = Quaternion.Euler(190f, -30f, 0);
                    break;
            }
        });

        //  蓄能
        longPress.downEvent += BtnDown;
        longPress.upEvent += BtnUp;
        imgRoot.gameObject.SetActive(false);

        //  为摇杆注册事件
        //  开始拖拽
        EventTrigger.Entry entry = new EventTrigger.Entry();
        entry.eventID = EventTriggerType.Drag;
        entry.callback.AddListener(JoyDrag);
        et.triggers.Add(entry);
        //  结束拖拽
        entry = new EventTrigger.Entry();
        entry.eventID = EventTriggerType.EndDrag;
        entry.callback.AddListener(EndJoyDrag);
        et.triggers.Add(entry);
    }

    private void Update()
    {
        //  蓄能条的处理逻辑留给面板做
        if(isDown)
        {
            nowTime += Time.deltaTime;
            if(nowTime > 0.2f)
            {
                imgRoot.gameObject.SetActive(true);
                imgBk.rectTransform.sizeDelta += new Vector2(addSpeed * Time.deltaTime, 0);
                if(imgBk.rectTransform.sizeDelta.x >= 750)
                {
                    imgBk.rectTransform.sizeDelta = new Vector2(0, 50);
                    hp += 10;
                    Debug.Log("当前Hp是:" +  hp);
                }
            }
        }

        player.Move(imgJoy.anchoredPosition);
    }

    private void JoyDrag(BaseEventData data)
    {
        PointerEventData eventData = data as PointerEventData;
        //  delta是控件相对锚点的偏移量,所以可以直接用来作为位置的向量
        //imgJoy.position += new Vector3(eventData.delta.x, eventData.delta.y, 0);

        //  新的移动摇杆逻辑
        //  说是用起来的变化更直接一点,但感觉用起来都差不多
        Vector2 nowPos;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(imgJoy.parent as RectTransform,
            eventData.position,
            eventData.enterEventCamera,
            out nowPos);
        imgJoy.localPosition = nowPos;

        //  有专门的参数可以获得相对于锚点的距离
        if (imgJoy.anchoredPosition.magnitude > 170)
        {
            //  这个也是相对于锚点的方向向量
            //  感觉都很有用
            imgJoy.anchoredPosition = imgJoy.anchoredPosition.normalized * 170;
        }
    }

    private void EndJoyDrag(BaseEventData data)
    {
        //  松手回到中间
        imgJoy.anchoredPosition = Vector2.zero;
    }
    private void BtnDown()
    {
        isDown = true;
        nowTime = 0;
        imgBk.rectTransform.sizeDelta = new Vector2(0, 50);
    }
    
    private void BtnUp()
    {
        isDown = false;
        imgRoot.gameObject.SetActive(false);
    }

    private void ChangeValue(bool v)
    {
        foreach (Toggle item in tg.ActiveToggles())
        {
            if(item == togOn)
            {
                MusicData.soundIsOpen = true;
            }
            else if(item == togOff)
            {
                MusicData.soundIsOpen = false;
            }
        }
    }
}
