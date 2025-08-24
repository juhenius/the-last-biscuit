using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;

namespace Project
{
  public class TechTree
  {
    public class Tech
    {
      public string Name { get; private set; }
      public int Level { get; private set; }
      public int MaxLevel { get; private set; }
      public Price Price { get; private set; }
      public Price BasePrice { get; private set; }
      public float PriceGrowthPerLevel { get; private set; }
      public Action<Tech> Effect { get; private set; }
      public Func<int, bool> Requirement { get; private set; }
      public float FloatValue { get; set; }
      public int IntValue { get; set; }

      public bool CanPurchase => CanAfford && LevelsRemaining && RequirementsFulfilledForNextLevel;
      public bool CanAfford => Price?.CanAfford(Game.Run.Stockpile) ?? true;
      public bool LevelsRemaining => !HasLevelCap || !IsAtMaxLevel;
      public bool IsAtMaxLevel => Level >= MaxLevel;
      public bool HasLevelCap => MaxLevel > 0;
      public int NextLevel => Level + 1;
      public bool RequirementsFulfilledForNextLevel => Requirement?.Invoke(NextLevel) ?? true;
      public bool DisplayInShop => LevelsRemaining && RequirementsFulfilledForNextLevel;

      public Tech(
        string name,
        Price basePrice,
        Action<Tech> effect = default,
        Func<int, bool> requirement = default,
        int level = 0,
        int maxLevel = 0,
        float priceGrowthPerLevel = 1.5f,
        float floatValue = default,
        int intValue = default)
      {
        Name = name;
        BasePrice = basePrice;
        Effect = effect;
        Requirement = requirement;
        Level = level;
        MaxLevel = maxLevel;
        PriceGrowthPerLevel = priceGrowthPerLevel;
        FloatValue = floatValue;
        IntValue = intValue;

        Price = Price.CalculateAtLevel(BasePrice, NextLevel, PriceGrowthPerLevel);
      }

      public void Apply()
      {
        if (!CanPurchase)
        {
          return;
        }

        Price?.RemoveFrom(Game.Run.Stockpile);
        Level += 1;
        Effect?.Invoke(this);
        Price = Price.CalculateAtLevel(BasePrice, NextLevel, PriceGrowthPerLevel);
        Game.TechTree.TriggerTechTreeUpdate();
      }
    }

    public class Price
    {
      public List<(ResourceType, float)> ResourceCost { get; set; } = new();

      public Price(params (ResourceType, float)[] resourceCost)
      {
        ResourceCost = new List<(ResourceType, float)>(resourceCost);
      }

      public Price(params (ResourceType, int)[] resourceCost)
      {
        ResourceCost = new List<(ResourceType, float)>(resourceCost.Select(pair => (pair.Item1, (float)pair.Item2)));
      }

      public Price(List<(ResourceType, float)> resourceCost)
      {
        ResourceCost = new(resourceCost);
      }

      public bool CanAfford(ResourceInventory resources)
      {
        foreach (var (type, amount) in ResourceCost)
        {
          if (resources.GetAmount(type) < ToIntAmount(amount))
          {
            return false;
          }
        }

        return true;
      }

      public void RemoveFrom(ResourceInventory resources)
      {
        foreach (var (type, amount) in ResourceCost)
        {
          resources.Remove(type, ToIntAmount(amount));
        }
      }

      public override string ToString()
      {
        if (ResourceCost.Count == 0)
        {
          return "Free";
        }

        return string.Join(", ", ResourceCost.Select((pair) => $"{pair.Item1}: {ToIntAmount(pair.Item2)}"));
      }

      private int ToIntAmount(float amount)
      {
        return Mathf.FloorToInt(amount);
      }

      public static Price operator *(Price price, float multiplier)
      {
        var resourceCost = new List<(ResourceType, float)>();
        foreach (var (type, amount) in price.ResourceCost)
        {
          resourceCost.Add((type, amount * multiplier));
        }
        return new Price(resourceCost);
      }

      public static Price CalculateAtLevel(Price basePrice, int level, float growthRate)
      {
        return basePrice * Mathf.Pow(growthRate, level - 1);
      }
    }

    public Tech DayDuration { get; private set; } = new(
      name: "+day duration",
      basePrice: new((ResourceType.Wood, 3)),
      floatValue: 15f,
      effect: (item) =>
      {
        item.FloatValue += 0.5f;
      });

