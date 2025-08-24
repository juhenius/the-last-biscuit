using UnityEngine;

namespace Project
{
  public class Player : MonoBehaviour
  {
    private static readonly Node[] resources = new Node[300];

    [SerializeField]
    private float toolTickDelay = 0.5f;
    private float secondsUntilNextToolTick = 0f;
    private CircleCursor cursor;
    private float toolRadius;

    public float ToolRadius
    {
      get => toolRadius;
      set
      {
        toolRadius = value;
        cursor.Radius = toolRadius;
      }
    }

    void Start()
    {
      cursor = GetComponentInChildren<CircleCursor>();
      ToolRadius = 0.5f;
    }

    private void Update()
    {
      FollowMouse();
      TickTool(Time.deltaTime);
    }

    private void FollowMouse()
    {
      transform.position = MouseUtil.GetCurrentMousePositionInWorld();
    }

    private void TickTool(float deltaTime)
    {
      secondsUntilNextToolTick -= deltaTime;
      if (secondsUntilNextToolTick > 0f)
      {
        return;
      }

      secondsUntilNextToolTick += toolTickDelay;
      var position = MouseUtil.GetCurrentMousePositionInWorld();

      var count = Game.NodeLocator.GetNodes(position, toolRadius, resources);
      for (int i = 0; i < count; i++)
      {
        var resource = resources[i];
        resource.ApplyTool();
      }

      if (count > 0)
      {
        Game.Sfx.PlayToolSfx();
      }
    }
  }
}
