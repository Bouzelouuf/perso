using UnityEngine;
using System.Collections;
using UnityEngine.InputSystem;
using TMPro;

public class SurvivalManager : MonoBehaviour
{   
    [SerializeField] private PlayerController playerController;

    [Header("Survival Stats")]
    [SerializeField] private float maxHealth = 100f;        // Santé maximum
    [SerializeField] private float maxHunger = 100f;        // Faim maximum  
    [SerializeField] private float maxThirst = 100f;       // Soif maximum
    [SerializeField] private float maxEnergy = 100f;       // Énergie maximum

    [Header("Current Values")]
    [SerializeField] private float currentHealth = 100f;
    [SerializeField] private float currentHunger = 100f;
    [SerializeField] private float currentThirst = 100f;
    [SerializeField] private float currentEnergy = 100f;

    [Header("Timer")]
    [SerializeField] private float statDecayfloaterval = 10f; // Temps entre chaque baisse
    private float timerThirst = 0f;
    private float timerHunger = 0f;
    private float timerBad = 0f;

    [Header("UI References")]
    [SerializeField] private TextMeshProUGUI healthText;
    [SerializeField] private TextMeshProUGUI thirstText;
    [SerializeField] private TextMeshProUGUI hungerText;

    void Update()
    {
    }

    void FixedUpdate()
    {
        if (playerController == null)
        {
            Debug.LogError("PlayerController reference is missing!");
            return;
        }
        if (playerController.is_moving)
        {
            timerThirst += Time.deltaTime;
            timerHunger += Time.deltaTime;
            if (currentThirst <= 0 || currentHunger <= 0)
            {
                timerBad += Time.deltaTime;
            }
        }
        if (timerBad >= 10)
        {
            Debug.Log("10 Sec , \n reduction de vie");
            timerBad = 0;
            currentHealth--;
        }
        if (timerThirst >= 7)
        {
            //UpdateStats(currentThirst);
            Debug.Log("7 Sec , \n reduction de soif");
            currentThirst--;
            timerThirst = 0f;
        }
        if (timerHunger >= statDecayfloaterval)
        {
            // UpdateStats(currentHunger);
            Debug.Log("10 secondes de move \n reduction de faim");
            currentHunger--;
            timerHunger = 0f;
        }
        hungerText.text = currentHunger.ToString();
        thirstText.text = currentThirst.ToString();
        healthText.text = currentHealth.ToString();
    }
    // void UpdateStats(float valueStat)
    // {
    //     Debug.Log("Updates Stats methode");
    //     valueStat--;
    //     Debug.Log("current stats : "  + valueStat);
    // }
}