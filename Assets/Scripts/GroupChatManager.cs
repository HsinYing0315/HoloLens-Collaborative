// GroupChatManager.cs — Manages group NPC conversation via SocketIO
using UnityEngine;
using SocketIOClient;  // from SocketIOUnity package
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;

public class GroupChatManager : MonoBehaviour
{
    [Header("Backend Config")]
    public string backendUrl = "http://192.168.50.133:5050";
    
    private SocketIOUnity socket;
    private string currentRoomId;

    // Events other scripts can subscribe to
    public event Action<string, string> OnUserMessage;      // (userName, message)
    public event Action<string, string> OnNPCResponse;      // (npcRole, response)
    public event Action<string> OnSystemMessage;             // (message)
    public event Action<bool> OnNPCTyping;                   // (isTyping)

    void Start()
    {
        InitializeSocket();
    }

    void InitializeSocket()
    {
        var uri = new Uri(backendUrl);
        socket = new SocketIOUnity(uri, new SocketIOOptions
        {
            Transport = SocketIOClient.Transport.TransportProtocol.WebSocket
        });

        // Register event handlers matching your backend's socket_events.py
        socket.On("connected", (response) =>
        {
            Debug.Log("Connected to AI Backend");
        });

        socket.On("room_joined", (response) =>
        {
            var data = response.GetValue<JObject>();
            currentRoomId = data["room_id"]?.ToString();
            Debug.Log($"Joined room: {currentRoomId}");
        });

        socket.OnUnityThread("user_message", (response) =>
        {
            var data = response.GetValue<JObject>();
            string userName = data["user_name"]?.ToString();
            string message = data["message"]?.ToString();
            OnUserMessage?.Invoke(userName, message);
        });

        socket.OnUnityThread("npc_response", (response) =>
        {
            var data = response.GetValue<JObject>();
            string npcRole = data["npc_role"]?.ToString();
            string npcMessage = data["response"]?.ToString();
            OnNPCTyping?.Invoke(false);
            OnNPCResponse?.Invoke(npcRole, npcMessage);
        });

        socket.OnUnityThread("npc_typing", (response) =>
        {
            OnNPCTyping?.Invoke(true);
        });

        socket.OnUnityThread("system_message", (response) =>
        {
            var data = response.GetValue<JObject>();
            string msg = data["message"]?.ToString();
            OnSystemMessage?.Invoke(msg);
        });

        socket.ConnectAsync();
    }

    /// <summary>
    /// Join a chat room. Call this when players enter a PUN2 room.
    /// Use the Photon Room name as room_id to link them together.
    /// </summary>
    public void JoinChatRoom(string roomId, string userName, 
        string npcRole = "博物館導覽員", string lang = "zh-TW")
    {
        socket.EmitAsync("join", new
        {
            room_id = roomId,
            user_name = userName,
            npc_role = npcRole,
            lang = lang,
            is_rag = true
        });
    }

    /// <summary>
    /// Send a message to the NPC in the current room.
    /// </summary>
    public void SendMessage(string message)
    {
        socket.EmitAsync("send_message", new
        {
            message = message
        });
    }

    public void LeaveRoom()
    {
        socket.EmitAsync("leave");
        currentRoomId = null;
    }

    void OnDestroy()
    {
        socket?.DisconnectAsync();
        socket?.Dispose();
    }

    void OnApplicationPause(bool pause)
    {
        if (pause)
        {
            // Disconnect when app is paused to save resources
            socket?.DisconnectAsync();
            Debug.Log("Socket disconnected due to application pause");
        }
        else
        {
            // Reconnect when app resumes
            if (socket != null && !socket.Connected)
            {
                socket.ConnectAsync();
                Debug.Log("Socket reconnecting after application resume");
            }
        }
    }

    void OnApplicationQuit()
    {
        // Ensure proper cleanup before application exits
        socket?.DisconnectAsync();
        socket?.Dispose();
        Debug.Log("Socket cleaned up on application quit");
    }
}