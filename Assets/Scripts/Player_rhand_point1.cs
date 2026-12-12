// using System.Collections;
// using System.Collections.Generic;
// using UnityEngine;
// using Photon.Pun;
// using UnityEngine.SceneManagement;
// public class Player_rhand_point1 : MonoBehaviour
// {
//     public GameObject udpReceive;
//     // private Renderer render;
//     // private float timer = 0.0f;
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
//         string rdata = udpReceive.GetComponent<LoadPython>().rdata2;
//         if(rdata==""){
//             _transform.localPosition=new Vector3(0,0,0);
//         }
//         else{
//             if(pv.IsMine){
//                 // timer+=Time.deltaTime;
//                 string rdata1 = udpReceive.GetComponent<LoadPython>().rdata2;
//                 rdata1 = rdata1.Remove(0,1);
//                 // print(rdata1);
//                 string[] rpoints1 = rdata1.Split(',');
//                 // print(rpoints1[0]);
//                 for (int i = 0; i < 1; i++)
//                 {
//                     float x =(50-(float.Parse(rpoints1[i * 3]))/10);
//                     float y = (float.Parse(rpoints1[i * 3 + 1])/10)-30;
//                     float z = (float.Parse(rpoints1[i * 3 + 2])/10)-3;
//                     int pose =int.Parse(rpoints1[i*3+3]);
//                     _transform.localPosition=new Vector3(x,y,z);
//                 }
//             }
//         }
//     }
//     // void OnTriggerEnter(Collider other)
//     //     {
//     //         render.material.color = Color.yellow;
//     //     }
//     //     void OnTriggerExit(Collider other)
//     //     {
//     //         render.material.color = original_color;
//     //     }
//     //     void OnTriggerStay(Collider other){
//     //         if(timer%2==0){
//     //             camera.SetActive(false);
//     //             large_intestine_group.SetActive(true);
//     //         // Exit_UI.SetActive(true);
//     //         }
//     //     } 
// }
