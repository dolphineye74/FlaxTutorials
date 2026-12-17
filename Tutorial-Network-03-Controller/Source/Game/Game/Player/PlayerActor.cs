using FlaxEngine;
using FlaxEngine.Networking;
using System;

namespace Game;

/// <summary>
/// Basic player actor
/// </summary>
public class PlayerActor : Actor
{
    /// <summary>
    /// Reference to the player's camera
    /// </summary>
    [Tooltip("Camera")]
    public Camera PlayerCamera = null;

    /// <summary>
    /// Reference to the controller
    /// </summary>
    private PlayerControllerActor _controllerActor = null;

    ///
    /// <inheritdoc/>
    ///
    public override void OnBeginPlay()
    {
        // Call the parent class
        base.OnBeginPlay();

        // Add the actor to the replication system
        NetworkReplicator.AddObject(this);
    }

    ///
    /// <inheritdoc/>
    ///
    public override void OnEndPlay()
    {
        // Remove the actor from the replication system
        NetworkReplicator.RemoveObject(this);

        // Call the parent class
        base.OnEndPlay();
    }

    /// <summary>
    /// Indicates whether or not the player is locally controlled
    /// </summary>
    public Boolean IsLocallyControlled()
    {
        return _controllerActor ? _controllerActor.IsLocalController() : false;
    }

    /// <summary>
    /// Set the controller for this player
    /// </summary>
    public void SetController(PlayerControllerActor controllerActor)
    {
        // Verify the value has changed
        if (_controllerActor == controllerActor)
        {
            return;
        }

        // Determine if the controller was previously locally controlled
        var wasLocallyControlled = IsLocallyControlled();

        // Set the new controller actor
        _controllerActor = controllerActor;

        // Update the player actor's authority on the client
        if (NetworkManager.IsClient)
        {
            if (IsLocallyControlled())
            {
                // The client can control the actor while remaining under the server's authority
                NetworkReplicator.SetObjectOwnership(this, NetworkManager.LocalClientId, NetworkObjectRole.ReplicatedSimulated, true);
            }
            else
            {
                // The client only replicates the actor
                NetworkReplicator.SetObjectOwnership(this, NetworkManager.LocalClientId, NetworkObjectRole.Replicated, true);
            }
        }
        
        // Special treament on owning client
        if (IsLocallyControlled())
        {
            // Take control of the camera
            Camera.OverrideMainCamera = PlayerCamera;

            // Lock the mouse cursor
            Screen.CursorVisible = false;
            Screen.CursorLock = CursorLockMode.Locked;
        }
        else if (wasLocallyControlled)
        {
            // Unlock the mouse cursor
            Screen.CursorVisible = true;
            Screen.CursorLock = CursorLockMode.Locked;
        }

        // Notify the client
        if (NetworkManager.IsServer || NetworkManager.IsHost)
        {
            Client_SetController(controllerActor);
        }
    }

    /// <summary>
    /// This is called by the server to change the controller that manipulates this actor
    /// </summary>
    [NetworkRpc(Client = true, Channel = NetworkChannelType.ReliableOrdered)]
    public void Client_SetController(PlayerControllerActor controllerActor)
    {
        if (NetworkManager.IsClient)
        {
            SetController(controllerActor);
        }
    }
}
