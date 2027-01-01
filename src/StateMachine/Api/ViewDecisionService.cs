using Demo.Domain;

namespace Demo.Api;

public interface IViewFactReader
{
    Task<フォロー確認結果> IsFollowingAsync(
        利用者ID viewer,
        利用者ID author,
        CancellationToken ct
    );
    Task<VIP会員確認結果> IsVipAsync(利用者ID viewer, CancellationToken ct);
    Task<購入確認結果> HasPurchasedAsync(
        利用者ID viewer,
        ストーリーID storyId,
        CancellationToken ct
    );
}

public sealed record ViewDecisionResponse(bool Allowed, 閲覧拒否理由? Reason);

public sealed class ViewDecisionService(IViewFactReader facts)
{
    public async Task<ViewDecisionResponse> DecideAsync(
        ストーリー story,
        利用者ID viewer,
        CancellationToken ct
    )
    {
        var result = await AdvanceAsync(閲覧判定.開始する(story, viewer), ct);
        return result switch
        {
            許可 => new(true, null),
            拒否 denied => new(false, denied.理由),
        };
    }

    private async Task<閲覧結果> AdvanceAsync(閲覧判定 decision, CancellationToken ct) =>
        decision switch
        {
            判定完了 completed => completed.結果,
            事実取得待ち pending => await AdvanceAsync(
                await FetchFactAsync(pending.要求, ct),
                ct
            ),
        };

    private async Task<閲覧判定> FetchFactAsync(事実要求 request, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();
        return request switch
        {
            フォロー確認が必要 n => n.フォロー確認をする(
                await facts.IsFollowingAsync(n.閲覧者, n.対象.作者, ct)
            ),
            VIP会員確認が必要 n => n.VIP会員確認をする(await facts.IsVipAsync(n.閲覧者, ct)),
            購入確認が必要 n => n.購入確認をする(
                await facts.HasPurchasedAsync(n.閲覧者, n.対象.ID, ct)
            ),
        };
    }
}
