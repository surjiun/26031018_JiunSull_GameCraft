using System.Drawing;
using System.Numerics;
using Vortice.Direct2D1;
using Vortice.Mathematics;

enum PlayerAction
{
    Idle,
    Move,
    Attack,
    Parry,
    ParryRecovery,
    Dead
}

enum AttackResult
{
    Miss,
    Blocked,
    Hit
}

enum DefenseResult
{
    Miss,
    Hit,
    Parried
}

class Player : Character
{
    public PlayerAction Action { get; private set; } = PlayerAction.Idle;
    public float ParryCooldown { get; private set; }
    public const int AttackDamage = 1;
    public bool IsDeathAnimationFinished => IsDead && _actionTime >= 8 * FrameDuration;

    private float _invincibleTime;
    private G2Texture _deadTexture;

    private const float Speed = 260;
    private const float FrameDuration = 0.1f;
    private const float InvincibleDuration = 0.65f;
    private const float AttackDuration = 0.6f;
    private const float AttackActiveStart = 0.2f;
    private const float AttackActiveEnd = 0.4f;
    private const float ParryDuration = 0.2f;
    private const float ParryRecoveryDuration = 0.12f;
    public const float ParryCooldownDuration = 0.8f;
    private const float AttackEffectFrameDuration = 0.04f;
    private const float ParryEffectDuration = 0.1f;
    private float _parryEffectTime = ParryEffectDuration;
    private float _parryEffectX;
    private float _parryEffectY;
    private G2Texture _attackEffectTexture;
    private G2Texture _parryEffectTexture;

    private G2Texture _idleTexture;
    private G2Texture _moveTexture;
    private G2Texture _attackTexture;
    private G2Texture _parryTexture;
    private G2Audio _swingSound;
    private G2Audio _parryStartSound;
    private G2Audio _parrySuccessSound;
    private bool _attackSoundPlayed;
    private int _frame;
    private float _frameTime;
    private float _actionTime;
    private HashSet<int> _hitEnemyIds = new HashSet<int>();

    public Player() : base(384, 250, 5, false)
    {
        string sfxDir = "resource/audio/sfx/";
        _swingSound = new G2Audio(sfxDir + "sword_swing.wav");
        _parryStartSound = new G2Audio(sfxDir + "parry_start.wav");
        _parrySuccessSound = new G2Audio(sfxDir + "parry_success.wav");
        string playerDir = "resource/player/";
        _idleTexture = new G2Texture(playerDir + "player_idle.png");
        _moveTexture = new G2Texture(playerDir + "player_move.png");
        _attackTexture = new G2Texture(playerDir + "player_attack.png");
        _parryTexture = new G2Texture(playerDir + "player_parry.png");
        _deadTexture = new G2Texture(playerDir + "player_dead.png");
        string effectDir = "resource/effects/";
        _attackEffectTexture = new G2Texture(effectDir + "effect_attack.png");
        _parryEffectTexture = new G2Texture(effectDir + "effect_parry_success.png");
    }

    public override void Reset()
    {
        base.Reset();
        Action = PlayerAction.Idle;
        ParryCooldown = 0;
        _invincibleTime = 0;
        _frame = 0;
        _frameTime = 0;
        _actionTime = 0;
        _attackSoundPlayed = false;
        _hitEnemyIds.Clear();
        _parryEffectTime = ParryEffectDuration;
        _parryEffectX = 0;
        _parryEffectY = 0;
        _swingSound.Stop();
        _parryStartSound.Stop();
        _parrySuccessSound.Stop();
    }

    public void Update(G2InputContext input, float deltaTime, float stageWidth)
    {
        _parryEffectTime += deltaTime;
        if (IsDead)
        {
            _actionTime += deltaTime;
            _frame = Math.Min(7, (int)(_actionTime / FrameDuration));
            return;
        }
        _invincibleTime = Math.Max(0, _invincibleTime - deltaTime);
        UpdateParryCooldown(deltaTime);

        // 한 프레임에는 한 행동만 처리한다. 공격·패링 중에는 이동 함수를 호출하지 않는다.
        if (Action == PlayerAction.Attack)
        {
            UpdateAttack(deltaTime);
        }
        else if (Action == PlayerAction.Parry || Action == PlayerAction.ParryRecovery)
        {
            UpdateParry(input, deltaTime);
        }
        else if (input.IsKeyDown(Keys.K) && ParryCooldown == 0)
        {
            ChangeAction(PlayerAction.Parry);
            UpdateParry(input, 0);
        }
        else if (input.IsKeyDown(Keys.J))
        {
            StartAttack();
        }
        else
        {
            UpdateMovement(input, deltaTime, stageWidth);
        }

        UpdateAnimation(deltaTime);
    }

    private void UpdateParryCooldown(float deltaTime)
    {
        ParryCooldown -= deltaTime;
        if (ParryCooldown < 0)
        {
            ParryCooldown = 0;
        }
    }

