using FlaxEditor.Content.Settings;
using FlaxEngine;
using FlaxEngine.Networking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Game;

/// <summary>
/// Script that sets up a simple network gameplay
/// </summary>
public class NetworkGameScript : Script
{
    /// <summary>
    /// Player prefab to spawn
    /// </summary>
    public Prefab PlayerPrefab = null;

    /// <summary>
    /// Player actors dictionary
    /// </summary>
    public Dictionary<UInt32, PlayerActor> _playerActors = new();

    ///
    /// <inheritdoc/>
    ///
    public override void OnStart()
    {
        // Call the parent class
        base.OnStart();

#if FLAX_EDITOR
        // Enable network replicator logging
        NetworkReplicator.EnableLog = true;
#endif

        // Subscribe to events
        NetworkManager.ClientConnected += OnClientConnected;
        NetworkManager.ClientDisconnected += OnClientDisconnected;

        // Try to start host or client
        if (NetworkManager.StartHost())
        {
            NetworkManager.StartClient();
        }
    }

    ///
    /// <inheritdoc/>
    ///
    public override void OnDestroy()
    {
        // Unsubscribe from events
        NetworkManager.ClientConnected -= OnClientConnected;
        NetworkManager.ClientDisconnected -= OnClientDisconnected;

        // Call the parent class
        base.OnDestroy();
    }

    ///
    /// <inheritdoc/>
    ///
    public override void OnUpdate()
    {
        // Call the parent class
        base.OnUpdate();

        // Exit game when pressing the escape key
        if (Input.GetKeyDown(KeyboardKeys.Escape))
        {
            Engine.RequestExit();
        }
    }

    /// <summary>
    /// Called whenever a client connects on a server (including host client)
    /// </summary>
    private void OnClientConnected(NetworkClient client)
    {
        // Print some logs
        Debug.Log($"[NetworkGameScript] OnClientConnected > Client ID: {client.ClientId}");

        // Spawn a player actor for the new client
        var playerActor = PrefabManager.SpawnPrefab(PlayerPrefab, null) as PlayerActor;
        if (playerActor)
        {
            // Keep track of the player actor
            _playerActors.Add(client.ClientId, playerActor);

            // Spawn the actor on the network
            NetworkReplicator.SpawnObject(playerActor);

            // Give ownership to the server
            NetworkReplicator.SetObjectOwnership(playerActor, NetworkManager.ServerClientId, NetworkObjectRole.OwnedAuthoritative, true);

            // Spawn the actor in the level
            Level.SpawnActor(playerActor);

            // Setup the player on the controlling client
            var rpc = new NetworkRpcParams
            {
                TargetIds = [client.ClientId],
            };
            playerActor.Client_SetupPlayerOnControllingClient(rpc);
        }
    }

    /// <summary>
    /// Called whenever a client disconnects from a server (including host client)
    /// </summary>
    private void OnClientDisconnected(NetworkClient client)
    {
        // Print some logs
        Debug.Log($"[NetworkGameScript] OnClientDisconnected > Client ID: {client.ClientId}");

        // Destroy the player actor
        if (_playerActors.TryGetValue(client.ClientId, out var playerActor))
        {
            // Remove the player actor from the list
            _playerActors.Remove(client.ClientId);

            // Despawn the actor on the network
            NetworkReplicator.DespawnObject(playerActor);

            // Destroy the player actor
            Destroy(playerActor);
        }
    }
}
