using FlaxEngine;
using FlaxEngine.Networking;
using System;
using System.Collections.Generic;

namespace Game;

/// <summary>
/// Script that handles a very basic player transform replication (no interpolation)
/// </summary>
public class PlayerTransformReplicationScript : Script, INetworkSerializable
{
    ///
    /// <inheritdoc/>
    ///
    public override void OnStart()
    {
        // Call the parent class
        base.OnStart();

        // Add the script to the replication system
        NetworkReplicator.AddObject(this);
    }

    ///
    /// <inheritdoc/>
    ///
    public override void OnDestroy()
    {
        // Remove the script from the replication system
        NetworkReplicator.RemoveObject(this);

        // Call the parent class
        base.OnDestroy();
    }

    ///
    /// <inheritdoc/>
    ///
    public virtual void Serialize(NetworkStream stream)
    {
        // Write the network stream
        stream.WriteFloat3(Actor.Position);
        stream.WriteFloat3(Actor.EulerAngles);
    }

    ///
    /// <inheritdoc/>
    ///
    public virtual void Deserialize(NetworkStream stream)
    {
        // Read the network stream
        Actor.Position = stream.ReadFloat3();
        Actor.EulerAngles = stream.ReadFloat3();
    }
}
