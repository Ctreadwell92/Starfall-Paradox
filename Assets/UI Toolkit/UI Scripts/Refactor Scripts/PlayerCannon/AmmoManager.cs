using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class Ammo
{
    public ShotType shotType;
    public GameObject projectilePrefab;
    public int currentAmmoCount = 0;

    public int statedAmmoCount = 0;
}

public class AmmoManager : MonoBehaviour
{
    public static AmmoManager Instance { get; private set; }
    [SerializeField] private SO_RuntimeUIDisplayInfo gameInfo;
    [SerializeField] private ShotType currentShotType = ShotType.Normal;
    [SerializeField] private Dictionary<ShotType, Ammo> ammoDictionary = new Dictionary<ShotType, Ammo>();
    public ShotType GetCurrentShotType() => currentShotType;

    void Awake()
    {
        InitializeSingleton();
        if (ammoDictionary.Count == 0)
        {
            Debug.LogError("Ammo dictionary is empty. Please ensure that ammo types are properly initialized.");
            return;
        }
        SetSO_GameInfo(ammoDictionary[currentShotType]);

    }

    public int GetCurrentAmmoCount()
    {
        return ammoDictionary.ContainsKey(currentShotType) ? ammoDictionary[currentShotType].currentAmmoCount : 0;
    }

    public GameObject GetCurrentAmmoPrefab()
    {
        return ammoDictionary.ContainsKey(currentShotType) ? ammoDictionary[currentShotType].projectilePrefab : null;
    }

    public int GetTotalAmmoCount()
    {
        int totalAmmo = 0;
        foreach (var ammo in ammoDictionary.Values)
        {
            totalAmmo += ammo.statedAmmoCount;
        }

        return totalAmmo;
    }

    public int GetRemainingAmmoCount()
    {
        int remainingAmmo = 0;

        foreach (var ammo in ammoDictionary.Values)
        {
            remainingAmmo += ammo.currentAmmoCount;
        }

        return remainingAmmo;
    }

    public bool ConsumeAmmo()
    {
        if (ammoDictionary.Count == 0)
        {
            Debug.LogError("Ammo dictionary is empty. Cannot consume ammo.");
            return false;
        }
        if (ammoDictionary.ContainsKey(currentShotType) && ammoDictionary[currentShotType].currentAmmoCount > 0)
        {
            ammoDictionary[currentShotType].currentAmmoCount--;
            SetSO_GameInfo(ammoDictionary[currentShotType]);
            return true;
        }
        return false;
    }


    // Subscribe InputManager to the OnSwitchAmmoType event when this script is enabled
    private void OnEnable()
    {
        // Wait for a frame to ensure InputManager is initialized before subscribing
        StartCoroutine(SubscribeToInputManager());


    }

    private IEnumerator SubscribeToInputManager()
    {

        yield return new WaitUntil(() => InputManager.Instance != null);
        InputManager inputManager = InputManager.Instance;
        inputManager.OnSwitchAmmoType += HandleSwitchAmmoType;
    }

    private void OnDisable()
    {
        StopAllCoroutines(); // Stop the coroutine if the script is disabled before it finishes
        InputManager inputManager = InputManager.Instance;
        if (inputManager != null)
        {
            inputManager.OnSwitchAmmoType -= HandleSwitchAmmoType;
        }
    }

    private void HandleSwitchAmmoType()
    {
        if (ammoDictionary.Count == 0)
        {
            Debug.LogError("Ammo dictionary is empty. Cannot switch ammo types.");
            return;
        }
        List<ShotType> shotTypes = new List<ShotType>(ammoDictionary.Keys);

        int currentIndex = shotTypes.IndexOf(currentShotType);
        int nextIndex = (currentIndex + 1) % shotTypes.Count;
        currentShotType = shotTypes[nextIndex];
        SetSO_GameInfo(ammoDictionary[currentShotType]);

        Debug.Log($"Switched ammo type to: {currentShotType}");

    }

    // Helper method to initialize the singleton instance
    void InitializeSingleton()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
        }
        else
        {
            Instance = this;
        }
    }

    void SetSO_GameInfo(Ammo ammo)
    {
        gameInfo.CurrentProjectileType = currentShotType;
        gameInfo.CurrentAmmoCount = GetCurrentAmmoCount();
        gameInfo.TotalAmmoAmount = GetTotalAmmoCount();
    }
}
