// SPDX-FileCopyrightText: 2026 Alper Çelik <alper@alper-celik.dev>
//
// SPDX-License-Identifier: AGPL-3.0-or-later
using FluentValidation;
using NodaTime;
using Riok.Mapperly.Abstractions;
using Server.Auth.Handlers;
using Server.Auth.Utils;
using Server.Database;
using Server.Database.Utils;
using Server.Utils;
using Server.Works.Models;
using Server.Works.Queries;
using static Server.Utils.ValidatorUtils;

namespace Server.Works.Mutations;

[MutationType]
public static partial class AddWorkMutations
{
    [PermissionCheckAuthorize(Auth.Models.UserPermissionBits.WorkWrite)]
    [Error(typeof(DomainError))]
    public static async Task<AddWorkPayload> AddWorkAsync(
        [Service] PGContext db,
        [Service] ICurrentUserId userId,
        [Service] IEFTransactionDIAccessorService txGetter,
        [Service] IValidator<AddWorkInput> validator,
        AddWorkInput input,
        CancellationToken ct
    )
    {
        await validator.ValidateOrThrowInputAsync(input, ct);

        var tx = await txGetter.BeginOrGetTransactionAsync();

        var work = AddWorkInputMapper.CreateFromDto(input, userId.Id!.Value, Now());

        await db.AddAsync(work, cancellationToken: ct);
        await db.SaveChangesAsync(cancellationToken: ct);

        await tx.CommitAsync(ct);
        return new AddWorkPayload(WorkMapper.ToDto(work));
    }
}

public record AddWorkPayload(Queries.Work Work);

public record AddWorkInput
{
    public required string Title { get; init; }

    public string? Description { get; init; }

    public Instant? WorkPublishedAt { get; init; }
    public Instant? WorkUpdatedAt { get; init; }
    public required List<Guid> TagIds { get; init; } = [];
    public required List<Guid> AuthorIds { get; init; } = [];

    public class AddWorkInputValidator : AbstractValidator<AddWorkInput>
    {
        public AddWorkInputValidator(
            PGContext db,
            ICurrentUserId userId,
            IEFTransactionDIAccessorService tx
        )
        {
            RuleFor(w => w).BeginTransaction(tx);

            RuleFor(w => w.TagIds).MustBeDistinct(nameof(TagIds));
            RuleFor(w => w.TagIds).IdsMustExist(db.WorkTags, userId.Id);

            RuleFor(w => w.AuthorIds).MustBeDistinct(nameof(AuthorIds));
            RuleFor(w => w.AuthorIds).IdsMustExist(db.Authors, userId.Id);
        }
    }
}

[Mapper]
public static partial class AddWorkInputMapper
{
    [MapperIgnoreTarget(nameof(Models.Work.RowVersion))]
    [MapperIgnoreSource(nameof(AddWorkInput.TagIds))]
    [MapperIgnoreSource(nameof(AddWorkInput.AuthorIds))]
    private static partial Models.Work CreateFromDtoInternal(
        AddWorkInput w,
        Guid id,
        Instant metadataAddedAt,
        Instant metadataUpdatedAt
    );

    public static Models.Work CreateFromDto(AddWorkInput w, Guid ownerId, Instant now)
    {
        var id = Guid.CreateVersion7().WithPostfix(Models.Work.IdPostfix);
        var work = CreateFromDtoInternal(w, id, now, now);
        work.OwnerId = ownerId;

        work.WorkTag_Works = [.. w.TagIds.Select(tId => new WorkTag_Work(id, tId))];
        work.Work_Authors = [.. w.AuthorIds.Select(aId => new Work_Author(id, aId))];

        return work;
    }
}
