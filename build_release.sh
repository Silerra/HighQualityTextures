#!/bin/sh

exec dotnet build "$(dirname "$0")/Release.proj" "$@"
