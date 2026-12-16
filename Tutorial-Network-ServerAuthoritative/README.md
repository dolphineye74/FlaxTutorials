# Description

This tutorial provides a simple network game setup with server-authoritative transform replication. It assumes you are familiar with Flax's [High Level Networking](https://docs.flaxengine.com/manual/networking/high-level/index.html) basics.

# Technical details

The `NetworkGameScript` handles the connection & disconnection of clients.

## Client connection

When a new client connects to the server, the server will:

1. Spawn a new player actor for that client
2. Give ownership of that actor to the server
3. Send an RPC to the new client so that it can change its role to `ReplicatedSimulated`

The `ReplicatedSimulated` role gives the client the ability to control the actor but leaves the final authority to the server. In our tutorial, we use the `NetworkTransform` script provided by Flax and configured with client-side prediction. One may use their own implementation if needed.

```csharp
private void OnClientConnected(NetworkClient client)
{
    ...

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

    ...
}

[NetworkRpc(Client = true, Channel = NetworkChannelType.ReliableOrdered)]
public void Client_SetupPlayerOnControllingClient(NetworkRpcParams rpc)
{
    ...

    // Let the client control the actor while remaining under the server's authority
    if (NetworkManager.IsClient)
    {
        NetworkReplicator.SetObjectOwnership(this, NetworkManager.LocalClientId, NetworkObjectRole.ReplicatedSimulated, true);
    }

    ...
}
```

## Client disconnection

When a client disconnects, the server despawns the associated actor from the network system before destroying it:

```csharp
private void OnClientDisconnected(NetworkClient client)
{
    ...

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
```

## Client movement

The `PlayerMovementScript` script first checks the player is locally controlled by the client and then reads the keyboard & mouse input to apply the appropriate rotation & movement inputs:

```csharp
public override void OnUpdate()
{
    ...

    // Verify the player is locally controlled
    if (IsLocallyControlled())
    {
        // Add rotation
        ...

        // Add movement
        ...
    }
}
```

The movement is simulated on the client then is sent to the server via a dedicated RPC. Once the RPC is received, the server performs the movement simulation as well.

```csharp
private void AddRotation(Float3 eulerAnglesDelta)
{
    // Perform the rotation
    ...
    
    // Send the rotation input to the server
    if (NetworkManager.IsClient)
    {
        Server_AddRotation(eulerAnglesDelta);
    }
}

private void AddMovement(Vector3 movementInput)
{
    // Perform the movement
    ...

    // Send the movement input to the server
    if (NetworkManager.IsClient)
    {
        Server_AddMovement(movementInput);
    }
}

[NetworkRpc(Server = true, Channel = NetworkChannelType.ReliableOrdered)]
private void Server_AddRotation(Float3 eulerAnglesDelta)
{
    AddRotation(eulerAnglesDelta);
}

[NetworkRpc(Server = true, Channel = NetworkChannelType.ReliableOrdered)]
private void Server_AddMovement(Vector3 movementInput)
{
    AddMovement(movementInput);
}
```

When the `NetworkTransform` script is configured with client-side prediction, it will let the client perform a local simulation unless it deviates too much from the server's values.
