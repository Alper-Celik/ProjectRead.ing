#!/usr/bin/env bash
# SPDX-FileCopyrightText: 2026 Alper Çelik <alper@alper-celik.dev>
#
# SPDX-License-Identifier: AGPL-3.0-or-later OR Apache-2.0

set -euo pipefail

services="./$1"
tests="./$2"

cat /nix/store/9qy032qyp4xc9ik1iapjp0r3ndpwqnrg-process-compose-ci-services.json

$services up -D

$services project is-ready --wait

exit_services() {
        $services down
}

trap exit_services EXIT

$tests
