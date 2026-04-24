// GroupChatManager.cs — Manages group NPC conversation via SocketIO
using UnityEngine;
using SocketIOClient;
using System;
using System.Text.Json.Serialization;

public class GroupChatManager : MonoBehaviour
{
    [Header("Backend Config")]
    public string backendUrl = "http://192.168.50.133:5050";

    [Header("Room Config")]
    public string fixedRoomId = "museum-room";
    public string userName = "Player";

    [Header("NPC Config")]
    public string npc_role = "白起";
    public string personality = "introvert";
    public bool is_rag = true;

    public TextToSpeech ttsManager;
    public TextManager textManager;

    private SocketIOUnity socket;

    public event Action<string, string> OnUserMessage;
    public event Action<string, string> OnNPCResponse;
    public event Action<string> OnSystemMessage;
    public event Action<bool> OnNPCTyping;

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

        socket.OnConnected += (sender, args) =>
        {
            Debug.Log("Connected to AI Backend — joining fixed room");
            socket.EmitAsync("join", new
            {
                room_id = fixedRoomId,
                user_name = userName,
                npc_role,
                lang = "zh-TW",
                is_rag
            });
        };

        socket.On("error", (response) =>
        {
            Debug.LogError($"[Socket] Server error: {response}");
        });

        socket.On("room_joined", (response) =>
        {
            var data = response.GetValue<RoomJoinedData>();
            Debug.Log($"Socket room joined: {data.RoomId}");
        });

        socket.OnUnityThread("user_message", (response) =>
        {
            var data = response.GetValue<UserMessageData>();
            OnUserMessage?.Invoke(data.UserName, data.Message);
        });

        socket.OnUnityThread("npc_response", (response) =>
        {
            var data = response.GetValue<NpcResponseData>();
            OnNPCTyping?.Invoke(false);
            OnNPCResponse?.Invoke(data.NpcRole, data.Response);
            if (textManager != null) textManager.UpdateText(data.Response);
            if (ttsManager != null) ttsManager.ConvertTextToSpeech(data.Response);
        });

        socket.OnUnityThread("npc_typing", (response) =>
        {
            OnNPCTyping?.Invoke(true);
            if (textManager != null) textManager.UpdateText("NPC typing...");
        });

        socket.OnUnityThread("system_message", (response) =>
        {
            var data = response.GetValue<SystemMessageData>();
            OnSystemMessage?.Invoke(data.Message);
        });

        socket.ConnectAsync();
    }

    public void SendChatMessage(string message)
    {
        Debug.Log($"Sending chat message: {message}");
        socket.EmitAsync("send_chat_message", new { message });
    }

    public void LeaveRoom()
    {
        socket.EmitAsync("leave");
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
            socket?.DisconnectAsync();
        }
        else if (socket != null && !socket.Connected)
        {
            socket.ConnectAsync();
        }
    }

    void OnApplicationQuit()
    {
        socket?.DisconnectAsync();
        socket?.Dispose();
    }

    private class RoomJoinedData { [JsonPropertyName("room_id")] public string RoomId { get; set; } }
    private class UserMessageData { [JsonPropertyName("user_name")] public string UserName { get; set; } [JsonPropertyName("message")] public string Message { get; set; } }
    private class NpcResponseData { [JsonPropertyName("npc_role")] public string NpcRole { get; set; } [JsonPropertyName("response")] public string Response { get; set; } }
    private class SystemMessageData { [JsonPropertyName("message")] public string Message { get; set; } }
}
