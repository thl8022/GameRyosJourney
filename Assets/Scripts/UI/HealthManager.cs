using UnityEngine;
using UnityEngine.UI;

public class HealthManager : MonoBehaviour
{
    [Header("Hearts UI")]
    public Sprite fullHeart;
    public Sprite emptyHeart;
    public Image[] hearts;

    [Header("Configuração")]
    public int maxHearts = 3;
    private int currentHearts;

    void Start()
    {
        currentHearts = maxHearts;
        UpdateHeartsUI();
    }

    public void SetHearts(int heartsCount)
    {
        currentHearts = Mathf.Clamp(heartsCount, 0, maxHearts);
        UpdateHeartsUI();
    }

    private void UpdateHeartsUI()
    {
        if (hearts == null || hearts.Length == 0) return;

        for (int i = 0; i < hearts.Length; i++)
        {
            if (i < currentHearts)
                hearts[i].sprite = fullHeart;
            else
                hearts[i].sprite = emptyHeart;
        }
    }
}
