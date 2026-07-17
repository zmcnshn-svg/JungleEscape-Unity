using System.Collections.Generic;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    [SerializeField] private CraftConfiguration craftConfig;
    [SerializeField] private UIManager uiManager;
    [SerializeField] private ClubManager clubManager;

    private readonly Dictionary<CraftItem, int> _items = new Dictionary<CraftItem, int>();

    private void Start()
    {
        UpdateCraftProgressUI();
    }

    public void AddItem(CraftItem item)
    {
        if (item == null)
        {
            Debug.LogWarning("Collected item is null!");
            return;
        }

        if (!_items.ContainsKey(item))
        {
            _items[item] = 0;
        }

        _items[item]++;

        Debug.Log(item.itemName + " Count: " + _items[item]);

        TryCraftOrUpgrade();
        UpdateCraftProgressUI();
    }

    public int GetItemCount(CraftItem item)
    {
        if (item == null)
        {
            return 0;
        }

        if (!_items.ContainsKey(item))
        {
            return 0;
        }

        return _items[item];
    }

    private void TryCraftOrUpgrade()
    {
        if (craftConfig == null || craftConfig.recipes == null)
        {
            return;
        }

        foreach (CraftConfiguration.Recipe recipe in craftConfig.recipes)
        {
            if (!CanCraft(recipe))
            {
                continue;
            }

            UseRecipeItems(recipe);

            if (clubManager != null)
            {
                clubManager.CraftOrUpgradeClub();
            }
          
            Debug.Log("Recipe completed!");

            return;
        }
    }

    private bool CanCraft(CraftConfiguration.Recipe recipe)
    {
        if (recipe == null || recipe.entries == null)
        {
            return false;
        }

        foreach (CraftConfiguration.Entry entry in recipe.entries)
        {
            int currentCount = GetItemCount(entry.item);

            if (currentCount < entry.count)
            {
                return false;
            }
        }

        return true;
    }

    private void UseRecipeItems(CraftConfiguration.Recipe recipe)
    {
        foreach (CraftConfiguration.Entry entry in recipe.entries)
        {
            if (!_items.ContainsKey(entry.item))
            {
                continue;
            }

            _items[entry.item] -= entry.count;

            if (_items[entry.item] < 0)
            {
                _items[entry.item] = 0;
            }
        }
    }

    private void UpdateCraftProgressUI()
    {
        if (uiManager == null)
        {
            return;
        }

        if (craftConfig == null || craftConfig.recipes == null || craftConfig.recipes.Length == 0)
        {
            return;
        }

        CraftConfiguration.Recipe recipe = craftConfig.recipes[0];

        if (recipe.entries == null || recipe.entries.Length == 0)
        {
            return;
        }

        CraftConfiguration.Entry entry = recipe.entries[0];

        int currentCount = GetItemCount(entry.item);
        int requiredCount = entry.count;

        uiManager.UpdateWoodCounter(currentCount, requiredCount);
    }
}