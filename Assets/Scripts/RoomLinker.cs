// RoomLinker.cs — Bridges PUN2 room lifecycle with AI Backend chat rooms
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

public class RoomLinker : MonoBehaviourPunCallbacks
{
    public GroupChatManager chatManager;

    public override void OnJoinedRoom()
    {
        // Use the Photon room name as the AI backend room_id
        string roomId = PhotonNetwork.CurrentRoom.Name;
        string userName = PhotonNetwork.NickName;
        
        // Determine NPC role from room properties (set during room creation)
        string npcRole = "博物館導覽員";
        if (PhotonNetwork.CurrentRoom.CustomProperties.TryGetValue("npc_role", out object role))
        {
            npcRole = role.ToString();
        }

        chatManager.JoinChatRoom(roomId, userName, npcRole);
        Debug.Log($"PUN2 + AI Backend room linked: {roomId}");
    }

    public override void OnLeftRoom()
    {
        chatManager.LeaveRoom();
    }
}