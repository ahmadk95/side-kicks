using UnityEngine;

public class PetActionService : MonoBehaviour
{
    /*[SerializeField] private PetStatusService status;
    [SerializeField] public FoxyAnimatorScript anim; // assign in inspector
    
    public void Feed()
    {
        status.Feed();
        anim?.ToggleEat();
        Debug.Log("[PetAction] Foxy is eating");
    }

    public void Play()
    {
        if (status.TryPlay())
        {
            anim?.TogglePlay();
            Debug.Log("[PetAction] Foxy is playing");
        }
        else
            Debug.Log("[PetAction] Too tired to play ");
    }

    public void Clean()
    {
        status.Clean();
        anim?.ToggleClean();
        Debug.Log("[PetAction] Foxy is being cleaned ");
    }

    public void Sleep()
    {
        if (!status.IsSleeping)
        {
            status.Sleep(true);
            anim?.ToggleSleep(true);
            Debug.Log("[PetAction] Foxy goes to sleep ");
        }
        else
        {
            status.Sleep(false);
            anim?.ToggleSleep(false);
            Debug.Log("[PetAction] Foxy wakes up ");
        }
    }
}











using UnityEngine;

public class PetActionService : MonoBehaviour
{*/
    [SerializeField] private PetStatusService status;
    [SerializeField] public FoxyAnimator anim; // assign in inspector

    // How long to wait with no button presses before stopping the current action
    [SerializeField] private float inactivityDuration = 3f;

    private enum ActionType { None, Feed, Play, Clean, Sleep }

    private ActionType currentAction = ActionType.None;
    private float lastActionTime = 0f;
    private bool actionActive => currentAction != ActionType.None;

    private void Update()
    {
        // If an action is active and we've been idle longer than inactivityDuration, stop it
        if (actionActive && Time.time - lastActionTime > inactivityDuration)
        {
            StopCurrentAction();
        }
    }

    // Public wrappers for button callbacks — call these from your input system/UI
    public void Feed()
    {
        status.Feed(); 
        StartAction(ActionType.Feed);
    }

    public void Play()
    {
        status.TryPlay();
        StartAction(ActionType.Play);
    }

    public void Clean()
    {
        status.Clean(); 
        StartAction(ActionType.Clean);
    }

    public void Sleep()
    {
        status.Sleep(true);
        // IMPORTANT: changed behavior from toggle -> start-sustained state
        StartAction(ActionType.Sleep);
    }

    // Call to start (or refresh) an action
    private void StartAction(ActionType action)
    {
        // If same action is already active, just refresh timer
        if (currentAction == action)
        {
            lastActionTime = Time.time;
            Debug.Log($"[PetAction] Refreshing {action} timer");
            return;
        }

        // If trying to start Play, check TryPlay() first
        if (action == ActionType.Play && !status.TryPlay())
        {
            Debug.Log("[PetAction] Too tired to play");
            return;
        }

        // Switch from previous action to new one (if any)
        if (actionActive)
            StopActionInternal(currentAction);

        // Start the new action
        currentAction = action;
        lastActionTime = Time.time;

        // Notify status & animator for start
        switch (action)
        {
            case ActionType.Feed:
                anim.SetFeed(true);// your existing method
                //ToggleAnimFeed(true);
                Debug.Log("[PetAction] Foxy starts eating");
                break;

            case ActionType.Play:
                // We already checked TryPlay() above
                anim.SetPlay(true);
                Debug.Log("[PetAction] Foxy starts playing");
                break;

            case ActionType.Clean:
                
                anim.SetClean(true);// your existing method
                //ToggleAnimClean(true);
                Debug.Log("[PetAction] Foxy starts being cleaned");
                break;

            case ActionType.Sleep:
                anim.SetSleep(true);// your Sleep(bool) method
                //ToggleAnimSleep(true);
                Debug.Log("[PetAction] Foxy goes to sleep");
                break;
        }
    }

    // Stops the currently active action (public if you want to force-stop)
    public void StopCurrentAction()
    {
        if (!actionActive) return;
        StopActionInternal(currentAction);
        currentAction = ActionType.None;
        Debug.Log("[PetAction] Action stopped due to inactivity");
    }

    // Internal helper to stop a specific action (keeps responsibilities explicit)
    private void StopActionInternal(ActionType action)
    {
        switch (action)
        {
            case ActionType.Feed:
                // NOTE: your API doesn't expose a Feed(false) — if you'd like feeding to have a stop hook,
                // implement a Feed(bool) or StopFeed() in PetStatusService and call it here.
                //if (notifyAnim) ToggleAnimFeed(false);
                anim.SetFeed(false);
                Debug.Log("[PetAction] Foxy finished eating");
                break;

            case ActionType.Play:
                // NOTE: similarly, if you track playing state in status, add a stop method there and call it.
                //if (notifyAnim) ToggleAnimPlay(false);
                anim.SetPlay(false);
                Debug.Log("[PetAction] Foxy stopped playing");
                break;

            case ActionType.Clean:
                // No Clean(false) provided in your example — same comment as Feed.
               // if (notifyAnim) ToggleAnimClean(false);
                anim.SetClean(false);
                Debug.Log("[PetAction] Foxy finished being cleaned");
                break;

            case ActionType.Sleep:
                 status.Sleep(false);
                //if (notifyAnim) ToggleAnimSleep(false);
                anim.SetSleep(false);
                Debug.Log("[PetAction] Foxy wakes up");
                break;
        }
    }

}











