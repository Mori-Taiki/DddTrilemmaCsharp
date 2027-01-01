using Demo.Domain;
using Microsoft.EntityFrameworkCore;

namespace Demo.Api;

public static class StoryEndpoints
{
    public static void Map(WebApplication app)
    {
        app.MapGet("/stories", async (AppDb db, CancellationToken ct) =>
            await db
                .Stories.AsNoTracking()
                .OrderBy(x => x.Id)
                .Select(x => new
                {
                    id = x.Id,
                    authorId = x.Author,
                    visibility = x.Visibility,
                    price = x.Price,
                })
                .ToListAsync(ct)
        );

        app.MapGet(
            "/stories/{id}/view",
            async Task<IResult> (
                string id,
                string? viewer,
                AppDb db,
                ViewDecisionService service,
                CancellationToken ct
            ) =>
            {
                if (
                    !利用者ID.作成を試みる(viewer, out var viewerId)
                    || !ストーリーID.作成を試みる(id, out var storyId)
                )
                    return Results.BadRequest(new { error = "viewer is required" });

                var row = await db
                    .Stories.AsNoTracking()
                    .SingleOrDefaultAsync(x => x.Id == storyId.値, ct);
                if (row is null)
                    return Results.NotFound();

                var result = await service.DecideAsync(row.ToDomain(), viewerId, ct);
                return Results.Json(result, statusCode: result.Allowed ? 200 : 403);
            }
        );

        app.MapPut(
            "/stories/{id}/visibility",
            async Task<IResult> (
                string id,
                UpdateVisibilityRequest request,
                AppDb db,
                CancellationToken ct
            ) =>
            {
                var visibility = BoundaryConversion.ParseVisibility(request.Visibility);
                if (
                    !利用者ID.作成を試みる(request.Actor, out var actor)
                    || !ストーリーID.作成を試みる(id, out var storyId)
                    || visibility is null
                )
                    return Results.BadRequest(
                        new { error = "actor and valid visibility are required" }
                    );

                var row = await db.Stories.SingleOrDefaultAsync(x => x.Id == storyId.値, ct);
                if (row is null)
                    return Results.NotFound();

                var story = row.ToDomain();
                var result = story.公開範囲を変える(visibility, actor);
                if (result is 変更完了 changed)
                {
                    row.Apply(changed.変更後);
                    await db.SaveChangesAsync(ct);
                }

                return result switch
                {
                    変更完了 success => Results.Ok(
                        new
                        {
                            id = success.変更後.ID.値,
                            visibility = BoundaryConversion.Format(success.変更後.公開範囲),
                        }
                    ),
                    変更拒否 d => Results.Json(
                        new { reason = d.理由 },
                        statusCode: d.理由 == 変更拒否理由.作者ではない ? 403 : 409
                    ),
                };
            }
        );
    }
}
