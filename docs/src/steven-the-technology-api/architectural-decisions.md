# Architectural decisions

* "dotnet ef database update" is run at deployment to update db structure
* There is no local instance of Steven. As of the current plan its only one instance and it is on Azure.
* The web app reaches the SQL server through managed identity
