// using System.Collections;
// using System.Collections.Generic;
// using UnityEngine;
// using Photon.Pun;
// using UnityEngine.SceneManagement;
// public class Player_lhand_point1 : MonoBehaviour
// {
//     // private Renderer render;
//     public GameObject udpReceive;
//     // private Color original_color;
//     private Transform _transform;
//     // public GameObject camera;
//     // public GameObject large_intestine_group;
//     // Start is called before the first frame update
//     private PhotonView pv;
//     void Start()
//     {   
//         // large_intestine_group=GameObject.Find("large intestine_group");
//         // render = GetComponent<Renderer>();
//         // original_color = this.render.material.color;
//         // camera=GameObject.Find("Camera");
//         udpReceive=GameObject.Find("LoadPython");
//         _transform=this.transform;
//         pv=this.gameObject.GetComponent<PhotonView>();
//     }

//     // Update is called once per frame
//     void Update()
//     {   
//         string ldata = udpReceive.GetComponent<LoadPython>().ldata2;
//         if(ldata==""){
//             _transform.localPosition = new Vector3(0,0,0);
//         }
//         else{
//             if(pv.IsMine){
//                 string ldata1 = udpReceive.GetComponent<LoadPython>().ldata2;
//                 ldata1 = ldata1.Remove(0,1);

//                 string[] lpoints1 = ldata1.Split(',');
//                 //print(lpoints1[0]);
//                 for (int i = 0; i < 1; i++)
//                 {
//                     float x = (60-(float.Parse(lpoints1[i * 3]))/10);
//                     float y = (float.Parse(lpoints1[i * 3 + 1])/10)-30;
//                     float z = (float.Parse(lpoints1[i * 3 + 2])/10)-3;
//                     // Debug.Log(x);
//                     _transform.localPosition=new Vector3(x,y,z);
//                 }
//             }
//         }
//     }
    
// }
