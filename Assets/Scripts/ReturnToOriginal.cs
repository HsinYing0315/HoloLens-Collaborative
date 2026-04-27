using UnityEngine;

/// <summary>
/// Places the object on a table at Start (if tableTop provided) and records
/// both local and world original transforms so it can be restored later.
/// Supports being a child of an Anchor: initial placement will be converted
/// to the appropriate local transform and restoration will restore local transforms.
/// </summary>
public class ReturnToOriginal : MonoBehaviour
{
    [Header("Table placement")]
    [Tooltip("Optional: assign the transform that represents the table surface location (X/Z). If null, current position is used.")]
    public Transform tableTop;
    [Tooltip("Small gap above the surface to avoid z-fighting / collision")]
    public float surfaceOffset = 0.01f;

    [Header("Collision restore (optional)")]
    [Tooltip("Tag to consider as 'floor' for triggering automatic restore")]
    public string floorTag = "Floor";
    [Tooltip("Time in seconds colliding with floor before auto-restore")]
    public float requiredCollisionTime = 3f;

    private Vector3 originalPosition; // world
    private Quaternion originalRotation; // world
    private Vector3 originalLocalPosition; // local to parent
    private Quaternion originalLocalRotation; // local to parent

    private float collisionTime = 0f;
    private bool isColliding = false;

    void Start()
    {
        // Store current transforms as defaults
        originalPosition = transform.position;
        originalRotation = transform.rotation;
        originalLocalPosition = transform.localPosition;
        originalLocalRotation = transform.localRotation;

        // If a tableTop is assigned, compute a world target position on the table surface
        if (tableTop != null)
        {
            float surfaceY = tableTop.position.y;

            // Prefer using table collider's top if present
            Collider tableCollider = tableTop.GetComponent<Collider>();
            if (tableCollider != null)
            {
                surfaceY = tableCollider.bounds.max.y;
            }

            // Determine object's height so we can sit it on the surface (prefer collider then renderer)
            float objectHeight = 0f;
            Collider myCol = GetComponent<Collider>();
            if (myCol != null)
            {
                objectHeight = myCol.bounds.size.y;
            }
            else
            {
                Renderer r = GetComponent<Renderer>();
                if (r != null)
                    objectHeight = r.bounds.size.y;
            }

            float yPos = surfaceY + (objectHeight > 0f ? objectHeight * 0.5f : 0f) + surfaceOffset;

            // Place object centered on tableTop X/Z (world coordinates)
            Vector3 worldTarget = new Vector3(tableTop.position.x, yPos, tableTop.position.z);

            // If object has a parent (anchor), convert worldTarget to local and set local transform
            if (transform.parent != null)
            {
                originalLocalPosition = transform.parent.InverseTransformPoint(worldTarget);
                originalLocalRotation = Quaternion.Inverse(transform.parent.rotation) * originalRotation;

                transform.localPosition = originalLocalPosition;
                transform.localRotation = originalLocalRotation;

                // Also update stored world values to match placed transform
                originalPosition = transform.position;
                originalRotation = transform.rotation;
            }
            else
            {
                transform.position = worldTarget;
                originalPosition = transform.position;
                originalRotation = transform.rotation;
                originalLocalPosition = transform.localPosition;
                originalLocalRotation = transform.localRotation;
            }
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (!string.IsNullOrEmpty(floorTag) && collision.gameObject.CompareTag(floorTag))
        {
            isColliding = true;
            collisionTime = 0f;
        }
    }

    void OnCollisionExit(Collision collision)
    {
        if (!string.IsNullOrEmpty(floorTag) && collision.gameObject.CompareTag(floorTag))
        {
            isColliding = false;
            collisionTime = 0f;
        }
    }

    void Update()
    {
        if (isColliding)
        {
            collisionTime += Time.deltaTime;
            if (collisionTime >= requiredCollisionTime)
            {
                ReturnToOriginalPosition();
                isColliding = false;
                collisionTime = 0f;
            }
        }
    }

    /// <summary>
    /// Restores the object to the original transform recorded at Start.
    /// If the object has a parent, restores local transforms. Otherwise restores world transforms.
    /// </summary>
    public void ReturnToOriginalPosition()
    {
        if (transform.parent != null)
        {
            transform.localPosition = originalLocalPosition;
            transform.localRotation = originalLocalRotation;
        }
        else
        {
            transform.position = originalPosition;
            transform.rotation = originalRotation;
        }
    }
}
