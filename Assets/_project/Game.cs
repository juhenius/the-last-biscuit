using System;
using PrimeTween;
using UnityEngine;

namespace Project
{
  [RequireComponent(typeof(Run))]
  [RequireComponent(typeof(TimeOfDay))]
  [RequireComponent(typeof(WorkerManager))]
  public class Game : MonoBehaviour
  {
    public static Game Instance { get; private set; }
    public static Run Run => Instance.run;
    public static Music Music => Instance.music;
    public static NodeLocator NodeLocator => Instance.nodeLocator;
    public static ResourceManager ResourceManager => Instance.resourceManager;
    public static Sfx Sfx => Instance.sfx;
    public static TechTree TechTree => Run.TechTree;
    public static TimeOfDay TimeOfDay => Instance.timeOfDay;
    public static WorkerManager WorkerManager => Instance.workerManager;
    public static Campsite Campsite => Instance.campsite;

    private enum State
    {
      Created,
      Initializing,
      Start,
      Guide,
      Day,
      Night,
      End,
    }

    private Run run;
    private TimeOfDay timeOfDay;
    private WorkerManager workerManager;

    [SerializeField]
    private NodeLocator nodeLocator;
    [SerializeField]
    private ResourceManager resourceManager;
    [SerializeField]
    private GameViewBlocker gameViewBlocker;
    [SerializeField]
    private StartUi startUi;
    [SerializeField]
    private GuideUi guideUi;
    [SerializeField]
    private GameUi gameUi;
    [SerializeField]
    private EndUi endUi;
    [SerializeField]
    private Campsite campsite;
    [SerializeField]
    private Music music;
    [SerializeField]
    private Sfx sfx;

    private State state = State.Created;
    private Func<State, Awaitable> exitAction;

    private void Awake()
    {
      PrimeTweenConfig.SetTweensCapacity(800);

      Instance = this;
      run = GetComponent<Run>();
      timeOfDay = GetComponent<TimeOfDay>();
      workerManager = GetComponent<WorkerManager>();

      ChangeState(State.Initializing, onExit: (_) =>
      {
        gameViewBlocker.Init();
        run.Init();
        startUi.Init();
        guideUi.Init();
        gameUi.Init();
        endUi.Init();
        return AwaitableUtils.CompletedAwaitable;
      });
    }

    private void Start()
    {
      ActivateStartState();
    }

    private void ActivateStartState()
    {
      ChangeState(State.Start, async () =>
      {
        await startUi.Activate();
        startUi.OnContinue += StartGame;
      }, async (_) =>
      {
        startUi.OnContinue -= StartGame;
        await startUi.Deactivate();
        await gameViewBlocker.Deactivate();
      });
    }

    private void ActivateGuideState()
    {
      ChangeState(State.Guide, async () =>
      {
        await guideUi.Activate();
        guideUi.OnContinue += StartGame;
      }, async (_) =>
      {
        guideUi.OnContinue -= StartGame;
        await guideUi.Deactivate();
        await gameViewBlocker.Deactivate();
      });
    }

    private async void StartGame()
    {
      await gameUi.Activate();
      await run.Activate();
      ActivateDayState();
    }

    private void EndGame()
    {
      ActivateEndState();
    }

    private void ActivateDayState()
    {
      ChangeState(State.Day, async () =>
      {
        await gameUi.ActivateDayUi();
        run.OnDayEnd += ActivateNightState;
        run.StartDay();
      }, async (_) =>
      {
        run.OnDayEnd -= ActivateNightState;
        await gameUi.DeactivateDayUi();
      });
    }

    private void ActivateNightState()
    {
      ChangeState(State.Night, async () =>
      {
        await gameUi.ActivateNightUi();
        gameUi.OnNightEnd += ActivateDayState;
        run.OnGameEnd += EndGame;
      }, async (toState) =>
      {
        gameUi.OnNightEnd -= ActivateDayState;
        run.OnGameEnd -= EndGame;
        await gameUi.DeactivateNightUi();

        if (toState == State.End)
        {
          await gameUi.Deactivate();
          await run.Deactivate();
        }
      });
    }

    private void ActivateEndState()
    {
      ChangeState(State.End, async () =>
      {
        await endUi.Activate();
      });
    }

    private async void ChangeState(State state, Func<Awaitable> onEnter = default, Func<State, Awaitable> onExit = default)
    {
      if (this.state == state)
      {
        Debug.LogError($"Changed back to same state: {state}");
        return;
      }

      if (exitAction != null)
      {
        await exitAction(state);
      }

      this.state = state;
      exitAction = onExit;

      if (onEnter != null)
      {
        await onEnter();
      }
    }
  }
}
