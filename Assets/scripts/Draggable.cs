// Lets players drag around objects in the level
using UnityEngine;
using UnityEngine.InputSystem;

public class Draggable : MonoBehaviour
{
    public Color selectColor;
    [SerializeField] protected GameObject overlayPrefab;
    protected GameObject overlay;
    protected Rigidbody2D rigidbody;
    private TrayItem whoSpawnedMe;
    private SpriteRenderer spriteRenderer;
    private Color defaultColor;
    protected static Draggable currentlySelected; // One selected draggable at a time
    private static int lastFrameSetSelected = -1;
    private Vector2 overlayOffset = new Vector2(0, -1);
    Vector3 clickOffset; // Offset of mouse click and object coordinates
    Vector3 spotToMoveNext; // Stores the location to move to
    bool shouldMoveRigidBody;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected virtual void Awake()
    {
        rigidbody = GetComponent<Rigidbody2D>();

        // A draggable should never be static (for performence)
        if (rigidbody.bodyType == RigidbodyType2D.Static)
        {
            rigidbody.bodyType = RigidbodyType2D.Kinematic;
        }

        // Initialize movement variables
        spotToMoveNext = rigidbody.transform.position;
        shouldMoveRigidBody = false;

        // Set sprite renderer and color
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            defaultColor = spriteRenderer.color;
        }

        // Create the overlay
        if (overlayPrefab != null)
        {
            overlay = Instantiate(overlayPrefab, Vector3.zero, Quaternion.identity);
            overlay.transform.position = rigidbody.position + overlayOffset;
            overlay.SetActive(false);
        }
    }

    // Update is called once per frame
    protected virtual void Update()
    {
        // do nothing if simulation is running
        if (LevelManager.isRunning)
        {
            if (this == currentlySelected) ClearSelected();
            return;
        }

        // get mouse coordinates
        Vector3 mouseCoord = GetMouseCoordinates();
        // if mouse was just clicked
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            // Using static frame counter to run exactly once per click among draggables, set selected
            if (lastFrameSetSelected != Time.frameCount)
            {
                lastFrameSetSelected = Time.frameCount;
                SetSelectedFromMouse();
            }

            // If I am being clicked on, save offset between mouse pointer and object coordinates
            if (IsSelected())
            {
                clickOffset = transform.position - mouseCoord;
            }
        }

        // If selected and backspace is held, delete my object's root object
        if (IsSelected() && Keyboard.current.backspaceKey.isPressed)
        {
            // Even if there are other draggables in the root, only this one needs to call OnSpawnedObjectDeleted
            whoSpawnedMe.OnSpawnedObjectDeleted();
            Destroy(overlay);
            Destroy(transform.root.gameObject);
        }

        // if dragging is active and left click is being held, change board positions
        if (IsSelected() && Mouse.current.leftButton.isPressed)
        {
            Move(mouseCoord + clickOffset);
        }
    }

    // Move the rigidbody directly so that the rigidbody position updates immediately
    protected virtual void FixedUpdate()
    {
        if (shouldMoveRigidBody)
        {
            rigidbody.MovePosition((Vector2)spotToMoveNext);
            shouldMoveRigidBody = false;
            if (overlay != null)
            {
                overlay.transform.position = rigidbody.position + overlayOffset;
            }
        }
    }

    protected virtual void Move(Vector3 destination)
    {
        // Do not move beyond the camera bounds
        Camera cam = Camera.main;
        float halfCamHeight = cam.orthographicSize;
        float halfCamWidth = halfCamHeight * cam.aspect;
        float minX = cam.transform.position.x - halfCamWidth + transform.localScale.x / 4;
        float maxX = cam.transform.position.x + halfCamWidth - transform.localScale.x / 4;
        float minY = cam.transform.position.y - halfCamHeight + transform.localScale.y / 4;
        float maxY = cam.transform.position.y + halfCamHeight - +transform.localScale.y / 4;
        destination.x = Mathf.Min(Mathf.Max(destination.x, minX), maxX);
        destination.y = Mathf.Min(Mathf.Max(destination.y, minY), maxY);

        // Perform the movement
        spotToMoveNext = destination;
        shouldMoveRigidBody = true;
    }

    protected virtual void OnJustSelected()
    {
        if (overlay != null)
        {
            overlay.SetActive(true);
        }
    }
    protected virtual void OnNoLongerSelected()
    {
        if (overlay != null)
        {
            overlay.SetActive(false);
        }
    }

    // Updates the color based on the given value of selected
    protected void UpdateColor(bool selected)
    {
        if (spriteRenderer != null)
        {
            spriteRenderer.color = selected == this ? selectColor : defaultColor;
        }
    }

    // Returns whether this object is currently being dragged
    public bool IsBeingDragged()
    {
        return this == currentlySelected && Mouse.current.leftButton.isPressed;
    }

    // Returns whether this object is currently selected
    public bool IsSelected()
    {
        return this == currentlySelected;
    }

    public void SetWhoSpawnedMe(TrayItem spawner)
    {
        whoSpawnedMe = spawner;
    }

    // Returns whether the currently selected draggable is actively being dragged
    public static bool SomethingIsBeingDragged()
    {
        return currentlySelected != null && currentlySelected.IsBeingDragged();
    }

    // select 1 board based on mouse coordinates
    static protected void SetSelectedFromMouse()
    {
        Physics2D.SyncTransforms();
        Collider2D[] hits = Physics2D.OverlapPointAll(GetMouseCoordinates());
        bool hitCurrentlySelectedObject = false;
        // Iterate all the collideres
        for (int i = 0; i < hits.Length; i++)
        {
            // If the collider is a draggable that isn't already selected, choose that one as selected
            if (hits[i].TryGetComponent<Draggable>(out Draggable newSelection))
            {
                if (newSelection == currentlySelected)
                {
                    hitCurrentlySelectedObject = true;
                    continue;
                }
                SetSelected(newSelection);
                return;
            }
        }
        // If clicking nothing draggable, including the currently selected object, deselect
        if (!hitCurrentlySelectedObject)
        {
            ClearSelected();
        }
    }

    // set the selected draggable to the given draggable
    static protected void SetSelected(Draggable newSelection)
    {
        ClearSelected();
        currentlySelected = newSelection;
        currentlySelected.UpdateColor(true);
        currentlySelected.OnJustSelected();
    }

    // clear the selected draggable
    static protected void ClearSelected()
    {
        if (currentlySelected == null)
        {
            return;
        }
        currentlySelected.UpdateColor(false);
        currentlySelected.OnNoLongerSelected();
        currentlySelected = null;
    }

    // Returns mouse click as a Vector3 so it's compatible with transform.position
    static protected Vector3 GetMouseCoordinates()
    {
        Vector3 coord = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        // prevents vector from going off coordinates
        coord.z = 0;
        return coord;
    }
}