    private void UpdateMovement(G2InputContext input, float deltaTime, float stageWidth)
    {
        int direction = 0;
        if (input.IsKeyDown(Keys.A) || input.IsKeyPress(Keys.A))
        {
            direction--;
        }
        if (input.IsKeyDown(Keys.D) || input.IsKeyPress(Keys.D))
        {
            direction++;
        }

        float previousX = X;
        X += direction * Speed * deltaTime;
        if (X < 0)
        {
            X = 0;
        }
        if (X > stageWidth - FrameSize)
        {
            X = stageWidth - FrameSize;
        }
        if (direction < 0)
        {
            FacingLeft = true;
        }
        else if (direction > 0)
        {
            FacingLeft = false;
        }

        if (X != previousX)
        {
            ChangeAction(PlayerAction.Move);
        }
        else
        {
            ChangeAction(PlayerAction.Idle);
        }
    }

    private void StartAttack()
    {
        _hitEnemyIds.Clear();
        ChangeAction(PlayerAction.Attack);
    }

    private void UpdateAttack(float deltaTime)
    {
        _actionTime += deltaTime;
        if (_actionTime >= AttackDuration)
        {
            ChangeAction(PlayerAction.Idle);
            return;
        }
        if (_actionTime >= AttackActiveStart && _attackSoundPlayed == false)
        {
            _swingSound.Play();
            _attackSoundPlayed = true;
        }
    }

    private void UpdateParry(G2InputContext input, float deltaTime)
    {
        if (Action == PlayerAction.ParryRecovery)
        {
            // 성공 직후에는 마무리 자세 중에도 새 패링을 시작할 수 있다.
            if (input.IsKeyDown(Keys.K) && ParryCooldown == 0)
            {
                ChangeAction(PlayerAction.Parry);
                deltaTime = 0;
            }
            else
            {
                _actionTime += deltaTime;
                if (_actionTime >= ParryRecoveryDuration)
                {
                    ChangeAction(PlayerAction.Idle);
                }
                return;
            }
        }

        _actionTime += deltaTime;
        if (_actionTime >= ParryDuration)
        {
            ParryCooldown = ParryCooldownDuration;
            ChangeAction(PlayerAction.ParryRecovery);
            return;
        }
    }

    private void UpdateAnimation(float deltaTime)
    {
        // 마무리 중에는 칼을 회수한 시트 1번 자세를 유지한다. 패링 판정은 없다.
        if (Action == PlayerAction.ParryRecovery)
        {
            _frame = 0;
            return;
        }

        int frameCount = 4;
        if (Action == PlayerAction.Move || Action == PlayerAction.Attack)
        {
            frameCount = 6;
        }
        else if (Action == PlayerAction.Parry)
        {
            frameCount = 2;
        }

        if (Action == PlayerAction.Attack || Action == PlayerAction.Parry)
        {
            _frame = (int)(_actionTime / FrameDuration);
            if (_frame >= frameCount)
            {
                _frame = frameCount - 1;
            }
            // 패링은 앞으로 쳐내는 시트 2번부터, 회수하는 시트 1번 순서로 재생한다.
            if (Action == PlayerAction.Parry)
            {
                _frame = frameCount - 1 - _frame;
            }
        }
        else
        {
            _frameTime += deltaTime;
            while (_frameTime >= FrameDuration)
            {
                _frameTime -= FrameDuration;
                _frame = (_frame + 1) % frameCount;
            }
        }
    }

    private void ChangeAction(PlayerAction action)
    {
        if (Action == action)
        {
            return;
        }
        Action = action;
        if (action == PlayerAction.Attack)
        {
            _attackSoundPlayed = false;
        }
        else if (action == PlayerAction.Parry)
        {
            _parryStartSound.Play();
        }
        _frame = 0;
        _frameTime = 0;
        _actionTime = 0;
    }

    public RectangleF GetAttackBounds()
    {
        if (Action != PlayerAction.Attack || _actionTime < AttackActiveStart || _actionTime >= AttackActiveEnd)
        {
            return RectangleF.Empty;
        }

        return GetFrontBounds(110, 48, 112);
    }

    // 적 번호는 중복되지 않게 부여한다. 체력 감소는 적 쪽에서 Hit 결과를 받아 처리한다.
    public AttackResult TryHitEnemy(int enemyId, RectangleF enemyBounds, bool isDefending)
    {
        if (_hitEnemyIds.Contains(enemyId))
        {
            return AttackResult.Miss;
        }
        RectangleF attackBounds = GetAttackBounds();
        if (attackBounds.IsEmpty || !attackBounds.IntersectsWith(enemyBounds))
        {
            return AttackResult.Miss;
        }

        _hitEnemyIds.Add(enemyId);
        if (isDefending)
        {
            return AttackResult.Blocked;
        }
        return AttackResult.Hit;
    }

