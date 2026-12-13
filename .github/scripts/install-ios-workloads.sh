#!/usr/bin/env bash
set -euo pipefail

log=$(mktemp)
trap 'rm -f "$log"' EXIT

if dotnet workload install "$@" 2>&1 | tee "$log"; then
  exit 0
else
  statuses=("${PIPESTATUS[@]}")
fi

if (( statuses[1] != 0 )); then
  exit "${statuses[1]}"
fi

if ! grep -Eiq 'Workload installation failed:.*response status code does not indicate success: 5[0-9][0-9]' "$log"; then
  exit "${statuses[0]}"
fi

echo "NuGet returned a server error during workload installation. Retrying through Microsoft's public .NET feed."
dotnet workload install "$@" --source https://pkgs.dev.azure.com/dnceng/public/_packaging/dotnet-public/nuget/v3/index.json
