using Demo.Domain;
using Microsoft.EntityFrameworkCore;

namespace Demo.Api;

public sealed class FollowRow
{
    public string FollowerId { get; set; } = "";
    public string AuthorId { get; set; } = "";
}

public sealed class MembershipRow
{
    public string UserId { get; set; } = "";
    public bool IsVip { get; set; }
}

public sealed class PurchaseRow
{
    public string UserId { get; set; } = "";
    public ストーリーID StoryId { get; set; } = null!;
}

public sealed class AppDb(DbContextOptions<AppDb> options) : DbContext(options)
{
    // 永続化用の行を挟まず、ドメインエンティティを直接マッピングする。
    public DbSet<ストーリー> Stories => Set<ストーリー>();
    public DbSet<FollowRow> Follows => Set<FollowRow>();
    public DbSet<MembershipRow> Memberships => Set<MembershipRow>();
    public DbSet<PurchaseRow> Purchases => Set<PurchaseRow>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        var story = b.Entity<ストーリー>();
        story.HasKey(x => x.ID);
        story
            .Property(x => x.ID)
            .HasConversion(x => x.値, x => new ストーリーID(x))
            .ValueGeneratedNever();
        story.Property(x => x.作者).HasConversion(x => x.値, x => new 利用者ID(x)).IsRequired();
        story
            .Property(x => x.公開範囲)
            .HasConversion(x => BoundaryConversion.Format(x), x => RestoreVisibility(x))
            .IsRequired();
        story
            .Property(x => x.料金区分)
            .HasConversion(x => BoundaryConversion.Format(x), x => RestorePrice(x))
            .IsRequired();

        b.Entity<FollowRow>().HasKey(x => new { x.FollowerId, x.AuthorId });
        b.Entity<MembershipRow>().HasKey(x => x.UserId);
        b.Entity<PurchaseRow>().HasKey(x => new { x.UserId, x.StoryId });
        b.Entity<PurchaseRow>()
            .Property(x => x.StoryId)
            .HasConversion(x => x.値, x => new ストーリーID(x));
        b.Entity<PurchaseRow>().HasOne<ストーリー>().WithMany().HasForeignKey(x => x.StoryId);
    }

    private static 公開範囲 RestoreVisibility(string value) =>
        BoundaryConversion.ParseVisibility(value)
        ?? throw new InvalidOperationException("DBの公開範囲が不正です。");

    private static 料金区分 RestorePrice(string value) =>
        BoundaryConversion.ParsePrice(value)
        ?? throw new InvalidOperationException("DBの料金区分が不正です。");
}

public sealed class EfCoreViewFactReader(IDbContextFactory<AppDb> factory) : IViewFactReader
{
    public async Task<フォロー確認結果> IsFollowingAsync(
        利用者ID viewer,
        利用者ID author,
        CancellationToken ct
    )
    {
        await using var db = await factory.CreateDbContextAsync(ct);
        return new フォロー確認結果(
            await db
                .Follows.AsNoTracking()
                .AnyAsync(x => x.FollowerId == viewer.値 && x.AuthorId == author.値, ct)
        );
    }

    public async Task<VIP会員確認結果> IsVipAsync(利用者ID viewer, CancellationToken ct)
    {
        await using var db = await factory.CreateDbContextAsync(ct);
        return new VIP会員確認結果(
            await db
                .Memberships.AsNoTracking()
                .AnyAsync(x => x.UserId == viewer.値 && x.IsVip, ct)
        );
    }

    public async Task<購入確認結果> HasPurchasedAsync(
        利用者ID viewer,
        ストーリーID storyId,
        CancellationToken ct
    )
    {
        await using var db = await factory.CreateDbContextAsync(ct);
        return new 購入確認結果(
            await db
                .Purchases.AsNoTracking()
                .AnyAsync(x => x.UserId == viewer.値 && x.StoryId == storyId, ct)
        );
    }
}

public static class SeedData
{
    public static async Task EnsureSeededAsync(AppDb db)
    {
        await db.Database.EnsureCreatedAsync();
        if (await db.Stories.AnyAsync())
            return;

        db.Stories.AddRange(
            new ストーリー(
                new ストーリーID("public-free"),
                new 利用者ID("author"),
                new 公開範囲.全体公開(),
                new 料金区分.無料()
            ),
            new ストーリー(
                new ストーリーID("public-paid"),
                new 利用者ID("author"),
                new 公開範囲.全体公開(),
                new 料金区分.有料()
            ),
            new ストーリー(
                new ストーリーID("followers-free"),
                new 利用者ID("author"),
                new 公開範囲.フォロワー限定(),
                new 料金区分.無料()
            ),
            new ストーリー(
                new ストーリーID("followers-paid"),
                new 利用者ID("author"),
                new 公開範囲.フォロワー限定(),
                new 料金区分.有料()
            )
        );

        foreach (var follower in new[] { "follower", "vip", "buyer" })
            db.Follows.Add(new() { FollowerId = follower, AuthorId = "author" });

        db.Memberships.Add(new() { UserId = "vip", IsVip = true });

        foreach (var id in new[] { "public-paid", "followers-paid" })
            db.Purchases.Add(new() { UserId = "buyer", StoryId = new ストーリーID(id) });

        await db.SaveChangesAsync();
    }
}
