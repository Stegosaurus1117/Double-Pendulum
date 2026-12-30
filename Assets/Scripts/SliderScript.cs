using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class SliderScript : MonoBehaviour
{
    public float Power = 10;

    public float Rotation;

    public Slider rotSlider;
    [SerializeField] private TextMeshProUGUI rotsliderText;

    [SerializeField] private Slider powSlider;
    [SerializeField] private TextMeshProUGUI powsliderText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rotSlider.onValueChanged.AddListener((v) =>
        {
            rotsliderText.text = "Rotation: " + v.ToString() + "°";
            Rotation = v;
        });

        powSlider.onValueChanged.AddListener((v) =>
        {
            powsliderText.text = "Power: " + v.ToString();
            Power = v;

        });
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
