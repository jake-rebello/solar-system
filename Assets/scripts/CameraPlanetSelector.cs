using UnityEngine;
using UnityEngine.InputSystem;
public class CameraPlanetSelector : MonoBehaviour
{
 [Header("Input Actions")]
 [SerializeField] private InputActionReference clickAction;
 [SerializeField] private InputActionReference pointerPositionAction;
 [Header("Camera Settings")]
 [SerializeField] private Camera mainCamera;
 [SerializeField] private Transform target;
 [SerializeField] private float maxRayDistance = 1000f;
 [SerializeField] private LayerMask selectableLayers = ~0;
 [Header("Zoom Settings")]
 [SerializeField] private bool zoomOnClick = true;
 [SerializeField] private float zoomMultiplier = 60f;
 [SerializeField] private float minFieldOfView = 12f;
 [SerializeField] private float maxFieldOfView = 60f;
 private void Awake()
 {
 if (mainCamera == null)
 {
 mainCamera = Camera.main;
 }
 }
 private void OnEnable()
 {
 if (clickAction != null)
 {
 clickAction.action.performed += OnClickPerformed;
 clickAction.action.Enable();
 }
 if (pointerPositionAction != null)
 {
 pointerPositionAction.action.Enable();
 }
 }
 private void OnDisable()
 {
 if (clickAction != null)
 {
 clickAction.action.performed -= OnClickPerformed;
 clickAction.action.Disable();
 }
 if (pointerPositionAction != null)
 {
 pointerPositionAction.action.Disable();
 }
 }
 private void LateUpdate()
 {
 if (target != null)
 {
 transform.LookAt(target.position);
 }
 }
 private void OnClickPerformed(InputAction.CallbackContext context)
 {
 if (mainCamera == null || pointerPositionAction == null)
 {
 return;
 }
 Vector2 screenPosition =
pointerPositionAction.action.ReadValue<Vector2>();
Ray ray = mainCamera.ScreenPointToRay(screenPosition);
 if (Physics.Raycast(ray, out RaycastHit hit, maxRayDistance,
selectableLayers))
 {
 target = hit.transform;
 Debug.Log("Camera target changed to: " + target.name);
 if (zoomOnClick)
 {
 float newFieldOfView = Mathf.Clamp(
 zoomMultiplier * target.localScale.x,
minFieldOfView,
maxFieldOfView
 );
 mainCamera.fieldOfView = newFieldOfView;
 }
 }
 }
}