using UnityEngine;

/// <summary>
/// Déplacement (flèches) et zoom (molette) de la caméra.
/// À mettre sur l'objet Main Camera.
/// Fonctionne en orthographique (2D) et en perspective (3D vue du dessus).
/// </summary>
[RequireComponent(typeof(Camera))]
public class CameraController : MonoBehaviour
{
    [Header("Plan de la carte")]
    [Tooltip("XZ = sol 3D (caméra au-dessus). XY = jeu 2D.")]
    public HexPlane plane = HexPlane.XZ;

    [Header("Déplacement")]
    public float panSpeed = 1.5f;      // multiplié par le niveau de zoom : plus on est loin, plus on va vite

    [Header("Zoom")]
    public float zoomStep = 0.1f;      // orthographique : % de zoom par cran de molette
    public float zoomSpeed = 2f;       // perspective : unités par cran de molette
    public float minZoom = 2f;         // orthographicSize min, ou hauteur min en perspective
    public float maxZoom = 20f;

    [Header("Limites (optionnel)")]
    public bool useBounds = false;
    public Vector2 boundsMin = new Vector2(-10, -10);
    public Vector2 boundsMax = new Vector2(10, 10);

    Camera cam;

    void Awake()
    {
        cam = GetComponent<Camera>();
    }

    void Update()
    {
        HandlePan();
        HandleZoom();
        ApplyBounds();
    }

    void HandlePan()
    {
        // Flèches (et WASD / ZQSD selon la config des axes Unity)
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");
        if (h == 0f && v == 0f) return;

        Vector3 dir = plane == HexPlane.XZ ? new Vector3(h, 0f, v) : new Vector3(h, v, 0f);
        if (dir.sqrMagnitude > 1f) dir.Normalize();   // pas plus vite en diagonale

        transform.position += dir * (panSpeed * ZoomLevel() * Time.unscaledDeltaTime);
    }

    void HandleZoom()
    {
        float scroll = Input.mouseScrollDelta.y;
        if (scroll == 0f) return;

        if (cam.orthographic)
        {
            // zoom proportionnel : même ressenti de près et de loin
            float size = cam.orthographicSize * (1f - scroll * zoomStep);
            cam.orthographicSize = Mathf.Clamp(size, minZoom, maxZoom);
        }
        else
        {
            // on avance/recule le long de l'axe de visée, en limitant la hauteur
            Vector3 next = transform.position + transform.forward * (scroll * zoomSpeed);
            float h = plane == HexPlane.XZ ? next.y : Mathf.Abs(next.z);
            if (h >= minZoom && h <= maxZoom)
                transform.position = next;
        }
    }

    void ApplyBounds()
    {
        if (!useBounds) return;

        Vector3 p = transform.position;
        p.x = Mathf.Clamp(p.x, boundsMin.x, boundsMax.x);
        if (plane == HexPlane.XZ) p.z = Mathf.Clamp(p.z, boundsMin.y, boundsMax.y);
        else p.y = Mathf.Clamp(p.y, boundsMin.y, boundsMax.y);
        transform.position = p;
    }

    float ZoomLevel()
    {
        if (cam.orthographic) return cam.orthographicSize;
        return plane == HexPlane.XZ ? transform.position.y : Mathf.Abs(transform.position.z);
    }
}