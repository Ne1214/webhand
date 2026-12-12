using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;
using UnityEngine.SceneManagement;
using System;
public class Player_lhand_show : MonoBehaviour
{
    public GameObject udpReceive;
    public GameObject posesure;
    private Transform _transform;
    private PhotonView pv;
    void Start()
    {
        udpReceive = GameObject.Find("LoadPython");
        _transform = this.transform;
        pv = this.gameObject.GetComponent<PhotonView>();
    }

    void Update()
    {
        string ldata = udpReceive.GetComponent<Socket_Sever>().ldata1;
        if (ldata == "")
        {
            _transform.localPosition = new Vector3(0, 0, 0);
        }
        else
        {
            if (pv.IsMine)
            {
                string ldata1 = udpReceive.GetComponent<Socket_Sever>().ldata1;
                ldata1 = ldata1.Remove(0, 1);
                string[] lpoints1 = ldata1.Split(',');
                for (int i = 0; i < 1; i++)
                {
                    // float x = (60 - (float.Parse(lpoints1[i * 3])) / 10);
                    float x = ( (float.Parse(lpoints1[i * 3])-60) / 17)-25;
                    float y = (float.Parse(lpoints1[i * 3 + 1]) / 10) - 30;
                    float z = (float.Parse(lpoints1[i * 3 + 2]) / 10) - 5;
                    _transform.localPosition = new Vector3(x, y, z);
                }
            }
        }
    }
}
