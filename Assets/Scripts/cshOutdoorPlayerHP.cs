using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class cshOutdoorPlayerHP : MonoBehaviour
{
    public Slider healthBar;
    public float maxHealth = 500f;
    public float decreaseAmount = 30f;

    private float currentHealth;
    private bool isDead;
    private Image healthBarFillImage;

    private void Start()
    {
        currentHealth = maxHealth;
        healthBar.maxValue = maxHealth;
        healthBar.value = currentHealth;

        healthBarFillImage = healthBar.fillRect.GetComponent<Image>();

        StartCoroutine(AutoDecreaseHP());
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Fire"))
        {
            DecreaseHealth(decreaseAmount);
        }
    }

    public void DecreaseHealth(float amount)
    {
        if (isDead || cshOutdoorCall.isSurvived || amount <= 0f) return;
        currentHealth = Mathf.Max(0f, currentHealth - amount);
        healthBar.value = currentHealth;


        healthBarFillImage.color = Color.Lerp(Color.red, Color.green, currentHealth / maxHealth);

        if (currentHealth <= 0)
        {
            isDead = true;
            StopAllCoroutines();
            Debug.Log("Player is dead");
            SceneManager.LoadScene("OutdoorDeadScene");
        }
    }

    private IEnumerator AutoDecreaseHP()
    {
        while (!isDead && !cshOutdoorCall.isSurvived)
        {
            DecreaseHealth(decreaseAmount / 50);
            yield return new WaitForSeconds(0.075f);
        }
    }
}
