using FlaxEngine;
using FlaxEngine.GUI;
using FlaxEngine.Networking;
using System;

namespace Game;

/// <summary>
/// Script that handles a very basic player movement
/// </summary>
public class PlayerMovementScript : Script
{
    /// <summary>
    /// Camera look sensitivity
    /// </summary>
    [Limit(0.1f, 5.0f), Tooltip("Camera look sensitivity")]
    public float LookSensitivity { get; set; } = 0.35f;

    /// <summary>
    /// Movement speed in cm/sec
    /// </summary>
    [Limit(0), Tooltip("Movement speed")]
    public float MoveSpeed { get; set; } = 500.0f;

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
    public override void OnUpdate()
    {
        // Call the parent class
        base.OnUpdate();

        // Verify the player is locally controlled
        if (IsLocallyControlled())
        {
            // Update orientation
            var mouseDelta = new Float2(Input.GetAxisRaw("Mouse X"), Input.GetAxisRaw("Mouse Y"));
            if (mouseDelta.Length > 0)
            {
                var eulerAnglesDelta = new Float3(mouseDelta.Y, mouseDelta.X, 0) * LookSensitivity;
                AddRotation(eulerAnglesDelta);
            }

            // Perform movement
            var inputH = Input.GetAxis("Horizontal");
            var inputV = Input.GetAxis("Vertical");
            var movementInput = new Vector3(inputH, 0.0f, inputV);
            if (movementInput.Length > 0)
            {
                AddMovement(movementInput);
            }
        }
    }

    /// <summary>
    /// Add rotation to the player
    /// </summary>
    private void AddRotation(Float3 eulerAnglesDelta)
    {
        var eulerAngles = Actor.EulerAngles;
        eulerAngles.X = Mathf.Clamp(eulerAngles.X + eulerAnglesDelta.X, -89.999f, +89.999f);
        eulerAngles.Y = eulerAngles.Y + eulerAnglesDelta.Y;
        Actor.EulerAngles = eulerAngles;
    }

    /// <summary>
    /// Add movement to the player
    /// </summary>
    private void AddMovement(Vector3 movementInput)
    {
        var orientation = Actor.Orientation;
        var movementVelocity = MoveSpeed * Vector3.Transform(movementInput, orientation);
        var newPosition = Actor.Position + movementVelocity * Time.DeltaTime;
        Actor.Position = newPosition;
    }

    /// <summary>
    /// Indicates whether or not the player is locally controlled
    /// </summary>
    private Boolean IsLocallyControlled()
    {
        return NetworkReplicator.IsObjectOwned(this);
    }
}
