using System;
using System.Collections.Generic;
using System.Linq;

namespace Project
{
  public class ResourceInventory
  {
    private readonly Dictionary<ResourceType, int> resources = new();

    public event Action<ResourceType, int> OnAmountChanged;

    public int TotalAmount
    {
      get
      {
        var result = 0;
        foreach (var key in new List<ResourceType>(resources.Keys))
        {
          result += GetAmount(key);
        }
        return result;
      }
    }

    public bool IsEmpty => TotalAmount == 0;
    public bool ContainsResources => TotalAmount > 0;

    public List<ResourceType> Types => new(resources.Keys.Where(k => GetAmount(k) > 0));

    public int GetAmount(ResourceType type)
    {
      if (resources.TryGetValue(type, out int amount))
      {
        return amount;
      }

      return 0;
    }

    public void SetAmount(ResourceType type, int amount)
    {
      resources[type] = amount;
      OnAmountChanged?.Invoke(type, amount);
    }

    public void Add(ResourceType type, int amount)
    {
      SetAmount(type, GetAmount(type) + amount);
    }

    public void Remove(ResourceType type, int amount)
    {
      SetAmount(type, GetAmount(type) - amount);
    }

    public void MoveTo(ResourceInventory target, ResourceType type)
    {
      target.Add(type, GetAmount(type));
      SetAmount(type, 0);
    }

    public void MoveTo(ResourceInventory target)
    {
      foreach (var key in new List<ResourceType>(resources.Keys))
      {
        MoveTo(target, key);
      }
    }

    public void Reset()
    {
      foreach (var key in new List<ResourceType>(resources.Keys))
      {
        SetAmount(key, 0);
      }
    }
  }
}
