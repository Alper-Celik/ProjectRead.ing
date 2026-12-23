// SPDX-FileCopyrightText: 2026 Alper Çelik <alper@alper-celik.dev>
//
// SPDX-License-Identifier: AGPL-3.0-or-later

using Microsoft.EntityFrameworkCore;
using Server.Auth.Models;

namespace Server.Database;

public partial class PGContext : DbContext
{
    public DbSet<UserEF> Users { get; set; }

    public DbSet<UserTokenEF> UserTokens { get; set; }

    public DbSet<RemoteService> RemoteServices { get; set; }

    public DbSet<RemoteServiceToken> RemoteServiceTokens { get; set; }

    public DbSet<RemoteServiceUserPermission> RemoteServiceUserPermissions { get; set; }
}
