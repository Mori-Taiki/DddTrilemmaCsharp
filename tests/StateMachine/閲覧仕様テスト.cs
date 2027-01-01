using Demo.Domain;

namespace Demo.Tests;

public sealed class 閲覧仕様テスト
{
    [Fact]
    public void 作者本人は全体公開の無料ストーリーを追加取得なしで読める()
    {
        var story = new ストーリー(
            new ストーリーID("story"),
            new 利用者ID("author"),
            new 公開範囲.全体公開(),
            new 料金区分.無料()
        );
        var viewer = new 利用者ID("author");

        var 開始時点 = 閲覧判定.開始する(story, viewer);

        Assert.Equal(new 許可(), Assert.IsType<判定完了>(開始時点).結果);
    }

    [Fact]
    public void 作者本人は全体公開の有料ストーリーを追加取得なしで読める()
    {
        var story = new ストーリー(
            new ストーリーID("story"),
            new 利用者ID("author"),
            new 公開範囲.全体公開(),
            new 料金区分.有料()
        );
        var viewer = new 利用者ID("author");

        var 開始時点 = 閲覧判定.開始する(story, viewer);

        Assert.Equal(new 許可(), Assert.IsType<判定完了>(開始時点).結果);
    }

    [Fact]
    public void 作者本人はフォロワー限定の無料ストーリーを追加取得なしで読める()
    {
        var story = new ストーリー(
            new ストーリーID("story"),
            new 利用者ID("author"),
            new 公開範囲.フォロワー限定(),
            new 料金区分.無料()
        );
        var viewer = new 利用者ID("author");

        var 開始時点 = 閲覧判定.開始する(story, viewer);

        Assert.Equal(new 許可(), Assert.IsType<判定完了>(開始時点).結果);
    }

    [Fact]
    public void 作者本人はフォロワー限定の有料ストーリーを追加取得なしで読める()
    {
        var story = new ストーリー(
            new ストーリーID("story"),
            new 利用者ID("author"),
            new 公開範囲.フォロワー限定(),
            new 料金区分.有料()
        );
        var viewer = new 利用者ID("author");

        var 開始時点 = 閲覧判定.開始する(story, viewer);

        Assert.Equal(new 許可(), Assert.IsType<判定完了>(開始時点).結果);
    }

    [Fact]
    public void 全体公開の無料ストーリーは作者以外も追加取得なしで読める()
    {
        var story = new ストーリー(
            new ストーリーID("story"),
            new 利用者ID("author"),
            new 公開範囲.全体公開(),
            new 料金区分.無料()
        );
        var viewer = new 利用者ID("reader");

        var 開始時点 = 閲覧判定.開始する(story, viewer);

        Assert.Equal(new 許可(), Assert.IsType<判定完了>(開始時点).結果);
    }

    [Fact]
    public void フォロワー限定の無料ストーリーはフォロワーなら読める()
    {
        var story = new ストーリー(
            new ストーリーID("story"),
            new 利用者ID("author"),
            new 公開範囲.フォロワー限定(),
            new 料金区分.無料()
        );
        var viewer = new 利用者ID("reader");

        var 開始時点 = 閲覧判定.開始する(story, viewer);
        var フォロー確認 = Assert.IsType<フォロー確認が必要>(
            Assert.IsType<事実取得待ち>(開始時点).要求
        );
        Assert.Equal(viewer, フォロー確認.閲覧者);
        Assert.Equal(story, フォロー確認.対象);
        var フォロー確認後 = フォロー確認.フォロー確認をする(new フォロー確認結果(true));

        Assert.Equal(new 許可(), Assert.IsType<判定完了>(フォロー確認後).結果);
    }

    [Fact]
    public void フォロワー限定の無料ストーリーは非フォロワーを拒否する()
    {
        var story = new ストーリー(
            new ストーリーID("story"),
            new 利用者ID("author"),
            new 公開範囲.フォロワー限定(),
            new 料金区分.無料()
        );
        var viewer = new 利用者ID("reader");

        var 開始時点 = 閲覧判定.開始する(story, viewer);
        var フォロー確認 = Assert.IsType<フォロー確認が必要>(
            Assert.IsType<事実取得待ち>(開始時点).要求
        );
        Assert.Equal(viewer, フォロー確認.閲覧者);
        Assert.Equal(story, フォロー確認.対象);
        var フォロー確認後 = フォロー確認.フォロー確認をする(new フォロー確認結果(false));

        Assert.Equal(
            new 拒否(閲覧拒否理由.フォローが必要),
            Assert.IsType<判定完了>(フォロー確認後).結果
        );
    }

