#!/usr/bin/env bash
set -euo pipefail

sdk_dir="$(mktemp -d)"
trap 'rm -rf "$sdk_dir"' EXIT
curl -fsSL --retry 3 https://dot.net/v1/dotnet-install.sh -o "$sdk_dir/install.sh"
bash "$sdk_dir/install.sh" --channel 10.0 --install-dir "$sdk_dir" --no-path

node <<'NODE'
const fs = require('node:fs');
const apiUrl = new URL(process.env.PORTAL_API_URL);
if (apiUrl.protocol !== 'https:') throw new Error('PORTAL_API_URL must use HTTPS');
fs.writeFileSync(
  'TODOs.Portal/wwwroot/appsettings.json',
  JSON.stringify({ ApiUrl: apiUrl.href })
);
NODE

"$sdk_dir/dotnet" publish TODOs.Portal/TODOs.Portal.csproj -c Release \
  -o "$PWD/TODOs.Portal/bin/vercel-publish"