    public Tech WorkerCount { get; private set; } = new(
      name: "+1 worker",
      basePrice: new((ResourceType.Wood, 3)),
      priceGrowthPerLevel: 1.25f,
      effect: (item) =>
      {
        Game.Campsite.SpawnWorker();
      });

    public Tech WorkerMoveSpeed { get; private set; } = new(
      name: "+worker move speed",
      basePrice: new((ResourceType.Wood, 3)),
      priceGrowthPerLevel: 1.5f,
      maxLevel: 15,
      floatValue: 1f,
      effect: (item) =>
      {
        item.FloatValue += 0.25f;
      },
      requirement: (_) =>
      {
        return Game.TechTree.WorkerCount.Level > 1;
      });

    public Tech WorkerCollectSpeed { get; private set; } = new(
      name: "+worker collect speed",
      basePrice: new((ResourceType.Stone, 1)),
      priceGrowthPerLevel: 2f,
      maxLevel: 10,
      floatValue: 1f,
      effect: (item) =>
      {
        item.FloatValue -= 0.099f;
      },
      requirement: (_) =>
      {
        return Game.TechTree.StoneSpawnRate.Level > 0 && Game.TechTree.WorkerCount.Level > 5;
      });

    public Tech WorkerDepositSpeed { get; private set; } = new(
      name: "+worker deposit speed",
      basePrice: new((ResourceType.Stone, 1)),
      priceGrowthPerLevel: 2f,
      maxLevel: 10,
      floatValue: 1f,
      effect: (item) =>
      {
        item.FloatValue -= 0.099f;
      },
      requirement: (_) =>
      {
        return Game.TechTree.StoneSpawnRate.Level > 0 && Game.TechTree.WorkerCount.Level > 1;
      });

    public Tech WorkerInventoryCapacity { get; private set; } = new(
      name: "+worker inventory capacity",
      basePrice: new((ResourceType.Stone, 5)),
      priceGrowthPerLevel: 3f,
      maxLevel: 3,
      intValue: 1,
      effect: (item) =>
      {
        item.IntValue += 1;
      },
      requirement: (_) =>
      {
        return Game.TechTree.StoneSpawnRate.Level > 0;
      });

    public Tech ToolRadius { get; private set; } = new(
      name: "+tool radius",
      maxLevel: 10,
      basePrice: new((ResourceType.Wood, 3)),
      priceGrowthPerLevel: 2f,
      floatValue: 0.5f,
      effect: (item) =>
      {
        item.FloatValue += 0.1f;
        Game.Run.Player.ToolRadius = item.FloatValue;
      },
      requirement: (_) =>
      {
        return Game.TechTree.WorkerCount.Level > 1;
      });

    public Tech ToolWoodStrength { get; private set; } = new(
      name: "+tool wood strength",
      maxLevel: 2,
      basePrice: new((ResourceType.Stone, 1)),
      priceGrowthPerLevel: 4f,
      intValue: 1,
      effect: (item) =>
      {
        item.IntValue += 1;
      },
      requirement: (_) =>
      {
        return Game.TechTree.StoneSpawnRate.Level > 0;
      });

    public Tech ToolStoneStrength { get; private set; } = new(
      name: "+tool stone strength",
      maxLevel: 4,
      basePrice: new((ResourceType.Gold, 1)),
      priceGrowthPerLevel: 4f,
      intValue: 1,
      effect: (item) =>
      {
        item.IntValue += 1;
      },
      requirement: (_) =>
      {
        return Game.TechTree.GoldSpawnRate.Level > 0;
      });

    public Tech ToolGoldStrength { get; private set; } = new(
      name: "+tool gold strength",
      maxLevel: 8,
      basePrice: new((ResourceType.Gold, 1)),
      priceGrowthPerLevel: 4f,
      intValue: 1,
      effect: (item) =>
      {
        item.IntValue += 1;
      },
      requirement: (_) =>
      {
        return Game.TechTree.GoldSpawnRate.Level > 0;
      });

    public Tech WoodSpawnRate { get; private set; } = new(
      name: "+wood spawn rate",
      level: 1,
      maxLevel: 3,
      basePrice: new((ResourceType.Wood, 3)),
      priceGrowthPerLevel: 2f,
      intValue: 2,
      effect: (item) =>
      {
        item.IntValue += 1;
      },
      requirement: (_) =>
      {
        return Game.TechTree.WorkerCount.Level > 1;
      });

