using UnityEngine;
using UnityEngine.UI;

public class TutorialManager : MonoBehaviour
{
    public GameObject tutorialPanel;
    public GameObject startPanel;
    public Text titleText;
    public Text contentText;
    public Image iconImage;

    public Sprite boxSprite;
    public Sprite locationSprite;
    public Sprite thunderSprite;
    public Sprite clockSprite;
    public Sprite controlsSprite;

    private int step = 0;

    public void StartTutorial()
    {
        tutorialPanel.SetActive(true);
        step = 0;
        ShowStep();
    }

    public void NextStep()
    {
        step++;
        ShowStep();
    }

    public void PreviousStep()
    {
        step--;
        ShowStep();
    }
    
    void EndTutorial()
    {
        tutorialPanel.SetActive(false);
        startPanel.SetActive(true);
        step = 0; // reset lại step
    }

    void ShowStep()
    {
        switch (step)
        {
            case 0:
                titleText.text = "Welcome Driver!";
                contentText.text = "1. Bạn có 2 phút để giao toàn bộ kiện hàng.";
                iconImage.sprite = clockSprite;
                iconImage.gameObject.SetActive(true);
                break;

            case 1:
                titleText.text = "Điều khiển";
                contentText.text = "2. WASD hoặc phím mũi tên để điều khiển xe.";
                iconImage.sprite = controlsSprite;
                iconImage.gameObject.SetActive(true);
                break;

            case 2:
                titleText.text = "Nhận hàng";
                contentText.text = "3. Chạm vào kiện hàng để nhận.";
                iconImage.sprite = boxSprite;
                iconImage.gameObject.SetActive(true);
                break;

            case 3:
                titleText.text = "Giao hàng";
                contentText.text = "4. Mang hàng đến điểm màu đỏ.";
                iconImage.sprite = locationSprite;
                iconImage.gameObject.SetActive(true);
                break;

            case 4:
                titleText.text = "Tăng tốc";
                contentText.text = "5. Chạm tia sét để tăng tốc 2 giây và có thể cộng dồn tối đa 2 lần.";
                iconImage.sprite = thunderSprite;
                iconImage.gameObject.SetActive(true);
                break;

            default:
                EndTutorial();
                break;
        }
    }
}