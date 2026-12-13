using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
#if !UNITY_2021_2_OR_NEWER
using UnityEditor.Experimental.SceneManagement;
#endif
#endif

/// <summary>
/// Simple decorative motion (float, move, spin, wobble, pulse) that works entirely
/// in LOCAL space. The object keeps its starting local position/rotation/scale as a
/// "home" and moves around it, so it always stays in relation to its parent.
///
/// Put this on the object you want to animate. If that object is also moved by
/// something else (another script, an Animator), put it on a child object instead,
/// because this script owns localPosition / localRotation / localScale.
///
/// Tick "Preview In Editor" to see the motion in the Scene view without entering
/// Play mode. While previewing, the object is driven by this script, so untick it
/// before repositioning the object. The original transform is restored when
/// previewing stops, before the scene or prefab is saved, and before entering Play mode.
/// </summary>
[ExecuteAlways]
[DisallowMultipleComponent]
public class DecorativeMotion : MonoBehaviour
{
    [Header("General")]
    [Tooltip("Play the motion in edit mode (Scene view) without entering Play mode.")]
    public bool previewInEditor = false;

    [Tooltip("Ignore Time.timeScale in Play mode (useful for menus / paused games).")]
    public bool useUnscaledTime = false;

    [Tooltip("Start at a random point in time so many copies don't move in sync.")]
    public bool randomizeStartTime = false;

    [Tooltip("Restore the original local transform when this component is disabled in Play mode.")]
    public bool resetOnDisable = true;

    // ---------------------------------------------------------------------

    [Header("Float / Bob (smooth looping offset)")]
    public bool bob = true;

    [Tooltip("Maximum distance from the home position on each local axis.")]
    public Vector3 bobAmplitude = new Vector3(0f, 0.25f, 0f);

    [Tooltip("Cycles per second.")]
    [Min(0f)] public float bobFrequency = 0.5f;

    [Tooltip("Per-axis phase offset in cycles (0-1). Offset X and Z by 0.25 to get a circular path, for example.")]
    public Vector3 bobPhase = Vector3.zero;

    [Tooltip("Use the curve below instead of a plain sine wave.")]
    public bool useCustomBobCurve = false;

    [Tooltip("One full cycle: time 0-1 on the horizontal axis, value -1 to 1 on the vertical axis.")]
    public AnimationCurve bobCurve = new AnimationCurve(
        new Keyframe(0f, 0f, 6.2832f, 6.2832f),
        new Keyframe(0.25f, 1f, 0f, 0f),
        new Keyframe(0.75f, -1f, 0f, 0f),
        new Keyframe(1f, 0f, 6.2832f, 6.2832f));

    // ---------------------------------------------------------------------

    [Header("Move (back and forth between home and home + offset)")]
    public bool move = false;

    [Tooltip("Local-space offset to travel to.")]
    public Vector3 moveOffset = new Vector3(1f, 0f, 0f);

    [Tooltip("Seconds for a one-way trip.")]
    [Min(0.01f)] public float moveDuration = 2f;

    [Tooltip("Ease in and out at each end.")]
    public bool smoothMove = true;

    // ---------------------------------------------------------------------

    [Header("Spin (continuous rotation)")]
    public bool spin = false;

    [Tooltip("Degrees per second around each local axis.")]
    public Vector3 spinSpeed = new Vector3(0f, 45f, 0f);

    // ---------------------------------------------------------------------

    [Header("Wobble (rocking back and forth)")]
    public bool wobble = false;

    [Tooltip("Maximum angle in degrees on each local axis.")]
    public Vector3 wobbleAmplitude = new Vector3(0f, 0f, 10f);

    [Tooltip("Cycles per second.")]
    [Min(0f)] public float wobbleFrequency = 0.4f;

    [Tooltip("Per-axis phase offset in cycles (0-1).")]
    public Vector3 wobblePhase = Vector3.zero;

    // ---------------------------------------------------------------------

    [Header("Pulse (scale breathing)")]
    public bool pulse = false;

    [Tooltip("Scale change as a fraction of the original scale (0.1 = +/-10%).")]
    public float pulseAmount = 0.1f;

    [Min(0f)] public float pulseFrequency = 0.5f;

    // ---------------------------------------------------------------------

    private Vector3 _homePosition;
    private Quaternion _homeRotation;
    private Vector3 _homeScale;
    private float _time;

    private void Awake()
    {
        // In edit mode the home is captured when a preview starts instead.
        if (!Application.isPlaying) return;

        CaptureHome();

        if (randomizeStartTime)
            _time = Random.Range(0f, 1000f);
    }

    private void Update()
    {
        // Edit mode is driven by EditorTick (Update is not called continuously there).
        if (!Application.isPlaying) return;

        Tick(useUnscaledTime ? Time.unscaledDeltaTime : Time.deltaTime);
    }

    private void Tick(float deltaTime)
    {
        _time += deltaTime;
        Apply();
    }

