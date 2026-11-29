using System.Drawing;
using Vortice.Direct2D1;
using Vortice.DirectWrite;
using Vortice.Mathematics;

class ResultScreen
{
    public const int RetryButtonIndex = 0;
    public const int MenuButtonIndex = 1;

    // 생성 도중 실패하면 일부 자원은 null이다. Dispose에서 생성 여부를 확인한다.
    private bool _disposed;
    private MenuButtons _buttons = null!;
    private G2Texture _resultPanel = null!;
    private G2Texture _clearTitle = null!;
    private G2Texture _gameOverTitle = null!;
    private G2Font _font = null!;
    private ID2D1SolidColorBrush _overlayBrush = null!;
    private PlayResult _result;
    private string _defeatedEnemiesText = "";
    private string _playTimeText = "";

    public ResultScreen(ID2D1RenderTarget renderTarget)
    {
        try
        {
            string resultDir = "resource/result/";
            _buttons = new MenuButtons([new PointF(224, 348), new PointF(480, 348)]);
            _resultPanel = new G2Texture(resultDir + "ui_result_panel.png");
            _clearTitle = new G2Texture(resultDir + "ui_stage_clear.png");
            _gameOverTitle = new G2Texture(resultDir + "ui_game_over.png");
            _font = new G2Font("맑은 고딕", 24,
                textAlignment: TextAlignment.Center, paragraphAlignment: ParagraphAlignment.Center);
            _overlayBrush = renderTarget.CreateSolidColorBrush(new Color4(0, 0, 0, 0.72f));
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

    public void Show(PlayResult result, int defeatedEnemies, int totalEnemies, double elapsedPlayTime)
    {
        _result = result;
        _defeatedEnemiesText = $"처치  {defeatedEnemies} / {totalEnemies}";
        int totalSeconds = (int)elapsedPlayTime;
        _playTimeText = $"플레이 시간  {totalSeconds / 60:00}:{totalSeconds % 60:00}";
        _buttons.Reset();
    }

    // 선택한 버튼 번호를 반환한다. 선택이 없으면 -1이다.
    public int Update(G2InputContext input)
    {
        return _buttons.Update(input);
    }

    public void Render(ID2D1RenderTarget renderTarget, G2InputContext input)
    {
        // 멈춘 플레이 화면을 어둡게 덮은 뒤 결과 패널을 그린다.
        renderTarget.FillRectangle(new Rect(0, 0, GameGlobal.ScreenSize.Width, GameGlobal.ScreenSize.Height), _overlayBrush);
        _resultPanel.Draw(208, 100, interpolationMode: BitmapInterpolationMode.NearestNeighbor);

        if (_result == PlayResult.Clear)
        {
            _clearTitle.Draw(288, 128, interpolationMode: BitmapInterpolationMode.NearestNeighbor);
        }
        else if (_result == PlayResult.GameOver)
        {
            _gameOverTitle.Draw(288, 128, interpolationMode: BitmapInterpolationMode.NearestNeighbor);
        }

        Color4 textColor = new(1, 0.94f, 0.82f, 1);
        _font.DrawText(_defeatedEnemiesText, new Rect(288, 236, 384, 44), textColor);
        _font.DrawText(_playTimeText, new Rect(288, 284, 384, 44), textColor);

        // 공통 버튼 이미지를 그린 뒤 결과 화면의 글자를 얹는다.
        _buttons.Render(input);
        for (int i = 0; i < _buttons.Count; i++)
        {
            RectangleF bounds = _buttons.GetBounds(i);
            string label = "RETRY";
            if (i == MenuButtonIndex)
            {
                label = "MENU";
            }
            float textY = bounds.Y;
            if (_buttons.IsPressed(i, input))
            {
                textY += 2;
            }
            _font.DrawText(label,
                new Rect(bounds.X, textY, bounds.Width, bounds.Height),
                textColor);
        }
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }
        _disposed = true;

        if (_overlayBrush != null)
        {
            _overlayBrush.Dispose();
        }
        if (_buttons != null)
        {
            _buttons.Dispose();
        }
        if (_font != null)
        {
            _font.Dispose();
        }
        if (_gameOverTitle != null)
        {
            _gameOverTitle.Dispose();
        }
        if (_resultPanel != null)
        {
            _resultPanel.Dispose();
        }
        if (_clearTitle != null)
        {
            _clearTitle.Dispose();
        }
    }
}
