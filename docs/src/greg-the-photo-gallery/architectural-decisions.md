# Architectural decisions

* Sign-in uses App Service's built-in authentication
* Greg reads stgreg through managed identity
* The browser loads photos directly from stgreg through short-lived links.
* Photo links only last 5 minutes to save on cost.
* Only owners Microsoft account can log in.
* Folders are one dimensional, there are no folders inside folders
