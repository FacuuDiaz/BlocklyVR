using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit;

/// <summary>
/// Permite mover un panel de UI en world space con los controles:
///  - Apuntar con el rayo al panel y mantener el GRIP: el panel sigue al rayo.
///  - Mientras está agarrado, JOYSTICK arriba/abajo: lo aleja/acerca.
///    La distancia a la cabeza se limita a la zona cómoda de lectura (minDistance..maxDistance).
///  - CLICK del joystick: vuelve a la posición que tenía antes de moverlo.
/// Se agrega al objeto raíz de la UI (el que contiene los Canvas).
/// </summary>
public class GrabbableUIPanel : MonoBehaviour
{
    [Header("Zona cómoda de lectura (metros desde la cabeza)")]
    [Tooltip("Más cerca de ~0,5 m la vista tiene que forzar el enfoque y cansa.")]
    [SerializeField] private float minDistance = 0.6f;
    [Tooltip("Más lejos, el texto con la escala actual de la UI deja de leerse bien.")]
    [SerializeField] private float maxDistance = 2.5f;

    [Header("Movimiento")]
    [Tooltip("Metros por segundo al acercar/alejar con el joystick a fondo.")]
    [SerializeField] private float pushPullSpeed = 1.0f;
    [Tooltip("Zona muerta del joystick para ignorar movimientos mínimos.")]
    [SerializeField] private float stickDeadzone = 0.2f;
    [Tooltip("Suavizado del seguimiento (más alto = más rápido).")]
    [SerializeField] private float followSharpness = 15f;

    // Último frame en que se reseteó un panel; lo consulta AdjustUI para no pisarlo.
    public int LastResetFrame { get; private set; } = -1;
    public bool IsDisplaced => m_HasHome;
    public bool IsGrabbed => m_ActiveHand != null;

    private class Hand
    {
        public string name;
        public InputAction grip, stick, click;
        public XRRayInteractor ray;
    }

    private Hand m_Left, m_Right, m_ActiveHand;
    private Camera m_Head;

    // Agarre
    private float m_GrabDistance;          // distancia a lo largo del rayo hasta el punto agarrado
    private Vector3 m_GrabOffsetLocal;     // del punto agarrado al pivote del panel, en espacio del panel
    private InputAction m_PausedScroll;    // scroll de UI pausado mientras se arrastra

    // Posición "de casa" para el reset
    private bool m_HasHome;
    private Pose m_Home;
    private Pose m_LastApplied;

    private void Awake()
    {
        m_Left = CreateHand("Left");
        m_Right = CreateHand("Right");
    }

    private static Hand CreateHand(string side)
    {
        string device = $"<XRController>{{{side}Hand}}";
        return new Hand
        {
            name = side,
            grip = new InputAction($"Panel Grip {side}", InputActionType.Button, $"{device}/{{GripButton}}"),
            stick = new InputAction($"Panel Stick {side}", InputActionType.Value, $"{device}/{{Primary2DAxis}}", expectedControlType: "Vector2"),
            click = new InputAction($"Panel Reset {side}", InputActionType.Button, $"{device}/{{Primary2DAxisClick}}"),
        };
    }

    private void OnEnable()
    {
        foreach (var h in new[] { m_Left, m_Right })
        {
            var hand = h;
            hand.grip.performed += _ => TryBeginGrab(hand);
            hand.grip.canceled += _ => { if (m_ActiveHand == hand) EndGrab(); };
            hand.click.performed += _ => ResetToHome();
            hand.grip.Enable();
            hand.stick.Enable();
            hand.click.Enable();
        }
    }

    private void OnDisable()
    {
        if (m_ActiveHand != null) EndGrab();
        foreach (var hand in new[] { m_Left, m_Right })
        {
            // Dispose libera los callbacks registrados con lambdas.
            hand.grip.Dispose();
            hand.stick.Dispose();
            hand.click.Dispose();
        }
        // Recrear para un posible OnEnable posterior.
        m_Left = CreateHand("Left");
        m_Right = CreateHand("Right");
    }

    private Transform Head
    {
        get
        {
            if (m_Head == null) m_Head = Camera.main;
            return m_Head != null ? m_Head.transform : null;
        }
    }

    private static XRRayInteractor FindRay(string side)
    {
        foreach (var ray in FindObjectsOfType<XRRayInteractor>())
        {
            if (ray.isActiveAndEnabled && ray.name.IndexOf(side, System.StringComparison.OrdinalIgnoreCase) >= 0)
                return ray;
        }
        return null;
    }

