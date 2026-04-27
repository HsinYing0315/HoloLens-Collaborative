using System;
using Microsoft.MixedReality.Toolkit;
using Microsoft.MixedReality.Toolkit.Input;
using UnityEngine;

[RequireComponent(typeof(EyeTrackingTarget))]
public class AOIObject : MonoBehaviour
{
    public string aoiName;

    private float enterTime;
    private float fixationThreshold = 0.2f; // 200ms

    private EyeTrackingTarget eyeTarget;
    // public TextManager textManager;

    void Start()
    {
        eyeTarget = GetComponent<EyeTrackingTarget>();

        eyeTarget.OnLookAtStart.AddListener(HandleGazeEnter);
        eyeTarget.OnLookAway.AddListener(HandleGazeExit);

        if (LoggingManager.Instance == null)
            Debug.LogWarning("[AOIObject] LoggingManager.Instance is null — 請確認場景中有 LoggingManager GameObject");

        Debug.Log($"[AOIObject] '{aoiName}' initialized on {gameObject.name}");
    }

    private void OnDisable()
    {
        if (eyeTarget != null)
        {
            eyeTarget.OnLookAtStart.RemoveListener(HandleGazeEnter);
            eyeTarget.OnLookAway.RemoveListener(HandleGazeExit);
        }
    }

    private void OnEnable()
    {
        if (eyeTarget != null)
        {
            eyeTarget.OnLookAtStart.AddListener(HandleGazeEnter);
            eyeTarget.OnLookAway.AddListener(HandleGazeExit);
        }
    }

    private Vector3 GazeOrigin()
    {
        return CoreServices.InputSystem?.EyeGazeProvider?.GazeOrigin ?? Vector3.zero;
    }

    private Vector3 GazeDirection()
    {
        return CoreServices.InputSystem?.EyeGazeProvider?.GazeDirection ?? Vector3.forward;
    }

    private void HandleGazeEnter()
    {
        enterTime = Time.time;

        Debug.Log($"[AOIObject] Gaze ENTER '{aoiName}' | origin={GazeOrigin():F2} dir={GazeDirection():F2}");
        // textManager?.UpdateText($"Gaze Enter: {aoiName}");

        if (LoggingManager.Instance != null)
            LoggingManager.Instance.LogEvent(new AOILogEvent
            {
                timestamp = DateTime.Now,
                event_type = "gaze_enter",
                aoi_name = aoiName,
                gaze_origin = GazeOrigin(),
                gaze_direction = GazeDirection()
            });
    }

    private void HandleGazeExit()
    {
        float duration = Time.time - enterTime;
        Vector3 origin = GazeOrigin();
        Vector3 direction = GazeDirection();

        Debug.Log($"[AOIObject] Gaze EXIT '{aoiName}' | duration={duration:F2}s");
        // textManager?.UpdateText($"Gaze Exit: {aoiName}");

        if (LoggingManager.Instance != null)
            LoggingManager.Instance.LogEvent(new AOILogEvent
            {
                timestamp = DateTime.Now,
                event_type = "gaze_exit",
                aoi_name = aoiName,
                duration = duration,
                gaze_origin = origin,
                gaze_direction = direction
            });

        if (duration >= fixationThreshold)
        {
            Debug.Log($"[AOIObject] FIXATION '{aoiName}' | duration={duration:F2}s");
            
            if (LoggingManager.Instance != null)
                LoggingManager.Instance.LogEvent(new AOILogEvent
                {
                    timestamp = DateTime.Now,
                    event_type = "fixation",
                    aoi_name = aoiName,
                    duration = duration,
                    gaze_origin = origin,
                    gaze_direction = direction
                });
        }
    }
}
