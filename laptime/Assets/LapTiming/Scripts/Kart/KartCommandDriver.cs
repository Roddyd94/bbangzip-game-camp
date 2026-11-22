using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(KartMotor))]
public sealed class KartCommandDriver : MonoBehaviour
{
    [SerializeField] private InputActionAsset inputActions;

    private KartPlayerDriveSource playerSource;
    private KartReplayDriveSource replaySource;
    private IKartDriveSource activeSource;

    private void Awake()
    {
        var motor = GetComponent<KartMotor>();
        var body = GetComponent<Rigidbody>();
        playerSource = new KartPlayerDriveSource(motor, body, inputActions);
        replaySource = new KartReplayDriveSource(motor, body);
        activeSource = playerSource;
    }

    private void OnEnable() => activeSource.Activate();

    private void OnDisable() => activeSource.Deactivate();

    private void OnDestroy() => playerSource.Dispose();

    private void FixedUpdate()
    {
        float step = Time.fixedDeltaTime;
        if (activeSource.Tick(step))
            return;

        if (!playerSource.InputEnabled)
        {
            replaySource.HoldFinalPose();
            return;
        }

        SwitchSource(playerSource);
        activeSource.Tick(step);
    }

    public void SetPlayerInputEnabled(bool enabled)
    {
        playerSource.SetInputEnabled(enabled);
    }

    internal void UseDriveSource(IKartDriveSource driveSource)
    {
        SwitchSource(driveSource);
    }

    public void BeginRecording()
    {
        if (activeSource != playerSource)
            SwitchSource(playerSource);

        playerSource.BeginRecording(Time.fixedDeltaTime);
    }

    public KartReplay EndRecording()
    {
        return playerSource.EndRecording();
    }

    public bool PlayReplay(KartReplay replay)
    {
        if (!replaySource.TryLoad(replay, Time.fixedDeltaTime))
            return false;

        playerSource.DiscardRecording();
        SwitchSource(replaySource);
        return true;
    }

    private void SwitchSource(IKartDriveSource nextSource)
    {
        if (isActiveAndEnabled)
            activeSource.Deactivate();

        activeSource = nextSource;
        if (isActiveAndEnabled)
            activeSource.Activate();
    }
}
