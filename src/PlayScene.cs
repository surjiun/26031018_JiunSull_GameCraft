using System.Drawing;
using System.Numerics;
using Vortice.Direct2D1;
using Vortice.Mathematics;

enum PlayResult
{
    None,
    Clear,
    GameOver
}

class PlayScene
{
    private const float StageWidth = 1920; // 전체 스테이지 너비(px)
    private const float MaxUpdateStep = 0.05f; // 한 번에 진행할 최대 시간(초)
    private const float SpawnInterval = 0.8f; // 적 등장 사이의 최소 간격(초)
    private const float ReinforcementDelay = 0.9f; // 첫 발사부터 증원까지의 대기 시간(초)
    private const int ReflectedProjectileDamage = 2; // 반사 탄이 깎는 적 체력

    // 첫 적은 왼쪽, 이후에는 양쪽 끝에서 번갈아 등장한다.
    private static readonly EnemyKind[] SpawnOrder =
    [
        EnemyKind.Melee,
        EnemyKind.Melee,
        EnemyKind.Dash,
        EnemyKind.Ranged,
        EnemyKind.Melee
    ];

    // 자원 로딩에 실패하면 그 시점까지 생성한 자원만 해제한다.
    private bool _disposed;
    private G2Texture _background = null!;
    private PlayHud _hud = null!;
    private Player _player = null!;
    private EnemySprites _meleeSprites = null!;
    private EnemySprites _dashSprites = null!;
    private EnemySprites _rangedSprites = null!;
    private G2Texture _projectileTexture = null!;
    private G2Texture _reflectedTexture = null!;
    private G2Audio _enemyFireSound = null!;
    private G2Audio _dashReadySound = null!;
    private G2Audio _dashChargeSound = null!;
    private G2Audio _swordHitSound = null!;
    private G2Audio _reflectedShotHitSound = null!;
    private G2Audio _enemyDeathSound = null!;

    private readonly List<Enemy> _enemies = new();
    private readonly List<Projectile> _projectiles = new();
    private float _cameraX;
    private int _nextEnemyIndex;
    private float _spawnDelay;
    private bool _rangedHasFired;
    private float _reinforcementTimeLeft;

    public PlayResult Result { get; private set; } = PlayResult.None;
    public double ElapsedPlayTime { get; private set; } // 실제 플레이 경과 시간(초)
    public int TotalEnemies => SpawnOrder.Length;
    public int DefeatedEnemies => _nextEnemyIndex - _enemies.Count;
    private int RemainingEnemies => TotalEnemies - DefeatedEnemies;

