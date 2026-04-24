using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

public class LoggingManager : MonoBehaviour
{
    public static LoggingManager Instance;

    private List<AOILogEvent> buffer = new List<AOILogEvent>();
    private string sessionId;
    private string logPath;
    private bool headerWritten = false;

    private const string CsvHeader =
        "session_id,timestamp,event_type,aoi_name,duration," +
        "gaze_origin_x,gaze_origin_y,gaze_origin_z," +
        "gaze_direction_x,gaze_direction_y,gaze_direction_z";

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        ParticipantManager.OnParticipantSelected += InitSession;
    }

    private void InitSession()
    {
        ParticipantManager.OnParticipantSelected -= InitSession;
        sessionId = ParticipantManager.Instance.ParticipantId;
        logPath = Path.Combine(Application.persistentDataPath, $"log_{sessionId}.csv");
        Debug.Log("[LoggingManager] Log path: " + logPath);
    }

    public void LogEvent(AOILogEvent e)
    {
        if (logPath == null) return; // participant not selected yet
        e.session_id = sessionId;
        buffer.Add(e);

        if (buffer.Count >= 20)
            Flush();
    }

    public void Flush()
    {
        if (buffer.Count == 0) return;

        var sb = new StringBuilder();

        if (!headerWritten)
        {
            sb.AppendLine(CsvHeader);
            headerWritten = true;
        }

        foreach (var e in buffer)
        {
            sb.AppendLine(
                $"{e.session_id},{e.timestamp:F4},{e.event_type},{e.aoi_name},{e.duration:F4}," +
                $"{e.gaze_origin.x:F4},{e.gaze_origin.y:F4},{e.gaze_origin.z:F4}," +
                $"{e.gaze_direction.x:F4},{e.gaze_direction.y:F4},{e.gaze_direction.z:F4}"
            );
        }

        File.AppendAllText(logPath, sb.ToString());
        buffer.Clear();
    }

    void OnApplicationQuit()
    {
        Flush();
    }
}
