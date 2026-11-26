using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class ChillControl : MonoBehaviour, IParameterControlPanel, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [SerializeField] private Transform leverBase;
    [SerializeField] private Transform leverRotationBase;
    [SerializeField] private float maxDragDistance = 4f;
    [SerializeField] private float minAngle = 0f;
    [SerializeField] private float maxAngle = -60f;
    private Plane dragPlane;
    private Vector2 previousMousePosition;
    private float currentAngle;

    [SerializeField] private float leverBackLerpValue = 0.05f;
    [SerializeField] private float leverBackLerpMin = 0.01f;
    [SerializeField] private ReactorParameterType parameterType = ReactorParameterType.CoolantR;
    [SerializeField] private float coolantPerDistancePerState = 1f;

    private Reactor reactor = null;
    private bool dragging;

    private Camera mainCamera = null;
    [SerializeField] LocalAudioSourceManager localAudioSourceManager;
    public ReactorParameterType controlledParameterType => parameterType;

    public bool isMalfunctioning { get; set; }

    public Func<float> deltaOnClick
    {
        get
        {
            return () =>
            {
                Debug.Log("Delta on Click in Fuel Control");
                return 0f;
            };
        }
    }

    public Func<float> deltaOnState
    {
        get
        {
            return () =>
            {
                float currentAngle = (leverBase.localRotation.eulerAngles.x + Mathf.Abs(minAngle)) % 360;
                if(currentAngle > minAngle + Mathf.Abs(minAngle))
                {
                    float soundVolume = Mathf.InverseLerp(minAngle + Mathf.Abs(minAngle), maxAngle + Mathf.Abs(minAngle), currentAngle);
                    localAudioSourceManager.SetVolume(soundVolume);
                    localAudioSourceManager.PlayInLoop(SoundManager.Sound.ChillFaucet);
                    // play currentAngle/(minAngle + Mathf.Abs(minAngle))

                }
                else
                {
                    //stop
                    localAudioSourceManager.StopSound();
                }
                return currentAngle > minAngle + Mathf.Abs(minAngle) ? Mathf.InverseLerp(minAngle + Mathf.Abs(minAngle), maxAngle + Mathf.Abs(minAngle), currentAngle) * coolantPerDistancePerState : 0f;
            };
        }
    }

    // ---------- Unity methods

    private void Awake()
    {
        mainCamera = Camera.main;
        reactor = FindFirstObjectByType<Reactor>();
    }

    private void Update()
    {
        if (!dragging)
        {
            leverBase.localRotation = Quaternion.Euler(
                Mathf.LerpAngle(
                    leverBase.localRotation.eulerAngles.x,
                    minAngle,
                    leverBackLerpValue),
                0f,
                0f);

            if (Mathf.Abs(leverBase.localRotation.eulerAngles.x) < leverBackLerpMin)
                leverBase.localRotation = Quaternion.Euler(0f, 0f, 0f);
        }
    }

    // ---------- Event methods
    public void OnBeginDrag(PointerEventData eventData)
    {
        dragging = true;
        currentAngle = leverBase.localEulerAngles.x;
        if (currentAngle > 180f)
            currentAngle -= 360f;

        previousMousePosition = eventData.position;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!dragging)
            return;

        Vector3 axis = leverRotationBase.right;

        // Calculate dragging plane whose normal is the camera direction
        dragPlane = new Plane(
            mainCamera.transform.forward,
            leverRotationBase.position
        );

        // Recalcualte previous mouse position into the current dragging plane
        Ray previousRay = mainCamera.ScreenPointToRay(previousMousePosition);
        if (!dragPlane.Raycast(previousRay, out float previousDistance))
            return;

        Vector3 previousHit = previousRay.GetPoint(previousDistance);
        Vector3 updatedPreviousDirection = Vector3.ProjectOnPlane(
            previousHit - leverRotationBase.position,
            axis
        );
        if (updatedPreviousDirection.sqrMagnitude < 0.0001f)
            return;

        updatedPreviousDirection.Normalize();

        // Calculate current mouse position on the dragging plane
        Ray currentRay = mainCamera.ScreenPointToRay(eventData.position);

        if (!dragPlane.Raycast(currentRay, out float currentDistance))
            return;

        Vector3 currentHit = currentRay.GetPoint(currentDistance);
        Vector3 currentMouseDirection = Vector3.ProjectOnPlane(
            currentHit - leverRotationBase.position,
            axis
        );
        if (currentMouseDirection.sqrMagnitude < 0.0001f)
            return;

        currentMouseDirection.Normalize();

        // Calculate angle delta between OnDrag Events
        float deltaAngle = Vector3.SignedAngle(
            updatedPreviousDirection,
            currentMouseDirection,
            axis
        );
        // Set new angle
        currentAngle = Mathf.Clamp(
            currentAngle + deltaAngle,
            minAngle,
            maxAngle
        );
        Vector3 localEuler = leverBase.localEulerAngles;
        localEuler.x = currentAngle;
        leverBase.localEulerAngles = localEuler;
        // Store current mouse position as previous mouse position (for next OnDrag event)
        previousMousePosition = eventData.position;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        dragging = false;
    }
}
