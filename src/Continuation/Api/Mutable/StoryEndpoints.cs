using Demo.Domain;
using Microsoft.EntityFrameworkCore;

namespace Demo.Api;

public static class StoryEndpoints
{
    public static void Map(WebApplication app)
    {
        app.MapGet("/stories", async (AppDb db, CancellationToken ct) =>
        {
            var stories = await db.Stories.AsNoTracking().OrderBy(x => x.ID).ToListAsync(ct);
            return stories.Select(story => new
            {
                id = story.ID.値,
                authorId = story.作者.値,
                visibility = BoundaryConversion.Format(story.公開範囲),
                price = BoundaryConversion.Format(story.料金区分),
            });
        });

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

                // Queryでは追跡せず、このオブジェクトを判定の途中で変更しない。
                var story = await db
                    .Stories.AsNoTracking()
                    .SingleOrDefaultAsync(x => x.ID == storyId, ct);
                if (story is null)
                    return Results.NotFound();

                var result = await service.DecideAsync(story, viewerId, ct);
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

                // 同じDbContextで取得・変更・保存する。AttachやUpdateは不要。
                var story = await db.Stories.SingleOrDefaultAsync(x => x.ID == storyId, ct);
                if (story is null)
                    return Results.NotFound();

                var result = story.公開範囲を変える(visibility, actor);
                if (result is 変更完了)
                    await db.SaveChangesAsync(ct);

                return result switch
                {
                    変更完了 => Results.Ok(
                        new { id = story.ID.値, visibility = BoundaryConversion.Format(story.公開範囲) }
                    ),
                    変更拒否 denied => Results.Json(
                        new { reason = denied.理由 },
                        statusCode: denied.理由 == 変更拒否理由.作者ではない ? 403 : 409
                    ),
                };
            }
        );
    }
}
