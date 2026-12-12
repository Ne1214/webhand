using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class snareControl : MonoBehaviour
{
    public float speed = 5f;
    public Camera Cam;
    public GameObject[] target;
    private Color original_color;
    public GameObject udpReceive;
    private Transform _transform;
    private int lpose,rpose;
    void Start(){
        udpReceive=GameObject.Find("LoadPython");
        _transform=this.transform;
    }
    void Update()
    {
        string ldata1 = udpReceive.GetComponent<Socket_Sever>().ldata1;
        ldata1 = ldata1.Remove(0,1);
        string[] lpoints1 = ldata1.Split(',');
        int lpose =int.Parse(lpoints1[0*3+3]);

        string rdata1 = udpReceive.GetComponent<Socket_Sever>().rdata1;
        rdata1 = rdata1.Remove(0,1);
        // print(rdata1);
        string[] rpoints1 = rdata1.Split(',');
        // print(rpoints1[0]);
        for (int i = 0; i < 1; i++)
        {
            float x =-13-(((float.Parse(rpoints1[i * 3]))/100)/4);
            float y = ((float.Parse(rpoints1[i * 3 + 1])/100)/3)+38;
            // float z = ((float.Parse(rpoints1[i * 3 + 2])/10)-24);
            float z = ((float.Parse(rpoints1[i * 3 + 2])/15)-10);
            int rpose =int.Parse(rpoints1[i*3+3]);
            _transform.localPosition=new Vector3(x,y,z);
            if(lpose==9){   
                target[0].SetActive(true);
                target[1].SetActive(true);
                target[2].SetActive(true);
            }               
            // print( _transform.localPosition); 
        }
        // Vector3 mousePosition = Input.mousePosition;     
        // Vector3 mouseWorldPosition = Cam.ScreenToWorldPoint(new Vector3(mousePosition.x, mousePosition.y, 10f));      
        // Vector3 targetPosition = new Vector3(mouseWorldPosition.x, transform.position.y, mouseWorldPosition.y+17);   
        // transform.position = Vector3.Lerp(transform.position, targetPosition, speed * Time.deltaTime);
    }
    
        
        void OnTriggerEnter(Collider other)
    {
        
        if (other.gameObject.tag == "Polyp")
        {
            Debug.Log("Collision with target detected!");
            original_color = other.gameObject.GetComponent<Renderer>().material.color;
            other.gameObject.GetComponent<Renderer>().material.color = Color.yellow;

        }
    }
    void OnTriggerStay(Collider other)
    {
        if (other.gameObject.tag == "Polyp")
        { 
                other.gameObject.GetComponent<Renderer>().material.color = original_color;
                other.gameObject.SetActive(false);
        }
        // if (other.gameObject.tag == "Polyp")
        // {
        //     if (Input.GetMouseButtonDown(0))
        //     {
        //         other.gameObject.GetComponent<Renderer>().material.color = original_color;
        //         other.gameObject.SetActive(false);
        //     }
        // }
    }
    void OnTriggerExit(Collider other)
    {
        if (other.gameObject.tag == "Polyp")
        {
            other.gameObject.GetComponent<Renderer>().material.color = original_color;
        }
    }

}
