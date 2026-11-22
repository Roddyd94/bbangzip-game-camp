using System;
using UnityEngine;
using UnityEngine.InputSystem;

internal sealed class KartPlayerDriveSource : IKartDriveSource, IDisposable
{
    private readonly KartMotor motor;
    private readonly Rigidbody body;
    private readonly InputAction moveAction;
    private bool active;
    private KartReplay recording;

    public bool InputEnabled { get; private set; } = true;

    public KartPlayerDriveSource(KartMotor motor, Rigidbody body, InputActionAsset inputActions)
    {
        this.motor = motor;
        this.body = body;
        moveAction = inputActions?.FindAction("Player/Move")?.Clone();
    }

    public void Activate()
    {
        active = true;
        if (InputEnabled)
            moveAction?.Enable();
    }

    public void Deactivate()
    {
        active = false;
        moveAction?.Disable();
    }

    public bool Tick(float fixedDeltaTime)
    {
        Vector2 input = InputEnabled ? (moveAction?.ReadValue<Vector2>() ?? Vector2.zero) : Vector2.zero;
        var command = new KartDriveCommand(recording?.commands.Count ?? 0, input);
        recording?.commands.Add(command);
        command.Execute(motor, fixedDeltaTime);
        return true;
    }

    public void SetInputEnabled(bool enabled)
    {
        InputEnabled = enabled;
        if (active && enabled)
            moveAction?.Enable();
        else
            moveAction?.Disable();
    }

    public void BeginRecording(float step)
    {
        recording = new KartReplay
        {
            startPosition = body.position,
            startRotation = body.rotation,
            hasInitialVelocities = true,
            startLinearVelocity = body.linearVelocity,
            startAngularVelocity = body.angularVelocity,
            fixedStep = step
        };
    }

    public KartReplay EndRecording()
    {
        KartReplay replay = recording;
        recording = null;
        return replay;
    }

    public void DiscardRecording()
    {
        recording = null;
    }

    public void Dispose()
    {
        moveAction?.Dispose();
    }
}
