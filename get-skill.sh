#!/bin/sh

f=plugins/dotnet-aspnetcore/skills/dotnet-webapi/SKILL.md
t=.github/skills/dotnet-webapi/SKILL.md
mkdir -p $(dirname $t)
curl -L "https://raw.githubusercontent.com/dotnet/skills/refs/heads/main/$f" -o $t
