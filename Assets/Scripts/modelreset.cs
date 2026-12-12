using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class modelreset : MonoBehaviour
{
    public GameObject udpReceive;
    private Vector3 orign_trans;
    // Start is called before the first frame update
    void Start()
    {
        orign_trans = gameObject.transform.position;
        udpReceive=GameObject.Find("LoadPython");
    }

    // Update is called once per frame
    void Update()
    {
        string rdata1 = udpReceive.GetComponent<LoadPython>().rdata1;
        rdata1 = rdata1.Remove(0,1);
        // print(rdata1);
        string[] rpoints1 = rdata1.Split(',');

        string ldata1 = udpReceive.GetComponent<LoadPython>().ldata1 ;
        ldata1 = ldata1.Remove(0,1);
        string[] lpoints1 = ldata1.Split(',');
        int lpose=int.Parse(lpoints1[0*3+3]);
        int pose =int.Parse(rpoints1[0*3+3]);
        if(lpose==3&&pose==4){
            this.gameObject.transform.position = orign_trans;}
    }
}
