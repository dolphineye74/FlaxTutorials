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
    /// Indicates whether or not the player is locally controlled
    /// </summary>
    private Boolean _isLocallyControlled = false;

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
    /// 
    /// </summary>
    public Boolean IsLocallyControlled()
    {
        return _isLocallyControlled;
    }

    /// <summary>
    /// This is called by the server to setup the player on the client that controls this actor
    /// </summary>
    [NetworkRpc(Client = true, Channel = NetworkChannelType.ReliableOrdered)]
    public void Client_SetupPlayerOnControllingClient(NetworkRpcParams rpc)
    {
        // Set the player as locally controlled
        _isLocallyControlled = true;

        // Let the client control the actor while remaining under the server's authority
        if (NetworkManager.IsClient)
        {
            NetworkReplicator.SetObjectOwnership(this, NetworkManager.LocalClientId, NetworkObjectRole.ReplicatedSimulated, true);
        }

        // Take control of the camera
        Camera.OverrideMainCamera = PlayerCamera;

        // Lock the mouse cursor
        Screen.CursorVisible = false;
        Screen.CursorLock = CursorLockMode.Locked;
    }
}
