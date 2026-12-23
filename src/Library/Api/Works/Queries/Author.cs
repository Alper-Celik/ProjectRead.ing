// SPDX-FileCopyrightText: 2026 Alper Çelik <alper@alper-celik.dev>
//
// SPDX-License-Identifier: AGPL-3.0-or-later

using GreenDonut.Data;
using HotChocolate.Types.Pagination;
using LinqKit;
using Microsoft.EntityFrameworkCore;
using Riok.Mapperly.Abstractions;
using Server.Auth.Handlers;
using Server.Auth.Utils;
using Server.Database;
using Server.Utils;
using Server.Works.Models;
using static Server.Works.Queries.AuthorDataLoaders;
using static Server.Works.Queries.WorkDataLoaders;

namespace Server.Works.Queries;

[QueryType]
public static partial class AuthorQuery
{
    [PermissionCheckAuthorize(Auth.Models.UserPermissionBits.AuthorRead)]
    [UseSorting]
    public static async Task<PageConnection<Author>> GetAuthors(
        [Service] PGContext db,
        [Service] ICurrentUserId userId,
        [Service] IAuthorByIdDataLoader authorById,
        QueryContext<Author> qc,
        PagingArguments pg,
        AuthorFilter? filter,
        CancellationToken ct
    )
    {
        var query = db.Authors.Where(a => a.OwnerId == userId.Id);
        if (filter is not null)
        {
            query = query.Where(a => filter.Filter.Invoke(a));
        }
        return await query
            .ProjectToDto()
            .WithQueryContext(qc)
            .ToPageWithDataLoaderAsync(pg, authorById, ct);
    }
}

[ObjectType<Author>]
public static partial class AuthorNode
{
    [PermissionCheckAuthorize(Auth.Models.UserPermissionBits.WorkRead)]
    [UseSorting]
    [GraphQLName("Works")]
    public static async Task<PageConnection<Work>> GetWorksByAuthor(
        [Parent] Author author,
        [Service] PGContext db,
        [Service] ICurrentUserId userId,
        [Service] IWorkByIdDataLoader workById,
        QueryContext<Work> qc,
        PagingArguments pagingArguments,
        WorkFilter? filter,
        CancellationToken ct
    )
    {
        var query = db
            .Works.Where(w => w.OwnerId == userId.Id)
            .Where(w => w.Authors.Select(a => a.Id).Contains(author.Id));
        if (filter is not null)
        {
            query = query.Where(w => filter.Filter.Invoke(w));
        }
        return await query
            .ProjectToDto()
            .WithQueryContext(qc)
            .ToPageWithDataLoaderAsync(pagingArguments, workById, ct);
    }

    [PermissionCheckAuthorize(Auth.Models.UserPermissionBits.AuthorRead)]
    [GraphQLIgnore]
    public static async Task<Author?> GetByIdAsync(
        IAuthorByIdDataLoader authorById,
        Guid id,
        CancellationToken ct
    ) => await authorById.LoadAsync(id, ct);
}

public static class AuthorDataLoaders
{
    public interface IAuthorByIdDataLoader : IBatchDataLoader<Guid, Author>;

    [GraphQLIgnore]
    [DataLoader<IAuthorByIdDataLoader>]
    public static async Task<IDictionary<Guid, Author>> GetAuthorByIdAsync(
        IReadOnlyList<Guid> ids,
        [Service] PGContext db,
        [Service] ICurrentUserId userId,
        CancellationToken ct
    )
    {
        return await db
            .Authors.Where(a => a.OwnerId == userId.Id)
            .Where(a => ids.Contains(a.Id))
            .ProjectToDto()
            .ToDictionaryAsync(a => a.Id, cancellationToken: ct);
    }
}

[Node(
    NodeResolverType = typeof(AuthorNode),
    NodeResolver = nameof(AuthorNode.GetByIdAsync)
)]
public class Author : IEntityMetadata, INode
{
    public static byte IdPostfix => Models.Author.IdPostfix;

    public Guid Id { get; set; }
    public int RowVersion { get; set; }
    public NodaTime.Instant MetadataAddedAt { get; set; }
    public NodaTime.Instant MetadataUpdatedAt { get; set; }

    public string? FirstName { get; set; }

    public string? LastName { get; set; }

    public required string DisplayName { get; set; }

    public required List<string> PenNames { get; set; }
}

[Mapper]
public static partial class AuthorMapper
{
    public static partial IQueryable<Author> ProjectToDto(
        this IQueryable<Models.Author> q
    );

    public static partial Author ToDto(Models.Author a);
}
