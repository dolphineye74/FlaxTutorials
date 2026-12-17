# Description

This tutorial provides a minimalistic network game setup with a basic client-authoritative transform replication. It assumes you are familiar with Flax's [High Level Networking](https://docs.flaxengine.com/manual/networking/high-level/index.html) basics.

# Technical details

In `NetworkGameScript`, whenever a client connects to a server, the script will:

1. Spawn a new player actor for that client
2. Give ownership to the client on that actor

Note that the player actor is automatically destroyed when its owning client disconnects from the server, hence there is no need to manually destroy it.

```csharp
private void OnClientConnected(NetworkClient client)
{
    ...

    // Spawn a player actor for the new client
    var playerActor = PrefabManager.SpawnPrefab(PlayerPrefab, null) as PlayerActor;
    if (playerActor)
    {
        // Spawn the actor on the network
        NetworkReplicator.SpawnObject(playerActor);

        // Give ownership to the owningclient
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

        // Spawn the actor in level
        Level.SpawnActor(playerActor);

        ...
    }
}
```

The `PlayerMovementScript` script handles the player movement after checking the actor is locally controlled by the client.

```csharp
public override void OnUpdate()
{
    // Call the parent class
    base.OnUpdate();

    // Verify the player is locally controlled
    if (IsLocallyControlled())
    {
        // Update orientation
        ...

        // Perform movement
        ...
    }
}

private Boolean IsLocallyControlled()
{
    return NetworkReplicator.IsObjectOwned(this);
}
```

Finally, the `PlayerTransformReplicationScript` inherits `INetworkSerializable` to perform a custom replication of the player's transform.

This script is provided for the sake of this tutorial, but one should rather consider using the `NetworkTransform` script included in Flax as it provides more advanced features (e.g: interpolation & prediction).

```csharp
public virtual void Serialize(NetworkStream stream)
{
    // Write the network stream
    stream.WriteFloat3(Actor.Position);
    stream.WriteFloat3(Actor.EulerAngles);
}

public virtual void Deserialize(NetworkStream stream)
{
    // Read the network stream
    Actor.Position = stream.ReadFloat3();
    Actor.EulerAngles = stream.ReadFloat3();
}
```

# Limitations

The initial replication of existing players for a late-joining client will not work correctly in this tutorial. In such scenario, the late-joining client will see the other players at the origin until they move a bit.

In a real world scenario, it is quite common to spawn a player controller actor that's only visible to the server and the owning client. In that scenario, the client only has authority on its controller, and the server has authority on all the player actors. The controller then sends server RPCs to move the player actor in the world.
