// using System.Collections;
// using System.Collections.Generic;
// using UnityEngine;
// using Photon.Pun;
// public class Player_rhand_catch1 : MonoBehaviour
// {
//     public GameObject udpReceive;
//     private Transform _transform;
//     private PhotonView pv;
//     // Start is called before the first frame update
//     void Start()
//     {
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
//                 string rdata1 = udpReceive.GetComponent<LoadPython>().rdata2;
//                 rdata1 = rdata1.Remove(0,1);
//                 // print(rdata1);

//                 string[] rpoints1 = rdata1.Split(',');
//                 // print(rpoints1[0]);
//                 for (int i = 0; i < 1; i++)
//                 {
//                     float x =(50-(float.Parse(rpoints1[i * 3]))/10);
//                     float y = (float.Parse(rpoints1[i * 3 + 1])/10)-30;
//                     float z = (float.Parse(rpoints1[i * 3 + 2])/10)-5;
//                     _transform.localPosition=new Vector3(x,y,z);
//                 }
//                 //Vector3 worldCenter = _.transform.TransformPoint(_);
//                 // Model.transform.position = worldCenter;
//                 //print("point: "+worldCenter);
//             }
//         }
//     }
//     private void OnTriggerStay(Collider other){
//             pv.RequestOwnership();
//             // 將滑鼠位置轉換為世界座標
//             Vector3 worldPosition = Camera.main.ScreenToWorldPoint(_transform.localPosition);
//             // 更新物件位置
//             other.transform.localPosition=worldPosition;
//     }
// }
