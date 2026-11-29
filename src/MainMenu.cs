using System.Drawing;
using Vortice.Direct2D1;
using Vortice.DirectWrite;
using Vortice.Mathematics;

// 시작 화면을 그리고, 시작·종료 선택을 GameMain에 전달한다.
class MainMenu
{
    public const int StartButtonIndex = 0;
    public const int ExitButtonIndex = 1;

    private const int MenuCharacterSize = 384; // 메인 화면에 그리는 캐릭터 셀 크기(px)

    // 생성 도중 실패하면 일부 자원은 null이다. Dispose에서 생성 여부를 확인한다.
    private bool _disposed;
    private G2Texture _menuBackground = null!;
    private G2Texture _titleLogo = null!;
    private G2Texture _playerBase = null!;
    private MenuButtons _buttons = null!;
    private G2Font _buttonFont = null!;

    public MainMenu()
    {
        try
        {
            string backgroundDir = "resource/background/";
            string menuDir = "resource/menu/";
            _menuBackground = new G2Texture(backgroundDir + "title_background.png");
            _titleLogo = new G2Texture(menuDir + "title_logo.png");
            _playerBase = new G2Texture("resource/player/player_base.png");
            _buttons = new MenuButtons([new PointF(544, 208), new PointF(544, 304)]);
            _buttonFont = new G2Font("맑은 고딕", 24,
                textAlignment: TextAlignment.Center, paragraphAlignment: ParagraphAlignment.Center);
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
        _buttons.Reset();
    }

    // 선택한 버튼 번호를 반환한다. 선택이 없으면 -1이다.
    public int Update(G2InputContext input)
    {
        return _buttons.Update(input);
    }

    public void Render(G2InputContext input)
    {
        _menuBackground.Draw(0, 0, interpolationMode: BitmapInterpolationMode.NearestNeighbor);
        RenderPlayer();
        _titleLogo.Draw(480, 80, interpolationMode: BitmapInterpolationMode.NearestNeighbor);

        _buttons.Render(input);
        DrawButtonLabel(StartButtonIndex, "START", input);
        DrawButtonLabel(ExitButtonIndex, "EXIT", input);
    }

    private void RenderPlayer()
    {
        Rect source = new(0, 0, Character.FrameSize, Character.FrameSize);
        Rect destination = new(84, 102, MenuCharacterSize, MenuCharacterSize);
        _playerBase.Draw(destination, source, interpolationMode: BitmapInterpolationMode.NearestNeighbor);
    }

    private void DrawButtonLabel(int index, string label, G2InputContext input)
    {
        RectangleF bounds = _buttons.GetBounds(index);
        if (_buttons.IsPressed(index, input))
        {
            bounds.Y += 2;
        }
        _buttonFont.DrawText(label, new Rect(bounds.X, bounds.Y, bounds.Width, bounds.Height),
            new Color4(1, 0.94f, 0.82f, 1));
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }
        _disposed = true;

        if (_buttonFont != null)
        {
            _buttonFont.Dispose();
        }
        if (_playerBase != null)
        {
            _playerBase.Dispose();
        }
        if (_buttons != null)
        {
            _buttons.Dispose();
        }
        if (_titleLogo != null)
        {
            _titleLogo.Dispose();
        }
        if (_menuBackground != null)
        {
            _menuBackground.Dispose();
        }
    }
}
