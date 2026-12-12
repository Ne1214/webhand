using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Photon.Realtime;
using System.Text;
public class LobbyScene : MonoBehaviourPunCallbacks
{
    [SerializeField]
    InputField inputroomName;
    [SerializeField]
    Text textroomlist;
    [SerializeField]
    InputField inputplayerName;
    // Start is called before the first frame update
    void Start()
    {
        if(PhotonNetwork.IsConnected == false){
            SceneManager.LoadScene("StartScene");
        }
        else{
            if(PhotonNetwork.CurrentLobby ==null){
            PhotonNetwork.JoinLobby();
            }
        }
    }
    public override void OnConnectedToMaster() {
        PhotonNetwork.JoinLobby();
    }
    // public override void OnJoinedLobby(){
    //     print("link OK");
    // }
    public string GetRoomName(){
        string roomName=inputroomName.text;
        return roomName.Trim();
    }
    public string GetPlayerName(){
        string playerName=inputplayerName.text;
        return playerName.Trim();
    }
    public void OnClickCreateRoom(){
        string roomName=GetRoomName();
        string playerName=GetPlayerName();
        if(roomName.Length>0 && playerName.Length>0){
            PhotonNetwork.CreateRoom(roomName);
            PhotonNetwork.LocalPlayer.NickName=playerName;
        }else{
        print("error name or playername");
        }
    }
    public void OnClickJoinRoom(){
        string roomName=GetRoomName();
        string playerName=GetPlayerName();
        if(roomName.Length>0 && playerName.Length>0){
            PhotonNetwork.JoinRoom(roomName);
            PhotonNetwork.LocalPlayer.NickName=playerName;
        }else{
        print("error name or playername");
        }
    }
    public override void OnJoinedRoom(){
        SceneManager.LoadScene("RoomScene");
    }
    public override void OnRoomListUpdate(List<RoomInfo> roomList)
    {
        StringBuilder sb=new StringBuilder();
        foreach(RoomInfo roomInfo in roomList){
            if(roomInfo.PlayerCount>0){
            sb.AppendLine("→ "+roomInfo.Name);//+roomInfo.PlayerCount:人數顯示
            }
        }
        textroomlist.text=sb.ToString();
    }
}