    [Fact]
    public void 全体公開の有料ストーリーはVIPなら購入確認なしで読める()
    {
        var story = new ストーリー(
            new ストーリーID("story"),
            new 利用者ID("author"),
            new 公開範囲.全体公開(),
            new 料金区分.有料()
        );
        var viewer = new 利用者ID("reader");

        var 開始時点 = 閲覧判定.開始する(story, viewer);
        var VIP会員確認 = Assert.IsType<VIP会員確認が必要>(
            Assert.IsType<事実取得待ち>(開始時点).要求
        );
        Assert.Equal(viewer, VIP会員確認.閲覧者);
        Assert.Equal(story, VIP会員確認.対象);
        var VIP会員確認後 = VIP会員確認.VIP会員確認をする(new VIP会員確認結果(true));

        Assert.Equal(new 許可(), Assert.IsType<判定完了>(VIP会員確認後).結果);
    }

    [Fact]
    public void 全体公開の有料ストーリーは一般会員でも購入済みなら読める()
    {
        var story = new ストーリー(
            new ストーリーID("story"),
            new 利用者ID("author"),
            new 公開範囲.全体公開(),
            new 料金区分.有料()
        );
        var viewer = new 利用者ID("reader");

        var 開始時点 = 閲覧判定.開始する(story, viewer);
        var VIP会員確認 = Assert.IsType<VIP会員確認が必要>(
            Assert.IsType<事実取得待ち>(開始時点).要求
        );
        Assert.Equal(viewer, VIP会員確認.閲覧者);
        Assert.Equal(story, VIP会員確認.対象);
        var VIP会員確認後 = VIP会員確認.VIP会員確認をする(new VIP会員確認結果(false));
        var 購入確認 = Assert.IsType<購入確認が必要>(
            Assert.IsType<事実取得待ち>(VIP会員確認後).要求
        );
        Assert.Equal(viewer, 購入確認.閲覧者);
        Assert.Equal(story, 購入確認.対象);
        var 購入確認後 = 購入確認.購入確認をする(new 購入確認結果(true));

        Assert.Equal(new 許可(), Assert.IsType<判定完了>(購入確認後).結果);
    }

    [Fact]
    public void 全体公開の有料ストーリーは未購入の一般会員を拒否する()
    {
        var story = new ストーリー(
            new ストーリーID("story"),
            new 利用者ID("author"),
            new 公開範囲.全体公開(),
            new 料金区分.有料()
        );
        var viewer = new 利用者ID("reader");

        var 開始時点 = 閲覧判定.開始する(story, viewer);
        var VIP会員確認 = Assert.IsType<VIP会員確認が必要>(
            Assert.IsType<事実取得待ち>(開始時点).要求
        );
        Assert.Equal(viewer, VIP会員確認.閲覧者);
        Assert.Equal(story, VIP会員確認.対象);
        var VIP会員確認後 = VIP会員確認.VIP会員確認をする(new VIP会員確認結果(false));
        var 購入確認 = Assert.IsType<購入確認が必要>(
            Assert.IsType<事実取得待ち>(VIP会員確認後).要求
        );
        Assert.Equal(viewer, 購入確認.閲覧者);
        Assert.Equal(story, 購入確認.対象);
        var 購入確認後 = 購入確認.購入確認をする(new 購入確認結果(false));

        Assert.Equal(new 拒否(閲覧拒否理由.購入が必要), Assert.IsType<判定完了>(購入確認後).結果);
    }

    [Fact]
    public void フォロワー限定の有料ストーリーはフォロー済みVIPなら購入確認なしで読める()
    {
        var story = new ストーリー(
            new ストーリーID("story"),
            new 利用者ID("author"),
            new 公開範囲.フォロワー限定(),
            new 料金区分.有料()
        );
        var viewer = new 利用者ID("reader");

        var 開始時点 = 閲覧判定.開始する(story, viewer);
        var フォロー確認 = Assert.IsType<フォロー確認が必要>(
            Assert.IsType<事実取得待ち>(開始時点).要求
        );
        Assert.Equal(viewer, フォロー確認.閲覧者);
        Assert.Equal(story, フォロー確認.対象);
        var フォロー確認後 = フォロー確認.フォロー確認をする(new フォロー確認結果(true));
        var VIP会員確認 = Assert.IsType<VIP会員確認が必要>(
            Assert.IsType<事実取得待ち>(フォロー確認後).要求
        );
        Assert.Equal(viewer, VIP会員確認.閲覧者);
        Assert.Equal(story, VIP会員確認.対象);
        var VIP会員確認後 = VIP会員確認.VIP会員確認をする(new VIP会員確認結果(true));

        Assert.Equal(new 許可(), Assert.IsType<判定完了>(VIP会員確認後).結果);
    }

