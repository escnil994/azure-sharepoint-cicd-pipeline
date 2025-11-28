# Azure DevOps to SharePoint CI/CD Pipeline

![Azure DevOps](https://img.shields.io/badge/Azure%20DevOps-0078D7?style=for-the-badge&logo=azure-devops&logoColor=white)
![Microsoft Graph](https://img.shields.io/badge/Microsoft%20Graph-0078D4?style=for-the-badge&logo=microsoft&logoColor=white)
![PowerShell](https://img.shields.io/badge/PowerShell-5391FE?style=for-the-badge&logo=powershell&logoColor=white)
![.NET 8](https://img.shields.io/badge/.NET%208-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![Status](https://img.shields.io/badge/Status-Maintained-green?style=for-the-badge)

## 📋 Overview

This repository hosts a robust **CI/CD solution** designed to automate the lifecycle of software artifacts. It bridges the gap between **Azure DevOps** (Build) and **SharePoint Online** (Storage/Archival) using a custom pipeline defined in YAML.

The core value of this project lies in its **Smart Versioning Logic**: a custom PowerShell script that interacts with the Microsoft Graph API to automatically detect existing versions in the remote drive, calculate the next incremental version, and organize builds into timestamped folders for auditability.

## 🚀 Architecture

The pipeline (`authentication_dll_pipeline.yml`) is split into two distinct stages:

### Stage 1: Build (Ubuntu Agent)
* **Environment:** Linux (`ubuntu-latest`).
* **Process:** Restores and builds the .NET 8 solution using `dotnet publish` to ensure optimized, production-ready binaries.
* **Output:** Publishes the compiled DLLs as a pipeline artifact named `drop`.

### Stage 2: Upload & Archive (Windows Agent)
* **Environment:** Windows (`windows-latest`).
* **Authentication:** Secure Server-to-Server authentication using OAuth 2.0 Client Credentials flow (Azure App Registration).
* **Logic:**
    1. **Scan:** Queries the SharePoint target library via REST API.
    2. **Calculate:** Regex parsing identifies the latest `Version-X` folder.
    3. **Create:** Generates a new folder `Version-{X+1}-{Timestamp}`.
    4. **Stream:** Uploads artifacts using memory-efficient streaming to prevent agent resource exhaustion.

## ✨ Key Features

- **Automated Versioning:** No manual version tracking required; the script adapts to the existing folder structure.
- **Secure Integration:** Uses Azure AD (Entra ID) Service Principals instead of user credentials.
- **Cross-Platform:** Demonstrates hybrid workflows using both Linux and Windows agents.
- **Memory Optimization:** Utilizes `Invoke-RestMethod -InFile` to handle large binaries efficiently.

## 🛠️ Configuration

To deploy this pipeline, configure the following variables in your Azure DevOps **Library** (Variable Group):

| Variable | Description |
| :--- | :--- |
| `CLIENT_ID` | Application (Client) ID from Azure App Registration |
| `CLIENT_SECRET` | Client Secret from Azure App Registration |
| `TENANT_ID` | Directory (Tenant) ID |
| `SHAREPOINT_DOMAIN` | Your tenant domain (e.g., `company.sharepoint.com`) |
| `SHAREPOINT_SITE` | Relative path to the site (e.g., `/sites/MyProject`) |
| `SHAREPOINT_LIBRARY_NAME` | Name of the Document Library (e.g., `Documents`) |

## 📂 Repository Structure

```text
├── AuthenticationLibrary/       # .NET 8 Source Code
│   ├── AuthenticationService.cs # Logic for JWT Token generation
│   └── ...
├── authentication_dll_pipeline.yml # Main Pipeline Definition (YAML)
└── README.md                    # Documentation
```

## 🔐 Permissions Required

The Azure App Registration requires the following Application Permission in Microsoft Graph:

`Sites.ReadWrite.All`  
(To read existing versions and write new files)

## 🤝 Contributing

Contributions, issues, and feature requests are welcome. Feel free to check the issues page.

## 📄 License

This project is licensed under the MIT License - see the LICENSE file for details.

---

### Tips extra para GitHub:

1. **Archivos a ignorar (.gitignore):**  
   Asegúrate de tener un archivo `.gitignore` para .NET en la raíz para no subir las carpetas `bin` y `obj`.

2. **Topics:**  
   En la sección “About” de tu repositorio, en el engranaje ⚙️, agrega estos topics:  
   `devops`, `azure-pipelines`, `powershell`, `sharepoint-api`, `dotnet`
