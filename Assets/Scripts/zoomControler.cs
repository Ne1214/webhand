using System.Collections;
using System.Collections.Generic;
using UnityEngine.EventSystems;
using UnityEngine;
using UnityEngine.UI;
public class zoomControler : MonoBehaviour
{
    public float test;
    int r=0;
    float x=0.0f;
    float y=0.0f;
    float z=0.0f;
    float rx,ry,rz,lx,ly,lz;
    private string[] rpoints1;
    public GameObject Fix_point;
    public Transform fixed_X_Rotate_point;
    private float rotate_x = 0;
    private float rotate_y = 0;
    private float rotate_z = 0;
    private float posite_x = 0;
    private float posite_y = 0;
    private float posite_z = 0;
    private float waitTime = 2.0f;
    private float timer = 0.0f;
    public GameObject udpReceive;
    public int pose,lpose;
    public Camera cam;
    public GameObject camera1;
    public GameObject camera2;
    private float targetZoom;
    private float zoomFactor=3f;
    private Button right_button, left_button, front_button, back_button, left_45_button, right_45_button, left_135_button, right_135_button;
    private Button view_button;
    private Button Back_Button, Next_Button;
    private Slider Zoom_Slider, CameraX_Slider;
    private GameObject Cav;
    public GameObject[] GamObjList;
    private string[] ModelNames;
    private Text view;
    private string originalTag;
    private float previousValue;
    public GameObject Isopened;
    private float camX;
    public Sprite view_img, view_off_img;
    public int selectedOption = 0;
    private Text Model_Name;
    private Toggle Tog_1, Tog_2, Tog_3, Tog_4;
    [SerializeField] private float zoomLerpSpeed = 100;
    public float speed = 0.1f;
    public float rotateSpeed = 0.1f;
    public GameObject model, rightshell, leftshell;
    public int stable=1;
    void Start()
    {
        
        //udpReceive=GameObject.Find("GameManger");
        udpReceive=GameObject.Find("LoadPython");
        ModelNames = new string[] { "家具","車子","風力發電機","人體模型"};
        targetZoom = cam.orthographicSize;
        camX = cam.transform.position.x;
        Tog_1 = GameObject.Find("Tog_1").GetComponent<Toggle>();
        Tog_2 = GameObject.Find("Tog_2").GetComponent<Toggle>();
        Tog_3 = GameObject.Find("Tog_3").GetComponent<Toggle>();
        Tog_4 = GameObject.Find("Tog_4").GetComponent<Toggle>();
        Isopened = GameObject.Find("Isopened");
        Cav = GameObject.Find("Canvas");
        Back_Button= GameObject.Find("Back_Button").GetComponent<Button>();
        Next_Button = GameObject.Find("Next_Button").GetComponent<Button>();
        view_button = GameObject.Find("view_button").GetComponent<Button>();
        left_button = GameObject.Find("left_button").GetComponent<Button>();
        right_button = GameObject.Find("right_button").GetComponent<Button>();      
        front_button = GameObject.Find("front_button").GetComponent<Button>();
        back_button = GameObject.Find("back_button").GetComponent<Button>();
        left_45_button= GameObject.Find("left_45_button").GetComponent<Button>();
        right_45_button= GameObject.Find("right_45_button").GetComponent<Button>();
        left_135_button = GameObject.Find("left_135_button").GetComponent<Button>();
        right_135_button = GameObject.Find("right_135_button").GetComponent<Button>();
        Zoom_Slider = GameObject.Find("Zoom_Slider").GetComponent<Slider>();
        CameraX_Slider= GameObject.Find("CameraX_Slider").GetComponent<Slider>();
        view = GameObject.Find("view").GetComponent<Text>();
        Model_Name= GameObject.Find("Model_Name").GetComponent<Text>();
        left_button.onClick.AddListener(Left_view);
        right_button.onClick.AddListener(Right_view);
        front_button.onClick.AddListener(Front_view);
        back_button.onClick.AddListener(Back_view);
        right_45_button.onClick.AddListener(right_45_view);
        left_45_button.onClick.AddListener(left_45_view);
        right_135_button.onClick.AddListener(right_135_view);
        left_135_button.onClick.AddListener(left_135_view);
        view_button.onClick.AddListener(view_but);
        Back_Button.onClick.AddListener(BackOption);
        Next_Button.onClick.AddListener(NextOption);
        CameraX_Slider.onValueChanged.AddListener(ValueChangeCheck);
        previousValue = Zoom_Slider.value;
        originalTag = view.tag;
        CameraX_Slider.minValue = camX -20;
        CameraX_Slider.maxValue = camX + 20;
        Application.targetFrameRate = 60;
    }
    void Update()
    {   
        string rdata1 = udpReceive.GetComponent<Socket_Sever>().rdata1;
        string ldata1 = udpReceive.GetComponent<Socket_Sever>().ldata1 ;
        if(rdata1!=""&&ldata1!=""){
            // string rdata1 = udpReceive.GetComponent<LoadPython>().rdata1;
            rdata1 = rdata1.Remove(0,1);
            // print(rdata1);
            rpoints1 = rdata1.Split(',');
            
            ldata1 = ldata1.Remove(0,1);
            string[] lpoints1 = ldata1.Split(',');

            lpose=int.Parse(lpoints1[0*3+3]);
            pose =int.Parse(rpoints1[0*3+3]);

            rx =(70-(float.Parse(rpoints1[0 * 3]))/10);
            ry = (float.Parse(rpoints1[0* 3 + 1])/10)-30;
            rz=(float.Parse(rpoints1[0 * 3 + 2])/10)-3;

            lx = (70-(float.Parse(lpoints1[0 * 3]))/10);
            ly = (float.Parse(lpoints1[0 * 3 + 1])/10)-30;
            lz=(float.Parse(lpoints1[0 * 3 + 2])/10)-5;
            }

        if (Zoom_Slider.value == previousValue)
        {
            view.tag=originalTag;
        }
        else
        {
            view.tag = "False";
        }

        previousValue =Zoom_Slider.value;
        targetZoom -= zoomFactor;
        targetZoom = Mathf.Clamp(targetZoom, 1f, 100f);
        cam.orthographicSize = Mathf.Lerp(cam.orthographicSize, targetZoom*Zoom_Slider.value, Time.deltaTime*zoomLerpSpeed);   
        // print(r);
        if(r<1||stable==1){
            x=-11.6099997f;
            y=6.0000000f;
            z=-31.7999992f;
            // r++;
            }
        if(r<1||stable==2){
            x=-11.6099997f;
            y=6.0000000f;
            z=29.0000000f;
            // r++;
        }
        if(pose==1&&lpose==5){
            camera1.SetActive(true);
            camera2.SetActive(false);
            stable=1;
        }   
        if(pose==2&&lpose==5){
            camera2.SetActive(true);
            camera1.SetActive(false);
            stable=2;
        }
        if(pose==2&&lpose==2){  //視角角度旋轉
            switch(stable){
                case 1:
                    rotate_x=-(9*ry);
                    rotate_y=((9/2)*rx);
                    var rotate1=Quaternion.Euler(rotate_x+fixed_X_Rotate_point.rotation.x,rotate_y+fixed_X_Rotate_point.rotation.y,0);
                    transform.rotation=rotate1;
                    break;
                case 2:
                    rotate_x=-(9*ry);
                    rotate_y=((9/2)*rx);
                    var rotate2=Quaternion.Euler(rotate_x+fixed_X_Rotate_point.rotation.x,rotate_y+fixed_X_Rotate_point.rotation.y+90,0);
                    transform.rotation=rotate2;
                    break;
            }
        }     
        if(pose==4&&lpose==4){
            switch(stable){
                case 1:
                    posite_x=(rx);
                    posite_y=ry;
                    transform.position=new Vector3(posite_x-16,posite_y,rz-33);
                    break;
                case 2:
                    posite_x=-(rx);
                    posite_y=ry;
                    transform.position=new Vector3(posite_x-16,posite_y,rz+33);//+fixed_X_Rotate_point.position.y   +fixed_X_Rotate_point.position.x
                    break;
            }
        }
        if(pose==8){
            timer+=Time.deltaTime;
            if(timer>waitTime){
                timer-=waitTime;
                NextOption();
            }
        }
        if(pose==6){
            timer+=Time.deltaTime;
            if(timer>waitTime){
                timer-=waitTime;
                BackOption();
            }
        }
        if(pose==3){
            x=-11.6099997f;
            y=6.0000000f;
            z=-31.7999992f;
            transform.position =new Vector3(x,y,z);
            transform.rotation = Quaternion.Euler(0,0,0);
        }
        if(pose==7){
            if(rdata1!=null){
                float slop=float.Parse(rpoints1[0*3+4]); 
                if(slop>60){
                    transform.position += transform.forward * 1;
                    pose=99;
                }
                else{
                    transform.position -= transform.forward * 1;
                    pose=99;
                }
            }
        }
    }
    void Left_view()
    {
        for(int i=0;i<GamObjList.Length;i++)
        {
            GamObjList[i].transform.rotation= Quaternion.Euler(0, -90, 0);
        }
        Isopened.transform.rotation = Quaternion.Euler(0, -90, 0);
        view.tag = "Left";
        view.text = "左視";
        originalTag = view.tag;
    }
    void Right_view()
    {
        for (int i = 0; i < GamObjList.Length; i++)
        {
            GamObjList[i].transform.rotation = Quaternion.Euler(0, 90, 0);
        }
        Isopened.transform.rotation = Quaternion.Euler(0, 90, 0);
        view.tag = "Right";
        view.text = "右視";
        originalTag = view.tag;
    }
    void Front_view()
    {
        for (int i = 0; i < GamObjList.Length; i++)
        {
            GamObjList[i].transform.rotation = Quaternion.Euler(0, 0, 0);
        }
        Isopened.transform.rotation = Quaternion.Euler(0, 0, 0);
        rightshell.tag = "RightObject";
        leftshell.tag = "LeftObject";
        view.tag = "Front";
        view.text = "前視";
        originalTag = view.tag;
    }

