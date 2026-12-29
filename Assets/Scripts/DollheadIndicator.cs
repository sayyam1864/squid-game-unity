using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DollHeadIndicator : MonoBehaviour
{
    [Header("Doll Head Reference")]
    public Transform dollHead; // Assign DollHead transform

    [Header("UI Elements")]
    public RectTransform headIndicatorUI; // Head image
    public TextMeshProUGUI actionText;    // Text for RUN/STOP

    [Header("Colors")]
    public Color greenColor = Color.green;
    public Color redColor = Color.red;

    [Tooltip("Angle threshold to switch RED/STOP (degrees)")]
    public float redThresholdAngle = 90f;

    private Image headImage;
    private Quaternion initialDollRotation;
    private Quaternion initialUIRotation;

    private void Start()
    {
        if (dollHead == null || headIndicatorUI == null || actionText == null)
        {
            Debug.LogError("Assign dollHead, headIndicatorUI, and actionText in Inspector!");
            enabled = false;
            return;
        }

        headImage = headIndicatorUI.GetComponent<Image>();
        if (headImage == null)
        {
            Debug.LogError("HeadIndicator must have an Image component!");
        }

        initialDollRotation = dollHead.localRotation;
        initialUIRotation = headIndicatorUI.localRotation;
    }

    private void Update()
    {
        // 1. Track doll head rotation
        Quaternion delta = Quaternion.Inverse(initialDollRotation) * dollHead.localRotation;
        headIndicatorUI.localRotation = initialUIRotation * delta;

        // 2. Calculate angle difference
        float angle = Quaternion.Angle(initialDollRotation, dollHead.localRotation);

        // 3. Update color and text
        if (angle >= redThresholdAngle)
        {
            headImage.color = redColor;
            actionText.text = "STOP";
        }
        else
        {
            headImage.color = greenColor;
            actionText.text = "RUN";
        }
    }
}
