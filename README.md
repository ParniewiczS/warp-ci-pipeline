# MyApp

Prosta aplikacja konsolowa C# obliczająca f(x) = 2x + 3, z testami xUnit.

## Uruchomienie lokalne
- `dotnet run --project src/MyApp`
- `dotnet test "tests/MyApp.Tests/MyApp.Tests.csproj"`
- `dotnet format --verify-no-changes`

## Continuous Integration

Workflow: `.github/workflows/ci.yml` (nazwa: CI).

**Zdarzenia:** `workflow_dispatch` (ręcznie), `push` do `main`, `pull_request` do `main`.
Nowsze uruchomienie dla tej samej gałęzi anuluje starsze (`concurrency`, `cancel-in-progress: true`).

**Projekt:** `src/MyApp/MyApp.csproj`, testy: `tests/MyApp.Tests/MyApp.Tests.csproj`.
**Wersja .NET:** 10.0.x.

**Kontrole:**
- `format` – `dotnet format --verify-no-changes`, działa równolegle z build
- `build` – restore, build (Release) i uruchomienie programu
- `test` – `dotnet test` z raportem TRX, uruchamia się po sukcesie build (`needs: build`)

**Artefakt:** `test-results` (plik `test-results.trx` z katalogu `./TestResults`), wysyłany zawsze, także gdy testy nie przejdą. Retencja: 7 dni.

**Ochrona main:** ruleset `protect-main` wymaga Pull Requesta oraz zielonych statusów `format`, `build` i `test`.

**Gdzie czytać logi:** zakładka **Actions** → uruchomienie workflow CI → wybrany job → rozwiń krok. Artefakt jest na dole strony uruchomienia (sekcja Artifacts). W Pull Requeście – link **Details** przy statusie.