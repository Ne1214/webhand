using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class LargeIntestineClick : MonoBehaviour
{
    private float timer = 0.0f;
    private Renderer render;
    private Color original_color;
    public GameObject[] hiddenGamobj;
    public GameObject[] polyps;
    public GameObject large_intestine_group;
    public GameObject Exit_UI;
    public GameObject udpReceive;
    public GameObject contorl;
    public GameObject contorl1;
    void Start()
    {
        render = GetComponent<Renderer>();
        original_color = this.render.material.color;
        udpReceive=GameObject.Find("LoadPython");
        contorl=GameObject.Find("GameManger");
        contorl1=GameObject.Find("GameManger1");
    }
    void Update(){
        int pose=99;
        timer+=Time.deltaTime;
        string rdata1 = udpReceive.GetComponent<Socket_Sever>().rdata1;
        rdata1 = rdata1.Remove(0,1);
        // print(rdata1);
        string[] rpoints1 = rdata1.Split(',');
        int rpose=int.Parse(rpoints1[0 * 3 + 3]);

        string ldata1 = udpReceive.GetComponent<Socket_Sever>().ldata1;
        ldata1 = ldata1.Remove(0,1);
//-----------------------------------------------------------bug pose
        string[] lpoints1 = ldata1.Split(',');
        int lpose=int.Parse(lpoints1[0 * 3 + 3]);
            if(lpose==7){
                for (int i = 0; i < hiddenGamobj.Length; i++){
                        hiddenGamobj[i].SetActive(true);
                    }
                    large_intestine_group.SetActive(false);
                    pose=0;
            }
//------------------------------------------------------------
    }
    void OnTriggerEnter(Collider other)
        {
            render.material.color = Color.yellow;
        }
    void OnTriggerExit(Collider other)
        {
            render.material.color= original_color;
        }
    void OnTriggerStay(Collider other){
        for (int i = 0; i < hiddenGamobj.Length; i++)
        {
            hiddenGamobj[i].SetActive(false);
        }
        large_intestine_group.SetActive(true);
        contorl.SetActive(false);
        contorl1.SetActive(false);
            Exit_UI.SetActive(true);
        } 
    
    void OnMouseEnter()
    {
        render.material.color = Color.yellow;
    }
    void OnMouseOver()
    {
        if (Input.GetMouseButtonDown(0))
        {
            for(int i=0;i<hiddenGamobj.Length;i++)
            {
                hiddenGamobj[i].SetActive(false);
            }
            large_intestine_group.SetActive(true);
            Exit_UI.SetActive(true);
        }
    }
    void OnMouseExit()
    {
        render.material.color = original_color;
    }
    public void Exit_Button()
    {
        for (int i = 0; i < hiddenGamobj.Length; i++)
        {
            hiddenGamobj[i].SetActive(true);
        }
        large_intestine_group.SetActive(false);
        Exit_UI.SetActive(false);
        contorl.SetActive(true);
        contorl1.SetActive(true);
    }
    public void Reset_Button()
    {
        for(int i=0;i<polyps.Length;i++)
        {
            polyps[i].SetActive(true);
        }
    }
}
