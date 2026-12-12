using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class objectDrag : MonoBehaviour
{
    private Renderer render;
    private Color original_color;
    float x,y;
    /*
    public int minX, maxX;
    public int BminX, BmaxX;
    */
    //private GameObject pyRunner;
    private Button reset_button, Undo_Button;
    private Toggle isX, isY;
    private Toggle Tog_1, Tog_2, Tog_3, Tog_4;
    private Vector3 orign_trans;
    private Text view;
    private Vector3 mOffsetX, mOffsetY, mOffset;
    private float mZCoord;
    private int c = 0;
    public int t = 0;
    private Stack<Vector3> stk = new Stack<Vector3>();
    void Start()
    {
        render = GetComponent<Renderer>();
        reset_button = GameObject.Find("Reset_Button").GetComponent<Button>();
        Undo_Button= GameObject.Find("Undo_Button").GetComponent<Button>();
        original_color = this.render.material.color;   
        x = transform.position.x;
        y = transform.position.y;
        reset_button.onClick.AddListener(button_reset);
        Undo_Button.onClick.AddListener(button_Undo);
        orign_trans = gameObject.transform.position;
        //pyRunner = GameObject.Find("PyRunner");
        isX = GameObject.Find("isX").GetComponent<Toggle>();
        isY = GameObject.Find("isY").GetComponent<Toggle>();
        Tog_1 = GameObject.Find("Tog_1").GetComponent<Toggle>();
        Tog_2 = GameObject.Find("Tog_2").GetComponent<Toggle>();
        Tog_3 = GameObject.Find("Tog_3").GetComponent<Toggle>();
        Tog_4 = GameObject.Find("Tog_4").GetComponent<Toggle>();
        view = GameObject.Find("view").GetComponent<Text>();
        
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
    private void Update()
    {
        //c = pyRunner.GetComponent<PyRunner>().c;
        //Debug.Log("c:" + c);

        // limit object transform range

        Vector3 currentPosition = transform.position;
        if (gameObject.tag == "RightObject")
        {
            currentPosition.x = Mathf.Clamp(currentPosition.x, x, x + 20);
        }
        else if (gameObject.tag == "LeftObject")
        {
            currentPosition.x = Mathf.Clamp(currentPosition.x, x-20, x);            
        }
        else
        {
            currentPosition.x = Mathf.Clamp(currentPosition.x, x , x+10);
        }
        currentPosition.y = Mathf.Clamp(currentPosition.y, y - 5, y + 10);
        transform.position = currentPosition;       
    }
    void OnMouseDown()
    {

        if(stk.Count==0)
        {            
            stk.Push(transform.position);
        }          
        else if (transform.position != stk.Peek())
        {            
            stk.Push(transform.position);
        }     
        mZCoord = Camera.main.WorldToScreenPoint(gameObject.transform.position).z;
        mOffsetX = gameObject.transform.position - GetMouseAsWorldPoint("x");
        mOffsetY = gameObject.transform.position - GetMouseAsWorldPoint("y");
        mOffset = gameObject.transform.position - GetMouseAsWorldPoint("");
    }
    private Vector3 GetMouseAsWorldPoint(string c)
    {
        Vector3 mousePoint = Input.mousePosition;
        if(c=="x")
            mousePoint.y = transform.position.y;
        else if(c=="y")
            mousePoint.x = transform.position.x;
        mousePoint.z = mZCoord;
        return Camera.main.ScreenToWorldPoint(mousePoint);
    }
    void OnMouseDrag()
    {
        if (gameObject.tag=="RightObject"|| gameObject.tag == "LeftObject")
        {
            if ((view.tag == "Front" || view.tag == "Back") && c >= t)
            {
                if (isY.isOn && !isX.isOn)
                    transform.position = GetMouseAsWorldPoint("x") + mOffsetX;
                else if (isX.isOn && !isY.isOn)
                    transform.position = GetMouseAsWorldPoint("y") + mOffsetY;
                else if (isX.isOn && isY.isOn)
                    transform.position = transform.position;
                else
                    transform.position = GetMouseAsWorldPoint("") + mOffset;
            }
        }
        else if(c>=t)
        {
            if (isY.isOn && !isX.isOn)
                transform.position = GetMouseAsWorldPoint("x") + mOffsetX;
            else if (isX.isOn && !isY.isOn)
                transform.position = GetMouseAsWorldPoint("y") + mOffsetY;
            else if (isX.isOn && isY.isOn)
                transform.position = transform.position;
            else
                transform.position = GetMouseAsWorldPoint("") + mOffset;
        }
        
    }
    private void OnMouseEnter()
    {
        render.material.color = Color.yellow;
    }
    private void OnMouseExit()
    {
        render.material.color =original_color;
    }
    void button_reset()
    {
        if(gameObject.activeInHierarchy == true)
        {
            stk.Clear();
            this.gameObject.transform.position = orign_trans;
        }
    }
    void button_Undo()
    {
        if(stk.Count>0&& gameObject.activeInHierarchy == true)
        {
            if (stk.Peek() == transform.position)
                stk.Pop();
            if(stk.Count>0)
            {
                transform.position = stk.Peek();
                stk.Pop();
            }             
        }
    }
    void ToggleValueChanged(Toggle change)
    {
        if(change.isOn)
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