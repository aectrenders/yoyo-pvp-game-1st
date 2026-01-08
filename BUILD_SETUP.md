# GitHub Actions Build Setup

This project uses GitHub Actions to automatically build Windows executables.

## Setup Required (One-time)

To enable automated builds, you need to add your Unity license to GitHub Secrets:

### 1. Get Your Unity License File

1. Open Unity Hub on your computer
2. Log in with your Unity account
3. Open any Unity 2022.3 project
4. The license file is at:
   - **Windows**: `C:\ProgramData\Unity\Unity_lic.ulf`
   - **Mac**: `/Library/Application Support/Unity/Unity_lic.ulf`

### 2. Add Secrets to GitHub

Go to your repository → **Settings** → **Secrets and variables** → **Actions** → **New repository secret**

Add these secrets:

| Secret Name | Value |
|-------------|-------|
| `UNITY_LICENSE` | Base64-encoded contents of `Unity_lic.ulf` |
| `UNITY_EMAIL` | Your Unity account email |
| `UNITY_PASSWORD` | Your Unity account password |

To base64 encode the license file (PowerShell):

```powershell
[Convert]::ToBase64String([System.IO.File]::ReadAllBytes("C:\ProgramData\Unity\Unity_lic.ulf"))
```

## How to Create a Release

1. Create and push a version tag:

   ```bash
   git tag v0.1.0
   git push origin v0.1.0
   ```

2. GitHub Actions will:
   - Build the Windows executable
   - Create a GitHub Release with the `.zip` file attached

## Manual Build Download

Even without secrets configured, the workflow runs on every push. You can:

1. Go to **Actions** tab in GitHub
2. Click the latest workflow run
3. Download the build artifact from the bottom of the page

## Alternative: Run Workflow Manually

1. Go to **Actions** → **Build and Release**
2. Click **Run workflow**
3. Select the branch and click **Run workflow**
