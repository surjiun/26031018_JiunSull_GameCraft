using System.Drawing;
using System.Numerics;
using Vortice.Direct2D1;
using Vortice.Mathematics;

enum EnemyAction
{
    Approach,
    AttackReady,
    Attack,
    Wait,
    Stunned,
    Dead
}

class Enemy : Character
{
    public int Id { get; }
    public EnemyKind Kind { get; }
    private readonly EnemySettings _settings;
    private readonly EnemySprites _sprites;
    public EnemyAction Action { get; private set; } = EnemyAction.Approach;
    public bool IsDashing => Kind == EnemyKind.Dash && Action == EnemyAction.Attack && _dashDistanceLeft < DashDistance;

    private const float AttackActiveStart = 0.1f; // 근접형 공격 시작 후 명중 판정이 켜지는 시점(초)
    private const float AttackActiveEnd = 0.2f; // 근접형 공격 시작 후 명중 판정이 꺼지는 시점(초)
    private const float StunDuration = 1.0f; // 패링당한 적이 이동·공격을 멈추는 시간(초)
    private const float FrameDuration = 0.1f; // 적 기본 애니메이션의 한 프레임 표시 시간(초)
    private const float IdleFrameDuration = 0.14f; // 원거리형과 돌격형 대기 한 프레임 표시 시간(초)

    private const float RangedMoveFrameDuration = 0.085f; // 원거리형 이동 한 프레임 표시 시간(초)
    private const float RangedReadyStepDuration = 0.08f; // 원거리형 조준 중 다음 자세로 넘어가는 간격(초)
    private const float RangedAttackFrameDuration = 0.085f; // 원거리형 발사 한 프레임 표시 시간(초)
    private const float RangedFireTime = RangedAttackFrameDuration; // 발사 동작 시작 후 실제 탄을 만드는 시점(초)
    private const float RangedShotOffsetX = 83; // 몸 중심에서 발사 방향으로 잰 탄 생성 거리(px)
    private const float RangedShotOffsetY = 68; // 스프라이트 위쪽에서 탄 생성 중심까지의 거리(px)

    private const float AttackReach = 118; // 근접형 몸 중심에서 앞으로 뻗는 공격 판정의 거리(px)
    private const float AttackTopOffset = 44; // 스프라이트 위쪽에서 근접·돌진 판정의 윗변까지의 거리(px)
    private const float AttackHeight = 118; // 근접·돌진 공격 판정의 세로 높이(px)

    private const int DashReadyFrames = 2; // 돌격형 예고 시트의 프레임 수
    private const int DashAttackFrames = 6; // 돌격형 돌진에 반복 사용하는 프레임 수
    private const int DashStunnedFrames = 2; // 돌격형 무력화 시트의 프레임 수
    private const float DashAttackFrameDuration = 0.075f; // 돌진 한 프레임의 표시 시간(초)
    private const float DashSpeed = 500; // 돌격형이 실제로 돌진할 때의 이동 속도(px/초)
    private const float DashAttackReach = 54; // 돌진 중 몸 중심에서 앞으로 뻗는 판정 거리(px)
    private const float DashDistance = 320; // 한 번의 돌진으로 이동할 수 있는 최대 거리(px)

    private bool _attackConsumed;
    private float _dashDistanceLeft;
    private bool _dashFinished;
    private bool _dashMovedThisUpdate;
    private float _actionTime;
    private float _hitFlashTime;

    public Enemy(int id, EnemyKind kind, EnemySettings settings, EnemySprites sprites, float x, bool facingLeft)
        : base(x, 250, settings.Health, facingLeft)
    {
        Id = id;
        Kind = kind;
        _settings = settings;
        _sprites = sprites;
    }

