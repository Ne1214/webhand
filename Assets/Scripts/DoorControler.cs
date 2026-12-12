using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class DoorControler : MonoBehaviour
{
    //private GameObject pyRunner;
    public int openRot,closeRot;
    bool opening;
    private Text view;
    private Toggle Tog_1, Tog_2, Tog_3, Tog_4;
    private Button reset_button;
    public int t = 0;
    private int c = 0;
    private void Start()
    {
        //pyRunner = GameObject.Find("PyRunner");
        reset_button = GameObject.Find("Reset_Button").GetComponent<Button>();
        view = GameObject.Find("view").GetComponent<Text>();
        Tog_1 = GameObject.Find("Tog_1").GetComponent<Toggle>();
        Tog_2 = GameObject.Find("Tog_2").GetComponent<Toggle>();
        Tog_3 = GameObject.Find("Tog_3").GetComponent<Toggle>();
        Tog_4 = GameObject.Find("Tog_4").GetComponent<Toggle>();
        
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
        
        reset_button.onClick.AddListener(button_reset);
        Application.targetFrameRate = 60;
    }
    void Update()
    {
        //c = pyRunner.GetComponent<PyRunner>().c;

        if ((gameObject.tag=="RightDoor"&&view.tag=="Front")|| (gameObject.tag == "LeftDoor" && view.tag == "Back")||view.tag == "Left")
        {
            if (opening)
            {
                transform.localEulerAngles = new Vector3(0, openRot, 0);
            }
            else
            {
                transform.localEulerAngles = new Vector3(0, closeRot, 0);
            }
        }
    }
    void OnMouseUpAsButton()
    {
        if(c>=t)
            opening = !opening;
    }
    void ToggleValueChanged(Toggle change)
    {
        if (change.isOn)
        {
            c++;
        }
        else
        {
            c--;
        }
    }
    void button_reset()
    {
        transform.localEulerAngles = new Vector3(0, closeRot, 0);
        opening = false;
    }
}
