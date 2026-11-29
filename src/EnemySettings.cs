enum EnemyKind
{
    Melee,
    Dash,
    Ranged
}

// Health: 최대 체력, Speed: 접근 속도(px/초), AttackDistance: 공격 예고가 시작되는 수평 거리(px)
// ReadyDuration: 공격 예고 시간, AttackDuration: 공격 동작 시간(근접·원거리), WaitDuration: 재공격 대기 시간(모두 초)
readonly record struct EnemySettings(
    int Health, float Speed, float AttackDistance,
    float ReadyDuration, float AttackDuration, float WaitDuration)
{
    public static EnemySettings For(EnemyKind kind)
    {
        return kind switch
        {
            EnemyKind.Dash => new EnemySettings(
                Health: 4, Speed: 150, AttackDistance: 250,
                ReadyDuration: 0.65f, AttackDuration: 0.7f, WaitDuration: 1.0f),
            EnemyKind.Ranged => new EnemySettings(
                Health: 2, Speed: 155, AttackDistance: 360,
                ReadyDuration: 0.75f, AttackDuration: 0.4f, WaitDuration: 1.35f),
            _ => new EnemySettings(
                Health: 4, Speed: 140, AttackDistance: 112,
                ReadyDuration: 0.4f, AttackDuration: 0.4f, WaitDuration: 0.7f)
        };
    }
}
