using System.Collections;
using System.Collections.Generic;
using UnityEditor.Rendering;
using UnityEngine;

public class PlayerObject : MonoBehaviour
{
    public AudioClip ac;

    //  移动相关
    public float moveSpeed = 10;
    public float rotateSpeed = 50;
    private Vector3 nowDir = Vector3.zero;
    void Start()
    {
        
    }

    private void Update()
    {
        if(nowDir != Vector3.zero)
        {
            transform.Translate(Vector3.forward * Time.deltaTime * moveSpeed);
            transform.rotation = Quaternion.Lerp(transform.rotation, Quaternion.LookRotation(nowDir), rotateSpeed * Time.deltaTime);
        }
    }

    public void Move(Vector2 dir)
    {
        nowDir.x = dir.x;
        nowDir.y = 0;
        nowDir.z = dir.y;
    }

    public void Fire()
    {
        if (MusicData.soundIsOpen)
        {
            AudioSource audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.clip = ac;
            audioSource.Play();
            //  设置音效大小
            audioSource.volume = MusicData.soundValue;


            Destroy(audioSource, 0.8f);

        }
        Instantiate(Resources.Load<GameObject>("Bullet"), transform.position, transform.rotation);
    }
}
