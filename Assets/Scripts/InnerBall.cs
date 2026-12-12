using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class InnerBall : MonoBehaviour
{
    //private GameObject pyRunner;
    private float lastMouseX, lastMouseY;
    private Renderer render;
    private Color original_color;
    float x, y;
    private Toggle isX, isY;
    private Toggle Tog_1, Tog_2, Tog_3, Tog_4;
    private Button reset_button, Undo_Button;
    private Vector3 orign_trans;
    private bool isleft, isright,isdown,isup;
    private bool isopened = false;
    private Text view;
    private GameObject Isopened;
    private int c = 0;
    public int t = 0;
    private float mZCoord;
    private Vector3 mOffsetX, mOffsetY, mOffset;
    private bool isout=false;
    private Stack<Vector3> stk = new Stack<Vector3>();
    void Start()
    {
        render = GetComponent<Renderer>();
        original_color = this.render.material.color; //get original_color
        x = transform.position.x;
        y = transform.position.y;
        //pyRunner = GameObject.Find("PyRunner");
        isX = GameObject.Find("isX").GetComponent<Toggle>();
        isY = GameObject.Find("isY").GetComponent<Toggle>();
        Tog_1 = GameObject.Find("Tog_1").GetComponent<Toggle>();
        Tog_2 = GameObject.Find("Tog_2").GetComponent<Toggle>();
        Tog_3 = GameObject.Find("Tog_3").GetComponent<Toggle>();
        Tog_4 = GameObject.Find("Tog_4").GetComponent<Toggle>();
        Isopened = GameObject.Find("Isopened");
        reset_button = GameObject.Find("Reset_Button").GetComponent<Button>();
        Undo_Button = GameObject.Find("Undo_Button").GetComponent<Button>();
        view =GameObject.Find("view").GetComponent<Text>();
        reset_button.onClick.AddListener(button_reset);
        Undo_Button.onClick.AddListener(button_Undo);
        orign_trans = gameObject.transform.position;
        isleft = isright = isdown=isup =true;
        
        Tog_1.onValueChanged.AddListener(delegate {
            ToggleValueChanged(Tog_1);
        });
        Tog_2.onValueChanged.AddListener(delegate {
            ToggleValueChanged(Tog_2);
        });
        Tog_3.onValueChanged.AddListener(delegate {
            ToggleValueChanged(Tog_3);
        });
        Tog_4.onValueChanged.AddListener(delegate {
            ToggleValueChanged(Tog_4);
        });
        
        Application.targetFrameRate = 60;
    }
    void Update()
    {
        //c = pyRunner.GetComponent<PyRunner>().c;

        Vector3 currentPosition = transform.position;
        currentPosition.x = Mathf.Clamp(currentPosition.x, x-20, x + 20);
        currentPosition.y = Mathf.Clamp(currentPosition.y, y - 5, y + 10);
        transform.position = currentPosition;
        if(gameObject.tag == "Wheel")
        {
            isopened = true;
        }
        if (isOpen()&&gameObject.tag!="Wheel")
        {
            isopened = true;
        }    
        if(stk.Count==0)
        {
            isout = false;
            if(gameObject.tag != "Wheel")
                isopened = false;
        }
            
    }
    private Vector3 GetMouseAsWorldPoint(string c)
    {
        Vector3 mousePoint = Input.mousePosition;
        if (c == "x")
            mousePoint.y = transform.position.y;
        else if (c == "y")
            mousePoint.x = transform.position.x;
        mousePoint.z = mZCoord;
        return Camera.main.ScreenToWorldPoint(mousePoint);
    }
    void OnMouseDown()
    {
        if (stk.Count == 0)
            stk.Push(transform.position);
        else if (transform.position != stk.Peek())
            stk.Push(transform.position);
        mZCoord = Camera.main.WorldToScreenPoint(gameObject.transform.position).z;
        mOffsetX = gameObject.transform.position - GetMouseAsWorldPoint("x");
        mOffsetY = gameObject.transform.position - GetMouseAsWorldPoint("y");
        mOffset = gameObject.transform.position - GetMouseAsWorldPoint("");
        lastMouseX = Input.mousePosition.x;
        lastMouseY = Input.mousePosition.y;
    }
    void OnMouseDrag()
    {
        float deltaX = Input.mousePosition.x - lastMouseX;
        float deltaY = Input.mousePosition.y - lastMouseY;
        lastMouseX = Input.mousePosition.x;
        lastMouseY = Input.mousePosition.y;
        if (isopened&&view.tag!="False" && c >= t)
        {
            if(view.tag=="Right")
            {
                isleft = isright = isdown = isup = true;
                if (!CheckForColliders("Right") && deltaX * 0.1f < 0)
                {
                    isright = false;
                    isup = false;
                    isdown = false;
                }
                else
                {
                    isright = true;
                    isup = true;
                    isdown = true;
                }
                if (!CheckForColliders("Left") && deltaX * 0.1f > 0)
                {

                    isleft = false;
                    isup = false;
                    isdown = false;
                }
                else
                {
                    isleft = true;
                    isup = true;
                    isdown = true;
                }
            }
            else if (view.tag == "Left")
            {
                isleft = isright = isdown = isup = true;
                if (!CheckForColliders("Right") && deltaX * 0.1f > 0)
                {
                    isleft = false;
                    isup = false;
                    isdown = false;
                }
                else
                {
                    isleft = true;
                    isup = true;
                    isdown = true;
                }
                if (!CheckForColliders("Left") && deltaX * 0.1f < 0)
                {

                    isright = false;
                    isup = false;
                    isdown = false;
                }
                else
                {
                    isright = true;
                    isup = true;
                    isdown = true;
                }
            }
            else if ((!CheckForColliders("Left") || !CheckForColliders("Right")) && (view.tag == "Front" || view.tag == "Back"))
            {
                isleft = isright = isdown = isup = false;
            }
            if ((isleft&& deltaX * 0.1f>0)|| (isright && deltaX * 0.1f < 0))
            {
                if (isY.isOn && !isX.isOn)
                {
                    transform.position = GetMouseAsWorldPoint("x") + mOffsetX;
                    isout = true;
                }                    
                else if (isX.isOn && isY.isOn)
                    transform.position = transform.position;
                else if ((isup || isdown) && (isright || isleft) && !isX.isOn && !isY.isOn&&isout)
                    transform.position = GetMouseAsWorldPoint("") + mOffset;
               if((!CheckForColliders("Left") || !CheckForColliders("Right") || !CheckForColliders("Down") || !CheckForColliders("Up")) &&isout)
                    transform.position =transform.position;
                    
            }            
        }
       if (isopened&&view.tag != "False" && c >= t)
       {
            if (!CheckForColliders("Up") && deltaY *0.1f > 0||!CheckForColliders("Right") || !CheckForColliders("Left"))
            {
                isup = false;
            }
            else
            {
                isup = true;
            }
            if (!CheckForColliders("Down") && deltaY * 0.1f < 0 || !CheckForColliders("Right") || !CheckForColliders("Left"))
            {
                isdown = false;
            }
            else
            {
                isdown = true;
            }           
            if ((isup && deltaY * 0.1f > 0) || (isdown && deltaY * 0.1f < 0))
            {
                if (isX.isOn && !isY.isOn)
                    transform.position = GetMouseAsWorldPoint("y") + mOffsetY;
                else if (isX.isOn && isY.isOn)
                    transform.position = transform.position;
                else if ((isup || isdown)&&(isright||isleft)&&!isX.isOn&&!isY.isOn && isout)
                    transform.position = GetMouseAsWorldPoint("") + mOffset;            
                if ((!CheckForColliders("Left") || !CheckForColliders("Right") || !CheckForColliders("Down") || !CheckForColliders("Up")) && isout)
                    transform.position = transform.position;
            }
        }
    }
    bool CheckForColliders(string c)
    {
        Vector3 boxsize = GetComponent<Collider>().bounds.size;
        Vector3 center = GetComponent<Collider>().bounds.center;
        Vector3 boxcastSize = new Vector3(boxsize.x, boxsize.y, 0);
        RaycastHit hit;
        bool isHit=false;
        if (c=="Left")
            isHit = Physics.BoxCast(center, boxcastSize / 2, transform.forward, out hit, transform.rotation, 2f);
        else if(c=="Right")
            isHit = Physics.BoxCast(center, boxcastSize / 2, -transform.forward, out hit, transform.rotation, 2f);
        else if(c=="Down")
            isHit = Physics.BoxCast(center, boxcastSize / 2, -transform.up, out hit, transform.rotation, 2f);
        else if(c=="Up")
            isHit = Physics.BoxCast(center, boxcastSize / 2, transform.up, out hit, transform.rotation, 2f);
        if (isHit)
        {
            Debug.Log(c+" false");
            return false;
        }
        Debug.Log(c+" true");
        return true;
    }
    bool isOpen()
    {
        Vector3 boxsize = Isopened.GetComponent<Collider>().bounds.size;
        Vector3 center = Isopened.GetComponent<Collider>().bounds.center;
        Vector3 boxcastSize = new Vector3(boxsize.x, boxsize.y, 0);
        RaycastHit hit;
        bool isHit = Physics.BoxCast(center, boxcastSize/2, transform.right, out hit, transform.rotation,5f);
        bool isHit2 = Physics.BoxCast(center, boxcastSize / 2, -transform.right, out hit, transform.rotation, 5f);
        bool isHit3 = Physics.BoxCast(center, boxcastSize / 2, transform.forward, out hit, transform.rotation, 5f);
        bool isHit4 = Physics.BoxCast(center, boxcastSize / 2, -transform.forward, out hit, transform.rotation, 5f);
        if(view.tag=="Left"||view.tag=="Right")
        {
            if (isHit || isHit2)
            {
                //Debug.Log("LRfalse");
                return false;
                
            }
            //Debug.Log("LRtrue");
            return true;
        }    
        else if(view.tag=="Front"||view.tag=="Back")
        {
            if (isHit3 || isHit4)
            {
                //Debug.Log("FBfalse");
                return false;
            }
            //Debug.Log("FBtrue");
            return true;
            
        }
        return true;
        
    }
    void OnDrawGizmos() //Debug(Detect 3D object)
    {


        Vector3 boxsize = GetComponent<Collider>().bounds.size;
        Vector3 boxcastSize = new Vector3(boxsize.x, boxsize.y, 0);
        Vector3 center = GetComponent<Collider>().bounds.center;
        RaycastHit hit;
        bool isHit = Physics.BoxCast(center, boxcastSize / 2, transform.forward, out hit, transform.rotation,1f);
        if (isHit)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawRay(center, transform.right * hit.distance);
            Gizmos.DrawWireCube(center + transform.forward * hit.distance, boxcastSize );
        }
    }
    private void OnMouseEnter()
    {
        render.material.color = Color.yellow;
    }
    private void OnMouseExit()
    {
        render.material.color = original_color;
    }
    void button_reset()
    {
        if (gameObject.activeInHierarchy == true)
        {
            this.gameObject.transform.position = orign_trans;
            isout = false;
            isopened = false;
            stk.Clear();
        }

    }
    void button_Undo()
    {
        if (stk.Count > 0 && gameObject.activeInHierarchy == true)
        {
            if (stk.Peek() == transform.position)
                stk.Pop();
            transform.position = stk.Peek();
            stk.Pop();
        }
    }
    void ToggleValueChanged(Toggle change)
    {
        if (change.isOn)
        {
            c++;
            Debug.Log("c: " + c);
        }
        else
        {
            c--;
            Debug.Log("c: " + c);
        }
    }
}
