// using System.Collections;
// using System.Collections.Generic;
// using UnityEngine;
// using Photon.Pun;

// public class Player_lhand_catch1 : MonoBehaviour
// {
//     // Start is called before the first frame update
//     public GameObject udpReceive;
//     public GameObject camera1control;
//     public GameObject camera2control;
//     public Transform cameraway1;
//     public Transform cameraway2;
//     public Transform _transform;
//     private PhotonView pv;
//     private float rotate_x = 0;
//     private float rotate_y = 0;
//     private float rotate_z = 0;
//     private int stable1,stable2;

//     // Start is called before the first frame update
//     void Start()
//     {
//         camera1control=GameObject.Find("Camera");
//         camera2control=GameObject.Find("Camera(back)");
//         cameraway1=transform.Find("Camera");
//         cameraway2=transform.Find("Camera(back)");
//         udpReceive=GameObject.Find("LoadPython");
//         _transform=this.transform;
//         pv=this.gameObject.GetComponent<PhotonView>();
//     }

//     // Update is called once per frame
//     void Update()
//     {
//         string ldata = udpReceive.GetComponent<LoadPython>().ldata2;
//         if(ldata==""){
//             _transform.localPosition=new Vector3(0,0,0);
//         }
//         else{
//             if(pv.IsMine){
//                 string ldata1 = udpReceive.GetComponent<LoadPython>().ldata2;
//                 if(camera1control.activeSelf==true)
//                     stable1=camera1control.GetComponent<zoomControler>().stable;
//                 if(camera2control.activeSelf==true)
//                     stable2=camera2control.GetComponent<zoomControler>().stable;
//                 ldata1 = ldata1.Remove(0,1);
//                 string[] lpoints1 = ldata1.Split(',');
//                 //print(lpoints1[0]);
//                 for (int i = 0; i < 1; i++)
//                 {
//                     float x = (60-(float.Parse(lpoints1[i * 3]))/10);
//                     float y = (float.Parse(lpoints1[i * 3 + 1])/10)-30;
//                     float z = (float.Parse(lpoints1[i * 3 + 2])/10)-5;
//                     _transform.localPosition=new Vector3(x,y,z);
//                     if(stable1==1||stable2==1){
//                     var rotateway1=Quaternion.Euler(camera1control.transform.rotation.x,camera1control.transform.rotation.y,camera1control.transform.rotation.z+90);
//                     _transform.rotation=rotateway1;
//                     }
//                     if(stable1==2||stable2==2){
//                     var rotateway2=Quaternion.Euler(camera2control.transform.rotation.x,camera2control.transform.rotation.y,camera2control.transform.rotation.z+90);
//                     _transform.rotation=rotateway2;
//                     }
//                 }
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
