using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Threading;
using UnityEngine;
using UnityEngine.UI;
public class PyRunner : MonoBehaviour
{
    private Process pythonProcess;
    private StreamReader pythonOutput;
    public int c = 0;
    private Thread thread;
    private string[] fileLines;
    private Text Error_Text;
    private bool fileExited=false;
    private void Start()
    {
        Error_Text = GameObject.Find("Error_Text").GetComponent<Text>();
        string filePath = Path.Combine(Application.persistentDataPath, "path.txt");
        if (File.Exists(filePath))
        {
            fileLines = File.ReadAllLines(filePath);
            fileExited = true;
        }
        else
        {
            Error_Text.color = Color.red;
            Error_Text.text = "File not found at path: " + filePath;
            UnityEngine.Debug.Log("File not found at path: " + filePath);
        }
        if(fileExited)
        {
            if (!File.Exists(fileLines[1]) || !File.Exists(fileLines[1]))
            {
                Error_Text.color = Color.red;
                Error_Text.text = "Path Error";
                UnityEngine.Debug.Log("Path Error");
            }
            else
            {
                pythonProcess = new Process();
                pythonProcess.StartInfo.FileName = fileLines[0];
                pythonProcess.StartInfo.Arguments = fileLines[1];
                pythonProcess.StartInfo.UseShellExecute = false;
                //pythonProcess.StartInfo.CreateNoWindow = true;
                pythonProcess.StartInfo.RedirectStandardOutput = true;
                pythonProcess.Start();
                pythonOutput = pythonProcess.StandardOutput;
                thread = new Thread(ReadPythonOutput);
                thread.Start();
            }
        }
        

    }
    private void ReadPythonOutput()
    {
        while (!pythonOutput.EndOfStream)
        {
            c = 0;
            string output = pythonOutput.ReadLine();
            UnityEngine.Debug.Log(output);
            string[] splitArray = output.Split(' ');
            foreach (string i in splitArray)
            {
                if (i == "true")
                    c++;
            }
            //UnityMainThreadDispatcher.Instance().Enqueue(() => UnityEngine.Debug.Log(output));
        }
    }
    private void OnApplicationQuit()
    {
        if(pythonProcess!=null||thread!=null)
        {
            if (!pythonProcess.HasExited)
                pythonProcess.Kill();
            if (thread.IsAlive)
                thread.Abort();
        }
        Destroy(this.gameObject);
    }

}
