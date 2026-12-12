using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

public class Socket_Sever : MonoBehaviour
{  
    private UdpClient udpServer;
    private bool isRunning = true;
    public string ldata1,rdata1;
    // Server 設定
    public int port = 8080;

    void Start()
    {
        // 啟動伺服器
        StartServer();
    }

    void StartServer()
    {
        udpServer = new UdpClient(port);
        Debug.Log($"UDP Server started on port {port}.");

        // 啟動非同步資料接收
        Task.Run(() => ReceiveData());
    }

    public async Task ReceiveData()
    {
        try
        {
            while (isRunning)
            {
                // 等待接收資料
                UdpReceiveResult result = await udpServer.ReceiveAsync();
                string message = Encoding.UTF8.GetString(result.Buffer);
                string[] splitArray = message.Split(']');
                foreach (string da in splitArray)
                {
                    if (da.Contains("r")) {Debug.Log("ldata");rdata1 = da.Remove(0, 1);}
                    else if(da.Contains("l")) { ldata1 = da.Remove(0, 1); }
                    // else if (da.Contains("x")) { rdata2 = da.Remove(0, 1); }
                    // else if(da.Contains("y")) { ldata2 = da.Remove(0, 1); }
                    // UnityEngine.Debug.Log(rdata1);
                }
                //Debug.Log($"Received: {message} from {result.RemoteEndPoint}");

                // 回應客戶端
                // string response = "123";
                // byte[] responseData = Encoding.UTF8.GetBytes(response);
                // await udpServer.SendAsync(responseData, responseData.Length, result.RemoteEndPoint);
                // Debug.Log("Response sent.");
            }
        }
        catch (Exception e)
        {
            Debug.LogError($"Error: {e.Message}");
        }
    }

    void OnApplicationQuit()
    {
        // 停止伺服器
        isRunning = false;
        udpServer?.Close();
        Debug.Log("UDP Server stopped.");
    }
}
