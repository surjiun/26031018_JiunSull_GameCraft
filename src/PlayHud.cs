using System.Drawing;
using Vortice.Direct2D1;
using Vortice.Mathematics;

class PlayHud
{
    private G2Texture _healthBar;
    private G2Texture _parryBar;
    private G2Font _font;
    private ID2D1SolidColorBrush _fillBrush;

    public PlayHud(ID2D1RenderTarget renderTarget)
    {
        string uiDir = "resource/ui/";
        _healthBar = new G2Texture(uiDir + "ui_health_bar.png");
        _parryBar = new G2Texture(uiDir + "ui_parry_bar.png");
        _font = new G2Font("맑은 고딕", 16);
        _fillBrush = renderTarget.CreateSolidColorBrush(new Color4(1, 1, 1, 1));
    }

    public void Render(ID2D1RenderTarget renderTarget, Player player, Enemy enemy)
    {
        Color4 textColor = new(1, 0.94f, 0.82f, 1);
        _font.DrawText($"체력  {player.Health} / {player.MaxHealth}", new Rect(20, 14, 240, 24), textColor);
        float healthRatio = player.Health / (float)player.MaxHealth;
        DrawBar(renderTarget, _healthBar, new PointF(20, 40), 168, healthRatio,
            new Color4(0.78f, 0.20f, 0.18f, 1));

        string status = "사용 가능";
        float parryRatio = 1 - player.ParryCooldown / Player.ParryCooldownDuration;
        Color4 parryColor = new(0.55f, 0.84f, 0.94f, 1);
        if (player.ParryCooldown > 0)
        {
            status = $"대기 {player.ParryCooldown:0.0}초";
            parryColor = new Color4(0.30f, 0.43f, 0.54f, 1);
        }
        else if (player.Action == PlayerAction.Parry)
        {
            status = "패링 중";
        }
        else if (player.Action == PlayerAction.Attack)
        {
            status = "공격 중";
        }
        else if (player.Action == PlayerAction.ParryRecovery)
        {
            status = "마무리 중 · K로 재사용";
        }
        if (player.IsDead)
        {
            status = "사용 불가";
            parryRatio = 0;
        }
        _font.DrawText("패링  " + status, new Rect(20, 70, 300, 24), textColor);
        DrawBar(renderTarget, _parryBar, new PointF(20, 96), 140, parryRatio, parryColor);
        _font.DrawText($"적 체력  {enemy.Health} / {enemy.MaxHealth}", new Rect(760, 14, 190, 24), textColor);
        _font.DrawText("A / D 이동    J 공격    K 패링", new Rect(20, 508, 650, 26), textColor);
    }

    // 두 바는 같은 여백과 높이를 사용한다. 색·길이·표시 비율만 전달한다.
    private void DrawBar(ID2D1RenderTarget renderTarget, G2Texture frame, PointF position,
        float fillWidth, float ratio, Color4 color)
    {
        frame.Draw(position.X, position.Y, interpolationMode: BitmapInterpolationMode.NearestNeighbor);
        ratio = Math.Clamp(ratio, 0, 1);
        if (ratio > 0)
        {
            _fillBrush.Color = color;
            renderTarget.FillRectangle(new Rect(position.X + 6, position.Y + 6,
                (int)(fillWidth * ratio), 12), _fillBrush);
        }
    }

    public void Dispose()
    {
        _fillBrush.Dispose();
        _font.Dispose();
        _parryBar.Dispose();
        _healthBar.Dispose();
    }
}
