using System.Drawing;
using Vortice.Direct2D1;

class MainMenu
{
    private G2Texture _menuBackground;
    private G2Texture _titleLogo;
    private MenuButtons _buttons;

    public MainMenu()
    {
        string backgroundDir = "resource/background/";
        string menuDir = "resource/menu/";
        _menuBackground = new G2Texture(backgroundDir + "title_background.png");
        _titleLogo = new G2Texture(menuDir + "title_logo.png");
        _buttons = new MenuButtons([new PointF(544, 208), new PointF(544, 304)]);
    }

    public void Reset()
    {
        _buttons.Reset();
    }

    // 0: 시작, 1: 종료, -1: 클릭하지 않음
    public int Update(G2InputContext input)
    {
        return _buttons.Update(input);
    }

    public void Render(G2InputContext input)
    {
        _menuBackground.Draw(0, 0, interpolationMode: BitmapInterpolationMode.NearestNeighbor);
        _titleLogo.Draw(480, 80, interpolationMode: BitmapInterpolationMode.NearestNeighbor);
        _buttons.Render(input);
    }

    public void Dispose()
    {
        _buttons.Dispose();
        _titleLogo.Dispose();
        _menuBackground.Dispose();
    }
}