    public void Update(Player player, float deltaTime, float maxX)
    {
        if (IsDead || player.IsDead)
        {
            return;
        }
        _hitFlashTime = Math.Max(0, _hitFlashTime - deltaTime);
        _actionTime += deltaTime;
        // 무력화, 공격 예고, 공격, 재공격 대기를 각각의 종료 조건까지 진행한다.
        if (Action == EnemyAction.Stunned)
        {
            if (_actionTime >= StunDuration)
            {
                ChangeAction(EnemyAction.Wait);
            }
        }
        else if (Action == EnemyAction.AttackReady)
        {
            // 예고가 시작된 뒤에는 방향을 바꾸거나 플레이어를 쫓지 않는다.
            if (_actionTime >= _settings.ReadyDuration)
            {
                StartAttack();
            }
        }
        else if (Action == EnemyAction.Attack)
        {
            if (Kind == EnemyKind.Dash)
            {
                UpdateDash(deltaTime, maxX);
            }
            else if (_actionTime >= _settings.AttackDuration)
            {
                ChangeAction(EnemyAction.Wait);
            }
        }
        else if (Action == EnemyAction.Wait)
        {
            if (_actionTime >= _settings.WaitDuration)
            {
                ChangeAction(EnemyAction.Approach);
            }
        }
        else
        {
            // 접근 중에만 플레이어 쪽으로 방향을 바꾸고, 사거리에 들어오면 공격을 예고한다.
            float distance = player.X - X;
            float absoluteDistance = Math.Abs(distance);
            FacingLeft = distance < 0;
            if (absoluteDistance <= _settings.AttackDistance)
            {
                ChangeAction(EnemyAction.AttackReady);
            }
            else
            {
                // 공격 거리까지만 접근해 목표 지점을 지나치지 않는다.
                float movementThisUpdate = _settings.Speed * deltaTime;
                float distanceUntilAttackRange = absoluteDistance - _settings.AttackDistance;
                float step = Math.Min(movementThisUpdate, distanceUntilAttackRange);
                if (FacingLeft)
                {
                    X -= step;
                }
                else
                {
                    X += step;
                }
            }
        }
    }

    private void ChangeAction(EnemyAction action)
    {
        Action = action;
        // 새 행동의 준비·공격·대기 시간을 이전 행동과 섞지 않는다.
        _actionTime = 0;
    }

    public void ReceiveHit(int damage)
    {
        if (IsDead)
        {
            return;
        }
        _hitFlashTime = 0.15f;
        // 일반 피격은 현재 이동·공격·무력화의 시간을 초기화하지 않는다.
        ApplyDamage(damage);
    }

    protected override void Die()
    {
        _attackConsumed = true;
        ChangeAction(EnemyAction.Dead);
    }

    private void StartAttack()
    {
        _attackConsumed = false;
        _dashDistanceLeft = DashDistance;
        _dashFinished = false;
        _dashMovedThisUpdate = false;
        ChangeAction(EnemyAction.Attack);
    }

    private void UpdateDash(float deltaTime, float maxX)
    {
        float step = Math.Min(DashSpeed * deltaTime, _dashDistanceLeft);
        float nextX = X + step;
        if (FacingLeft)
        {
            nextX = X - step;
        }

        float clampedX = Math.Clamp(nextX, 0, maxX);
        _dashMovedThisUpdate = clampedX != X;
        X = clampedX;
        _dashDistanceLeft -= step;
        _dashFinished = _dashDistanceLeft <= 0 || X == 0 || X == maxX;
        if (_dashFinished && !_dashMovedThisUpdate)
        {
            ChangeAction(EnemyAction.Wait);
        }
    }

    public bool TryFire(out Projectile projectile)
    {
        projectile = default;
        if (Kind != EnemyKind.Ranged || IsDead || Action != EnemyAction.Attack || _attackConsumed)
        {
            return false;
        }
        if (_actionTime < RangedFireTime)
        {
            return false;
        }

        _attackConsumed = true;
        float direction = 1;
        if (FacingLeft)
        {
            direction = -1;
        }
        projectile = new Projectile(CenterX + direction * RangedShotOffsetX, Y + RangedShotOffsetY, direction);
        return true;
    }

    private void EnterStunned()
    {
        _attackConsumed = true;
        ChangeAction(EnemyAction.Stunned);
    }

    public RectangleF GetAttackBounds()
    {
        if (IsDead || Action != EnemyAction.Attack || _attackConsumed)
        {
            return RectangleF.Empty;
        }
        if (Kind == EnemyKind.Dash)
        {
            // 예고에서 공격으로 바뀐 순간에는 아직 돌진 이동이 일어나지 않았다.
            if (!_dashMovedThisUpdate)
            {
                return RectangleF.Empty;
            }
            return GetFrontBounds(DashAttackReach, AttackTopOffset, AttackHeight);
        }
        // 첫 휘두름 프레임 이후부터 유효 종료 직전까지만 판정한다.
        if (Kind != EnemyKind.Melee || _actionTime < AttackActiveStart || _actionTime >= AttackActiveEnd)
        {
            return RectangleF.Empty;
        }

        return GetFrontBounds(AttackReach, AttackTopOffset, AttackHeight);
    }

