using System.Drawing;

// 캐릭터의 공통 정보·판정 계산만 관리한다. 행동과 사망 반응은 각 캐릭터가 맡는다.
abstract class Character
{
    public const int FrameSize = 192;
    public float X { get; protected set; }
    public float Y { get; protected set; }
    public float CenterX => X + FrameSize / 2;
    public bool FacingLeft { get; protected set; }
    public int Health { get; private set; }
    public int MaxHealth { get; }
    public bool IsDead => Health == 0;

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

    public virtual void Reset()
    {
        X = _startX;
        Y = _startY;
        FacingLeft = _startFacingLeft;
        Health = MaxHealth;
    }

    public RectangleF GetBodyBounds()
    {
        return new RectangleF(X + 68, Y + 24, 56, 152);
    }

    protected RectangleF GetFrontBounds(float reach, float topOffset, float height)
    {
        if (FacingLeft)
        {
            return new RectangleF(CenterX - reach, Y + topOffset, reach, height);
        }
        return new RectangleF(CenterX, Y + topOffset, reach, height);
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
            Die();
        }
    }

    protected abstract void Die();
}
