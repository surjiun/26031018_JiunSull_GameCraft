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
    public int Id { get; } = 1;
    public EnemyAction Action { get; private set; } = EnemyAction.Approach;

    private const float Speed = 140;
    private const float AttackDistance = 112;
    private const float ReadyDuration = 0.4f;
    private const float AttackDuration = 0.4f;
    private const float AttackActiveStart = 0.1f;
    private const float AttackActiveEnd = 0.2f;
    private const float WaitDuration = 0.7f;
    private const float StunDuration = 1.0f;
    private const float FrameDuration = 0.1f;

    private G2Texture _baseTexture;
    private G2Texture _moveTexture;
    private G2Texture _readyTexture;
    private G2Texture _attackTexture;
    private G2Texture _stunnedTexture;
    private bool _attackConsumed;
    private float _actionTime;
    private float _hitFlashTime;

    public Enemy() : base(720, 250, 4, true)
    {
        string enemyDir = "resource/enemy/";
        _baseTexture = new G2Texture(enemyDir + "enemy_melee_base.png");
        _moveTexture = new G2Texture(enemyDir + "enemy_melee_move.png");
        _readyTexture = new G2Texture(enemyDir + "enemy_melee_attack_ready.png");
        _attackTexture = new G2Texture(enemyDir + "enemy_melee_attack.png");
        _stunnedTexture = new G2Texture(enemyDir + "enemy_melee_stunned.png");
    }

    public override void Reset()
    {
        base.Reset();
        Action = EnemyAction.Approach;
        _attackConsumed = false;
        _actionTime = 0;
        _hitFlashTime = 0;
    }

    public void Update(Player player, float deltaTime)
    {
        if (IsDead || player.IsDead)
        {
            return;
        }
        _hitFlashTime = Math.Max(0, _hitFlashTime - deltaTime);
        _actionTime += deltaTime;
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
            if (_actionTime >= ReadyDuration)
            {
                StartAttack();
            }
        }
        else if (Action == EnemyAction.Attack)
        {
            if (_actionTime >= AttackDuration)
            {
                ChangeAction(EnemyAction.Wait);
            }
        }
        else if (Action == EnemyAction.Wait)
        {
            if (_actionTime >= WaitDuration)
            {
                ChangeAction(EnemyAction.Approach);
            }
        }
        else
        {
            float distance = player.X - X;
            FacingLeft = distance < 0;
            if (Math.Abs(distance) <= AttackDistance)
            {
                ChangeAction(EnemyAction.AttackReady);
            }
            else
            {
                // 공격 거리까지만 접근해 목표 지점을 지나치지 않는다.
                float step = Math.Min(Speed * deltaTime, Math.Abs(distance) - AttackDistance);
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
        ChangeAction(EnemyAction.Attack);
    }

    private void EnterStunned()
    {
        _attackConsumed = true;
        ChangeAction(EnemyAction.Stunned);
    }

    public RectangleF GetAttackBounds()
    {
        // 첫 휘두름 프레임을 보여준 뒤에만 피해·패링 판정을 허용한다.
        if (Action != EnemyAction.Attack || _actionTime < AttackActiveStart || _actionTime >= AttackActiveEnd || _attackConsumed || IsDead)
        {
            return RectangleF.Empty;
        }
        return GetFrontBounds(118, 44, 118);
    }

    public void ResolveAttack(Player player)
    {
        RectangleF bounds = GetAttackBounds();
        if (bounds.IsEmpty || player.IsDead)
        {
            return;
        }
        DefenseResult result = player.ReceiveAttack(bounds, CenterX);
        if (result == DefenseResult.Miss)
        {
            return;
        }
        if (result == DefenseResult.Parried)
        {
            EnterStunned();
        }
        else
        {
            _attackConsumed = true;
        }
    }

    public void Render(ID2D1RenderTarget renderTarget, float cameraX)
    {
        if (IsDead)
        {
            return;
        }
        G2Texture texture = _baseTexture;
        int frame = 0;
        if (Action == EnemyAction.Approach)
        {
            texture = _moveTexture;
            frame = (int)(_actionTime / FrameDuration) % 6;
        }
        else if (Action == EnemyAction.AttackReady)
        {
            texture = _readyTexture;
        }
        else if (Action == EnemyAction.Attack)
        {
            texture = _attackTexture;
            frame = Math.Min(3, (int)(_actionTime / FrameDuration));
        }
        else if (Action == EnemyAction.Stunned)
        {
            texture = _stunnedTexture;
            // 준비 자세로 되돌아가지 않고 패링 반동인 시트 2번을 바로 표시한다.
            frame = 1;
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
            renderTarget.Transform = Matrix3x2.CreateScale(-1, 1, new Vector2(screenX + FrameSize / 2, 0)) * originalTransform;
        }
        texture.Draw(new Rect(screenX, Y, FrameSize, FrameSize),
            new Rect(frame * FrameSize, 0, FrameSize, FrameSize), opacity,
            BitmapInterpolationMode.NearestNeighbor);
        renderTarget.Transform = originalTransform;
    }

    public void Dispose()
    {
        _stunnedTexture.Dispose();
        _attackTexture.Dispose();
        _readyTexture.Dispose();
        _moveTexture.Dispose();
        _baseTexture.Dispose();
    }
}
