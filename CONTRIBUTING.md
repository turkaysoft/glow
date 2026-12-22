# Contributing to Glow

- Report reproducible bugs or propose a concrete change in [Issues](https://github.com/turkaysoft/glow/issues/new/choose). Check for duplicates and link any related discussion.
- Use [Discussions Q&A](https://github.com/turkaysoft/glow/discussions/categories/q-a) for questions or troubleshooting, and [Ideas](https://github.com/turkaysoft/glow/discussions/categories/ideas) for early feedback.
- For translations, follow the [translation guide](https://github.com/turkaysoft/glow/discussions/20).
- For security vulnerabilities, follow [the security policy](SECURITY.md) and report privately.

## Title conventions

Use a concise English title with one prefix. For Issues and Discussions, use `[Bug]`, `[Request]`, `[Question]`, `[Feedback]`, `[Announcement]`, `[Roadmap]`, or `[Internal]` as appropriate. Reserve `[Internal]` for maintainer-owned work. For pull requests, use `[Fix]`, `[Feature]`, `[Translation]`, `[Docs]`, or `[Maintenance]`. For example, `[Bug] Incorrect driver count` or `[Fix] Correct the driver count`.

## Build locally

Use Windows, Visual Studio or Visual Studio Build Tools with the .NET desktop development tools and the .NET Framework 4.8.1 targeting pack. Open `Glow/Glow.sln` in Visual Studio, or run these commands from a Visual Studio Developer Command Prompt in the repository root:

```bat
msbuild Glow\Glow.sln /m /p:Configuration=Release /p:Platform=x64
msbuild Glow\Glow.sln /m /p:Configuration=Release /p:Platform=ARM64
```

The executables are written to `Glow/bin/x64/Release/` and `Glow/bin/ARM64/Release/`, respectively. Each output uses the tracked translations in `Glow/bin/x64/Release/g_langs/`. Run the executable for your architecture and check the screens or features your change touches.

Keep pull requests focused and state what you tested, which platform you used, and what remains untested. If you share screenshots or diagnostic reports, review them and their filenames for personal or device identifiers first.

## Release checklist

- Build both x64 and ARM64. Smoke-test each on the matching Windows architecture where available.
- Check that the ZIP contains both named executables and one shared `g_langs/` directory next to them, including `English.ini`.
- Check `TSUpdater.exe` separately before packaging. It is built outside this repository and is not covered by Glow's build checks.
- Verify the final ZIP and record its SHA-256 in the release notes. Recheck the checksum whenever the uploaded ZIP is replaced.
