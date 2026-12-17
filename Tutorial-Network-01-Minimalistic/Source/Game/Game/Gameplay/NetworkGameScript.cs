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
    /// Player prefab to spawn when a new client connects
    /// </summary>
    public Prefab PlayerPrefab = null;

    ///
    /// <inheritdoc/>
    ///
    public override void OnStart()
    {
        // Call the parent class
        base.OnStart();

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
            // Spawn the actor on the network
            NetworkReplicator.SpawnObject(playerActor);

            // Give ownership to the owning client
            if (NetworkManager.LocalClientId != client.ClientId)
            {
                // This basically tells the server that it will replicate this pawn
                NetworkReplicator.SetObjectOwnership(playerActor, client.ClientId, NetworkObjectRole.ReplicatedSimulated, true);
            }
            else
            {
                // This basically tells the server that it will own this pawn (e.g: if server is also host)
                NetworkReplicator.SetObjectOwnership(playerActor, client.ClientId, NetworkObjectRole.OwnedAuthoritative, true);
            }

            // Spawn the actor in the level
            Level.SpawnActor(playerActor);

            // Setup the player on the owning client
            var rpc = new NetworkRpcParams
            {
                TargetIds = [client.ClientId],
            };
            playerActor.Client_SetupPlayerOnOwningClient(rpc);
        }
    }

    /// <summary>
    /// Called whenever a client disconnects from a server (including host client)
    /// </summary>
    private void OnClientDisconnected(NetworkClient client)
    {
        // Print some logs
        Debug.Log($"[NetworkGameScript] OnClientDisconnected > Client ID:  {client.ClientId}");
    }
}