    void Back_view()
    {
        for (int i = 0; i < GamObjList.Length; i++)
        {
            GamObjList[i].transform.rotation = Quaternion.Euler(0, 180, 0);
        }
        Isopened.transform.rotation = Quaternion.Euler(0, 180, 0);
        rightshell.tag = "LeftObject";
        leftshell.tag = "RightObject";
        view.tag = "Back";
        view.text = "後視";
        originalTag = view.tag;
    }


    void right_45_view()
    {
        for (int i = 0; i < GamObjList.Length; i++)
        {
            GamObjList[i].transform.rotation = Quaternion.Euler(0, 45, 0);
        }
        Isopened.transform.rotation = Quaternion.Euler(0, 45, 0);
        rightshell.tag = "RightObject";
        leftshell.tag = "LeftObject";
        view.tag = "Front";
        view.text = "右45視";
        originalTag = view.tag;
    }
    void left_45_view()
    {
        for (int i = 0; i < GamObjList.Length; i++)
        {
            GamObjList[i].transform.rotation = Quaternion.Euler(0, -45, 0);
        }
        Isopened.transform.rotation = Quaternion.Euler(0, -45, 0);
        rightshell.tag = "RightObject";
        leftshell.tag = "LeftObject";
        view.tag = "Front";
        view.text = "左45視";
        originalTag = view.tag;
    }
    void right_135_view()
    {
        for (int i = 0; i < GamObjList.Length; i++)
        {
            GamObjList[i].transform.rotation = Quaternion.Euler(0, 135, 0);
        }
        Isopened.transform.rotation = Quaternion.Euler(0, 135, 0);
        view.tag = "Back";
        rightshell.tag = "LeftObject";
        leftshell.tag = "RightObject";
        view.text = "右135視";
        originalTag = view.tag;
    }
    void left_135_view()
    {
        for (int i = 0; i < GamObjList.Length; i++)
        {
            GamObjList[i].transform.rotation = Quaternion.Euler(0, -135, 0);
        }
        Isopened.transform.rotation = Quaternion.Euler(0, -135, 0);
        view.tag = "Back";
        rightshell.tag = "LeftObject";
        leftshell.tag = "RightObject";
        view.text = "左135視";
        originalTag = view.tag;
    }
    void view_but()
    {
        if(Cav.activeInHierarchy)
        {
            Cav.SetActive(false);
            view_button.GetComponent<Image>().sprite = view_off_img;
        }
        else
        {
            Cav.SetActive(true);
            view_button.GetComponent<Image>().sprite = view_img;
        }
    }
    void ValueChangeCheck(float value)
    {
        cam.transform.position = new Vector3(value, transform.position.y, transform.position.z);
    }
    void BackOption()
    {
        selectedOption--;
        if (selectedOption<0)
        {
            selectedOption =0;
        }
        else
        {
            Tog_1.isOn = Tog_2.isOn = Tog_3.isOn = Tog_4.isOn = false;
        }
        GamObjList[selectedOption + 1].SetActive(false);
        GamObjList[selectedOption].SetActive(true);
        Model_Name.text = ModelNames[selectedOption];
        
    }
    void NextOption()
    {
            selectedOption++;
            if(selectedOption==GamObjList.Length)
            {
                selectedOption = GamObjList.Length-1;
            }
            else
            {
                Tog_1.isOn = Tog_2.isOn = Tog_3.isOn = Tog_4.isOn = false;
            }
            GamObjList[selectedOption - 1].SetActive(false);
            GamObjList[selectedOption].SetActive(true);
            Model_Name.text = ModelNames[selectedOption];
    }
}
