using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Project
{
  public class ShopOptionUi : MonoBehaviour
  {
    [SerializeField]
    private TextMeshProUGUI text;
    [SerializeField]
    private Button button;

    private TechTree.Tech tech;

    private void Start()
    {
      button.onClick.AddListener(Purchase);
    }

    private void Update()
    {
      text.color = tech.CanAfford ? Color.gray2 : Color.red;
    }

    public void SetTech(TechTree.Tech tech)
    {
      this.tech = tech;

      var ss = new StringBuilder();
      ss.Append(tech.Name);

      ss.Append("\n<size=80%>Level ");
      if (tech.HasLevelCap)
      {
        ss.Append($"{tech.Level} / {tech.MaxLevel}");
      }
      else
      {
        ss.Append($"{tech.Level}");
      }

      ss.Append("\n");
      ss.Append(tech.Price);

      text.text = ss.ToString();
      text.color = tech.CanAfford ? Color.gray2 : Color.red;
    }

    private void Purchase()
    {
      tech.Apply();
    }
  }
}
