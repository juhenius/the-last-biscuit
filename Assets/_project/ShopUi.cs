using System.Collections.Generic;
using UnityEngine;

namespace Project
{
  public class ShopUi : MonoBehaviour
  {
    [SerializeField]
    private ShopOptionUi shopOptionPrefab;

    private readonly Dictionary<TechTree.Tech, ShopOptionUi> cache = new();

    public void UpdateShopItems()
    {
      foreach (var item in cache.Values)
      {
        item.gameObject.SetActive(false);
      }

      foreach (var tech in Game.TechTree.GetShopOptions())
      {
        var item = getOptionUiFor(tech);
        item.gameObject.SetActive(true);
        item.SetTech(tech);
      }
    }

    private ShopOptionUi getOptionUiFor(TechTree.Tech tech)
    {
      if (cache.TryGetValue(tech, out ShopOptionUi shopOptionUi))
      {
        return shopOptionUi;
      }

      var result = Instantiate(shopOptionPrefab, transform);
      cache.Add(tech, result);
      return result;
    }
  }
}
