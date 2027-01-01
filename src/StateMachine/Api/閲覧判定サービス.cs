using System.Text.Json.Serialization;
using Demo.Domain;

namespace Demo.Api;

public interface 閲覧事実取得
{
    Task<フォロー確認結果> フォローしているか(
        利用者ID viewer,
        利用者ID author,
        CancellationToken ct
    );
    Task<VIP会員確認結果> VIP会員か(利用者ID viewer, CancellationToken ct);
    Task<購入確認結果> 購入済みか(利用者ID viewer, ストーリーID storyId, CancellationToken ct);
}

public sealed record 閲覧判定応答(
    [property: JsonPropertyName("allowed")] bool 許可,
    [property: JsonPropertyName("reason")] 閲覧拒否理由? 理由,
    [property: JsonPropertyName("trace")] string[] 判定経路,
    [property: JsonPropertyName("factQueries")] int 事実取得回数
);

public sealed class 閲覧判定サービス(閲覧事実取得 facts)
{
    public async Task<閲覧判定応答> 判定する(
        ストーリー story,
        利用者ID viewer,
        CancellationToken ct
    )
    {
        var requests = new List<string>();
        var result = await 先に進める(閲覧判定.開始する(story, viewer), requests, ct);
        string[] trace = [.. requests, result.GetType().Name];
        return result switch
        {
            許可 => new(true, null, trace, requests.Count),
            拒否 denied => new(false, denied.理由, trace, requests.Count),
        };
    }

    private async Task<閲覧結果> 先に進める(
        閲覧判定 decision,
        List<string> requests,
        CancellationToken ct
    ) =>
        decision switch
        {
            判定完了 completed => completed.結果,
            事実取得待ち pending => await 先に進める(
                await 事実を取得する(pending.要求, requests, ct),
                requests,
                ct
            ),
        };

    private async Task<閲覧判定> 事実を取得する(
        事実要求 request,
        List<string> requests,
        CancellationToken ct
    )
    {
        ct.ThrowIfCancellationRequested();
        requests.Add(request.GetType().Name);
        return request switch
        {
            フォロー確認が必要 n => n.フォロー確認をする(
                await facts.フォローしているか(n.閲覧者, n.対象.作者, ct)
            ),
            VIP会員確認が必要 n => n.VIP会員確認をする(await facts.VIP会員か(n.閲覧者, ct)),
            購入確認が必要 n => n.購入確認をする(await facts.購入済みか(n.閲覧者, n.対象.ID, ct)),
        };
    }
}
