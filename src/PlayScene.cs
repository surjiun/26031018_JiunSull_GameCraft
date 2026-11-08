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
    public PlayResult Result { get; private set; } = PlayResult.None;

    private G2Texture _background;
    private Player _player;
    private Enemy _enemy;
    private PlayHud _hud;
    private float _cameraX;
    private const float StageWidth = 1920;

    public PlayScene(ID2D1RenderTarget renderTarget)
    {
        string backgroundDir = "resource/background/";
        _background = new G2Texture(backgroundDir + "stage_background.png");
        _player = new Player();
        _enemy = new Enemy();
        _hud = new PlayHud(renderTarget);
    }

    public void Reset()
    {
        _player.Reset();
        _enemy.Reset();
        _cameraX = 0;
        Result = PlayResult.None;
    }

    public void Update(G2InputContext input, float deltaTime)
    {
        if (Result != PlayResult.None)
        {
            return;
        }
        // 긴 일시 정지 뒤에도 공격 유효 구간 전체를 건너뛰지 않게 한다.
        deltaTime = Math.Min(deltaTime, 0.05f);
        _player.Update(input, deltaTime, StageWidth);
        if (_player.IsDead == false && _enemy.IsDead == false)
        {
            _enemy.Update(_player, deltaTime);
            AttackResult result = _player.TryHitEnemy(_enemy.Id, _enemy.GetBodyBounds(), false);
            if (result == AttackResult.Hit)
            {
                _enemy.ReceiveHit(Player.AttackDamage);
            }
            if (_enemy.IsDead == false)
            {
                _enemy.ResolveAttack(_player);
            }
        }

        _cameraX = _player.CenterX - GameGlobal.ScreenSize.Width / 2;
        _cameraX = Math.Clamp(_cameraX, 0, StageWidth - GameGlobal.ScreenSize.Width);

        // 체력 0인 경우 사망 동작을 끝까지 보여준다. 동시 사망은 패배를 우선한다.
        if (_player.IsDead)
        {
            if (_player.IsDeathAnimationFinished)
            {
                Result = PlayResult.GameOver;
            }
        }
        else if (_enemy.IsDead)
        {
            Result = PlayResult.Clear;
        }
    }

    public void Render(ID2D1RenderTarget renderTarget)
    {
        _background.Draw(-_cameraX, 0, interpolationMode: BitmapInterpolationMode.NearestNeighbor);
        _enemy.Render(renderTarget, _cameraX);
        _player.Render(renderTarget, _cameraX);
        _hud.Render(renderTarget, _player, _enemy);
    }

    public void Dispose()
    {
        _hud.Dispose();
        _enemy.Dispose();
        _player.Dispose();
        _background.Dispose();
    }
}
