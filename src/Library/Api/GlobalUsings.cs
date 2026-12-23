// SPDX-FileCopyrightText: 2026 Alper Çelik <alper@alper-celik.dev>
//
// SPDX-License-Identifier: AGPL-3.0-or-later OR Apache-2.0

// The global usings the MSBuild build used to inject, extracted from their
// sources: the Web SDK's set (Microsoft.NET.Sdk + Microsoft.NET.Sdk.Web
// targets, net11.0) and the set HotChocolate.AspNetCore/HotChocolate.Data
// package targets add while ImplicitUsings is enabled. It is disabled, so
// this file is now their only provider, compiled by MSBuild and Bazel alike.

// Mostly Ai Generated - Start
global using System;
global using System.Collections.Generic;
global using System.IO;
global using System.Linq;
global using System.Net.Http;
global using System.Net.Http.Json;
global using System.Threading;
global using System.Threading.Tasks;
global using Microsoft.AspNetCore.Builder;
global using Microsoft.AspNetCore.Hosting;
global using Microsoft.AspNetCore.Http;
global using Microsoft.AspNetCore.Routing;
global using Microsoft.Extensions.Configuration;
global using Microsoft.Extensions.DependencyInjection;
global using Microsoft.Extensions.Hosting;
global using Microsoft.Extensions.Logging;
global using GreenDonut;
global using HotChocolate;
global using HotChocolate.Data;
global using HotChocolate.Types;
global using HotChocolate.Types.Relay;
// Mostly Ai Generated - End
