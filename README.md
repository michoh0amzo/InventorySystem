# InventorySystem

Full-stack inventory and warehouse management system with scanner-assisted receiving, supplier shipment labels and purchase order reconciliation.

![.NET](https://img.shields.io/badge/.NET-10-512BD4)
![Vue](https://img.shields.io/badge/Vue-3-42b883)
![Database](https://img.shields.io/badge/PostgreSQL-database-336791)

## Highlights

- Receive complete shipments by scanning a single structured QR label.
- Register new products and quantities from structured shipment data.
- Receive confirmed purchase orders using supplier-generated QR references.
- Preview stock changes before committing; reject repeated shipment receipts.
- Manage orders, stock movements, returns, suppliers and business reports.

## Architecture

```mermaid
flowchart LR
    A[Warehouse operator] --> B[Vue administration panel]
    S[Supplier] --> P[Supplier portal]
    P --> C[ASP.NET Core API]
    B --> C
    C --> D[Identity and authorization]
    C --> E[Inventory and receiving services]
    E --> F[(PostgreSQL)]
    D --> F
    P --> G[Printable shipment QR]
    G --> A
```

## Repository layout

| Directory | Purpose |
|---|---|
| InventoryAPI | Backend controllers, services, models and migrations |
| inventory-admin | Vue administration and supplier applications |
| docs | Receiving test plan and release guidance |

## Stack

- ASP.NET Core (.NET 10), EF Core, PostgreSQL
- Vue 3, TypeScript, Vite, Bootstrap
- ASP.NET Identity and JWT authentication

## Modules

Products, categories, brands, departments, suppliers, customers, orders, purchase orders, returns, promotions, bundles, reporting, notifications and supplier portal.

## Local setup

Install the .NET 10 SDK, PostgreSQL and Node.js 22.12+ (or a compatible version supported by the frontend).

Create an empty PostgreSQL database and configure the backend using local environment variables. Do not commit credentials.

```powershell
$env:ConnectionStrings__DefaultConnection = "Host=localhost;Database=inventory;Username=YOUR_USER;Password=YOUR_PASSWORD"
$env:Jwt__Key = "REPLACE_WITH_A_RANDOM_SECRET_OF_AT_LEAST_32_BYTES"
$env:Jwt__Issuer = "InventoryAPI"
$env:Jwt__Audience = "InventoryAdmin"
dotnet ef database update --project InventoryAPI
```

If EF CLI is not installed, install the matching .NET 10 version of dotnet-ef. Trust the local HTTPS certificate with `dotnet dev-certs https --trust` if necessary.

### First administrator

Before starting the backend for the first time, set the following environment variables in the same PowerShell session. Use your own email and a strong, unique password. The bootstrap runs only if no administrator exists.

```powershell
$env:BootstrapAdmin__Email = "admin@example.com"
$secure = Read-Host "First administrator password" -AsSecureString
$env:BootstrapAdmin__Password = [System.Net.NetworkCredential]::new("", $secure).Password
dotnet run --project InventoryAPI --launch-profile https
```

After creating the account, stop the backend, remove both bootstrap variables and restart.

```powershell
Remove-Item Env:BootstrapAdmin__Password, Env:BootstrapAdmin__Email
dotnet run --project InventoryAPI --launch-profile https
```

No default administrator credentials are supplied.

In another terminal:

```sh
cd inventory-admin
npm ci
npm run dev
```

Set VITE_API_URL in a local .env file if the backend URL differs from https://localhost:7219/api.

## Smart receiving

Use a keyboard-wedge 2D USB/Bluetooth scanner configured to send Enter after each scan. Open Smart Receiving, focus the scanner field, scan, review and confirm.

- A known standard barcode receives one unit.
- A structured shipment QR can register new products and receive multiple product lines.
- Receipt identifiers must be globally unique. Repeated structured receipts are rejected.
- Existing product master data is not overwritten by a receipt.
- Unknown standard barcodes require registration or a complete structured QR.

Example QR payload (use only test data):

```json
{"version":1,"receiptId":"TEST-DEL-001","items":[{"barcode":"DEMO-CBL-01","sku":"CBL-01","name":"USB-C Cable","quantity":100,"sellingPrice":8.00,"description":"2m cable"}]}
```

Optional fields per line: categoryId, supplierId, brandId, departmentId. These must reference existing records. Price is the selling price, not purchase cost.

## Supplier shipments

Create a purchase order, assign a supplier and have the supplier confirm it in the portal. The supplier can print a locally generated QR label or copy its reference. Scan the label in Smart Receiving and confirm the quantities. Receipt updates stock, movement history and purchase order status together.

## Access control

Admin and Staff use the management workspace; suppliers use their own portal. Staff and supplier passwords can be reset by an administrator after password verification. Public self-service password recovery requires a secure email delivery implementation and is disabled.

## Release validation

The original structured receiving flow, product search, supplier confirmation and QR generation have been exercised locally. Physical USB/Bluetooth scanners have not been tested. The scanner input is designed for keyboard-wedge devices that send Enter after a scan.

Full integration, authorization and concurrency regression testing is required before production deployment. Use a separate test database and fictional records for demonstrations.
