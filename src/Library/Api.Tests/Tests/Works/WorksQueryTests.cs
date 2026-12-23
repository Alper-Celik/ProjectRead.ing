// SPDX-FileCopyrightText: 2026 Alper Çelik <alper@alper-celik.dev>
//
// SPDX-License-Identifier: AGPL-3.0-or-later

// Mostly Ai Generated - Start
using System.Threading.Tasks;
using ZeroQL;
using ZeroQL.Client;

namespace Server.Tests;

public class WorksQueryTests : WorksTestBase
{
    [Test]
    public async Task Authors_CanBeFilteredAndSorted(CancellationToken ct)
    {
        var client = await AuthenticatedClient();
        await AddAuthor(client, displayName: "Zed");
        await AddAuthor(client, displayName: "Alice");

        var order = new[] { new AuthorSortInput { DisplayName = SortEnumType.Asc } };
        var filter = new AuthorFilterInput
        {
            Just = new AuthorFilterPartInput
            {
                DisplayName = new BasicStringFilterInput
                {
                    Neq = new NeqFilterOfStringInput { Other = "Nobody" },
                },
            },
        };

        var result = await client.Query(q =>
            q.Authors(
                first: 10,
                after: null,
                last: null,
                before: null,
                filter: filter,
                order: order,
                selector: c => new
                {
                    c.TotalCount,
                    Nodes = c.Nodes(a => new { a.DisplayName }),
                }
            )
        );

        await Assert.That(result.Errors).IsNull().Or.IsEmpty();
        await Assert
            .That(result.Data!.Nodes!.Select(a => a.DisplayName))
            .IsEquivalentTo(["Alice", "Zed"]);
        await Assert.That(result.Data.TotalCount).IsEqualTo(2);
    }

    [Test]
    public async Task AuthorWorks_ReturnsOnlyThatAuthorsWorks(CancellationToken ct)
    {
        var client = await AuthenticatedClient();
        var (authorId, _) = await AddAuthor(client, displayName: "Solo");
        var (otherId, _) = await AddAuthor(client, displayName: "Other");
        await AddWork(client, title: "By Solo", authorIds: [authorId]);
        await AddWork(client, title: "By Other", authorIds: [otherId]);

        var result = await client.Query(q =>
            q.Authors(
                first: 10,
                after: null,
                last: null,
                before: null,
                filter: null,
                order: null,
                selector: c =>
                    c.Nodes(a => new
                    {
                        a.DisplayName,
                        Works = a.Works(
                            first: 10,
                            after: null,
                            last: null,
                            before: null,
                            filter: null,
                            order: null,
                            selector: w => w.Nodes(x => new { x.Title })
                        ),
                    })
            )
        );

        await Assert.That(result.Errors).IsNull().Or.IsEmpty();
        var authors = result.Data!.ToDictionary(a => a.DisplayName);
        await Assert.That(authors["Solo"].Works).HasSingleItem();
        await Assert.That(authors["Solo"].Works![0].Title).IsEqualTo("By Solo");
        await Assert.That(authors["Other"].Works).HasSingleItem();
        await Assert.That(authors["Other"].Works![0].Title).IsEqualTo("By Other");
    }

    [Test]
    public async Task Tags_CanBeFilteredAndSorted(CancellationToken ct)
    {
        var client = await AuthenticatedClient();
        await AddTag(client, tagName: "Zeta");
        await AddTag(client, tagName: "Alpha");

        var order = new[] { new TagSortInput { TagName = SortEnumType.Asc } };
        var filter = new TagFilterInput
        {
            Just = new TagFilterPartInput
            {
                TagName = new BasicStringFilterInput
                {
                    Contains = new ContainsFilterInput { Needle = "a" },
                },
            },
        };

        var result = await client.Query(q =>
            q.Tags(
                first: 10,
                after: null,
                last: null,
                before: null,
                filter: filter,
                order: order,
                selector: c => new
                {
                    c.TotalCount,
                    Nodes = c.Nodes(t => new { t.TagName }),
                }
            )
        );

        await Assert.That(result.Errors).IsNull().Or.IsEmpty();
        await Assert
            .That(result.Data!.Nodes!.Select(t => t.TagName))
            .IsEquivalentTo(["Alpha", "Zeta"]);
        await Assert.That(result.Data.TotalCount).IsEqualTo(2);
    }

