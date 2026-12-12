using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class cardoor1 : MonoBehaviour
{
    public GameObject udpReceive;
    bool doorstate=true;
    private Vector3 p;
    int pose;
    // Start is called before the first frame update
    void Start()
    {   
        p=transform.position;
        udpReceive=GameObject.Find("LoadPython");
    }

    // Update is called once per frame
    void Update()
    {
        string ldata1 = udpReceive.GetComponent<Socket_Sever>().ldata1;
        ldata1 = ldata1.Remove(0,1);
        string[] lpoints1 = ldata1.Split(',');
        //print(lpoints1[0]);
        for (int i = 0; i < 1; i++)
        {
            pose=int.Parse(lpoints1[0 * 3 + 3]);
        }
        if(pose==9){
            transform.position=p;
            transform.localEulerAngles = new Vector3(0, 0, 0);
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if (doorstate)
        {
            if(pose==1){
                transform.localEulerAngles = new Vector3(0, -60, 0);
                doorstate=false;
            }
        }
        else{
            if(pose==1){
                transform.localEulerAngles = new Vector3(0, 0, 0);
                doorstate=true;
            }
        }
    }
}

