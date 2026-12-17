using FlaxEngine;
using FlaxEngine.Networking;
using System;

namespace Game;

/// <summary>
/// Basic player controller actor
/// </summary>
public class PlayerControllerActor : Actor
{
    /// <summary>
    /// Player prefab to spawn
    /// </summary>
    public Prefab PlayerPrefab = null;

    /// <summary>
    /// Reference to the controlled actor
    /// </summary>
    private PlayerActor _controlledActor = null;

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
        // Destroy the controlled player actor if any (server only)
        DestroyPlayerActor();

        // Remove the actor from the replication system
        NetworkReplicator.RemoveObject(this);

        // Call the parent class
        base.OnEndPlay();
    }

    /// <summary>
    /// Set the controlled actor
    /// </summary>
    public void SetControlledActor(PlayerActor controlledActor)
    {
        // Verify the value has changed
        if (_controlledActor == controlledActor)
        {
            return;
        }

        // Clear the previously controlled actor's controller
        _controlledActor?.SetController(null);

        // Set the new controlled actor
        _controlledActor = controlledActor;

        // Set the new controlled actor's controller
        _controlledActor?.SetController(this);
    }

    /// <summary>
    /// Return the controlled actor
    /// </summary>
    public PlayerActor GetControlledActor()
    {
        return _controlledActor;
    }

    /// <summary>
    /// Indicates whether or not this is a local controller
    /// </summary>
    public Boolean IsLocalController()
    {
        if (NetworkReplicator.HasObject(this))
        {
            return NetworkReplicator.IsObjectOwned(this);
        }
        return false;
    }

    /// <summary>
    /// Gameplay function to "kill" the player
    /// </summary>
    public void KillPlayer()
    {
        // Destroy the player actor if any
        Server_DestroyPlayerActor();
    }

    /// <summary>
    /// Gameplay function to "respawn" the player
    /// </summary>
    public void RespawnPlayer()
    {
        // Create a new player actor if possible
        Server_SpawnPlayerActor();
    }

    /// <summary>
    /// This is called by the server to setup the controller on the owning client
    /// </summary>
    [NetworkRpc(Client = true, Channel = NetworkChannelType.ReliableOrdered)]
    public void Client_SetupController(NetworkRpcParams rpc)
    {
        // Spawn a new player actor
        Server_SpawnPlayerActor();
    }

    /// <summary>
    /// Spawn a new player actor for this controller (server-only)
    /// </summary>
    private void SpawnPlayerActor()
    {
        // Verify we are on a server
        if (NetworkManager.IsClient)
        {
            return;
        }

        // Verify we don't already control an existing player actor
        if (GetControlledActor())
        {
            return;
        }

        // Spawn a new player actor
        var playerActor = PrefabManager.SpawnPrefab(PlayerPrefab, null) as PlayerActor;
        if (playerActor)
        {
            // Print some logs
            Debug.Log($"[PlayerControllerActor] Spawned player actor: {playerActor.ID} for controller: {ID}");

            // Spawn the actor on the network
            NetworkReplicator.SpawnObject(playerActor);

            // Give ownership to the server
            NetworkReplicator.SetObjectOwnership(playerActor, NetworkManager.ServerClientId, NetworkObjectRole.OwnedAuthoritative, true);

            // Spawn the actor in the level
            Level.SpawnActor(playerActor);

            // Set the controlled actor
            SetControlledActor(playerActor);
        }
    }

    /// <summary>
    /// Destroy the player actor associated to this controller (server-only)
    /// </summary>
    private void DestroyPlayerActor()
    {
        // Verify we are on a server
        if (NetworkManager.IsClient)
        {
            return;
        }

        // Destroy the controlled actor
        var controlledActor = GetControlledActor();
        if (controlledActor)
        {
            // Print some logs
            Debug.Log($"[PlayerControllerActor] Destroying player actor: {controlledActor.ID} for controller: {ID}");

            // Clear the controlled actor
            SetControlledActor(null);

            // Despawn the actor on the network
            NetworkReplicator.DespawnObject(controlledActor);

            // Set the controlled actor
            Destroy(ref controlledActor);
        }
    }

    /// <summary>
    /// This is called by the client to spawn a new player actor
    /// </summary>
    [NetworkRpc(Server = true, Channel = NetworkChannelType.ReliableOrdered)]
    private void Server_SpawnPlayerActor()
    {
        SpawnPlayerActor();
    }

    /// <summary>
    /// This is called by the client to destroy the player actor
    /// </summary>
    [NetworkRpc(Server = true, Channel = NetworkChannelType.ReliableOrdered)]
    private void Server_DestroyPlayerActor()
    {
        DestroyPlayerActor();
    }
}
