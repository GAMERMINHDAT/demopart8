using UnityEngine;
using UnityEngine.UI;

public class GameHUD : MonoBehaviour
{
    public Text timerText;
    public Text hpText;

    void Update()
    {
        if (GameManager.Instance == null) return;

        // Update timer
        if (timerText != null)
        {
            float remaining = GameManager.Instance.GetRemainingTime();
            timerText.text = $"TIME: {Mathf.CeilToInt(remaining)}";
        }

        // Update HP
        if (hpText != null)
        {
            GameObject player = GameObject.FindWithTag("Player");
            if (player != null)
            {
                PlayerHealth ph = player.GetComponent<PlayerHealth>();
                if (ph != null)
                {
                    hpText.text = $"HP: {Mathf.CeilToInt(ph.currentHealth)}";
                    hpText.color = ph.currentHealth > 50 ? Color.green :
                                   ph.currentHealth > 25 ? Color.yellow : Color.red;
                }
            }
        }
    }
}
