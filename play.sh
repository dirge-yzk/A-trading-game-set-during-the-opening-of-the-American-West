#!/usr/bin/env bash
# 行商人を手で動かす：./play.sh <セーブ> new [種] [所持金]  /  ./play.sh <セーブ> <操作…>（help で一覧）
# 初めに一度だけ： dotnet build src/Frontier.Play -c Release
DIR="$(cd "$(dirname "$0")" && pwd)"
FRONTIER_DATA="$DIR/data" exec dotnet "$DIR/src/Frontier.Play/bin/Release/net10.0/Frontier.Play.dll" "$@"
