# Azure resources

All resources are in Sweden Central

| Resource         | Name                       | Payment Plan   | Config                                                                                                                    |
| ---------------- | -------------------------- | -------------- | ------------------------------------------------------------------------------------------------------------------------- |
| Subscription     | AgenticWorkflow            |                |                                                                                                                           |
| Resource Group   | rg-greg                    |                |                                                                                                                           |
| Storage Account  | stgreg                     | Standard, LRS  | Private container: photos                                                                                                 |
| App service plan | asp-agenticworkflow        | F1 Free, Linux |                                                                                                                           |
| Web App          | app-greg                   |                |                                                                                                                           |
| Managed Identity | app-greg (system-assigned) |                | Storage Blob Data Reader on stgreg                                                                                        |
| Managed Identity | id-greg-deploy             |                | <p>Website Contributor on app-greg, used by GitHub Actions.<br>db roles: db_ddladmin, db_datareader and db_datawriter</p> |
| App Registration | app-greg                   |                | 180 days                                                                                                                  |
| SQL Server       | sql-greg                   |                | <p>Entra-only authentication,<br>Azure services allowed</p>                                                               |
| SQL Database     | sqldb-greg                 | Free offer     | Database user app-greg-web with db\_datareader and db\_datawriter.                                                        |