    [Test]
    public async Task Works_CanBeFilteredAndSorted(CancellationToken ct)
    {
        var client = await AuthenticatedClient();
        await AddWork(client, title: "Zeta");
        await AddWork(client, title: "Alpha");

        var order = new[] { new WorkSortInput { Title = SortEnumType.Asc } };
        var filter = new WorkFilterInput
        {
            Just = new WorkFilterPartInput
            {
                Title = new BasicStringFilterInput
                {
                    Contains = new ContainsFilterInput { Needle = "a" },
                },
            },
        };

        var result = await client.Query(q =>
            q.Works(
                first: 10,
                after: null,
                last: null,
                before: null,
                filter: filter,
                order: order,
                selector: c => new { c.TotalCount, Nodes = c.Nodes(w => new { w.Title }) }
            )
        );

        await Assert.That(result.Errors).IsNull().Or.IsEmpty();
        await Assert
            .That(result.Data!.Nodes!.Select(w => w.Title))
            .IsEquivalentTo(["Alpha", "Zeta"]);
        await Assert.That(result.Data.TotalCount).IsEqualTo(2);
    }

    [Test]
    public async Task Node_ResolvesAuthorTagAndWork(CancellationToken ct)
    {
        var client = await AuthenticatedClient();
        var (authorId, _) = await AddAuthor(client);
        var (tagId, _) = await AddTag(client);
        var (workId, _) = await AddWork(client);

        var author = await client.Query(q => q.Node(authorId, n => n.Id));
        var tag = await client.Query(q => q.Node(tagId, n => n.Id));
        var work = await client.Query(q => q.Node(workId, n => n.Id));

        await Assert.That(author.Errors).IsNull().Or.IsEmpty();
        await Assert.That(tag.Errors).IsNull().Or.IsEmpty();
        await Assert.That(work.Errors).IsNull().Or.IsEmpty();

        await Assert.That(author.Data!.Value).IsEqualTo(authorId.ToString("D"));
        await Assert.That(tag.Data!.Value).IsEqualTo(tagId.ToString("D"));
        await Assert.That(work.Data!.Value).IsEqualTo(workId.ToString("D"));
    }

    [Test]
    public async Task Node_WithUnknownId_ReturnsInvalidIdError(CancellationToken ct)
    {
        var client = await AuthenticatedClient();
        var unknownId = Guid.CreateVersion7().WithPostfix(0xFF);

        var result = await client.Query(q => q.Node(unknownId, n => n.Id));

        await AssertErrorCode(result, ErrorCodes.INVALID_ID);
    }

    [Test]
    public async Task AuthorWorks_ArePaginated(CancellationToken ct)
    {
        var client = await AuthenticatedClient();
        var (authorId, _) = await AddAuthor(client);
        await AddWork(client, title: "First", authorIds: [authorId]);
        await AddWork(client, title: "Second", authorIds: [authorId]);

        var order = new[] { new WorkSortInput { Title = SortEnumType.Asc } };

        var result = await client.Query(q =>
            q.Authors(
                first: 1,
                after: null,
                last: null,
                before: null,
                filter: null,
                order: null,
                selector: c =>
                    c.Nodes(a => new
                    {
                        Works = a.Works(
                            first: 1,
                            after: null,
                            last: null,
                            before: null,
                            filter: null,
                            order: order,
                            selector: w => new
                            {
                                w.TotalCount,
                                Nodes = w.Nodes(x => new { x.Title }),
                            }
                        ),
                    })
            )
        );

        await Assert.That(result.Errors).IsNull().Or.IsEmpty();
        var page = result.Data!.Single().Works;
        await Assert.That(page.TotalCount).IsEqualTo(2);
        await Assert.That(page.Nodes).HasSingleItem();
        await Assert.That(page.Nodes![0].Title).IsEqualTo("First");
    }

