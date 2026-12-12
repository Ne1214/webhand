using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;
using UnityEngine.SceneManagement;
using System.Threading;
public class GameScripts : MonoBehaviour
{
    public GameObject udpReceive;
    public GameObject[] lhand;
    public GameObject[] rhand; 
    private PhotonView pv;
    // public Transform GameManger;
    // Start is called before the first frame update
    void Start()
    {
        pv=this.gameObject.GetComponent<PhotonView>();
        udpReceive=GameObject.Find("LoadPython");
        if(PhotonNetwork.CurrentRoom==null)
        {
            SceneManager.LoadScene("LobbyScene");
        }else{
                // Awake();
                initGame();
        }
        
    }
    void Update()
    {
        if(pv.IsMine){ 
            string ldata = udpReceive.GetComponent<Socket_Sever>().ldata1;
            if(ldata!="") {
                handchange();
            }          //if(PhotonNetwork.IsMasterClient)
        }
    }
    void initGame(){
        GameObject ch=new GameObject("GameScene");
        lhand[2]=PhotonNetwork.Instantiate("lpoint", new Vector3(0, 1, -8), Quaternion.Euler(135,180,-45));
        rhand[2]=PhotonNetwork.Instantiate("rpoint", new Vector3(0, 1, -8), Quaternion.Euler(-135,0,-45));
        lhand[1]=PhotonNetwork.Instantiate("lshow",new Vector3(0,1,-8),Quaternion.Euler(90,0,170));
        rhand[1]=PhotonNetwork.Instantiate("rshow",new Vector3(0,1,-8),Quaternion.Euler(-90,0,-10));      
        lhand[0]=PhotonNetwork.Instantiate("lcatch", new Vector3(0, 1, -8), Quaternion.Euler(0, 0, 90));
        rhand[0]=PhotonNetwork.Instantiate("rcatch", new Vector3(0, 1, -8), Quaternion.Euler(0, 180, 90));
        rhand[0].transform.SetParent(ch.transform);
        lhand[0].transform.SetParent(ch.transform);
        rhand[1].transform.SetParent(ch.transform);
        lhand[1].transform.SetParent(ch.transform);
        rhand[2].transform.SetParent(ch.transform);
        lhand[2].transform.SetParent(ch.transform);
        DontDestroyOnLoad(ch.transform);
    }
    // void Awake() {
    //     if (GameObject.Find("lhand") == null) {
        
    //     }
    // }
    void sendf(GameObject hand){
        hand.GetComponent<Renderer>().enabled = false;
        hand.GetComponent<Collider>().enabled = false;
    }
    void sendt(GameObject hand){
        hand.GetComponent<Renderer>().enabled = true;
        hand.GetComponent<Collider>().enabled = true;
    }
    void handchange(){
            // initGame();
            //print("error2");
            string ldata1 = udpReceive.GetComponent<Socket_Sever>().ldata1;
            string rdata1 = udpReceive.GetComponent<Socket_Sever>().rdata1;
            if(ldata1!=""&&rdata1!=""){
                ldata1 = ldata1.Remove(0,1);
                string[] lpoints1 = ldata1.Split(',');
                int lpose=int.Parse(lpoints1[0 * 3 + 3]);
                // print(lpose);
                switch(lpose){
                    case 0:
                        sendt(lhand[0]); 
                        sendf(lhand[1]);
                        sendf(lhand[2]);
                        break;
                    case 1:
                        sendf(lhand[0]);
                        sendf(lhand[1]);
                        sendt(lhand[2]);
                        break;
                    case 5:
                        sendt(lhand[1]);
                        sendf(lhand[0]);
                        sendf(lhand[2]);
                        break;
                    default:
                        sendf(lhand[0]);
                        sendf(lhand[1]);
                        sendf(lhand[2]);
                        break;
                }
                
                
                rdata1 = rdata1.Remove(0,1);
                
                string[] rpoints1 = rdata1.Split(',');
                int rpose=int.Parse(rpoints1[0 * 3 + 3]);
                switch(rpose){
                    case 0:
                        sendt(rhand[0]);
                        sendf(rhand[1]);
                        sendf(rhand[2]);
                        break;
                    case 1:
                        sendf(rhand[0]);
                        sendf(rhand[1]);
                        sendt(rhand[2]);
                        break;
                    case 5:
                        sendt(rhand[1]);
                        sendf(rhand[0]);
                        sendf(rhand[2]);
                        break;
                    default:
                        sendf(rhand[0]);
                        sendf(rhand[1]);
                        sendf(rhand[2]);
                        break;
            }
        }
    }
}


