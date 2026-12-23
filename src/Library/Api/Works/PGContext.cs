// SPDX-FileCopyrightText: 2026 Alper Çelik <alper@alper-celik.dev>
//
// SPDX-License-Identifier: AGPL-3.0-or-later

using Microsoft.EntityFrameworkCore;
using Server.Works.Models;

namespace Server.Database;

public partial class PGContext : DbContext
{
    public DbSet<Work> Works { get; set; }

    public DbSet<WorkTag> WorkTags { get; set; }

    public DbSet<Author> Authors { get; set; }
}