    [Test]
    public async Task Works_CanBePaginatedWithCursors(CancellationToken ct)
    {
        var client = await AuthenticatedClient();
        await AddWork(client, title: "Alpha");
        await AddWork(client, title: "Beta");

        var order = new[] { new WorkSortInput { Title = SortEnumType.Asc } };

        var first = await client.Query(q =>
            q.Works(
                first: 1,
                after: null,
                last: null,
                before: null,
                filter: null,
                order: order,
                selector: c => new
                {
                    Nodes = c.Nodes(w => new { w.Title }),
                    PageInfo = c.PageInfo(p => new
                    {
                        p.StartCursor,
                        p.EndCursor,
                        p.HasNextPage,
                    }),
                }
            )
        );

        await Assert.That(first.Errors).IsNull().Or.IsEmpty();
        await Assert.That(first.Data!.Nodes![0].Title).IsEqualTo("Alpha");
        await Assert.That(first.Data.PageInfo.HasNextPage).IsTrue();
        await Assert.That(first.Data.PageInfo.StartCursor).IsNotNull();
        await Assert.That(first.Data.PageInfo.EndCursor).IsNotNull();

        var endCursor = first.Data.PageInfo.EndCursor!;
        var second = await client.Query(q =>
            q.Works(
                first: 1,
                after: endCursor,
                last: null,
                before: null,
                filter: null,
                order: order,
                selector: c => new { Nodes = c.Nodes(w => new { w.Title }) }
            )
        );

        await Assert.That(second.Errors).IsNull().Or.IsEmpty();
        await Assert.That(second.Data!.Nodes![0].Title).IsEqualTo("Beta");
    }

    [Test]
    public async Task TagWorks_ReturnsOnlyThatTagsWorks(CancellationToken ct)
    {
        var client = await AuthenticatedClient();
        var (tagId, _) = await AddTag(client, tagName: "Fantasy");
        var (otherTagId, _) = await AddTag(client, tagName: "SciFi");
        await AddTag(client, tagName: "Unused");
        await AddWork(client, title: "Tagged Fantasy", tagIds: [tagId]);
        await AddWork(client, title: "Tagged SciFi", tagIds: [otherTagId]);

        var result = await client.Query(q =>
            q.Tags(
                first: 10,
                after: null,
                last: null,
                before: null,
                filter: null,
                order: null,
                selector: c =>
                    c.Nodes(t => new
                    {
                        t.TagName,
                        Works = t.Works(
                            first: 10,
                            after: null,
                            last: null,
                            before: null,
                            filter: null,
                            order: null,
                            selector: w => w.Nodes(x => new { x.Title })
                        ),
                    })
            )
        );

        await Assert.That(result.Errors).IsNull().Or.IsEmpty();
        var tags = result.Data!.ToDictionary(t => t.TagName);
        await Assert.That(tags["Fantasy"].Works).HasSingleItem();
        await Assert.That(tags["Fantasy"].Works![0].Title).IsEqualTo("Tagged Fantasy");
        await Assert.That(tags["SciFi"].Works).HasSingleItem();
        await Assert.That(tags["SciFi"].Works![0].Title).IsEqualTo("Tagged SciFi");
        await Assert.That(tags["Unused"].Works).IsEmpty();
    }

    [Test]
    public async Task TagWorks_CanBeFilteredAndSorted(CancellationToken ct)
    {
        var client = await AuthenticatedClient();
        var (tagId, _) = await AddTag(client, tagName: "Fantasy");
        var (otherTagId, _) = await AddTag(client, tagName: "SciFi");
        await AddWork(client, title: "Zeta", tagIds: [tagId]);
        await AddWork(client, title: "Alpha", tagIds: [tagId]);
        await AddWork(client, title: "SciFi Only", tagIds: [otherTagId]);

        var order = new[] { new WorkSortInput { Title = SortEnumType.Asc } };
        var filter = new WorkFilterInput
        {
            Just = new WorkFilterPartInput
            {
                Title = new BasicStringFilterInput
                {
                    Contains = new ContainsFilterInput { Needle = "a" },
                },
            },
        };

        var result = await client.Query(q =>
            q.Tags(
                first: 10,
                after: null,
                last: null,
                before: null,
                filter: null,
                order: null,
                selector: c =>
                    c.Nodes(t => new
                    {
                        t.TagName,
                        Works = t.Works(
                            first: 10,
                            after: null,
                            last: null,
                            before: null,
                            filter: filter,
                            order: order,
                            selector: w => new
                            {
                                w.TotalCount,
                                Nodes = w.Nodes(x => new { x.Title }),
                            }
                        ),
                    })
            )
        );

        await Assert.That(result.Errors).IsNull().Or.IsEmpty();
        var tags = result.Data!.ToDictionary(t => t.TagName);
        await Assert.That(tags["Fantasy"].Works!.TotalCount).IsEqualTo(2);
        await Assert
            .That(tags["Fantasy"].Works!.Nodes!.Select(n => n.Title))
            .IsEquivalentTo(["Alpha", "Zeta"]);
        await Assert.That(tags["SciFi"].Works!.TotalCount).IsEqualTo(0);
        await Assert.That(tags["SciFi"].Works!.Nodes).IsEmpty();
    }