    // 공격 수신은 판정을 맡고, 실제 성공·피해·사망 처리는 아래 메서드로 나눈다.
    public DefenseResult ReceiveAttack(RectangleF attackBounds, float attackerCenterX)
    {
        if (IsDead || !GetBodyBounds().IntersectsWith(attackBounds))
        {
            return DefenseResult.Miss;
        }

        bool isFront = attackerCenterX >= CenterX;
        if (FacingLeft)
        {
            isFront = attackerCenterX <= CenterX;
        }
        if (Action == PlayerAction.Parry && _actionTime < ParryDuration && isFront)
        {
            OnParrySuccess();
            return DefenseResult.Parried;
        }

        TakeDamage();
        // 무적 중 접촉도 Hit로 반환해 같은 적의 공격을 소모한다.
        return DefenseResult.Hit;
    }

    private void OnParrySuccess()
    {
        ParryCooldown = 0;
        ChangeAction(PlayerAction.ParryRecovery);
        _parryStartSound.Stop();
        _parrySuccessSound.Play();
        _parryEffectTime = 0;
        _parryEffectX = X + 54;
        if (FacingLeft)
        {
            _parryEffectX = X - 54;
        }
        _parryEffectY = Y - 16;
    }

    private void TakeDamage()
    {
        if (_invincibleTime > 0)
        {
            return;
        }
        _invincibleTime = InvincibleDuration;
        // 체력 감소는 공통 처리, 사망 반응은 아래 Die에서 처리한다.
        ApplyDamage(1);
    }

    protected override void Die()
    {
        _hitEnemyIds.Clear();
        _swingSound.Stop();
        _parryStartSound.Stop();
        _parryEffectTime = ParryEffectDuration;
        ChangeAction(PlayerAction.Dead);
    }

    public void Render(ID2D1RenderTarget renderTarget, float cameraX)
    {
        G2Texture texture = _idleTexture;
        if (Action == PlayerAction.Move)
        {
            texture = _moveTexture;
        }
        else if (Action == PlayerAction.Attack)
        {
            texture = _attackTexture;
        }
        else if (Action == PlayerAction.Parry || Action == PlayerAction.ParryRecovery)
        {
            texture = _parryTexture;
        }

        if (IsDead)
        {
            texture = _deadTexture;
        }
        float opacity = 1;
        if (IsDead == false && _invincibleTime > 0 && (int)(_invincibleTime / 0.08f) % 2 == 0)
        {
            opacity = 0.25f;
        }
        float screenX = X - cameraX;
        Rect destination = new(screenX, Y, FrameSize, FrameSize);
        Rect source = new(_frame * FrameSize, 0, FrameSize, FrameSize);

        Matrix3x2 originalTransform = renderTarget.Transform;
        if (FacingLeft)
        {
            Vector2 center = new(screenX + FrameSize / 2, 0);
            renderTarget.Transform = Matrix3x2.CreateScale(-1, 1, center) * originalTransform;
        }
        texture.Draw(destination, source, opacity, interpolationMode: BitmapInterpolationMode.NearestNeighbor);
        // 휘두름 유효 구간 시작과 동시에 4프레임을 한 번만 표시한다.
        float effectTime = _actionTime - AttackActiveStart;
        if (Action == PlayerAction.Attack && effectTime >= 0 && effectTime < 4 * AttackEffectFrameDuration)
        {
            int effectFrame = (int)(effectTime / AttackEffectFrameDuration);
            _attackEffectTexture.Draw(new Rect(screenX + 64, Y + 16, FrameSize, FrameSize),
                new Rect(effectFrame * FrameSize, 0, FrameSize, FrameSize),
                interpolationMode: BitmapInterpolationMode.NearestNeighbor);
        }
        renderTarget.Transform = originalTransform;

        // 충돌 지점은 스테이지 좌표로 저장해 카메라가 움직여도 같은 곳에 남긴다.
        if (_parryEffectTime < ParryEffectDuration)
        {
            int effectFrame = (int)(_parryEffectTime / 0.05f);
            _parryEffectTexture.Draw(new Rect(_parryEffectX - cameraX, _parryEffectY, FrameSize, FrameSize),
                new Rect(effectFrame * FrameSize, 0, FrameSize, FrameSize),
                interpolationMode: BitmapInterpolationMode.NearestNeighbor);
        }
    }

    public void Dispose()
    {
        _parryEffectTexture.Dispose();
        _attackEffectTexture.Dispose();
        _parrySuccessSound.Dispose();
        _parryStartSound.Dispose();
        _swingSound.Dispose();
        _deadTexture.Dispose();
        _parryTexture.Dispose();
        _attackTexture.Dispose();
        _moveTexture.Dispose();
        _idleTexture.Dispose();
    }
}
