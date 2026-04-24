using System;
using UnityEngine;

public class ParticipantManager : MonoBehaviour
{
    public static ParticipantManager Instance { get; private set; }

    public static event Action OnParticipantSelected;

    public int GroupNumber { get; private set; }
    public int ParticipantNumber { get; private set; }
    public bool IsSetupComplete { get; private set; }

    // e.g. "G3P1"
    public string ParticipantId => $"G{GroupNumber}P{ParticipantNumber}";
    // e.g. "MRMuseum-G3" — both participants in the same group share this room
    public string PhotonRoomName => $"MRMuseum-G{GroupNumber}";
    // e.g. "museum-白起-G3" — group-specific NPC room
    public string NpcRoomId(string npcRole) => $"museum-{npcRole}-G{GroupNumber}";

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void SetParticipant(int groupNumber, int participantNumber)
    {
        GroupNumber = groupNumber;
        ParticipantNumber = participantNumber;
        IsSetupComplete = true;
        Debug.Log($"[ParticipantManager] Set: {ParticipantId}, Photon room: {PhotonRoomName}");
        OnParticipantSelected?.Invoke();
    }
}
