# Architectural decisions

* GitHub Actions runs migrations as an EF bundle, using the deployment identity.
* There is no local instance of Steven. As of the current plan its only one instance and it is on Azure.
* The web app reaches the SQL server through managed identity
* Scalar is public UI instead of development tool.

