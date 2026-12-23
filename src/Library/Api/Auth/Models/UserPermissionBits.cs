// SPDX-FileCopyrightText: 2026 Alper Çelik <alper@alper-celik.dev>
//
// SPDX-License-Identifier: AGPL-3.0-or-later

namespace Server.Auth.Models;

[Flags]
public enum UserPermissionBits : long
{
    None = 0,
    All = ~0,
    WorkRead = 1L << 0,
    WorkWrite = 1L << 1,

    AuthorRead = 1L << 2,
    AuthorWrite = 1L << 3,

    TagRead = 1L << 4,
    TagWrite = 1L << 5,

    UserRead = 1L << 6,
    UserWrite = 1L << 7,

    // Mostly Ai Generated - Start
    FileRead = 1L << 8,
    FileWrite = 1L << 9,
    // Mostly Ai Generated - End
}