    public void ResolveAttack(Player player)
    {
        RectangleF bounds = GetAttackBounds();
        if (bounds.IsEmpty || player.IsDead)
        {
            return;
        }

        float attackSourceX = CenterX;
        if (Kind == EnemyKind.Dash)
        {
            // 이번 이동에서 중심이 교차해도 돌진이 들어온 방향으로 패링을 판정한다.
            attackSourceX = player.CenterX - 1;
            if (FacingLeft)
            {
                attackSourceX = player.CenterX + 1;
            }
        }

        DefenseResult result = player.ReceiveAttack(bounds, attackSourceX);
        if (result == DefenseResult.Parried)
        {
            EnterStunned();
        }
        else if (result == DefenseResult.Hit)
        {
            _attackConsumed = true;
        }

        // 마지막 이동 구간도 충돌을 한 번 검사한 뒤에 돌진을 끝낸다.
        if (Kind == EnemyKind.Dash && Action == EnemyAction.Attack && (_dashFinished || _attackConsumed))
        {
            ChangeAction(EnemyAction.Wait);
        }
    }

    public void Render(ID2D1RenderTarget renderTarget, float cameraX)
    {
        if (IsDead)
        {
            return;
        }
        G2Texture texture = _sprites.Base;
        int frame = 0;
        if (Kind != EnemyKind.Melee && Action == EnemyAction.Wait)
        {
            texture = _sprites.Idle;
            frame = (int)(_actionTime / IdleFrameDuration) % 4;
        }
        else if (Action == EnemyAction.Approach)
        {
            texture = _sprites.Move;
            if (Kind == EnemyKind.Ranged)
            {
                frame = (int)(_actionTime / RangedMoveFrameDuration) % 8;
            }
            else
            {
                int frameCount = 6;
                if (Kind == EnemyKind.Dash)
                {
                    frameCount = 8;
                }
                frame = (int)(_actionTime / FrameDuration) % frameCount;
            }
        }
        else if (Action == EnemyAction.AttackReady)
        {
            texture = _sprites.Ready;
            if (Kind == EnemyKind.Ranged)
            {
                // 마지막 조준 자세를 발사할 때까지 유지한다.
                frame = Math.Min(2, (int)(_actionTime / RangedReadyStepDuration));
            }
            else if (Kind == EnemyKind.Dash)
            {
                frame = Math.Min(DashReadyFrames - 1, (int)(_actionTime / FrameDuration));
            }
        }
        else if (Action == EnemyAction.Attack)
        {
            texture = _sprites.Attack;
            float frameDuration = FrameDuration;
            if (Kind == EnemyKind.Ranged)
            {
                frameDuration = RangedAttackFrameDuration;
            }
            if (Kind == EnemyKind.Dash)
            {
                frame = (int)(_actionTime / DashAttackFrameDuration) % DashAttackFrames;
            }
            else
            {
                frame = Math.Min(3, (int)(_actionTime / frameDuration));
            }
        }
        else if (Action == EnemyAction.Stunned)
        {
            texture = _sprites.Stunned;
            // 근접형은 시트 2번의 반동 자세를 유지하고, 돌격형은 반동 프레임을 순서대로 재생한다.
            frame = 1;
            if (Kind == EnemyKind.Dash)
            {
                frame = Math.Min(DashStunnedFrames - 1, (int)(_actionTime / FrameDuration));
            }
        }
        float opacity = 1;
        if (_hitFlashTime > 0)
        {
            opacity = 0.4f;
        }
        float screenX = X - cameraX;
        Matrix3x2 originalTransform = renderTarget.Transform;
        if (FacingLeft)
        {
            // 셀 중심을 기준으로 반전해야 바라보는 방향을 바꿔도 위치가 유지된다.
            Vector2 flipCenter = new(screenX + FrameSize / 2, 0);
            Matrix3x2 flipTransform = Matrix3x2.CreateScale(-1, 1, flipCenter);
            renderTarget.Transform = flipTransform * originalTransform;
        }
        Rect destination = new(screenX, Y, FrameSize, FrameSize);
        Rect source = new(frame * FrameSize, 0, FrameSize, FrameSize);
        texture.Draw(destination, source, opacity, BitmapInterpolationMode.NearestNeighbor);
        // 다음 객체까지 좌우 반전되지 않도록 그리기 전 상태로 복원한다.
        renderTarget.Transform = originalTransform;
    }

}
