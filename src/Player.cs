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
    public const int AttackDamage = 1; // 검 공격 한 번에 깎는 적 체력
    public bool IsDeathAnimationFinished => IsDead && _actionTime >= 8 * FrameDuration;

    // 생성 도중 실패하면 일부 자원은 null이다. Dispose에서 생성 여부를 확인한다.
    private bool _disposed;
    private float _invincibleTime;
    private G2Texture _deadTexture = null!;

    private const float Speed = 260; // 플레이어의 좌우 이동 속도(px/초)
    private const float FrameDuration = 0.1f; // 플레이어 기본 애니메이션의 한 프레임 표시 시간(초)
    private const float InvincibleDuration = 0.65f; // 피격 후 추가 피해를 받지 않는 시간(초)
    private const float HitFlashInterval = 0.08f; // 피격 무적 중 투명도를 번갈아 바꾸는 간격(초)
    private const float AttackDuration = 0.6f; // 검 공격 동작 전체 길이(초)
    private const float AttackActiveStart = 0.2f; // 공격 동작 시작 후 명중 판정이 켜지는 시점(초)
    private const float AttackActiveEnd = 0.4f; // 공격 동작 시작 후 명중 판정이 꺼지는 시점(초)
    private const float AttackReach = 110; // 몸 중심에서 바라보는 방향으로 뻗는 공격 판정의 거리(px)
    private const float AttackTopOffset = 48; // 스프라이트 위쪽에서 공격 판정의 윗변까지의 거리(px)
    private const float AttackHeight = 112; // 공격 판정의 세로 높이(px)
    private const float ParryDuration = 0.2f; // 패링 시작 후 공격을 받아낼 수 있는 시간(초)
    private const float ParryRecoveryDuration = 0.12f; // 패링 뒤 칼을 회수한 자세를 유지하는 시간(초)
    public const float ParryCooldownDuration = 0.8f; // 패링 실패 후 다시 사용할 수 있을 때까지 기다리는 시간(초)
    private const float AttackEffectFrameDuration = 0.04f; // 검 궤적 이펙트 한 프레임의 표시 시간(초)
    private const float ParryEffectDuration = 0.1f; // 패링 성공 이펙트 전체 표시 시간(초)
    private float _parryEffectTime = ParryEffectDuration;
    private float _parryEffectX;
    private float _parryEffectY;
    private G2Texture _attackEffectTexture = null!;
    private G2Texture _parryEffectTexture = null!;

    private G2Texture _idleTexture = null!;
    private G2Texture _moveTexture = null!;
    private G2Texture _attackTexture = null!;
    private G2Texture _parryTexture = null!;
    private G2Audio _swingSound = null!;
    private G2Audio _parryStartSound = null!;
    private G2Audio _parrySuccessSound = null!;
    private G2Audio _hitSound = null!;
    private G2Audio _deathSound = null!;
    private bool _attackSoundPlayed;
    private int _frame;
    private float _frameTime;
    private float _actionTime;
    private HashSet<int> _hitEnemyIds = new HashSet<int>();

    public Player() : base(384, 250, 5, false)
    {
        try
        {
            string sfxDir = "resource/audio/sfx/";
            _swingSound = new G2Audio(sfxDir + "sword_swing.wav");
            _parryStartSound = new G2Audio(sfxDir + "parry_start.wav");
            _parrySuccessSound = new G2Audio(sfxDir + "parry_success.wav");
            _hitSound = new G2Audio(sfxDir + "player_hit.wav");
            _deathSound = new G2Audio(sfxDir + "player_death.wav");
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
        _hitSound.Stop();
        _deathSound.Stop();
    }

    public void Update(G2InputContext input, float deltaTime, float stageWidth)
    {
        _parryEffectTime += deltaTime;
        // 사망 상태에서는 입력 처리를 멈추고 쓰러지는 프레임만 진행한다.
        if (IsDead)
        {
            _actionTime += deltaTime;
            _frame = Math.Min(7, (int)(_actionTime / FrameDuration));
            return;
        }
        _invincibleTime = Math.Max(0, _invincibleTime - deltaTime);
        UpdateParryCooldown(deltaTime);

        // 패링이 준비됐으면 새 K 입력으로 진행 중인 검 공격을 중단할 수 있다.
        if (Action == PlayerAction.Parry || Action == PlayerAction.ParryRecovery)
        {
            UpdateParry(input, deltaTime);
        }
        else if (input.IsKeyDown(Keys.K) && ParryCooldown == 0)
        {
            if (Action == PlayerAction.Attack)
            {
                _swingSound.Stop();
            }
            ChangeAction(PlayerAction.Parry);
        }
        else if (Action == PlayerAction.Attack)
        {
            UpdateAttack(deltaTime);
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
        // 이번 공격에서 처리한 적 ID만 기록하므로 새 공격을 시작할 때 비운다.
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
            // 성공하면 OnParrySuccess에서 먼저 마무리로 전환한다. 여기까지 오면 실패한 패링이다.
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
            // 갱신이 늦어져도 쌓인 시간에 해당하는 만큼 프레임을 진행한다.
            while (_frameTime >= FrameDuration)
            {
                _frameTime -= FrameDuration;
                // 나머지 연산으로 마지막 이미지 다음에는 첫 이미지로 돌아간다.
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
        // 행동이 바뀌면 시간을 새로 세어 이전 행동의 경과 시간을 가져오지 않는다.
        _actionTime = 0;
    }

    public RectangleF GetAttackBounds()
    {
        if (Action != PlayerAction.Attack)
        {
            return RectangleF.Empty;
        }
        // 공격 이미지가 보여도 유효 시간 시작 전과 종료 후에는 피해를 주지 않는다.
        if (_actionTime < AttackActiveStart)
        {
            return RectangleF.Empty;
        }
        if (_actionTime >= AttackActiveEnd)
        {
            return RectangleF.Empty;
        }

        return GetFrontBounds(AttackReach, AttackTopOffset, AttackHeight);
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
        _hitSound.Play();
        ApplyDamage(1);
    }

    protected override void Die()
    {
        _hitEnemyIds.Clear();
        _swingSound.Stop();
        _parryStartSound.Stop();
        _parryEffectTime = ParryEffectDuration;
        ChangeAction(PlayerAction.Dead);
        _deathSound.Play();
    }

    public void Render(ID2D1RenderTarget renderTarget, float cameraX)
    {
        G2Texture texture = GetActionTexture();
        float opacity = GetRenderOpacity();
        float screenX = X - cameraX;
        Rect destination = new(screenX, Y, FrameSize, FrameSize);
        Rect source = new(_frame * FrameSize, 0, FrameSize, FrameSize);

        Matrix3x2 originalTransform = renderTarget.Transform;
        if (FacingLeft)
        {
            // 셀 중심에서 반전하며 원래 확대·축소 등의 그리기 설정도 유지한다.
            Vector2 flipCenter = new(screenX + FrameSize / 2, 0);
            Matrix3x2 flipTransform = Matrix3x2.CreateScale(-1, 1, flipCenter);
            renderTarget.Transform = flipTransform * originalTransform;
        }

        // 캐릭터와 공격 효과에는 같은 좌우 반전을 적용한다.
        texture.Draw(destination, source, opacity, interpolationMode: BitmapInterpolationMode.NearestNeighbor);
        RenderAttackEffect(screenX);
        renderTarget.Transform = originalTransform;

        // 성공 효과는 저장한 스테이지 위치에 그리며 캐릭터의 반전을 적용하지 않는다.
        RenderParryEffect(cameraX);
    }

    private G2Texture GetActionTexture()
    {
        if (IsDead)
        {
            return _deadTexture;
        }
        if (Action == PlayerAction.Move)
        {
            return _moveTexture;
        }
        else if (Action == PlayerAction.Attack)
        {
            return _attackTexture;
        }
        else if (Action == PlayerAction.Parry || Action == PlayerAction.ParryRecovery)
        {
            return _parryTexture;
        }
        return _idleTexture;
    }

    private float GetRenderOpacity()
    {
        if (IsDead)
        {
            return 1;
        }
        if (_invincibleTime <= 0)
        {
            return 1;
        }

        // 남은 무적 시간을 구간으로 나누고 짝수 구간만 흐리게 표시해 깜빡이게 한다.
        int flashIntervalNumber = (int)(_invincibleTime / HitFlashInterval);
        bool shouldDim = flashIntervalNumber % 2 == 0;
        if (shouldDim)
        {
            return 0.25f;
        }
        return 1;
    }

    private void RenderAttackEffect(float screenX)
    {
        if (Action != PlayerAction.Attack)
        {
            return;
        }
        // 휘두름 유효 구간 시작과 동시에 4프레임을 한 번만 표시한다.
        float effectTime = _actionTime - AttackActiveStart;
        float effectDuration = 4 * AttackEffectFrameDuration;
        if (effectTime < 0)
        {
            return;
        }
        if (effectTime >= effectDuration)
        {
            return;
        }

        int effectFrame = (int)(effectTime / AttackEffectFrameDuration);
        Rect destination = new(screenX + 64, Y + 16, FrameSize, FrameSize);
        Rect source = new(effectFrame * FrameSize, 0, FrameSize, FrameSize);
        _attackEffectTexture.Draw(destination, source, interpolationMode: BitmapInterpolationMode.NearestNeighbor);
    }

    private void RenderParryEffect(float cameraX)
    {
        if (_parryEffectTime >= ParryEffectDuration)
        {
            return;
        }

        // 성공 순간의 위치와 방향으로 정한 표시 위치이며 실제 검 충돌점은 아니다.
        // 스테이지 좌표로 저장했으므로 그릴 때만 카메라 위치를 뺀다.
        float effectScreenX = _parryEffectX - cameraX;
        int effectFrame = (int)(_parryEffectTime / 0.05f);
        Rect destination = new(effectScreenX, _parryEffectY, FrameSize, FrameSize);
        Rect source = new(effectFrame * FrameSize, 0, FrameSize, FrameSize);
        _parryEffectTexture.Draw(destination, source, interpolationMode: BitmapInterpolationMode.NearestNeighbor);
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }
        _disposed = true;

        if (_parryEffectTexture != null)
        {
            _parryEffectTexture.Dispose();
        }
        if (_attackEffectTexture != null)
        {
            _attackEffectTexture.Dispose();
        }
        if (_deathSound != null)
        {
            _deathSound.Dispose();
        }
        if (_hitSound != null)
        {
            _hitSound.Dispose();
        }
        if (_parrySuccessSound != null)
        {
            _parrySuccessSound.Dispose();
        }
        if (_parryStartSound != null)
        {
            _parryStartSound.Dispose();
        }
        if (_swingSound != null)
        {
            _swingSound.Dispose();
        }
        if (_deadTexture != null)
        {
            _deadTexture.Dispose();
        }
        if (_parryTexture != null)
        {
            _parryTexture.Dispose();
        }
        if (_attackTexture != null)
        {
            _attackTexture.Dispose();
        }
        if (_moveTexture != null)
        {
            _moveTexture.Dispose();
        }
        if (_idleTexture != null)
        {
            _idleTexture.Dispose();
        }
    }
}
