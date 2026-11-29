using System.Drawing;
using Vortice.Direct2D1;

// 메뉴와 결과 화면이 같은 버튼 이미지·입력 규칙을 사용한다.
class MenuButtons
{
    // 생성 도중 실패하면 일부 자원은 null이다. Dispose에서 생성 여부를 확인한다.
    private bool _disposed;
    private readonly PointF[] _positions;
    private readonly RectangleF _panel = new(26, 32, 204, 64); // 투명 여백을 뺀 클릭 영역(버튼 이미지 기준)
    private G2Texture _normal = null!;
    private G2Texture _selected = null!;
    private G2Texture _pressed = null!;
    private G2Audio _clickSound = null!;
    private int _pressedButton = -1;
    public int Count => _positions.Length;

    public MenuButtons(PointF[] positions)
    {
        try
        {
            _positions = positions;
            string menuDir = "resource/menu/";
            _normal = new G2Texture(menuDir + "menu_button_normal.png");
            _selected = new G2Texture(menuDir + "menu_button_selected.png");
            _pressed = new G2Texture(menuDir + "menu_button_pressed.png");
            _clickSound = new G2Audio("resource/audio/sfx/button_click.wav");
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

    public int Update(G2InputContext input)
    {
        int hoveredButton = FindButton(input.MousePosition);
        // 누르는 순간의 버튼을 기억하고 클릭음을 재생한다.
        if (input.IsButtonDown(MouseButtons.Left))
        {
            _pressedButton = hoveredButton;
            if (hoveredButton >= 0)
            {
                _clickSound.Play();
            }
        }
        // 같은 버튼 위에서 뗐을 때만 선택을 확정한다.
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
        if (_disposed)
        {
            return;
        }
        _disposed = true;

        if (_clickSound != null)
        {
            _clickSound.Dispose();
        }
        if (_pressed != null)
        {
            _pressed.Dispose();
        }
        if (_selected != null)
        {
            _selected.Dispose();
        }
        if (_normal != null)
        {
            _normal.Dispose();
        }
    }
}
