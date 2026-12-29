# Azure resources

All resources are in Sweden Central

| Resource         | Name                       | Payment Plan   | Config                                                  |
| ---------------- | -------------------------- | -------------- | ------------------------------------------------------- |
| Subscription     | AgenticWorkflow            |                |                                                         |
| Resource Group   | rg-greg                    |                |                                                         |
| Storage Account  | stgreg                     | Standard, LRS  | Private container: photos                               |
| App service plan | asp-agenticworkflow        | F1 Free, Linux |                                                         |
| Web App          | app-greg                   |                |                                                         |
| Managed Identity | app-greg (system-assigned) |                | Storage Blob Data Reader on stgreg                      |
| Managed Identity | id-greg-deploy             |                | Website Contributor on app-greg, used by GitHub Actions |
| App Registration |                            |                | 180 days                                                |
| SQL Server       | sql-greg                   |                |                                                         |
| SQL Database     | sqldb-greg                 | Free offer     |                                                         |