    private void Apply()
    {
        // --- Position ---
        Vector3 offset = Vector3.zero;

        if (bob)
        {
            offset += new Vector3(
                bobAmplitude.x * Wave(_time * bobFrequency + bobPhase.x),
                bobAmplitude.y * Wave(_time * bobFrequency + bobPhase.y),
                bobAmplitude.z * Wave(_time * bobFrequency + bobPhase.z));
        }

        if (move)
        {
            float t = Mathf.PingPong(_time / moveDuration, 1f);
            if (smoothMove) t = Mathf.SmoothStep(0f, 1f, t);
            offset += moveOffset * t;
        }

        transform.localPosition = _homePosition + offset;

        // --- Rotation ---
        Quaternion rot = _homeRotation;

        if (wobble)
        {
            Vector3 angles = new Vector3(
                wobbleAmplitude.x * Mathf.Sin((_time * wobbleFrequency + wobblePhase.x) * Mathf.PI * 2f),
                wobbleAmplitude.y * Mathf.Sin((_time * wobbleFrequency + wobblePhase.y) * Mathf.PI * 2f),
                wobbleAmplitude.z * Mathf.Sin((_time * wobbleFrequency + wobblePhase.z) * Mathf.PI * 2f));
            rot *= Quaternion.Euler(angles);
        }

        if (spin)
        {
            // Repeat keeps the angle small so precision doesn't degrade over long sessions.
            Vector3 angles = new Vector3(
                Mathf.Repeat(spinSpeed.x * _time, 360f),
                Mathf.Repeat(spinSpeed.y * _time, 360f),
                Mathf.Repeat(spinSpeed.z * _time, 360f));
            rot *= Quaternion.Euler(angles);
        }

        transform.localRotation = rot;

        // --- Scale ---
        if (pulse)
        {
            float s = 1f + pulseAmount * Mathf.Sin(_time * pulseFrequency * Mathf.PI * 2f);
            transform.localScale = _homeScale * s;
        }
        else
        {
            transform.localScale = _homeScale;
        }
    }

    /// <summary>Returns a value in roughly -1..1 for a given number of cycles.</summary>
    private float Wave(float cycles)
    {
        if (useCustomBobCurve)
            return bobCurve.Evaluate(Mathf.Repeat(cycles, 1f));

        return Mathf.Sin(cycles * Mathf.PI * 2f);
    }

    /// <summary>Use the current local transform as the new "home". Call this if you reposition the object at runtime.</summary>
    public void CaptureHome()
    {
        _homePosition = transform.localPosition;
        _homeRotation = transform.localRotation;
        _homeScale = transform.localScale;
    }

    /// <summary>Snap back to the home transform.</summary>
    public void ResetToHome()
    {
        transform.localPosition = _homePosition;
        transform.localRotation = _homeRotation;
        transform.localScale = _homeScale;
    }

    // =====================================================================
    // Editor preview
    // =====================================================================
#if UNITY_EDITOR
    private bool _previewActive;
    private double _lastEditorTime;

    private void OnEnable()
    {
        if (Application.isPlaying) return;

        EditorApplication.update += EditorTick;
        EditorApplication.playModeStateChanged += OnPlayModeStateChanged;
        EditorSceneManager.sceneSaving += OnSceneSaving;
        PrefabStage.prefabSaving += OnPrefabSaving;
    }

    private void OnDisable()
    {
        EditorApplication.update -= EditorTick;
        EditorApplication.playModeStateChanged -= OnPlayModeStateChanged;
        EditorSceneManager.sceneSaving -= OnSceneSaving;
        PrefabStage.prefabSaving -= OnPrefabSaving;

        if (!Application.isPlaying)
        {
            // Edit mode: only undo our own preview, never touch the transform otherwise.
            StopPreview();
            return;
        }

        if (resetOnDisable)
            ResetToHome();
    }

    private void EditorTick()
    {
        if (this == null) return; // destroyed while the callback was still registered
        if (Application.isPlaying || EditorApplication.isPlayingOrWillChangePlaymode) return;

        if (!previewInEditor)
        {
            StopPreview();
            return;
        }

        if (!_previewActive)
            StartPreview();

        // Throttle to roughly 60 updates per second.
        double now = EditorApplication.timeSinceStartup;
        float dt = (float)(now - _lastEditorTime);
        if (dt < 1f / 60f) return;
        _lastEditorTime = now;

        Tick(Mathf.Min(dt, 0.1f)); // clamp so long editor stalls don't cause a jump

        SceneView.RepaintAll();
        EditorApplication.QueuePlayerLoopUpdate(); // refreshes the Game view too
    }

    private void StartPreview()
    {
        CaptureHome();
        _time = randomizeStartTime ? Random.Range(0f, 1000f) : 0f;
        _lastEditorTime = EditorApplication.timeSinceStartup;
        _previewActive = true;
    }

    private void StopPreview()
    {
        if (!_previewActive) return;

        _previewActive = false;
        ResetToHome();
        SceneView.RepaintAll();
    }

    // Make sure the animated pose is never baked into the scene / play-mode copy.

    private void OnPlayModeStateChanged(PlayModeStateChange state)
    {
        if (state == PlayModeStateChange.ExitingEditMode)
            StopPreview();
    }

    private void OnSceneSaving(UnityEngine.SceneManagement.Scene scene, string path)
    {
        if (_previewActive && scene == gameObject.scene)
            ResetToHome(); // preview resumes from the same home on the next tick
    }

    private void OnPrefabSaving(GameObject prefabRoot)
    {
        if (_previewActive && transform.IsChildOf(prefabRoot.transform))
            ResetToHome();
    }
#endif
}