    [Fact]
    public void フォロワー限定の有料ストーリーはフォロー済みで購入済みの一般会員なら読める()
    {
        var story = new ストーリー(
            new ストーリーID("story"),
            new 利用者ID("author"),
            new 公開範囲.フォロワー限定(),
            new 料金区分.有料()
        );
        var viewer = new 利用者ID("reader");

        var 開始時点 = 閲覧判定.開始する(story, viewer);
        var フォロー確認 = Assert.IsType<フォロー確認が必要>(
            Assert.IsType<事実取得待ち>(開始時点).要求
        );
        Assert.Equal(viewer, フォロー確認.閲覧者);
        Assert.Equal(story, フォロー確認.対象);
        var フォロー確認後 = フォロー確認.フォロー確認をする(new フォロー確認結果(true));
        var VIP会員確認 = Assert.IsType<VIP会員確認が必要>(
            Assert.IsType<事実取得待ち>(フォロー確認後).要求
        );
        Assert.Equal(viewer, VIP会員確認.閲覧者);
        Assert.Equal(story, VIP会員確認.対象);
        var VIP会員確認後 = VIP会員確認.VIP会員確認をする(new VIP会員確認結果(false));
        var 購入確認 = Assert.IsType<購入確認が必要>(
            Assert.IsType<事実取得待ち>(VIP会員確認後).要求
        );
        Assert.Equal(viewer, 購入確認.閲覧者);
        Assert.Equal(story, 購入確認.対象);
        var 購入確認後 = 購入確認.購入確認をする(new 購入確認結果(true));

        Assert.Equal(new 許可(), Assert.IsType<判定完了>(購入確認後).結果);
    }

    [Fact]
    public void フォロワー限定の有料ストーリーはフォロー済みでも未購入の一般会員を拒否する()
    {
        var story = new ストーリー(
            new ストーリーID("story"),
            new 利用者ID("author"),
            new 公開範囲.フォロワー限定(),
            new 料金区分.有料()
        );
        var viewer = new 利用者ID("reader");

        var 開始時点 = 閲覧判定.開始する(story, viewer);
        var フォロー確認 = Assert.IsType<フォロー確認が必要>(
            Assert.IsType<事実取得待ち>(開始時点).要求
        );
        Assert.Equal(viewer, フォロー確認.閲覧者);
        Assert.Equal(story, フォロー確認.対象);
        var フォロー確認後 = フォロー確認.フォロー確認をする(new フォロー確認結果(true));
        var VIP会員確認 = Assert.IsType<VIP会員確認が必要>(
            Assert.IsType<事実取得待ち>(フォロー確認後).要求
        );
        Assert.Equal(viewer, VIP会員確認.閲覧者);
        Assert.Equal(story, VIP会員確認.対象);
        var VIP会員確認後 = VIP会員確認.VIP会員確認をする(new VIP会員確認結果(false));
        var 購入確認 = Assert.IsType<購入確認が必要>(
            Assert.IsType<事実取得待ち>(VIP会員確認後).要求
        );
        Assert.Equal(viewer, 購入確認.閲覧者);
        Assert.Equal(story, 購入確認.対象);
        var 購入確認後 = 購入確認.購入確認をする(new 購入確認結果(false));

        Assert.Equal(new 拒否(閲覧拒否理由.購入が必要), Assert.IsType<判定完了>(購入確認後).結果);
    }

    [Fact]
    public void フォロワー限定の有料ストーリーは非フォロワーに対しVIP会員や購入を確認せず拒否する()
    {
        var story = new ストーリー(
            new ストーリーID("story"),
            new 利用者ID("author"),
            new 公開範囲.フォロワー限定(),
            new 料金区分.有料()
        );
        var viewer = new 利用者ID("reader");

        var 開始時点 = 閲覧判定.開始する(story, viewer);
        var フォロー確認 = Assert.IsType<フォロー確認が必要>(
            Assert.IsType<事実取得待ち>(開始時点).要求
        );
        Assert.Equal(viewer, フォロー確認.閲覧者);
        Assert.Equal(story, フォロー確認.対象);
        var フォロー確認後 = フォロー確認.フォロー確認をする(new フォロー確認結果(false));

        Assert.Equal(
            new 拒否(閲覧拒否理由.フォローが必要),
            Assert.IsType<判定完了>(フォロー確認後).結果
        );
    }
}