    private void TryBeginGrab(Hand hand)
    {
        if (m_ActiveHand != null || Head == null) return;

        if (hand.ray == null || !hand.ray.isActiveAndEnabled) hand.ray = FindRay(hand.name);
        if (hand.ray == null) return;

        // Solo se agarra si el rayo de esa mano está apuntando a UI de este panel.
        if (!hand.ray.TryGetCurrentUIRaycastResult(out RaycastResult hit) || hit.gameObject == null) return;
        if (!hit.gameObject.transform.IsChildOf(transform)) return;

        Transform origin = hand.ray.rayOriginTransform;
        m_GrabDistance = Vector3.Distance(origin.position, hit.worldPosition);
        m_GrabOffsetLocal = Quaternion.Inverse(transform.rotation) * (transform.position - hit.worldPosition);

        if (!m_HasHome)
        {
            m_Home = new Pose(transform.position, transform.rotation);
            m_HasHome = true;
        }

        // Pausar el scroll de UI de esa mano: el joystick ahora acerca/aleja el panel.
        var controller = hand.ray.GetComponentInParent<ActionBasedController>();
        var scroll = controller != null ? controller.uiScrollAction.action : null;
        if (scroll != null && scroll.enabled && scroll.bindings.Count > 0)
        {
            scroll.Disable();
            m_PausedScroll = scroll;
        }

        m_ActiveHand = hand;
    }

    private void EndGrab()
    {
        if (m_PausedScroll != null)
        {
            m_PausedScroll.Enable();
            m_PausedScroll = null;
        }
        m_ActiveHand = null;
        m_LastApplied = new Pose(transform.position, transform.rotation);
    }

    /// <summary>Vuelve el panel a donde estaba antes de moverlo. Devuelve true si lo movió.</summary>
    public bool ResetToHome()
    {
        if (!m_HasHome) return false;
        if (m_ActiveHand != null) EndGrab();
        transform.SetPositionAndRotation(m_Home.position, m_Home.rotation);
        m_HasHome = false;
        LastResetFrame = Time.frameCount;
        return true;
    }

    private void LateUpdate()
    {
        if (m_ActiveHand == null)
        {
            // Si otro script lo reubicó (por ejemplo AdjustUI.RepositionMenu), esa pasa a ser su nueva casa.
            if (m_HasHome && (transform.position != m_LastApplied.position || transform.rotation != m_LastApplied.rotation))
                m_HasHome = false;
            return;
        }

        Transform head = Head;
        XRRayInteractor ray = m_ActiveHand.ray;
        if (head == null || ray == null || !ray.isActiveAndEnabled)
        {
            EndGrab();
            return;
        }

        // Joystick Y: arriba aleja (push), abajo acerca (pull).
        float y = m_ActiveHand.stick.ReadValue<Vector2>().y;
        if (Mathf.Abs(y) > stickDeadzone)
            m_GrabDistance += y * pushPullSpeed * Time.deltaTime;

        Transform origin = ray.rayOriginTransform;
        Vector3 grabPoint = origin.position + origin.forward * m_GrabDistance;

        // Limitar la distancia a la cabeza a la zona cómoda de lectura.
        Vector3 fromHead = grabPoint - head.position;
        float headDistance = fromHead.magnitude;
        if (headDistance > 0.0001f)
        {
            float clamped = Mathf.Clamp(headDistance, minDistance, maxDistance);
            if (!Mathf.Approximately(clamped, headDistance))
            {
                grabPoint = head.position + fromHead / headDistance * clamped;
                // Ajustar la distancia del rayo para que el joystick no "acumule" fuera del límite.
                m_GrabDistance = Mathf.Max(0f, Vector3.Dot(grabPoint - origin.position, origin.forward));
            }
        }

        // El panel mira hacia el usuario (forward alejándose de la cabeza, como el resto de la UI), sin rolar.
        Vector3 look = grabPoint - head.position;
        Quaternion targetRotation = look.sqrMagnitude > 0.0001f
            ? Quaternion.LookRotation(look.normalized, Vector3.up)
            : transform.rotation;
        Vector3 targetPosition = grabPoint + targetRotation * m_GrabOffsetLocal;

        float t = 1f - Mathf.Exp(-followSharpness * Time.deltaTime);
        transform.SetPositionAndRotation(
            Vector3.Lerp(transform.position, targetPosition, t),
            Quaternion.Slerp(transform.rotation, targetRotation, t));
        m_LastApplied = new Pose(transform.position, transform.rotation);
    }

    private void OnValidate()
    {
        minDistance = Mathf.Max(0.1f, minDistance);
        maxDistance = Mathf.Max(minDistance, maxDistance);
    }
}