    public PlayScene(ID2D1RenderTarget renderTarget)
    {
        try
        {
            string backgroundDir = "resource/background/";
            _background = new G2Texture(backgroundDir + "stage_background.png");
            _player = new Player();
            _meleeSprites = new EnemySprites("enemy_melee", EnemyKind.Melee);
            _rangedSprites = new EnemySprites("enemy_ranged", EnemyKind.Ranged);
            _dashSprites = new EnemySprites("enemy_dash", EnemyKind.Dash);
            string enemyDir = "resource/enemy/";
            _projectileTexture = new G2Texture(enemyDir + "enemy_ranged_projectile.png");
            _reflectedTexture = new G2Texture(enemyDir + "enemy_ranged_reflected.png");
            string sfxDir = "resource/audio/sfx/";
            _enemyFireSound = new G2Audio(sfxDir + "enemy_fire.wav");
            _dashReadySound = new G2Audio(sfxDir + "dash_ready.wav");
            _dashChargeSound = new G2Audio(sfxDir + "dash_charge.wav");
            _swordHitSound = new G2Audio(sfxDir + "enemy_sword_hit.wav");
            _reflectedShotHitSound = new G2Audio(sfxDir + "enemy_hit.wav");
            _enemyDeathSound = new G2Audio(sfxDir + "enemy_death.wav");
            _hud = new PlayHud(renderTarget);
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

    public void Reset()
    {
        _player.Reset();
        _enemies.Clear();
        _projectiles.Clear();
        _enemyFireSound.Stop();
        _dashReadySound.Stop();
        _dashChargeSound.Stop();
        _swordHitSound.Stop();
        _reflectedShotHitSound.Stop();
        _enemyDeathSound.Stop();

        _nextEnemyIndex = 0;
        ElapsedPlayTime = 0;
        _spawnDelay = SpawnInterval;
        _rangedHasFired = false;
        _reinforcementTimeLeft = 0;

        SpawnNextEnemy();
        _cameraX = 0;
        Result = PlayResult.None;
    }

    public void Update(G2InputContext input, float deltaTime)
    {
        if (Result != PlayResult.None)
        {
            return;
        }

        // 공격 유효 구간을 한 번에 건너뛰지 않도록 초과 시간을 버린다.
        float updateStep = Math.Min(deltaTime, MaxUpdateStep);

        _player.Update(input, updateStep, StageWidth);
        if (!_player.IsDead)
        {
            ElapsedPlayTime += deltaTime;
            UpdateCombat(updateStep);
        }

        UpdateCamera();
        UpdateResult();
        if (Result == PlayResult.None && !_player.IsDead)
        {
            UpdateSpawning(updateStep);
        }
    }

    private void UpdateCombat(float deltaTime)
    {
        // 적의 행동을 갱신하고 플레이어 공격을 먼저 적용한다. 쓰러진 적은 공격에서 제외된다.
        foreach (Enemy enemy in _enemies)
        {
            EnemyAction previousAction = enemy.Action;
            bool wasDashing = enemy.IsDashing;
            enemy.Update(_player, deltaTime, StageWidth - Character.FrameSize);
            RectangleF body = enemy.GetBodyBounds();
            if (_player.TryHitEnemy(enemy.Id, body, false) == AttackResult.Hit)
            {
                DamageEnemy(enemy, Player.AttackDamage, _swordHitSound);
            }
            if (enemy.Kind == EnemyKind.Dash && !enemy.IsDead)
            {
                PlayDashSound(enemy, previousAction, wasDashing);
            }
        }
        RemoveDefeatedEnemies();

        // 살아남은 적의 근접·돌진 공격을 판정한다.
        foreach (Enemy enemy in _enemies)
        {
            enemy.ResolveAttack(_player);
            if (_player.IsDead)
            {
                return;
            }
        }

        // 새로 발사한 탄은 다음 갱신부터 이동한다.
        UpdateProjectiles(deltaTime);
        if (!_player.IsDead)
        {
            FireEnemyProjectiles();
        }
    }

    private void PlayDashSound(Enemy enemy, EnemyAction previousAction, bool wasDashing)
    {
        if (enemy.Action == EnemyAction.AttackReady && previousAction != EnemyAction.AttackReady)
        {
            _dashReadySound.Play();
        }
        else if (enemy.IsDashing && !wasDashing)
        {
            _dashReadySound.Stop();
            _dashChargeSound.Play();
        }
    }

    private void DamageEnemy(Enemy enemy, int damage, G2Audio hitSound)
    {
        enemy.ReceiveHit(damage);
        hitSound.Play();
    }

    private void RemoveDefeatedEnemies()
    {
        if (_enemies.RemoveAll(enemy => enemy.IsDead) > 0)
        {
            _enemyDeathSound.Play();
        }
    }

    private void FireEnemyProjectiles()
    {
        foreach (Enemy enemy in _enemies)
        {
            if (enemy.TryFire(out Projectile projectile))
            {
                _projectiles.Add(projectile);
                _enemyFireSound.Play();
                // 첫 발사 이후 마지막 적의 합류 시간을 세기 시작한다.
                if (!_rangedHasFired)
                {
                    _rangedHasFired = true;
                    _reinforcementTimeLeft = ReinforcementDelay;
                }
            }
        }
    }

    private void UpdateProjectiles(float deltaTime)
    {
        int index = 0;
        while (index < _projectiles.Count && !_player.IsDead)
        {
            Projectile projectile = _projectiles[index];
            RectangleF path = projectile.Move(deltaTime);

            // 일반 탄은 플레이어, 반사 탄은 적과의 충돌을 검사한다.
            bool consumed = false;
            if (projectile.IsReflected)
            {
                consumed = TryHitEnemyWithProjectile(path);
            }
            else
            {
                float parrySourceX = projectile.GetParrySourceX(_player.CenterX);
                DefenseResult result = _player.ReceiveAttack(path, parrySourceX);
                if (result == DefenseResult.Parried)
                {
                    projectile.Reflect();
                }
                else if (result == DefenseResult.Hit)
                {
                    consumed = true;
                }
            }

            // 맞았거나 스테이지를 벗어난 탄을 지우고, 남은 탄의 위치와 방향을 목록에 반영한다.
            if (consumed || projectile.Bounds.Right < 0 || projectile.Bounds.Left > StageWidth)
            {
                _projectiles.RemoveAt(index);
            }
            else
            {
                _projectiles[index] = projectile;
                index++;
            }
        }
        RemoveDefeatedEnemies();
    }

    private bool TryHitEnemyWithProjectile(RectangleF path)
    {
        foreach (Enemy enemy in _enemies)
        {
            if (!enemy.IsDead && enemy.GetBodyBounds().IntersectsWith(path))
            {
                DamageEnemy(enemy, ReflectedProjectileDamage, _reflectedShotHitSound);
                return true;
            }
        }
        return false;
    }

    private void UpdateSpawning(float deltaTime)
    {
        _spawnDelay = Math.Max(0, _spawnDelay - deltaTime);
        _reinforcementTimeLeft = Math.Max(0, _reinforcementTimeLeft - deltaTime);
        if (_nextEnemyIndex >= SpawnOrder.Length || _spawnDelay > 0)
        {
            return;
        }

        bool isReinforcement = _nextEnemyIndex == SpawnOrder.Length - 1;
        if (isReinforcement && _rangedHasFired && _reinforcementTimeLeft > 0)
        {
            return;
        }
        if (_enemies.Count > 0)
        {
            // 마지막 적은 사격을 먼저 보여준 뒤 합류한다.
            if (!isReinforcement || !_rangedHasFired)
            {
                return;
            }
        }

        // 원거리 적을 먼저 처치한 경우에도 마지막 적은 등장한다.
        SpawnNextEnemy();
        _spawnDelay = SpawnInterval;
    }

    private void SpawnNextEnemy()
    {
        bool spawnOnRight = _nextEnemyIndex % 2 != 0;
        float x = 0;
        if (spawnOnRight)
        {
            x = StageWidth - Character.FrameSize;
        }

        EnemyKind kind = SpawnOrder[_nextEnemyIndex];
        _nextEnemyIndex++;
        EnemySettings settings = EnemySettings.For(kind);
        EnemySprites sprites = _meleeSprites;
        if (kind == EnemyKind.Ranged)
        {
            sprites = _rangedSprites;
        }
        else if (kind == EnemyKind.Dash)
        {
            sprites = _dashSprites;
        }

        _enemies.Add(new Enemy(_nextEnemyIndex, kind, settings, sprites, x, spawnOnRight));
    }

    private void UpdateCamera()
    {
        _cameraX = _player.CenterX - GameGlobal.ScreenSize.Width / 2;
        _cameraX = Math.Clamp(_cameraX, 0, StageWidth - GameGlobal.ScreenSize.Width);
    }

    private void UpdateResult()
    {
        // 결과 판단에서는 플레이어 사망을 먼저 확인한다. 양쪽 공격을 동시에 적용한다는 뜻은 아니다.
        if (_player.IsDead)
        {
            // 전투는 멈추지만 Player.Update는 사망 애니메이션을 끝까지 진행한다.
            if (_player.IsDeathAnimationFinished)
            {
                Result = PlayResult.GameOver;
            }
        }
        else if (RemainingEnemies == 0)
        {
            Result = PlayResult.Clear;
        }
    }

    public void Render(ID2D1RenderTarget renderTarget)
    {
        _background.Draw(-_cameraX, 0, interpolationMode: BitmapInterpolationMode.NearestNeighbor);
        foreach (Enemy enemy in _enemies)
        {
            enemy.Render(renderTarget, _cameraX);
        }
        foreach (Projectile projectile in _projectiles)
        {
            DrawProjectile(renderTarget, projectile);
        }
        _player.Render(renderTarget, _cameraX);
        foreach (Enemy enemy in _enemies)
        {
            _hud.RenderEnemyStatus(renderTarget, enemy, _cameraX);
        }
        _hud.Render(renderTarget, _player, RemainingEnemies);
    }

    private void DrawProjectile(ID2D1RenderTarget renderTarget, Projectile projectile)
    {
        G2Texture texture = _projectileTexture;
        if (projectile.IsReflected)
        {
            texture = _reflectedTexture;
        }

        float screenX = projectile.X - _cameraX;
        // 투명 여백을 빼고 탄의 중심을 판정 중심에 맞춘다.
        Rect source = new(4, 8, 30, 14);
        Rect destination = new(screenX - 15, projectile.Y - 7, 30, 14);
        Matrix3x2 originalTransform = renderTarget.Transform;
        if (projectile.FacingLeft)
        {
            Vector2 center = new(screenX, projectile.Y);
            renderTarget.Transform = Matrix3x2.CreateScale(-1, 1, center) * originalTransform;
        }
        texture.Draw(destination, source, interpolationMode: BitmapInterpolationMode.NearestNeighbor);
        renderTarget.Transform = originalTransform;
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }
        _disposed = true;

        if (_hud != null)
        {
            _hud.Dispose();
        }
        if (_swordHitSound != null)
        {
            _swordHitSound.Dispose();
        }
        if (_reflectedShotHitSound != null)
        {
            _reflectedShotHitSound.Dispose();
        }
        if (_enemyDeathSound != null)
        {
            _enemyDeathSound.Dispose();
        }
        if (_dashChargeSound != null)
        {
            _dashChargeSound.Dispose();
        }
        if (_dashReadySound != null)
        {
            _dashReadySound.Dispose();
        }
        if (_enemyFireSound != null)
        {
            _enemyFireSound.Dispose();
        }
        if (_reflectedTexture != null)
        {
            _reflectedTexture.Dispose();
        }
        if (_projectileTexture != null)
        {
            _projectileTexture.Dispose();
        }
        if (_dashSprites != null)
        {
            _dashSprites.Dispose();
        }
        if (_rangedSprites != null)
        {
            _rangedSprites.Dispose();
        }
        if (_meleeSprites != null)
        {
            _meleeSprites.Dispose();
        }
        if (_player != null)
        {
            _player.Dispose();
        }
        if (_background != null)
        {
            _background.Dispose();
        }
    }
}
