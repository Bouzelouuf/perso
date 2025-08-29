using UnityEngine;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{
    [Header("Target Tracking")]
    public Transform target; // le joueur a suivre

    [Header("Follow Settings")]
    public float followSpeed = 2f; // Vitesse de suivi du joueur
    
    [Header("Zoom Settings")]
    public float currentZoomSize = 100f; // Taille actuelle de la vue
    public float minZoomSize = 100f; // Zoom maximum (vue rapprochée)
    public float maxZoomSize = 2000f; // Zoom minimum (vue éloignée)
    public float zoomSpeed = 500f; // Vitesse de changement de zoom

    private Camera cam;

    [Header("Map Navigation")]
    public float dragSensitivity = 200f;
    private bool isDragging = false;
    private Vector2 lastMousePosition;

    void Start()
    {
        cam = GetComponent<Camera>();
        if (cam == null)
        {
            //Debug.LogError("Aucune caméra trouvée sur cet objet !");
            return;
        }
        currentZoomSize = cam.orthographicSize;
    }
// late update pour rendere fluide , le player bouge dans update 
// et dans late update camera suis
    void LateUpdate()
    {
       // Debug.Log("LateUpdate appelée");
        
        // if (target != null)
        // {
        //     Debug.Log("Target trouvé : " + target.name);
        //     FollowTarget();
        // }
        // else
        // {
        //     Debug.Log("Target est NULL !");
        // }
        // Étape 1 : Gérer le zoom basé sur l'input du joueur
        HandleZoomInput();
        HandleMapNavigation();
        // Étape 2 : Suivre la cible si elle existe
        // if (target != null)
        // {
        //     FollowTarget();
        // }
        
        // Étape 3 : Appliquer le zoom calculé à la caméra
        //ApplyZoom();    
    }

    void HandleZoomInput()
    {
        float scroll = 0f;
        
        if (Mouse.current != null)
            scroll = Mouse.current.scroll.ReadValue().y / 120f;
        if (scroll != 0f)
        {
            //Debug.Log("entrer dans scroll != 0f et zoomspeed = " + zoomSpeed);
            currentZoomSize -= scroll * zoomSpeed;
        // molette vers le haut ( positif) = zoom donc reduire currentzoomsize
        // vers le bas , augment le current zoom size pour dezoom
         // Clamp seulement si nécessaire
            if (currentZoomSize < minZoomSize)
                currentZoomSize = minZoomSize;
            if (currentZoomSize > maxZoomSize)
                currentZoomSize = maxZoomSize;
            cam.orthographicSize = currentZoomSize;
        }
    }

    void FollowTarget()
    {
        Vector3 targetPos = new Vector3(target.position.x, target.position.y, -10f); // ← Force Z à -10
        Vector3 newPos = Vector3.Lerp(transform.position, targetPos, followSpeed * Time.deltaTime);
        transform.position = newPos;
    }

    void HandleMapNavigation()
    {
        Vector2 currentMousePos = Mouse.current.position.ReadValue();
        
        if (Mouse.current.leftButton.wasPressedThisFrame) // Début du drag
        {
            isDragging = true;
            lastMousePosition = currentMousePos;
        }
        
        if (Mouse.current.leftButton.isPressed && isDragging) // Pendant le drag
        {
            Vector2 mouseDelta = currentMousePos - lastMousePosition;
            transform.position -= new Vector3(mouseDelta.x, mouseDelta.y, 0) * dragSensitivity * Time.deltaTime;
            lastMousePosition = currentMousePos;
        }
        
        if (Mouse.current.leftButton.wasReleasedThisFrame) // Fin du drag
        {
            isDragging = false;
        }
    }

}