using Demo.Api;
using Microsoft.EntityFrameworkCore;

namespace Demo.Tests;

public sealed class 初期データテスト
{
    [Fact]
    public async Task 初期データを再投入しても重複せず保存済みの変更を上書きしない()
    {
        await using var database = await テスト用データベース.作成する();
        await using (var db = database.CreateDbContext())
        {
            await SeedData.EnsureSeededAsync(db);
            var member = await db.Memberships.SingleAsync(x => x.UserId == "vip");
            member.IsVip = false;
            db.Purchases.Remove(await db.Purchases.FirstAsync());
            await db.SaveChangesAsync();
        }

        await using (var db = database.CreateDbContext())
            await SeedData.EnsureSeededAsync(db);

        await using var verification = database.CreateDbContext();
        Assert.Equal(4, await verification.Stories.CountAsync());
        Assert.Equal(3, await verification.Follows.CountAsync());
        Assert.Equal(1, await verification.Memberships.CountAsync());
        Assert.Equal(1, await verification.Purchases.CountAsync());
        Assert.False((await verification.Memberships.SingleAsync()).IsVip);
    }
}
