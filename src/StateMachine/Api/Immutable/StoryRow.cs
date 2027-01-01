using Demo.Domain;

namespace Demo.Api;

// EFの追跡対象。可変な永続化モデルはアプリケーション側に限定する。
public sealed class StoryRow
{
    public string Id { get; set; } = "";
    public string Author { get; set; } = "";
    public string Visibility { get; set; } = "";
    public string Price { get; set; } = "";

    public ストーリー ToDomain() =>
        new ストーリー(
            new ストーリーID(Id),
            new 利用者ID(Author),
            BoundaryConversion.ParseVisibility(Visibility)
                ?? throw new InvalidOperationException("DBの公開範囲が不正です。"),
            BoundaryConversion.ParsePrice(Price)
                ?? throw new InvalidOperationException("DBの料金区分が不正です。")
        );

    // EFによる復元用。
    public StoryRow() { }

    public StoryRow(ストーリー story) => Apply(story);

    public void Apply(ストーリー story)
    {
        Id = story.ID.値;
        Author = story.作者.値;
        Visibility = BoundaryConversion.Format(story.公開範囲);
        Price = BoundaryConversion.Format(story.料金区分);
    }
}
