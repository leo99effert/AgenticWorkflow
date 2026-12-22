# Architectural decisions

* GitHub Actions runs migrations as an EF bundle, using the deployment identity.
* There is no local instance of Steven. As of the current plan its only one instance and it is on Azure.
* The web app reaches the SQL server through managed identity
* Scalar is public UI instead of development tool.
* The API key is stored in Key Vault, users of add or remove endpoints must provide that key.
