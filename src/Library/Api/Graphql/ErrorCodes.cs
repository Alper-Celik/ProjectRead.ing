// SPDX-FileCopyrightText: 2026 Alper Çelik <alper@alper-celik.dev>
//
// SPDX-License-Identifier: AGPL-3.0-or-later

namespace Server;

public static partial class ErrorCodes
{
    public const string INVALID_CREDS = "INVALID_CREDS";
    public const string INVALID_ID = "INVALID_ID";
    public const string IDS_DOES_NOT_EXIST = "IDS_DOES_NOT_EXIST";
    public const string ID_DOES_NOT_EXIST = "ID_DOES_NOT_EXIST";
    public const string IS_NOT_DISTINCT = "IS_NOT_DISTINCT";
    public const string ROW_VERSION_MISMATCH = "ROW_VERSION_MISMATCH";
    public const string TAG_ALREADY_EXISTS = "TAG_ALREADY_EXISTS";
    public const string TAG_FORBIDDEN_SEPARATOR = "TAG_FORBIDDEN_SEPARATOR";

    // Mostly Ai Generated - Start
    public const string INVALID_SHA256 = "INVALID_SHA256";
    public const string FILE_ALREADY_UPLOADED = "FILE_ALREADY_UPLOADED";
    public const string FILE_UPLOAD_FAILED = "FILE_UPLOAD_FAILED";
    // Mostly Ai Generated - End
}
