using System.Drawing;
using Vortice.Direct2D1;

// 메뉴와 결과 화면이 같은 버튼 이미지·입력 규칙을 사용한다.
class MenuButtons
{
    private readonly PointF[] _positions;
    private readonly RectangleF _panel = new(26, 32, 204, 64);
    private G2Texture _normal;
    private G2Texture _selected;
    private G2Texture _pressed;
    private G2Audio _clickSound;
    private int _pressedButton = -1;
    public int Count => _positions.Length;

    public MenuButtons(PointF[] positions)
    {
        _positions = positions;
        string menuDir = "resource/menu/";
        _normal = new G2Texture(menuDir + "menu_button_normal.png");
        _selected = new G2Texture(menuDir + "menu_button_selected.png");
        _pressed = new G2Texture(menuDir + "menu_button_pressed.png");
        _clickSound = new G2Audio("resource/audio/sfx/button_click.wav");
    }

    public void Reset()
    {
        _pressedButton = -1;
    }

    public RectangleF GetBounds(int index)
    {
        PointF position = _positions[index];
        return new RectangleF(position.X + _panel.X, position.Y + _panel.Y, _panel.Width, _panel.Height);
    }

    private int FindButton(PointF mousePosition)
    {
        for (int i = 0; i < Count; i++)
        {
            if (GetBounds(i).Contains(mousePosition))
            {
                return i;
            }
        }
        return -1;
    }

    public bool IsPressed(int index, G2InputContext input)
    {
        return _pressedButton == index && GetBounds(index).Contains(input.MousePosition);
    }

    // 같은 버튼 안에서 누르고 놓은 경우에만 해당 번호를 반환한다.
    public int Update(G2InputContext input)
    {
        int hoveredButton = FindButton(input.MousePosition);
        if (input.IsButtonDown(MouseButtons.Left))
        {
            _pressedButton = hoveredButton;
            if (hoveredButton >= 0)
            {
                _clickSound.Play();
            }
        }
        if (input.IsButtonUp(MouseButtons.Left))
        {
            int clickedButton = _pressedButton;
            Reset();
            if (clickedButton >= 0 && clickedButton == hoveredButton)
            {
                return clickedButton;
            }
        }
        return -1;
    }

    public void Render(G2InputContext input)
    {
        int hoveredButton = FindButton(input.MousePosition);
        for (int i = 0; i < Count; i++)
        {
            G2Texture texture = _normal;
            if (_pressedButton == i && hoveredButton == i)
            {
                texture = _pressed;
            }
            else if (hoveredButton == i)
            {
                texture = _selected;
            }
            PointF position = _positions[i];
            texture.Draw(position.X, position.Y, interpolationMode: BitmapInterpolationMode.NearestNeighbor);
        }
    }

    public void Dispose()
    {
        _clickSound.Dispose();
        _pressed.Dispose();
        _selected.Dispose();
        _normal.Dispose();
    }
}
