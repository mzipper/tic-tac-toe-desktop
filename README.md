# Tic Tac Toe

Tic Tac Toe is an offline desktop game for two players on the same PC or one
player against the computer. It includes classic 3×3 tic-tac-toe and **Four
boards**, a mode where four stacked 4×4 boards form one game and winning lines
can span all four.

## Run from source

You’ll need Windows x64 or macOS, Git, and an internet connection for the first
setup. Use PowerShell on Windows or Terminal on a Mac.

1. **Clone the repo.**

   ```powershell
   git clone https://github.com/mzipper/tic-tac-toe-desktop.git
   cd tic-tac-toe-desktop
   ```

2. **Set up .NET.** Skip this step if you already have .NET SDK 10.0.404 or a
   later 10.0.4xx patch. Otherwise, run this command to download the version in
   [global.json](global.json) into the project folder. On macOS, install the
   matching .NET 10 SDK from Microsoft; `bootstrap.ps1` is Windows-only.

   On Windows:

   ```powershell
   .\scripts\bootstrap.ps1
   ```

3. **Restore dependencies and launch the game.** Run the second command after
   the first finishes.

   ```powershell
   .\scripts\dotnet.ps1 restore TicTacToe.sln --locked-mode
   .\scripts\run.ps1
   ```

   On macOS, use the installed `dotnet` CLI:

   ```sh
   dotnet restore TicTacToe.sln --locked-mode
   dotnet run --project src/TicTacToe.Desktop
   ```

4. **Start a match.** Choose **Classic** or **Four Boards**, pick your opponent,
   and select **Start Game**.

To play again later, open PowerShell in the project folder and run
`.\scripts\run.ps1`.

## Build a Windows EXE

After cloning the repo and setting up .NET, run this from the project folder:

```powershell
.\scripts\publish.ps1
```

When the build finishes, double-click `.artifacts/win-x64/TicTacToe.Desktop.exe`
or launch it from PowerShell:

```powershell
.\.artifacts\win-x64\TicTacToe.Desktop.exe
```

The EXE includes the .NET runtime and can run on its own on another Windows x64 PC.

## Build a macOS app

On a Mac with the .NET 10 SDK, restore runtime-specific locked dependencies
once for the Mac architecture you plan to build. Apple Silicon uses `osx-arm64`;
Intel uses `osx-x64`.

```sh
dotnet restore src/TicTacToe.Desktop -r osx-arm64 --force-evaluate
bash scripts/publish-macos.sh osx-arm64
```

For an Intel Mac, replace `osx-arm64` with `osx-x64` in both commands. The app
bundle is written to `.artifacts/osx-arm64/TicTacToe.app` or
`.artifacts/osx-x64/TicTacToe.app`. It includes the .NET runtime and can be
opened on a Mac with the matching architecture. These builds are unsigned and
not notarized; distribution outside local development needs Apple signing and
notarization. macOS launch and UI behavior have not yet been verified on a Mac.

## More information

- [Game rules](docs/RULES.md)
- [Development, testing, and platform builds](CONTRIBUTING.md)
- [Architecture](docs/ARCHITECTURE.md)
