using System.Drawing;
using Vortice.Direct2D1;
using Vortice.Mathematics;

class PlayHud
{
    // 생성 도중 실패하면 일부 자원은 null이다. Dispose에서 생성 여부를 확인한다.
    private bool _disposed;
    private G2Texture _healthBar = null!;
    private G2Texture _parryBar = null!;
    private G2Font _font = null!;
    private ID2D1SolidColorBrush _fillBrush = null!;

    public PlayHud(ID2D1RenderTarget renderTarget)
    {
        try
        {
            string uiDir = "resource/ui/";
            _healthBar = new G2Texture(uiDir + "ui_health_bar.png");
            _parryBar = new G2Texture(uiDir + "ui_parry_bar.png");
            _font = new G2Font("맑은 고딕", 16);
            _fillBrush = renderTarget.CreateSolidColorBrush(new Color4(1, 1, 1, 1));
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

    public void Render(ID2D1RenderTarget renderTarget, Player player, int remainingEnemies)
    {
        Color4 textColor = new(1, 0.94f, 0.82f, 1);
        _font.DrawText($"체력  {player.Health} / {player.MaxHealth}", new Rect(20, 14, 240, 24), textColor);
        float healthRatio = player.Health / (float)player.MaxHealth;
        DrawBar(renderTarget, _healthBar, new PointF(20, 40), 168, healthRatio,
            new Color4(0.78f, 0.20f, 0.18f, 1));

        // 남은 쿨타임으로 막대의 채움 비율을 구하고, 행동에 따라 안내 문구를 바꾼다.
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
            status = "공격 중 · K로 패링";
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
        _font.DrawText($"남은 적  {remainingEnemies}명", new Rect(760, 14, 190, 24), textColor);
        _font.DrawText("A / D 이동    J 공격    K 패링", new Rect(20, 508, 650, 26), textColor);
    }

    public void RenderEnemyStatus(ID2D1RenderTarget renderTarget, Enemy enemy, float cameraX)
    {
        // 적의 화면 좌표를 기준으로 체력 바를 이동시킨다.
        float centerX = MathF.Round(enemy.CenterX - cameraX);
        float barX = centerX - 45;
        float barY = enemy.Y - 10;
        Rect barBounds = new(barX, barY, 90, 12);
        Rect frameBounds = new(0, 0, 180, 24);
        _healthBar.Draw(barBounds, frameBounds, interpolationMode: BitmapInterpolationMode.NearestNeighbor);

        float healthRatio = enemy.Health / (float)enemy.MaxHealth;
        _fillBrush.Color = new Color4(0.78f, 0.20f, 0.18f, 1);
        renderTarget.FillRectangle(new Rect(barX + 3, barY + 3, MathF.Round(84 * healthRatio), 6), _fillBrush);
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
        if (_disposed)
        {
            return;
        }
        _disposed = true;

        if (_fillBrush != null)
        {
            _fillBrush.Dispose();
        }
        if (_font != null)
        {
            _font.Dispose();
        }
        if (_parryBar != null)
        {
            _parryBar.Dispose();
        }
        if (_healthBar != null)
        {
            _healthBar.Dispose();
        }
    }
}
