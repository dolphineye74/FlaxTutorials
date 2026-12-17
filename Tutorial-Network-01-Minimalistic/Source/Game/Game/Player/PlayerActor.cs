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
    [Limit(0.1f, 5.0f), Tooltip("Camera")]
    public Camera PlayerCamera = null;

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
    /// Setup the player on the owning client (RPC called by the server)
    /// </summary>
    [NetworkRpc(Client = true, Channel = NetworkChannelType.ReliableOrdered)]
    public void Client_SetupPlayerOnOwningClient(NetworkRpcParams rpc)
    {
        // Take control of the camera
        Camera.OverrideMainCamera = PlayerCamera;

        // Lock the mouse cursor
        Screen.CursorVisible = false;
        Screen.CursorLock = CursorLockMode.Locked;
    }
}
