// A button that lets you spawn draggable objects into the level
// Configurable maximum object count that displays the current number remaining
// (negative maximum count means unlimited)
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TrayItem : MonoBehaviour
{
    public GameObject itemSpawn;
    public Transform spawnPoint;
    public string spawnedObjectName;
    public AudioClip sfx;
    public int max = 3; // negative values mean unlimited
    public Vector2 spawnViewport = new Vector2(0.5f, 0.6f);   // 0-1 across and up the screen
    AudioSource source;
    bool unlimited;
    private static Sprite numberCircleSprite;
    private float numberCircleSize = 40f;
    private TextMeshProUGUI numberText;
    private float nameTextSize = 28f;
    private static int numObjectsCreated = 0;
    private Vector2 spawnOffset = new Vector3(0.25f, -0.25f, 0f);
    private GameObject numberCircle;
    private int remaining;
    private Button button;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void OnGameStart()
    {
        numberCircleSprite = Resources.Load<Sprite>("number-circle");
    }

    void Awake()
    {
        unlimited = max < 0;
        if (!unlimited)
        {
            // initialize the amount you can have from the max
            remaining = max;
        }
        // initialize button
        button = GetComponent<Button>();
        // initialize audio source from parent
        source = GetComponent<AudioSource>();
        // make sure button spawns in board when clicked
        button.onClick.AddListener(Spawn);
        // make sure button is interactable
        button.interactable = unlimited || remaining > 0;
        numObjectsCreated = 0;

        // If there is no image attached to me, create it from the prefab
        if (TryGetComponent<Image>(out Image image) && image.sprite == null && itemSpawn.TryGetComponent<SpriteRenderer>(out SpriteRenderer otherSprite))
        {
            image.sprite = otherSprite.sprite;
        }

        if (name != null)
        {
            CreateNameText();
        }
        if (!unlimited)
        {
            CreateNumberCircle();
        }
    }

    void Spawn()
    {
        Debug.Log("Tray clicked. isRunning=" + LevelManager.isRunning + ", remaining=" + remaining);
        // skip if level running spawn limit has been reached
        if (LevelManager.isRunning || (!unlimited && remaining <= 0))
        {
            return;
        }

        source.PlayOneShot(sfx, 1f);
        Debug.Log("itemSpawn=" + itemSpawn + ", spawnPoint=" + spawnPoint);
        // Spawn the new object with an offset baseed on number created
        Vector3 currentSpawnOffset = (numObjectsCreated % 5) * spawnOffset;
       Vector3 spawnPos = Camera.main.ViewportToWorldPoint(new Vector3(spawnViewport.x, spawnViewport.y, 0f));
        spawnPos.z = 0f;
        GameObject spawned = Instantiate(itemSpawn, spawnPos + currentSpawnOffset, Quaternion.identity);
        Debug.Log("Spawned at " + spawned.transform.position);
        // Find all draggable objects in the spawned object, and tell them who they were spawned by
        Draggable[] draggables = spawned.GetComponentsInChildren<Draggable>();
        foreach (Draggable draggable in draggables)
        {
            draggable.SetWhoSpawnedMe(this);
        }

        if (!unlimited)
        {
            // Reduce the remaining object count
            SetRemaining(remaining - 1);
            button.interactable = unlimited || remaining > 0;
        }
        Debug.Log("Tray clicked. remaining=" + remaining + ", paused=" + PauseMenu.paused);
        numObjectsCreated++;
    }

    public void OnSpawnedObjectDeleted()
    {
        if (!unlimited)
        {
            SetRemaining(Mathf.Min(remaining + 1, max));
        }
    }

    private void SetRemaining(int amount)
    {
        if (unlimited)
        {
            return;
        }
        remaining = amount;
        numberText.text = remaining.ToString();
        button.interactable = unlimited || remaining > 0;
    }

    private void CreateNameText()
    {
        GameObject nameTextObj = new GameObject("nameText-" + name);
        nameTextObj.transform.SetParent(transform, false);
        nameTextObj.transform.localPosition -= new Vector3(0f, GetComponent<RectTransform>().rect.height / 2 + 20f);
        TextMeshProUGUI nameText = nameTextObj.AddComponent<TextMeshProUGUI>();
        nameText.text = spawnedObjectName;
        nameText.fontSize = nameTextSize;
        nameText.color = Color.white;
        nameText.alignment = TextAlignmentOptions.Center;
    }

    private void CreateNumberCircle()
    {
        // Make the sprite with the circle
        numberCircle = new GameObject("numberCircle-" + name);
        // Set parent to me
        numberCircle.transform.SetParent(transform, false);
        // Add the sprite
        Image image = numberCircle.AddComponent<Image>();
        image.sprite = numberCircleSprite;
        // Bring to corner
        RectTransform parentRect = GetComponent<RectTransform>();
        RectTransform spriteTransform = numberCircle.GetComponent<RectTransform>();
        spriteTransform.position = parentRect.position;
        spriteTransform.anchoredPosition += new Vector2(parentRect.rect.width / 2f - numberCircleSize / 4, -parentRect.rect.height / 2f + numberCircleSize / 4);
        spriteTransform.sizeDelta = new Vector2(numberCircleSize, numberCircleSize);

        // Make the text that has the number of objects remaining
        GameObject numberTextObj = new GameObject("numberText-" + name);
        numberTextObj.transform.SetParent(numberCircle.transform, false);
        numberText = numberTextObj.AddComponent<TextMeshProUGUI>();
        numberText.text = remaining.ToString();
        numberText.fontSize = numberCircleSize * 3 / 4;
        numberText.color = Color.black;
        numberText.alignment = TextAlignmentOptions.Center;
    }
}
