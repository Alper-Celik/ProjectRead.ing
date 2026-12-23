// SPDX-FileCopyrightText: 2026 Alper Çelik <alper@alper-celik.dev>
//
// SPDX-License-Identifier: AGPL-3.0-or-later

using Microsoft.EntityFrameworkCore;
using Server.Auth.Models;
using Server.Files.Models;

namespace Server.Database;

public partial class PGContext : DbContext
{
    public DbSet<FileRecord> FileRecords { get; set; }

    public DbSet<FileProviderBackendConfig> FileProviderBackendConfigs { get; set; }
}
