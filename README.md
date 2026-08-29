# cloud-resume

A single-page résumé built as a **Blazor WebAssembly (standalone)** app, deployed to
the **Azure Static Web Apps free tier** through a **GitHub Actions** pipeline that runs
the test suite before every deploy.

## Layout

| Path | What it is |
| --- | --- |
| `src/CloudResume.Client/` | Blazor WASM app. Résumé content lives in `Models/ResumeData.cs`; markup in `Pages/Home.razor`. |
| `src/CloudResume.Client/wwwroot/staticwebapp.config.json` | SPA fallback + MIME types + security headers for Static Web Apps. |
| `tests/CloudResume.Tests/` | xUnit + bUnit tests — data invariants and component rendering. |
| `.github/workflows/azure-static-web-apps.yml` | CI/CD: build → test → deploy. |

## Local development

```bash
dotnet restore
dotnet test
dotnet run --project src/CloudResume.Client
```

## Editing the résumé

Everything shown on the page comes from `Resume.Current` in
[`src/CloudResume.Client/Models/ResumeData.cs`](src/CloudResume.Client/Models/ResumeData.cs).
Replace the placeholder name, contact details, experience, skills and education there.
The tests assert against the same object, so they keep passing as long as the structure
stays valid (non-empty sections, real-looking email, experience ordered newest-first, etc.).

## CI/CD

`.github/workflows/azure-static-web-apps.yml` runs on push to `main` and on pull requests:

1. **build-and-test** — `dotnet restore`, `dotnet test` (must pass), then `dotnet publish`
   the client and upload `wwwroot` as an artifact.
2. **deploy** — `needs: build-and-test`, so it only runs if the tests passed. Downloads the
   artifact and uploads it with `Azure/static-web-apps-deploy` (`skip_app_build: true` —
   the build already happened in step 1). Pushes to `main` go to production; pull requests
   get a temporary preview environment.
3. **close-preview** — tears the preview environment down when the PR is closed.

### One-time setup

1. Create a Static Web App in Azure (free plan). Choose **"Other"** as the deployment
   source so Azure doesn't create its own workflow file.
2. Copy the **deployment token** (Static Web App → *Manage deployment token*).
3. In the GitHub repo: *Settings → Secrets and variables → Actions → New repository secret*
   - Name: `AZURE_STATIC_WEB_APPS_API_TOKEN`
   - Value: the deployment token
4. Push to `main`.

No other secrets are needed — `GITHUB_TOKEN` is provided automatically and is only used to
post the preview URL on pull requests.
