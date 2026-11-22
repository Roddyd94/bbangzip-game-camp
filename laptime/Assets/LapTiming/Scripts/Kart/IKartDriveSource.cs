internal interface IKartDriveSource
{
    void Activate();
    void Deactivate();

    /// <summary>현재 소스에 남은 주행 틱이 없으면 false를 반환합니다.</summary>
    bool Tick(float fixedDeltaTime);
}
