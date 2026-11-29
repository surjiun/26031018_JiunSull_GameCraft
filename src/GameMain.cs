using Vortice.Mathematics;

class GameMain : G2AppBase
{
    private enum Scene
    {
        MainMenu,
        Play,
        Result
    }

    // 자원 로딩에 실패하면 그 시점까지 생성한 자원만 해제한다.
    private bool _disposed;
    private G2Audio _backgroundMusic = null!;
    private MainMenu _mainMenu = null!;
    private PlayScene _playScene = null!;
    private ResultScreen _resultScreen = null!;
    private Scene _scene = Scene.MainMenu;

    public override System.Drawing.Size ScreenSize => GameGlobal.ScreenSize;
    public override string GameName => GameGlobal.GameName;

    public GameMain()
    {
        try
        {
            string bgmDir = "resource/audio/bgm/";
            _backgroundMusic = new G2Audio(bgmDir + "background.wav");
            _mainMenu = new MainMenu();
            _playScene = new PlayScene(RenderTarget);
            _resultScreen = new ResultScreen(RenderTarget);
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

    protected override void Initialize()
    {
        ClearColor = new Color4(0.06f, 0.08f, 0.11f, 1.0f);
        _backgroundMusic.Play(true);
    }

    // 현재 화면을 갱신하고, 버튼 입력이나 플레이 결과에 따라 화면을 전환한다.
    protected override void Update()
    {
        if (_scene == Scene.MainMenu)
        {
            int clickedButton = _mainMenu.Update(Input);
            if (clickedButton == MainMenu.StartButtonIndex)
            {
                StartPlay();
            }
            else if (clickedButton == MainMenu.ExitButtonIndex)
            {
                Close();
            }
        }
        else if (_scene == Scene.Play)
        {
            _playScene.Update(Input, (float)DeltaTime);
            if (_playScene.Result != PlayResult.None)
            {
                _resultScreen.Show(_playScene.Result, _playScene.DefeatedEnemies,
                    _playScene.TotalEnemies, _playScene.ElapsedPlayTime);
                _scene = Scene.Result;
            }
        }
        else if (_scene == Scene.Result)
        {
            int clickedButton = _resultScreen.Update(Input);
            if (clickedButton == ResultScreen.RetryButtonIndex)
            {
                StartPlay();
            }
            else if (clickedButton == ResultScreen.MenuButtonIndex)
            {
                _mainMenu.Reset();
                _scene = Scene.MainMenu;
            }
        }
    }

    private void StartPlay()
    {
        // 이미지와 음원을 다시 읽지 않고 한 판의 상태만 초기화한다.
        _playScene.Reset();
        _scene = Scene.Play;
    }

    protected override void Render()
    {
        if (_scene == Scene.MainMenu)
        {
            _mainMenu.Render(Input);
        }
        else if (_scene == Scene.Play)
        {
            _playScene.Render(RenderTarget);
        }
        else if (_scene == Scene.Result)
        {
            _playScene.Render(RenderTarget);
            _resultScreen.Render(RenderTarget, Input);
        }
    }

    public override void Dispose()
    {
        if (_disposed)
        {
            return;
        }
        _disposed = true;
        try
        {
            if (_backgroundMusic != null)
            {
                _backgroundMusic.Stop();
                _backgroundMusic.Dispose();
            }
            if (_resultScreen != null)
            {
                _resultScreen.Dispose();
            }
            if (_playScene != null)
            {
                _playScene.Dispose();
            }
            if (_mainMenu != null)
            {
                _mainMenu.Dispose();
            }
        }
        finally
        {
            // 하위 이미지·음원을 정리한 다음 공통 장치를 해제한다.
            base.Dispose();
        }
    }
}
