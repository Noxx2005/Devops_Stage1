# HNG Stage 1 - Personal API (.NET)

A simple .NET 8 API built for HNG Stage 1 DevOps track. This API provides basic information and health checks, deployed on an Azure VM using Nginx as a reverse proxy.

## Tech Stack
* **Language:** C# / .NET 8
* **Server:** Ubuntu (Azure VM)
* **Reverse Proxy:** Nginx
* **Process Manager:** Systemd

## Endpoints

### 1. Root
* **URL:** `https://bothng.duckdns.org/`
* **Method:** `GET`
* **Response:** `{ "message": "API is running" }`

### 2. Health Check
* **URL:** `https://bothng.duckdns.org/health`
* **Method:** `GET`
* **Response:** `{ "message": "healthy" }`

### 3. Personal Info
* **URL:** `https://bothng.duckdns.org/me`
* **Method:** `GET`
* **Response:** ```json
  {
    "name": "Tisloh Bot",
    "email": "tislohbot2022@gmail.com",
    "github": "[https://github.com/Noxx2005](https://github.com/Noxx2005)"
  }