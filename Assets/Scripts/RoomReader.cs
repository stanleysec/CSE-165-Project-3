using UnityEngine;
using Meta.XR.MRUtilityKit;
using Unity.AI.Navigation;

public class RoomReader : MonoBehaviour
{
    public NavMeshSurface navMeshSurface;

    private GameObject digitalFloor;

    void Start()
    {
        if (MRUK.Instance == null)
        {
            Debug.LogError("IMPORTANT: MRUK.Instance is null.");
            return;
        }

        MRUK.Instance.SceneLoadedEvent.AddListener(OnSceneLoaded);
    }

    void OnSceneLoaded()
    {
        var room = MRUK.Instance.GetCurrentRoom();

        if (room == null)
        {
            Debug.LogError("IMPORTANT: No room found.");
            return;
        }

        Debug.Log("IMPORTANT: Room loaded successfully.");

        // ===== FLOOR =====
        if (room.FloorAnchor != null)
{
    SetupSurface(room.FloorAnchor.gameObject, "IMPORTANT: Floor found.");
    LogFloorInfo(room.FloorAnchor.gameObject);

    if (room.FloorAnchor.PlaneRect.HasValue)
    {
        CreateDigitalFloorFromAnchor(room.FloorAnchor);
    }
    else
    {
        Debug.LogError("IMPORTANT: FloorAnchor has no PlaneRect. Cannot create accurate floor mesh.");
    }
}

        // ===== WALLS =====
        foreach (var wall in room.WallAnchors)
        {
            SetupSurface(wall.gameObject, "IMPORTANT: Wall found.");
        }

        // ===== BUILD NAVMESH =====
        if (navMeshSurface != null)
        {
            navMeshSurface.BuildNavMesh();

            var tri = UnityEngine.AI.NavMesh.CalculateTriangulation();

            Debug.Log("IMPORTANT: NavMesh vertices count = " + tri.vertices.Length);

            // ===== SHOW FLOOR FOR DEBUGGING =====
            if (digitalFloor != null)
            {
                MeshRenderer renderer = digitalFloor.GetComponent<MeshRenderer>();

                if (renderer != null)
                {
                    renderer.enabled = false;

                    Debug.Log("IMPORTANT: Digital floor hidden after NavMesh build.");
                }
            }
        }
        else
        {
            Debug.LogError("IMPORTANT: NavMeshSurface missing.");
        }
    }

    void CreateDigitalFloorFromAnchor(MRUKAnchor floorAnchor)
{
    digitalFloor = GameObject.CreatePrimitive(PrimitiveType.Quad);
    digitalFloor.name = "DigitalFloor_From_MRUK";

    // Use MRUK spatial anchor position
    digitalFloor.transform.position = floorAnchor.transform.position;

    // Floor quad needs to lie flat.
    // Unity Quad faces forward by default, so rotate it to horizontal.
    Vector3 euler = floorAnchor.transform.eulerAngles;
    digitalFloor.transform.rotation = Quaternion.Euler(90f, euler.y, 0f);

    // Use the actual MRUK plane rectangle size.
    // PlaneRect dimensions are in meters.
    Vector2 size = floorAnchor.PlaneRect.Value.size;

    digitalFloor.transform.localScale = new Vector3(size.x, size.y, 1f);

    digitalFloor.layer = LayerMask.NameToLayer("NavFloor");

    Debug.Log("IMPORTANT: Task 2 digital floor created from MRUK PlaneRect.");
    Debug.Log("IMPORTANT: MRUK floor PlaneRect size = " + size);
    Debug.Log("IMPORTANT: Digital floor position = " + digitalFloor.transform.position);
    Debug.Log("IMPORTANT: Digital floor rotation = " + digitalFloor.transform.eulerAngles);
    Debug.Log("IMPORTANT: Digital floor scale = " + digitalFloor.transform.localScale);
}

    void SetupSurface(GameObject obj, string message)
    {
        obj.layer = LayerMask.NameToLayer("Surface");

        if (obj.GetComponent<Collider>() == null)
        {
            if (obj.GetComponent<MeshFilter>() != null)
                obj.AddComponent<MeshCollider>();
            else
                obj.AddComponent<BoxCollider>();
        }

        Debug.Log(message);
    }

    void LogFloorInfo(GameObject floorAnchor)
    {
        Debug.Log("IMPORTANT: Floor anchor position = "
            + floorAnchor.transform.position);

        Debug.Log("IMPORTANT: Floor anchor rotation = "
            + floorAnchor.transform.rotation.eulerAngles);

        Debug.Log("IMPORTANT: Floor anchor scale = "
            + floorAnchor.transform.lossyScale);

        Collider col = floorAnchor.GetComponent<Collider>();

        if (col != null)
        {
            Debug.Log("IMPORTANT: Floor collider bounds size = "
                + col.bounds.size);

            Debug.Log("IMPORTANT: Floor collider bounds center = "
                + col.bounds.center);
        }
        else
        {
            Debug.Log("IMPORTANT: Floor has no collider.");
        }
    }
}