    [Test]
    public async Task TagWorks_ArePaginated(CancellationToken ct)
    {
        var client = await AuthenticatedClient();
        var (tagId, _) = await AddTag(client, tagName: "Fantasy");
        await AddWork(client, title: "First", tagIds: [tagId]);
        await AddWork(client, title: "Second", tagIds: [tagId]);

        var order = new[] { new WorkSortInput { Title = SortEnumType.Asc } };

        var result = await client.Query(q =>
            q.Tags(
                first: 1,
                after: null,
                last: null,
                before: null,
                filter: null,
                order: null,
                selector: c =>
                    c.Nodes(t => new
                    {
                        Works = t.Works(
                            first: 1,
                            after: null,
                            last: null,
                            before: null,
                            filter: null,
                            order: order,
                            selector: w => new
                            {
                                w.TotalCount,
                                Nodes = w.Nodes(x => new { x.Title }),
                            }
                        ),
                    })
            )
        );

        await Assert.That(result.Errors).IsNull().Or.IsEmpty();
        var page = result.Data!.Single().Works!;
        await Assert.That(page.TotalCount).IsEqualTo(2);
        await Assert.That(page.Nodes).HasSingleItem();
        await Assert.That(page.Nodes![0].Title).IsEqualTo("First");
    }

    [Test]
    public async Task WorkTags_ReturnsTagsForWork(CancellationToken ct)
    {
        var client = await AuthenticatedClient();
        var (tagOne, _) = await AddTag(client, tagName: "Alpha");
        var (tagTwo, _) = await AddTag(client, tagName: "Beta");
        await AddWork(client, title: "Tagged", tagIds: [tagOne, tagTwo]);
        await AddWork(client, title: "Untagged");

        var result = await client.Query(q =>
            q.Works(
                first: 10,
                after: null,
                last: null,
                before: null,
                filter: null,
                order: null,
                selector: c =>
                    c.Nodes(w => new
                    {
                        w.Title,
                        Tags = w.Tags(limit: null, selector: t => new { t.TagName }),
                    })
            )
        );

        await Assert.That(result.Errors).IsNull().Or.IsEmpty();
        var works = result.Data!.ToDictionary(w => w.Title);
        await Assert
            .That(works["Tagged"].Tags!.Select(t => t.TagName))
            .IsEquivalentTo(["Alpha", "Beta"]);
        await Assert.That(works["Untagged"].Tags).IsEmpty();
    }

    [Test]
    public async Task WorkTags_RespectsLimit(CancellationToken ct)
    {
        var client = await AuthenticatedClient();
        var (tagOne, _) = await AddTag(client, tagName: "Alpha");
        var (tagTwo, _) = await AddTag(client, tagName: "Beta");
        var (tagThree, _) = await AddTag(client, tagName: "Gamma");
        await AddWork(client, title: "Tagged", tagIds: [tagOne, tagTwo, tagThree]);

        var result = await client.Query(q =>
            q.Works(
                first: 10,
                after: null,
                last: null,
                before: null,
                filter: null,
                order: null,
                selector: c =>
                    c.Nodes(w => new
                    {
                        Tags = w.Tags(limit: 2, selector: t => new { t.TagName }),
                    })
            )
        );

        await Assert.That(result.Errors).IsNull().Or.IsEmpty();
        var work = result.Data!.Single();
        await Assert.That(work.Tags).IsNotNull();
        await Assert.That(work.Tags!.Length).IsEqualTo(2);
    }
}
// Mostly Ai Generated - End
