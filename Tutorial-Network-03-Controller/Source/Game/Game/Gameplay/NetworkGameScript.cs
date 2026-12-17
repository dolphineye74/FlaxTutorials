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
    /// Player controller prefab to spawn
    /// </summary>
    public Prefab PlayerControllerPrefab = null;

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

        // Quick pseudo-gameplay code to kill & respawn the local player
        var playerControllers = Level.GetActors<PlayerControllerActor>();
        foreach (var playerController in playerControllers)
        {
            if (playerController.IsLocalController())
            {
                if (Input.GetKeyDown(KeyboardKeys.K))
                {
                    playerController.KillPlayer();
                }
                if (Input.GetKeyDown(KeyboardKeys.R))
                {
                    playerController.RespawnPlayer();
                }
            }
        }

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

        // Spawn a player controller for the new client
        var playerControllerActor = PrefabManager.SpawnPrefab(PlayerControllerPrefab, null) as PlayerControllerActor;
        if (playerControllerActor)
        {
            // Spawn the actor on the network only for the server & owning client
            List <UInt32> clientIds = new List<UInt32>();
            clientIds.Add(NetworkManager.LocalClientId);
            if (NetworkManager.LocalClientId != client.ClientId)
            {
                clientIds.Add(client.ClientId);
            }
            NetworkReplicator.SpawnObject(playerControllerActor, clientIds.ToArray());

            // Assign network ownership to the client
            if (NetworkManager.LocalClientId != client.ClientId)
            {
                NetworkReplicator.SetObjectOwnership(playerControllerActor, client.ClientId, NetworkObjectRole.ReplicatedSimulated, true);
            }
            else
            {
                NetworkReplicator.SetObjectOwnership(playerControllerActor, client.ClientId, NetworkObjectRole.OwnedAuthoritative, true);
            }

            // Spawn the actor in the level
            Level.SpawnActor(playerControllerActor);

            // Setup the player controller on the owning client
            var rpc = new NetworkRpcParams
            {
                TargetIds = [client.ClientId],
            };
            playerControllerActor.Client_SetupController(rpc);
        }
    }

    /// <summary>
    /// Called whenever a client disconnects from a server (including host client)
    /// </summary>
    private void OnClientDisconnected(NetworkClient client)
    {
        // Print some logs
        Debug.Log($"[NetworkGameScript] OnClientDisconnected > Client ID: {client.ClientId}");
    }
}
