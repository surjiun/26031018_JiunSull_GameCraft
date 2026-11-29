using System.Drawing;

struct Projectile(float x, float y, float direction)
{
    private const float Speed = 410; // 일반 탄과 반사 탄의 수평 이동 속도(px/초)
    private const float Width = 20; // 탄 충돌 영역의 너비(px)
    private const float Height = 8; // 탄 충돌 영역의 높이(px)
    private float _direction = direction;

    public float X { get; private set; } = x;
    public float Y { get; } = y;
    public bool IsReflected { get; private set; }
    public bool FacingLeft => _direction < 0;
    public RectangleF Bounds => new(X - Width / 2, Y - Height / 2, Width, Height);

    public RectangleF Move(float deltaTime)
    {
        RectangleF previousBounds = Bounds;
        X += _direction * Speed * deltaTime;
        // 이전 위치와 새 위치 사이를 함께 검사해 빠른 탄이 몸을 건너뛰지 않는다.
        return RectangleF.Union(previousBounds, Bounds);
    }

    // 탄이 플레이어 중심을 지나쳐도 처음 날아온 쪽으로 정면 패링을 판정한다.
    public float GetParrySourceX(float targetCenterX)
    {
        return targetCenterX - _direction;
    }

    public void Reflect()
    {
        _direction = -_direction;
        IsReflected = true;
    }
}
