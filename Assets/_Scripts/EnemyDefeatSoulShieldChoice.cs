using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyDefeatSoulShieldChoice : MonoBehaviour
{
    [Header("Popup UI")]
    [Tooltip("Panel or Canvas child that contains the Spare / Soul+Shield choice UI.")]
    public GameObject choicePopup;

    [Header("Shield Settings")]
    [Tooltip("Reference to the player's ShieldAbility script.")]
    public ShieldAbility shieldAbility;

    [Tooltip("How many times the shield can be used after it is unlocked.")]
    public int maxShieldUses = 3;

    [Tooltip("Objects destroyed one-by-one each time the shield is used (e.g., UI icons or world objects).")]
    public GameObject[] shieldUseObjects;

    [Header("Soul Settings")]
    [Tooltip("Total souls collected by choosing the second option.")]
    public int soulCount = 0;

    // Internal state
    private bool popupOpen = false;

    // Has the shield ever been unlocked this run? (Only once per game)
    private bool shieldUnlockedOnce = false;

    // Is the shield currently usable (has remaining uses)?
    private bool shieldCurrentlyActive = false;

    private int remainingShieldUses = 0;

    private void Start()
    {
        if (choicePopup != null)
        {
            choicePopup.SetActive(false);
        }

        // Shield starts locked and disabled
        if (shieldAbility != null)
        {
            shieldAbility.enabled = false;
        }
    }

    private void Update()
    {
        // Only handle shield usage if it's active and we have a ShieldAbility to control visuals/behaviour
        if (!shieldCurrentlyActive || shieldAbility == null)
            return;

        // Use the same key defined in ShieldAbility
        if (Input.GetKeyDown(shieldAbility.shieldKey) && remainingShieldUses > 0)
        {
            ConsumeShieldUse();
        }
    }

    /// <summary>
    /// Call this when an enemy is defeated to show the choice popup.
    /// </summary>
    public void OnEnemyDefeated()
    {
        if (popupOpen) return;

        popupOpen = true;

        if (choicePopup != null)
        {
            choicePopup.SetActive(true);
        }

        // Pause the game
        Time.timeScale = 0f;
    }

    /// <summary>
    /// Option 1 - Spare: does nothing but resume the game.
    /// Hook this to the Spare button's OnClick.
    /// </summary>
    public void OnSpareButton()
    {
        ClosePopupOnly();
    }

    /// <summary>
    /// Option 2 - Take Soul & (once per game) unlock shield.
    /// Hook this to the second button's OnClick.
    /// </summary>
    public void OnTakeSoulAndShieldButton()
    {
        // Always add to soul count
        soulCount++;

        // Only unlock shield once per game
        if (!shieldUnlockedOnce)
        {
            shieldUnlockedOnce = true;
            remainingShieldUses = maxShieldUses;

            if (shieldAbility != null)
            {
                shieldAbility.enabled = true;
            }

            shieldCurrentlyActive = true;
        }

        ClosePopupOnly();
    }

    private void ClosePopupOnly()
    {
        popupOpen = false;

        if (choicePopup != null)
        {
            choicePopup.SetActive(false);
        }

        // Resume the game
        Time.timeScale = 1f;
    }

    private void ConsumeShieldUse()
    {
        remainingShieldUses--;

        // Destroy a specific object per use (e.g. a shield icon or shard)
        int indexToDestroy = (shieldUseObjects.Length - remainingShieldUses) - 1;
        // First use -> index 0, second -> index 1, etc., as long as array matches maxShieldUses

        if (indexToDestroy >= 0 && indexToDestroy < shieldUseObjects.Length)
        {
            GameObject obj = shieldUseObjects[indexToDestroy];
            if (obj != null)
            {
                Destroy(obj);
            }
        }

        if (remainingShieldUses <= 0)
        {
            // Out of uses: disable / deactivate shield
            shieldCurrentlyActive = false;

            if (shieldAbility != null)
            {
                shieldAbility.enabled = false;
            }
        }
    }
}
