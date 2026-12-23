// SPDX-FileCopyrightText: 2026 Alper Çelik <alper@alper-celik.dev>
//
// SPDX-License-Identifier: AGPL-3.0-or-later

// Mostly Ai Generated - Start
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Server.Auth.Handlers;
using Server.Auth.Models;
using Server.Auth.Utils;
using Server.Database;
using Server.Database.Utils;
using Server.Utils;
using Server.Works.Queries;

namespace Server.Works.Mutations;

[MutationType]
public static partial class UpdateAuthorMutations
{
    [PermissionCheckAuthorize(
        UserPermissionBits.AuthorRead | UserPermissionBits.AuthorWrite
    )]
    [Error(typeof(DomainError))]
    public static async Task<UpdateAuthorPayload> UpdateAuthorAsync(
        [Service] PGContext db,
        [Service] IEFTransactionDIAccessorService txGetter,
        [Service] IValidator<UpdateAuthorInput> validator,
        UpdateAuthorInput input,
        CancellationToken ct
    )
    {
        await validator.ValidateOrThrowInputAsync(input, ct);

        var tx = await txGetter.BeginOrGetTransactionAsync();
        var author = await db.Authors.SingleAsync(
            a => a.Id == input.Id,
            cancellationToken: ct
        );

        UpdateAuthorInput.ApplyToAuthor(author, input);
        author.RowVersion += 1;
        author.MetadataUpdatedAt = Now();

        await db.SaveChangesAsync(cancellationToken: ct);

        await tx.CommitAsync(ct);
        return new UpdateAuthorPayload(AuthorMapper.ToDto(author));
    }
}

public record UpdateAuthorPayload(Queries.Author Author);

public record UpdateAuthorInput : IBasicEntityMetadata
{
    public static byte IdPostfix => Models.Author.IdPostfix;

    public Guid Id { get; init; }
    public int RowVersion { get; init; }

    public Optional<string?> FirstName { get; init; }
    public Optional<string?> LastName { get; init; }
    public required Optional<string> DisplayName { get; init; }
    public required Optional<List<string>?> PenNames { get; init; }

    public class UpdateAuthorInputValidator : AbstractValidator<UpdateAuthorInput>
    {
        public UpdateAuthorInputValidator(
            PGContext db,
            ICurrentUserId userId,
            IEFTransactionDIAccessorService tx
        )
        {
            RuleFor(a => a).BeginTransaction(tx);

            RuleFor(w => w.Id).IdMustExist(db.Authors, userId.Id);

            RuleFor(w => w.RowVersion).RowVersionMustMatch(db.Authors);
        }
    }

    public static void ApplyToAuthor(Models.Author author, UpdateAuthorInput input)
    {
        if (input.FirstName.HasValue)
            author.FirstName = input.FirstName.Value;

        if (input.LastName.HasValue)
            author.LastName = input.LastName.Value;

        if (input.DisplayName.HasValue)
            author.DisplayName = input.DisplayName.Value;

        if (input.PenNames.HasValue)
            author.PenNames = input.PenNames.Value ?? [];
    }
}
// Mostly Ai Generated - End
