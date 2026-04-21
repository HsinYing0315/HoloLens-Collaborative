// MuseumRoomCreator.cs
using Photon.Pun;
using Photon.Realtime;
using ExitGames.Client.Photon;  // for Hashtable

public class MuseumRoomCreator : MonoBehaviourPunCallbacks
{
    /// <summary>
    /// Create a Photon room that also carries NPC config metadata.
    /// </summary>
    public void CreateMuseumRoom(string roomName, string npcRole, string lang, byte maxPlayers = 8)
    {
        var roomProperties = new Hashtable
        {
            { "npc_role", npcRole },
            { "lang", lang }
        };

        // Expose these properties in the lobby so players can see NPC info
        string[] lobbyProperties = { "npc_role", "lang" };

        var roomOptions = new RoomOptions
        {
            MaxPlayers = maxPlayers,
            CustomRoomProperties = roomProperties,
            CustomRoomPropertiesForLobby = lobbyProperties
        };

        PhotonNetwork.CreateRoom(roomName, roomOptions);
    }
}