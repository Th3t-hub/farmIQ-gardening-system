# Farm IQ — Setup Guide

This guide is based on the uploaded `iq.zip` source archive and `FarmIQ.pptx` presentation.

## 1. Required Software

Install on Windows:

1. **Visual Studio 2022**.
2. In Visual Studio Installer, select the **ASP.NET and web development** workload.
3. Install the **.NET Framework 4.8 Developer Pack / targeting pack**.
4. Ensure **SQL Server Express LocalDB** is installed.
5. Ensure NuGet package restore is enabled.

This is an ASP.NET Web Forms project targeting .NET Framework 4.8. It is not an ASP.NET Core project. Visual Studio 2022 is the recommended IDE; VS Code alone is not a reliable setup for this solution.

## 2. Extract and Open the Solution

1. Extract `iq.zip`.
2. Open the `FarmIQ` folder inside the extracted `iq` directory.
3. Double-click `FarmIQ.sln` or open it from Visual Studio.
4. Wait for Visual Studio to load the solution.
5. If prompted, allow NuGet packages to restore.
6. If the project reports a missing .NET Framework target, install the .NET Framework 4.8 Developer Pack and reload the project.

## 3. Check the Database File

The project archive includes:

```text
FarmIQ/
└── App_Data/
    ├── FarmIQ_DB.mdf
    └── FarmIQ_DB_log.ldf
```

The connection string in `Web.config` is configured for SQL Server LocalDB and attaches the MDF file through `|DataDirectory|`.

Check that:
- SQL Server LocalDB is installed.
- `FarmIQ_DB.mdf` exists in `App_Data`.
- The application process has permission to access the project folder.
- The MDF is not being exclusively locked by another SQL Server process.

Do not delete or replace the MDF file without making a backup first.

## 4. Restore NuGet Packages

In Visual Studio:

1. Right-click the solution in Solution Explorer.
2. Select **Restore NuGet Packages** (or use the NuGet restore option shown by Visual Studio).
3. Wait for restore to complete.
4. Build the solution using **Build → Build Solution**.

The supplied `packages.config` lists packages including:
- Microsoft.AspNet.SignalR 2.4.3
- Microsoft.Owin 4.2.3
- Newtonsoft.Json 13.0.3
- jQuery 3.7.1
- Microsoft.CodeDom.Providers.DotNetCompilerPlatform 2.0.1

## 5. Configure the Gemini API Key Securely

The cultivation advisor uses the `GeminiApiKey` app setting in `Web.config`.

**Security:** The uploaded archive contains an actual API key in `Web.config` and a build-output configuration file. Treat it as exposed. Revoke/rotate it before using or publishing the project. Never copy the old key into a public repository.

For local testing, configure a new key using a private local configuration approach and ensure the real value is excluded from Git. The application will not be able to call Gemini without a valid key and internet access.

## 6. Run the Website

1. In Solution Explorer, right-click the `FarmIQ` web project.
2. Select **Set as StartUp Project** if needed.
3. Select IIS Express in the Visual Studio run toolbar.
4. Press **F5** (debug) or **Ctrl+F5** (without debugging).
5. Wait for the browser to open the website.

The exact start page and first-run behavior can depend on the Visual Studio/IIS Express configuration.

## 7. Main Pages to Explore

User-facing:
- `index.aspx`
- `Signup.aspx`
- `PlantList.aspx`
- `PlantDetails.aspx`
- `DiseaseIdentifier.aspx`
- `CultivationAdvisor.aspx`
- `ManualCultivationAdvisor.aspx`
- `VideoLibrary.aspx`
- `BookList.aspx`
- `Gallery.aspx`
- `UserChat.aspx`

Admin:
- `Dashboard.aspx`
- `UserManagement.aspx`
- `Plantsmanage.aspx`
- `DiseaseManagement.aspx`
- `VideoManagement.aspx`
- `BookManagement.aspx`
- `GalleryManagement.aspx`
- `AdminChat.aspx`
- `Settings.aspx`

Admin pages check the session role. A valid administrator account in the database is required to access them. The uploaded presentation does not provide default login credentials, so do not assume any username or password.

## 8. Common Problems

### Project cannot find .NET Framework 4.8
Install the .NET Framework 4.8 Developer Pack/targeting pack, then reload the solution.

### LocalDB or database connection error
Check that SQL Server LocalDB is installed and that `App_Data/FarmIQ_DB.mdf` is present. Confirm the connection string still uses the correct `|DataDirectory|` location.

### NuGet references are missing
Run NuGet package restore, then clean and rebuild the solution.

### Gemini recommendation does not work
Check internet access and confirm a valid, active Gemini API key is configured privately. Do not expose the key in screenshots, commits, or public files.

### Real-time chat does not update
Confirm the application starts successfully, SignalR scripts and packages are restored, and the browser console/server output does not show errors.

### Admin pages redirect or deny access
The code checks session values and the administrator role. Sign in using an actual administrator account already configured in the database; credentials were not provided in the project materials.

## 9. Before Uploading to GitHub

The ZIP contains Visual Studio temporary files, compiled binaries, and other generated content. Do not upload the entire extracted folder without reviewing it.

At minimum, review and exclude:
- `.vs/`
- `bin/`
- `obj/`
- private API keys and local configuration
- temporary files and logs

Review `App_Data/FarmIQ_DB.mdf` before publishing. It may contain user records or other private/test data. Keep a private backup and publish only a sanitized database if sharing the database is appropriate.

Also check the full Git history for secrets before making the repository public. Deleting a key from the latest version does not remove it from older commits.
