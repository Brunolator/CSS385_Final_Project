// A button that lets you spawn draggable objects into the level
// Configurable maximum object count that displays the current number remaining
// (negative maximum count means unlimited)
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TrayItem : MonoBehaviour
{
    public GameObject itemSpawn;
    public Transform spawnPoint;
    public int max = 3; // negative values mean unlimited
    bool unlimited;
    private static Sprite numberCircleSprite;
    private TextMeshProUGUI numberText;
    private float numberCircleSize = 24f;
    private static int numObjectsCreated = 0;
    private Vector2 spawnOffset = new Vector3(0.25f, -0.25f, 0f);
    private GameObject numberCircle;
    private int remaining;
    private Button button;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void OnGameStart()
    {
        numberCircleSprite = Resources.Load<Sprite>("number-circle");
        Assert.NotNull(numberCircleSprite);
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
        // make sure button spawns in board when clicked
        button.onClick.AddListener(Spawn);
        // make sure button is interactable
        button.interactable = unlimited || remaining > 0;
        numObjectsCreated = 0;

        if (!unlimited)
        {
            CreateNumberCircle();
        }
    }

    void Spawn()
    {
        // skip if level running spawn limit has been reached
        if (LevelManager.isRunning || (!unlimited && remaining <= 0))
        {
            Debug.Log(LevelManager.isRunning + " " + max + " " + remaining);
            return;
        }

        // Spawn the new object with an offset baseed on number created
        Vector3 currentSpawnOffset = (numObjectsCreated % 5) * spawnOffset;
        GameObject spawned = Instantiate(itemSpawn, spawnPoint.position + currentSpawnOffset, spawnPoint.rotation);

        // reduce the amount of boards you can work with
        if (!unlimited)
        {
            remaining--;
            numberText.text = remaining.ToString();
            button.interactable = unlimited || remaining > 0;
        }
        numObjectsCreated++;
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
        numberText.fontSize = 16f;
        numberText.color = Color.black;
        numberText.alignment = TextAlignmentOptions.Center;
    }
}
