# HighQualityTextures

## RimWorld 1.7 (Waylith)

RimWorld 1.7 loads DDS textures natively. HighQualityTextures no longer patches texture loading on 1.7 and can be removed from your mod list. If it is enabled, it shows a one-time notice at startup.

[Graphics Settings](https://steamcommunity.com/sharedfiles/filedetails/?id=1678847247) is optional for texture filtering, sharpness and memory profiling.

The original mod features are still available on RimWorld 1.0, 1.1, 1.2, 1.3, 1.5 and 1.6.

## Building a release

With the .NET 10 SDK and RimWorld 1.7 installed, run this from the repository root on Windows, Linux or macOS:

```text
dotnet build Release.proj
```

The package is written to `release/`. The build compiles the 1.7 assembly and packages the existing assemblies for older versions.

For a custom Steam library or other installation, pass its path:

```text
dotnet build Release.proj "-p:RimWorldDir=/path/to/RimWorld"
```
