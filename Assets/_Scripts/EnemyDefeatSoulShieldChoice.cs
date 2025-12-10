using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyDefeatSoulShieldChoice : MonoBehaviour
{
    public GameObject choicePopup;
    public ShieldAbility shieldAbility;
    public int maxShieldUses = 3;
    public GameObject[] shieldUseObjects;

    public int soulCount = 0;

    private bool popupOpen = false;
    private bool shieldUnlockedOnce = false;
    private bool shieldActive = false;
    private int remainingUses = 0;

    private void Start()
    {
        if (choicePopup) choicePopup.SetActive(false);
        if (shieldAbility) shieldAbility.enabled = false;
    }

    private void Update()
    {
        if (!shieldActive || shieldAbility == null) return;

        if (Input.GetKeyDown(shieldAbility.shieldKey) && remainingUses > 0)
        {
            remainingUses--;
            int index = (shieldUseObjects.Length - remainingUses) - 1;

            if (index >= 0 && index < shieldUseObjects.Length)
                Destroy(shieldUseObjects[index]);

            if (remainingUses <= 0)
            {
                shieldActive = false;
                shieldAbility.enabled = false;
            }
        }
    }

    public void OnEnemyDefeated()
    {
        if (popupOpen) return;

        popupOpen = true;
        if (choicePopup) choicePopup.SetActive(true);

        Time.timeScale = 0;
    }

    public void SpareButton()
    {
        ClosePopup();
    }

    public void TakeSoulButton()
    {
        soulCount++;

        if (!shieldUnlockedOnce)
        {
            shieldUnlockedOnce = true;
            remainingUses = maxShieldUses;

            shieldActive = true;
            shieldAbility.enabled = true;
        }

        ClosePopup();
    }

    private void ClosePopup()
    {
        popupOpen = false;
        if (choicePopup) choicePopup.SetActive(false);

        Time.timeScale = 1;
    }
}
