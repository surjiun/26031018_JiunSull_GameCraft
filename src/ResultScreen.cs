using System.Drawing;
using Vortice.Direct2D1;
using Vortice.DirectWrite;
using Vortice.Mathematics;

class ResultScreen
{
    private MenuButtons _buttons;
    private G2Texture _clearTitle;
    private G2Texture _gameOverTitle;
    private G2Font _buttonFont;
    private ID2D1SolidColorBrush _overlayBrush;
    private PlayResult _result;

    public ResultScreen(ID2D1RenderTarget renderTarget)
    {
        string resultDir = "resource/result/";
        _buttons = new MenuButtons([new PointF(352, 260), new PointF(352, 356)]);
        _clearTitle = new G2Texture(resultDir + "ui_stage_clear.png");
        _gameOverTitle = new G2Texture(resultDir + "ui_game_over.png");
        _buttonFont = new G2Font("맑은 고딕", 24,
            textAlignment: TextAlignment.Center, paragraphAlignment: ParagraphAlignment.Center);
        _overlayBrush = renderTarget.CreateSolidColorBrush(new Color4(0, 0, 0, 0.72f));
    }

    public void Show(PlayResult result)
    {
        _result = result;
        _buttons.Reset();
    }

    // 0: 재시작, 1: 메인 메뉴, -1: 클릭하지 않음
    public int Update(G2InputContext input)
    {
        return _buttons.Update(input);
    }

    public void Render(ID2D1RenderTarget renderTarget, G2InputContext input)
    {
        renderTarget.FillRectangle(new Rect(0, 0, GameGlobal.ScreenSize.Width, GameGlobal.ScreenSize.Height), _overlayBrush);
        if (_result == PlayResult.Clear)
        {
            _clearTitle.Draw(288, 128, interpolationMode: BitmapInterpolationMode.NearestNeighbor);
        }
        else if (_result == PlayResult.GameOver)
        {
            _gameOverTitle.Draw(288, 128, interpolationMode: BitmapInterpolationMode.NearestNeighbor);
        }
        _buttons.Render(input);
        for (int i = 0; i < _buttons.Count; i++)
        {
            RectangleF bounds = _buttons.GetBounds(i);
            string label = "RETRY";
            if (i == 1)
            {
                label = "MENU";
            }
            float textY = bounds.Y;
            if (_buttons.IsPressed(i, input))
            {
                textY += 2;
            }
            _buttonFont.DrawText(label,
                new Rect(bounds.X, textY, bounds.Width, bounds.Height),
                new Color4(1, 0.94f, 0.82f, 1));
        }
    }

    public void Dispose()
    {
        _overlayBrush.Dispose();
        _buttons.Dispose();
        _buttonFont.Dispose();
        _gameOverTitle.Dispose();
        _clearTitle.Dispose();
    }
}