    public Tech WoodResourceDropMultiplier { get; private set; } = new(
      name: "+wood drop multiplier",
      maxLevel: 10,
      basePrice: new((ResourceType.Stone, 1)),
      priceGrowthPerLevel: 2f,
      intValue: 1,
      effect: (item) =>
      {
        item.IntValue += 1;
      },
      requirement: (_) =>
      {
        return false;
      });

    public Tech WoodDepositMultiplier { get; private set; } = new(
      name: "+wood deposit multiplier",
      maxLevel: 10,
      basePrice: new((ResourceType.Wood, 3)),
      priceGrowthPerLevel: 2f,
      intValue: 1,
      effect: (item) =>
      {
        item.IntValue += 1;
      },
      requirement: (_) =>
      {
        return Game.TechTree.WoodSpawnRate.Level == 3;
      });

    public Tech StoneSpawnRate { get; private set; } = new(
      name: "+stone spawn rate",
      maxLevel: 3,
      basePrice: new((ResourceType.Wood, 3)),
      priceGrowthPerLevel: 2f,
      intValue: 0,
      effect: (item) =>
      {
        item.IntValue += 1;
      },
      requirement: (_) =>
      {
        return Game.TechTree.WoodSpawnRate.Level == 3;
      });

    public Tech StoneResourceDropMultiplier { get; private set; } = new(
      name: "+stone drop multiplier",
      maxLevel: 10,
      basePrice: new((ResourceType.Gold, 1)),
      priceGrowthPerLevel: 2f,
      intValue: 1,
      effect: (item) =>
      {
        item.IntValue += 1;
      },
      requirement: (_) =>
      {
        return false;
      });

    public Tech StoneDepositMultiplier { get; private set; } = new(
      name: "+stone deposit multiplier",
      maxLevel: 10,
      basePrice: new((ResourceType.Gold, 3)),
      priceGrowthPerLevel: 2f,
      intValue: 1,
      effect: (item) =>
      {
        item.IntValue += 1;
      },
      requirement: (_) =>
      {
        return Game.TechTree.GoldSpawnRate.Level > 0;
      });

    public Tech GoldSpawnRate { get; private set; } = new(
      name: "+gold spawn rate",
      maxLevel: 3,
      basePrice: new((ResourceType.Stone, 3)),
      priceGrowthPerLevel: 2f,
      intValue: 0,
      effect: (item) =>
      {
        item.IntValue += 1;
      },
      requirement: (_) =>
      {
        return Game.TechTree.StoneSpawnRate.Level == 3;
      });

    public Tech GoldResourceDropMultiplier { get; private set; } = new(
      name: "+gold drop multiplier",
      maxLevel: 10,
      basePrice: new((ResourceType.Gold, 1)),
      priceGrowthPerLevel: 2f,
      intValue: 1,
      effect: (item) =>
      {
        item.IntValue += 1;
      },
      requirement: (_) =>
      {
        return false;
      });

    public Tech GoldDepositMultiplier { get; private set; } = new(
      name: "+gold deposit multiplier",
      maxLevel: 10,
      basePrice: new((ResourceType.Wood, 3), (ResourceType.Stone, 3)),
      priceGrowthPerLevel: 2f,
      intValue: 1,
      effect: (item) =>
      {
        item.IntValue += 1;
      },
      requirement: (_) =>
      {
        return Game.TechTree.GoldSpawnRate.Level > 0;
      });

    public Tech EndGame { get; private set; } = new(
      name: "win the game",
      maxLevel: 1,
      basePrice: new((ResourceType.Gold, 1000)),
      effect: (item) =>
      {
        Game.Run.EndGame();
      },
      requirement: (_) =>
      {
        return
          Game.TechTree.WoodSpawnRate.Level == 3
          && Game.TechTree.StoneSpawnRate.Level == 3
          && Game.TechTree.GoldSpawnRate.Level == 3;
      });



    private readonly List<Tech> items;

    public event Action OnTechTreeUpdate;

    public TechTree()
    {
      items = GetAllTech();
    }

    public IEnumerable<Tech> GetShopOptions()
    {
      return items.Where(t => t.DisplayInShop);
    }

    private void TriggerTechTreeUpdate()
    {
      OnTechTreeUpdate?.Invoke();
    }

    private List<Tech> GetAllTech()
    {
      PropertyInfo[] properties = GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance);
      List<Tech> result = new();

      foreach (var property in properties)
      {
        if (property.PropertyType != typeof(Tech))
        {
          continue;
        }

        if (property.GetValue(this) is Tech value)
        {
          result.Add(value);
        }
      }

      return result;
    }
  }
}
