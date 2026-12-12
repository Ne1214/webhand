using System;
using System.Collections;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using UnityEngine;

public class websocket : MonoBehaviour
{
    private UdpClient udpServer;
    private Thread receiveThread;
    public string ldata1, rdata1;
    public int port = 8080;
    private bool isRunning = true;

    void Start()
    {
        try
        {
            udpServer = new UdpClient(port);
            Debug.Log($"UDP 伺服器啟動於埠 {port}");
            receiveThread = new Thread(ReceiveData);
            receiveThread.Start();
        }
        catch (Exception ex)
        {
            Debug.LogError($"無法啟動 UDP 伺服器: {ex.Message}");
        }
    }

    private void ReceiveData()
    {
        try
        {
            while (isRunning)
            {
                IPEndPoint remoteEndPoint = new IPEndPoint(IPAddress.Any, 0);
                byte[] receivedBytes = udpServer.Receive(ref remoteEndPoint);
                string message = Encoding.UTF8.GetString(receivedBytes);
                ProcessMessage(message);
            }
        }
        catch (Exception ex)
        {
            if (isRunning)
                Debug.LogError($"UDP 接收錯誤: {ex.Message}");
        }
    }

    private void ProcessMessage(string message)
    {
        string[] splitArray = message.Split(']');
        foreach (string da in splitArray)
        {
            if (da.Contains("r")) { rdata1 = da.Remove(0, 1); }
            else if (da.Contains("l")) { ldata1 = da.Remove(0, 1); }
        }
    }

    private void OnApplicationQuit()
    {
        isRunning = false;
        udpServer?.Close();
        if (receiveThread != null && receiveThread.IsAlive)
            receiveThread.Abort();
        Debug.Log("UDP 伺服器已停止");
    }
}
