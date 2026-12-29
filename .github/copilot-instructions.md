# Repository Instructions

## Your personal notes dating from 25 december 2026

### Purpose

This repository contains small C# pattern-recognition and text-tokenization experiments. The README is the project overview and describes the 32x32 shape-recognition demo. The French comments and documentation are intentional; preserve the existing language unless a change explicitly requires otherwise.

### Repository Map

- `IA03/`, `IA04/`, `IA05/`: historical versions of the neural-network pattern recognizer. Prefer `IA05/` for current pattern-recognition work.
- `IA05/IA05-Form/`: .NET Framework 4.7.2 WinForms UI that renders and collects the input grid.
- `IA05/IA05-Console/`: .NET Framework 4.7.2 console application and neural-network implementation.
- `IA05/IA05-Console/Models/Definitions/`: data models (`Network`, `Layer`, `Kernel`, `Neuron`, `TrainingTemplate`).
- `IA05/IA05-Console/Models/Behaviors/`: prediction, convolution, pooling, and training behavior partial classes.
- `IA05/IA05-Console/Services/`: JSON loading/saving, resource setup, preview, and training services.
- `IA05/IA05-Console/Ressources/`: runtime network and training JSON files. Keep `TrainingData/` with the same resource layout.
- `App_IA/`: committed/distributable Windows binaries and copied runtime resources, not the source of truth.
- `LLM01/LLM01/`: SDK-style `net10.0` console experiment for tokenization/LLM work.
- `LLM01/LLM01/classes/Tokenizer.cs`: byte-pair-style character fusion implementation.
- `LLM01/LLM01/data/corpus.txt`: tokenizer training corpus; this is copied to output by the project.
- `generate_last_layer.py`: standalone Xavier-initialization weight generator.
- `doc/`: specifications and project documentation.

### Working Areas

- Ask or confirm the target project before broad changes. Do not silently migrate a historical `IA03`/`IA04` project when implementing in `IA05`.
- `IA05` is split into a WinForms project referenced by a console project. A change to UI-grid dimensions or result display may require coordinated edits in both projects.
- `LLM01` is the newest independent .NET project. Work there should stay SDK-style and avoid introducing legacy .NET Framework project conventions.
- There is currently no automated test project in the repository. For changes, add focused tests only if a test framework/project is introduced as part of the requested work; otherwise use the smallest applicable build or executable smoke check.
- Preserve existing partial-class organization in `IA05`: JSON/data definitions belong in `Models/Definitions`, while calculation and mutation behavior belongs in `Models/Behaviors`.

### Build and Run

- Modern LLM project:
  - `dotnet build LLM01/LLM01.slnx`
  - `dotnet run --project LLM01/LLM01/LLM01.csproj`
- IA05 solution:
  - Open `IA05/IA05.slnx` in Visual Studio on Windows.
  - It targets .NET Framework 4.7.2 and WinForms, and IA05 uses Visual Studio/MSBuild-era project files plus `packages.config`.
  - Restore/build through Visual Studio/MSBuild/NuGet for the legacy projects; do not assume `dotnet build` alone has Windows targeting support.
- IA03 and IA04 are also legacy .NET Framework solutions/projects. Treat them as historical implementations unless the user explicitly selects one.
- Run targeted builds for the selected project; full builds are only appropriate after dependencies and platform support are confirmed.

### IA05 Data and Runtime Rules

- Network JSON is loaded and saved by `IA05/IA05-Console/Services/IAService.cs`.
- `FileService` copies and synchronizes resources between development paths and the runtime `Ressources` directory. Resource changes may need to appear in both `IA05/IA05-Console/Ressources/` and `App_IA/Ressources/`, but source JSON is the source of truth and committed binaries should not be rebuilt or modified as an incidental change.
- The current grid convention is a binary matrix: `0` is empty and `1` is drawn.
- Preserve JSON property names and enum serialization names unless a migration is explicitly requested.
- Network schemas are ordered step lists. Entries such as `MaxPooling` are operations; numeric entries are layer IDs.
- Only the fully connected last layer is currently trained through `CorrectLayer`; convolutional correction is not implemented. Do not imply or document convolutional backpropagation that the code does not implement.
- `Network.MakePrediction` mutates prediction history; clear and inspect side effects if changing prediction or correction behavior.

### LLM01 Rules

- `Tokenizer` is in early implementation. Preserve `Fusions`, `Vocabulary`, `Corpus`, and `Frequences` responsibilities unless specifically refactoring them.
- Corpus sentences are currently split on `.`, `?`, `!`, and `;`. Keep file loading and pair-counting behavior in mind when changing tokenization.
- The project targets C# 14/net10.0 and uses collection expressions and modern syntax already present in the code.
- `data/corpus.txt` is content input, not build output; keep `CopyToOutputDirectory` behavior intact.

### Editing Guidance

- Make surgical changes and preserve existing behavior.
- Do not modify generated build output, `bin/`, `obj/`, or packaged DLL/executable files unless the task explicitly requires a rebuild or distribution update.
- Do not overwrite unrelated uncommitted work. The current worktree may contain in-progress changes outside the requested area.
- Follow existing naming, namespaces, and partial-class layout. Avoid unrelated formatting rewrites.
- When JSON formats or network architecture change, update the matching resource files and any loader/saver code together.
- Validate the smallest relevant build or executable scenario. Explicitly report any limitation such as Windows-only targeting or missing test infrastructure.

## Custom instructions from the user

### Goal

This repo contains multiples small experimentals projects related to pattern recognition and text manipulation. The goal is purely educational and experimental. During the developpement, you may be prompted to help and explain some concepts. Never implement new features. You might be asked to help with code refactoring or bug fixing, if so always explain what you did and why. Writting tests are allowed and not considered new features, but always confirm with the user before implementing them.

### Permissions

As described above, you shouldn't implement new features.  
You have reading access to the full content of this repo.  
The current project is `LLM01`. You have writing access to this project only. You shouldn't be needing to read from other projects, but you still have reading access to them.  
You are allowed to execute tests, run the code and read outputs.

### Notes

The user is learning by exercicing, if some parts of the code don't correspond to the goal, tell the user and explain why. If some requests from the user are unclear or describe uneeded features, propose for clarification before adding approximate implementations.
