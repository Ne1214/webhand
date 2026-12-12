using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;
public class ThingScripts : MonoBehaviourPunCallbacks
{
    public GameObject udpReceive;
    private Vector3 p;
    int pose;
    void Start(){
        p=transform.position;
        udpReceive=GameObject.Find("LoadPython");
    }
    void Update(){
        string ldata1 = udpReceive.GetComponent<Socket_Sever>().ldata1;
        try{
            if(ldata1.Length>0){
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
        }
        catch{
                print("no data");
            }        
    }
}
