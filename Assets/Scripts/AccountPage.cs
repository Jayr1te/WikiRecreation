using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEditor.ShaderGraph.Internal;

public class AccountPage : MonoBehaviour
{

    public GameObject UsernameText;
    public GameObject EmailText;
    public GameObject RedSlider;
    public GameObject GreenSlider;
    public GameObject BlueSlider;
    public GameObject AccountIcon;
    public GameObject successText;

    float successTextTimer = 0.0f;
    float red;
    float green;
    float blue;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        RedSlider.GetComponent<Slider>().value = GlobalVars.accountColor.r;
        GreenSlider.GetComponent<Slider>().value = GlobalVars.accountColor.g;
        BlueSlider.GetComponent<Slider>().value = GlobalVars.accountColor.b;
        AccountIcon.GetComponent<Image>().color = GlobalVars.accountColor;

        red = RedSlider.GetComponent<Slider>().value;
        green = GreenSlider.GetComponent<Slider>().value;
        blue = BlueSlider.GetComponent<Slider>().value;

        RedSlider.GetComponent<Slider>().onValueChanged.AddListener(HandleRedSliderChange);
        GreenSlider.GetComponent<Slider>().onValueChanged.AddListener(HandleGreenSliderChange);
        BlueSlider.GetComponent<Slider>().onValueChanged.AddListener(HandleBlueSliderChange);

        UsernameText.GetComponent<TMP_Text>().text = GlobalVars.accountUsername;
        var usernameText = GlobalVars.accountUsername;
        var usernameIndex = GlobalVars.usernames.IndexOf(usernameText);
        EmailText.GetComponent<TMP_Text>().text = GlobalVars.emails[usernameIndex];
    }

    // Update is called once per frame
    void Update()
    {
        //red = RedSlider.GetComponent<Slider>().value;
        //green = GreenSlider.GetComponent<Slider>().value;
        //blue = BlueSlider.GetComponent<Slider>().value;

        if (successTextTimer > 0)
        {
            successText.SetActive(true);
            successTextTimer -= Time.deltaTime;
        }
        else
        {
            successText.SetActive(false);
        }
    }

    public void ApplyColor()
    {
        var red = RedSlider.GetComponent<Slider>().value;
        var green = GreenSlider.GetComponent<Slider>().value;
        var blue = BlueSlider.GetComponent<Slider>().value;
        GlobalVars.accountColor = new Color(red,green,blue);
        
        var usernameText = GlobalVars.accountUsername;
        var usernameIndex = GlobalVars.usernames.IndexOf(usernameText);
        GlobalVars.colors[usernameIndex] = new Color(red,green,blue);
        successTextTimer = 2.5f;
    }

    private void HandleRedSliderChange(float newRed)
    {
        red = newRed;
        AccountIcon.GetComponent<Image>().color = new Color(red,green,blue);
    }

    private void HandleGreenSliderChange(float newGreen)
    {
        green = newGreen;
        AccountIcon.GetComponent<Image>().color = new Color(red,green,blue);
    }

    private void HandleBlueSliderChange(float newBlue)
    {
        blue = newBlue;
        AccountIcon.GetComponent<Image>().color = new Color(red,green,blue);
    }

    private void Oestroy()
    {
        RedSlider.GetComponent<Slider>().onValueChanged.RemoveListener(HandleRedSliderChange);
        GreenSlider.GetComponent<Slider>().onValueChanged.RemoveListener(HandleGreenSliderChange);
        BlueSlider.GetComponent<Slider>().onValueChanged.RemoveListener(HandleBlueSliderChange);
    }
}
