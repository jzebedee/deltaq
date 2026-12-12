#!/usr/bin/env bash
set -euo pipefail
shopt -s nullglob

mode=${1:?Specify github, nuget, or dry-run}
packages=("${2:?Specify the package directory}"/*.nupkg)
if ((${#packages[@]} == 0)); then
  echo 'No NuGet packages found.' >&2
  exit 1
fi

push_packages() {
  local source=$1
  shift
  dotnet nuget push "${packages[@]}" --source "$source" "$@"
}

case "$mode" in
  github|nuget)
    : "${NUGET_API_KEY:?Configure the API key for this feed}"
    if [[ "$mode" == github ]]; then
      push_packages https://nuget.pkg.github.com/jzebedee/index.json --skip-duplicate --no-symbols
    else
      push_packages https://api.nuget.org/v3/index.json --skip-duplicate
    fi
    ;;
  dry-run)
    unset NUGET_API_KEY NUGET_SYMBOL_API_KEY
    feeds=$(mktemp -d)
    trap 'rm -rf "$feeds"' EXIT
    mkdir "$feeds/github" "$feeds/nuget"
    for feed in github nuget; do
      echo "Testing package push for $feed against a local feed"
      push_packages "$feeds/$feed" --no-symbols
      for package in "${packages[@]}"; do
        cmp "$package" "$feeds/$feed/${package##*/}"
      done
    done
    ;;
  *)
    echo "Unknown push mode: $mode" >&2
    exit 1
    ;;
esac
