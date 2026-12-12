using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;
using UnityEngine.SceneManagement;
public class Test1 : MonoBehaviour
{
    public GameObject udpReceive;
    // private PhotonView _pv;
    public GameObject[] posesure1;
    public GameObject[] posesure2;

    void Start()
    {   
        // _pv=this.gameObject.GetComponent<PhotonView>();
        udpReceive=GameObject.Find("LoadPython");
        for(int i=0;i<2;i++){
            posesure1[i].SetActive(false);
            posesure2[i].SetActive(false);
            // posesure3[i].SetActive(false);
            // posesure4[i].SetActive(false);
        }

        // Display.displays[1]=camera_1;
        // Display.displays[2]=camera_2;
    }
    void Update(){
        // print("linkstart");

        string rdata1 = udpReceive.GetComponent<LoadPython>().rdata1;
        rdata1 = rdata1.Remove(0,1);
        // print(rdata1);

        string ldata1 = udpReceive.GetComponent<LoadPython>().ldata1;
        ldata1 = ldata1.Remove(0,1);;
        // print(ldata1);

        string[] rpoints1 = rdata1.Split(',');
        // print(rpoints1[0]);
        for (int i = 0; i < 1; i++)
        {
            print("OK");
            float x =(7-(float.Parse(rpoints1[i * 3]) / 100));
            float y = (float.Parse(rpoints1[i * 3 + 1]) / 100)-3;
            float z = float.Parse(rpoints1[i * 3 + 2]) / 100;
            int pose =int.Parse(rpoints1[i*3+3]);
            // posesure1[0].SetActive(false);
            // posesure1[1].SetActive(false);
            // posesure1[2].SetActive(false);
            for(int j=0;j<2;j++){
                if(j==2&&pose==5){
                    print("OK");
                    posesure1[j].SetActive(true);
                    // PhotonNetwork.Instantiate(posesure1[j],new Vector3(x,y,z),Quaternion.identity,0);
                    posesure1[j].transform.localPosition=new Vector3(x,y,z);
                }
                else if(j==0&&pose==0){
                    print("OK");
                    posesure1[j].SetActive(true);
                    posesure1[j].transform.localPosition=new Vector3(x,y+2,z);
                }
                else if(j==1&&pose==1){
                    print("OK");
                    posesure1[j].SetActive(true);
                    posesure1[j].transform.localPosition=new Vector3(x,y,z);
                }
                else{
                    posesure1[j].SetActive(false);
                    posesure1[j].transform.localPosition=new Vector3(0,0,0);
                }
            }
        }

        string[] lpoints1 = ldata1.Split(',');
        //print(lpoints1[0]);
        for (int i = 0; i < 1; i++)
        {
            float x = (7-(float.Parse(lpoints1[i * 3])/ 100));
            float y = (float.Parse(lpoints1[i * 3 + 1]) / 100)-3;
            float z = float.Parse(lpoints1[i * 3 + 2]) / 100;
            int pose=int.Parse(lpoints1[i * 3 + 3]);
            // l_pose1=pose;
            // posesure2[0].SetActive(false);
            // posesure2[1].SetActive(false);
            // posesure2[2].SetActive(false);
            for(int j=0;j<2;j++){
                if(j==2&&pose==5){
                    posesure2[j].SetActive(true);
                    posesure2[j].transform.localPosition=new Vector3(x,y,z);
                }
                else if(j==0&&pose==0){
                    posesure2[j].SetActive(true);
                    posesure2[j].transform.localPosition=new Vector3(x,y+2,z);
                }
                else if(j==1&&pose==1){
                    posesure2[j].SetActive(true);
                    posesure2[j].transform.localPosition=new Vector3(x,y,z);
                }
                else{
                    posesure2[j].SetActive(false);
                    posesure2[j].transform.localPosition=new Vector3(0,0,0);
                }
            }
        }
    }
}

