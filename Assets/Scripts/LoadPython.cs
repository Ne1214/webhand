using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Threading;
using UnityEngine;
using UnityEngine.UI;
public class LoadPython: MonoBehaviour{
    private Process p;
    public StreamReader pythonOutput;
    private Thread thread;
    public string ldata1,rdata1;//,ldata2,rdata2
	 string sArguments = "./example_unity.py";//這裏是python的文件名字 //路徑使用

    // Use this for initialization
    void Start()
    {

        RunPythonScript(sArguments); //路徑使用
        // RunPythonScript();//包好exe使用
    }

    // Update is called once per frame

    public void RunPythonScript(string sArgName)  //路徑使用,string rdata2 = "",string ldata2="",string rdata1 = "",string ldata1=""
    // public void RunPythonScript() //包好exe使用
    {
        p = new Process();
		//python腳本的路徑
		string path =@"D:\untiy\webhand\Assets\python" + sArgName;
        string sArguments = path;
		//(注意：用的話需要換成自己的)沒有配環境變量的話，可以像我這樣寫python.exe的絕對路徑
		//(用的話需要換成自己的)。如果配了，直接寫"python.exe"即可
        p.StartInfo.FileName = @"python.exe";
        // p.StartInfo.FileName = @"D:\untiy\webhand\Assets\python\build\exe.win-amd64-3.8\example_unity.exe";
		// sArguments爲python腳本的路徑   python值的傳遞路線strArr[]->teps->sigstr->sArguments 
		//在python中用sys.argv[ ]使用該參數
		p.StartInfo.UseShellExecute = false;
        p.StartInfo.Arguments = sArguments; 
        p.StartInfo.RedirectStandardOutput = true;
        p.StartInfo.RedirectStandardInput = true;
        p.StartInfo.RedirectStandardError = true;
        p.StartInfo.CreateNoWindow = true;
        p.Start();
        pythonOutput = p.StandardOutput;
        thread = new Thread(ReadPythonOutput);
        thread.Start();
    }
    public void ReadPythonOutput()
    {
        while (!pythonOutput.EndOfStream)
        {
            string output = pythonOutput.ReadLine();
            // UnityEngine.Debug.Log(output);
            string[] splitArray = output.Split(']');
            foreach (string da in splitArray)
            {
                if (da.Contains("r")) {rdata1 = da.Remove(0, 1);}
                else if(da.Contains("l")) { ldata1 = da.Remove(0, 1); }
                // else if (da.Contains("x")) { rdata2 = da.Remove(0, 1); }
                // else if(da.Contains("y")) { ldata2 = da.Remove(0, 1); }
                // UnityEngine.Debug.Log(rdata1);
            }
            //UnityMainThreadDispatcher.Instance().Enqueue(() => UnityEngine.Debug.Log(output));
        }
    }
    // public void ReadPythonOutput2()
    // {
    //     while (!pythonOutput.EndOfStream)
    //     {
    //         string output = pythonOutput.ReadLine();
    //         // UnityEngine.Debug.Log(output);
    //         string[] splitArray = output.Split(']');
    //         foreach (string da in splitArray)
    //         {
    //             if (da.Contains("x")) { rdata2 = da.Remove(0, 1); }
    //             else if(da.Contains("y")) { ldata2 = da.Remove(0, 1); }
    //             // UnityEngine.Debug.Log(rdata1);
    //         }
    //         //UnityMainThreadDispatcher.Instance().Enqueue(() => UnityEngine.Debug.Log(output));
    //     }
    // }
    private void OnApplicationQuit()
    {
        if(p!=null||thread!=null)
        {
            if (!p.HasExited)
                p.Kill();
            if (thread.IsAlive)
                thread.Abort();
        }
        Destroy(this.gameObject);
    }
}    