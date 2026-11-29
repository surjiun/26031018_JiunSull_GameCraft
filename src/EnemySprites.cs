// 같은 종류의 적들은 씬에서 로드한 스프라이트를 공유한다.
sealed class EnemySprites : IDisposable
{
    private bool _disposed;
    public G2Texture Base { get; private set; } = null!;
    public G2Texture Move { get; private set; } = null!;
    public G2Texture Ready { get; private set; } = null!;
    public G2Texture Attack { get; private set; } = null!;
    public G2Texture Stunned { get; private set; } = null!;

    public G2Texture Idle { get; private set; } = null!;

    public EnemySprites(string prefix, EnemyKind kind)
    {
        try
        {
            string enemyDir = "resource/enemy/";
            Base = new G2Texture(enemyDir + prefix + "_base.png");
            Move = new G2Texture(enemyDir + prefix + "_move.png");
            Ready = new G2Texture(enemyDir + prefix + "_attack_ready.png");
            Attack = new G2Texture(enemyDir + prefix + "_attack.png");
            // 근접형은 기본 자세로 대기하고, 원거리형은 반사된 탄으로 무력화되지 않는다.
            if (kind != EnemyKind.Melee)
            {
                Idle = new G2Texture(enemyDir + prefix + "_idle.png");
            }
            if (kind != EnemyKind.Ranged)
            {
                Stunned = new G2Texture(enemyDir + prefix + "_stunned.png");
            }
        }
        catch
        {
            // 생성 도중 실패해도 앞서 만든 자원은 정리한 뒤 원래 오류를 전달한다.
            try
            {
                Dispose();
            }
            catch (Exception cleanupError)
            {
                // 정리 중 오류가 나도 처음 로딩 실패 원인은 그대로 전달한다.
                System.Diagnostics.Debug.WriteLine(cleanupError);
            }
            throw;
        }
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }
        _disposed = true;

        if (Idle != null)
        {
            Idle.Dispose();
        }
        if (Stunned != null)
        {
            Stunned.Dispose();
        }
        if (Attack != null)
        {
            Attack.Dispose();
        }
        if (Ready != null)
        {
            Ready.Dispose();
        }
        if (Move != null)
        {
            Move.Dispose();
        }
        if (Base != null)
        {
            Base.Dispose();
        }
    }
}
