using System.Drawing;

// 캐릭터의 공통 정보·판정 계산만 관리한다. 행동과 사망 반응은 각 캐릭터가 맡는다.
abstract class Character
{
    public const int FrameSize = 192; // 캐릭터 스프라이트 한 프레임의 가로·세로 크기(px)
    public float X { get; protected set; }
    public float Y { get; protected set; }
    public float CenterX => X + FrameSize / 2;
    public bool FacingLeft { get; protected set; }
    public int Health { get; private set; }
    public int MaxHealth { get; }
    public bool IsDead => Health == 0;

    // 192×192 이미지의 투명 여백을 제외하고 실제 몸에 해당하는 영역이다.
    private const float BodyOffsetX = 68; // 프레임 왼쪽에서 피격 영역까지의 거리(px)
    private const float BodyOffsetY = 24; // 프레임 위쪽에서 피격 영역까지의 거리(px)
    private const float BodyWidth = 56; // 피격 영역의 너비(px)
    private const float BodyHeight = 152; // 피격 영역의 높이(px)

    private readonly float _startX;
    private readonly float _startY;
    private readonly bool _startFacingLeft;

    protected Character(float x, float y, int maxHealth, bool facingLeft)
    {
        _startX = x;
        _startY = y;
        _startFacingLeft = facingLeft;
        X = x;
        Y = y;
        FacingLeft = facingLeft;
        MaxHealth = maxHealth;
        Health = maxHealth;
    }

    // 새 판을 시작할 때 공통 상태인 위치·방향·체력부터 복구한다.
    public virtual void Reset()
    {
        X = _startX;
        Y = _startY;
        FacingLeft = _startFacingLeft;
        Health = MaxHealth;
    }

    public RectangleF GetBodyBounds()
    {
        // 충돌은 스테이지 좌표로 계산한다. 카메라 위치는 그릴 때만 뺀다.
        float bodyX = X + BodyOffsetX;
        float bodyY = Y + BodyOffsetY;
        return new RectangleF(bodyX, bodyY, BodyWidth, BodyHeight);
    }

    protected RectangleF GetFrontBounds(float reach, float topOffset, float height)
    {
        float boundsX = CenterX;
        float boundsY = Y + topOffset;
        if (FacingLeft)
        {
            // 사각형은 왼쪽 위에서 시작하므로 왼쪽 공격은 너비만큼 시작점을 옮긴다.
            boundsX -= reach;
        }
        return new RectangleF(boundsX, boundsY, reach, height);
    }

    protected void ApplyDamage(int damage)
    {
        if (IsDead || damage <= 0)
        {
            return;
        }
        Health = Math.Max(0, Health - damage);
        if (IsDead)
        {
            // 체력 계산은 공통으로 하고, 사망 행동은 Player/Enemy의 Die가 처리한다.
            Die();
        }
    }

    protected abstract void Die();
}
