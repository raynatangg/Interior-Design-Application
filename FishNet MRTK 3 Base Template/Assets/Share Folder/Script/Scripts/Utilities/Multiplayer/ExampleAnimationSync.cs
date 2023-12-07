using FishNet.Component.Animating;
using FishNet.Object;
using FishNet.Object.Synchronizing;
using UnityEngine;

public class ExampleAnimationSync : NetworkBehaviour
{
    [Header("Example Object References")]
    [SerializeField]
    private Animator animator;
    [SerializeField]
    private NetworkAnimator networkAnimator;

    //SyncVars are synced across the session and must be updated in Server for it to sync!
    [SyncVar(OnChange = nameof(OnValueChanged))]
    public int exampleAnimatorState = 0;

    private void Awake()
    {
        if (networkAnimator == null)
            networkAnimator = GetComponent<NetworkAnimator>();
    }

    /// <summary>
    /// Called from the Example Button OnClick() Event
    /// </summary>
    public void CountUpOnClick()
    {
        CountUpOnClick_Server();
    }

    /// <summary>
    /// Called from client to server to update the SyncVar across all clients
    /// </summary>
    [ServerRpc(RequireOwnership = false)]
    public void CountUpOnClick_Server()
    {
        //Updates the SyncVar
        exampleAnimatorState = 1;
    }

    /// <summary>
    /// Called from the Example Button OnClick() Event
    /// </summary>
    public void CountDownOnClick()
    {
        CountDownOnClick_Server();
    }

    /// <summary>
    /// Called from client to server to update the SyncVar across all clients
    /// </summary>
    [ServerRpc(RequireOwnership = false)]
    public void CountDownOnClick_Server()
    {
        //Updates the SyncVar
        exampleAnimatorState = 0;
    }

    /// <summary>
    /// Callback locally from the SyncVar being updated
    /// Perform your local actions here
    /// </summary>
    public void OnValueChanged(int prev, int next, bool asServer)
    {
        if (!asServer)
        {
            animator.SetInteger("State", next);
        }
    }
}
