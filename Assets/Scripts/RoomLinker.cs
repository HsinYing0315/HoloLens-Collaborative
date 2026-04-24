// RoomLinker.cs — Auto-joins a single fixed PUN room for all players
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

public class RoomLinker : MonoBehaviourPunCallbacks
{
    public GroupChatManager chatManager;
    public string fixedRoomName = "MRMuseum";

    public override void OnConnectedToMaster()
    {
        PhotonNetwork.JoinOrCreateRoom(fixedRoomName, new RoomOptions { MaxPlayers = 20 }, TypedLobby.Default);
    }

    public override void OnJoinedRoom()
    {
        Debug.Log($"Joined PUN room: {PhotonNetwork.CurrentRoom.Name}");
        chatManager?.OnPhotonRoomJoined();
    }

    public override void OnLeftRoom()
    {
        chatManager?.OnPhotonRoomLeft();
        chatManager.EndChat();
    }
}
