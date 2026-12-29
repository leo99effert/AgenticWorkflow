# Architectural decisions

* Sign-in uses App Service's built-in authentication
* Greg reads, renames and deletes photos in stgreg through managed identity.
* The browser loads photos directly from stgreg through short-lived links.
* Photo links only last 5 minutes to save on cost.
* Only owners Microsoft account can log in.
* Folders are one dimensional, there are no folders inside folders
* A photo without a folder goes in the default folder "Unsorted", which is a folder in the UI but not in the database.
* Greg reaches the SQL server through managed identity.
* GitHub Actions runs migrations as an EF bundle, using id-greg-deploy.
* Renaming a photo renames the file in stgreg: copy to the new name, update the database, then delete the original.
* Removing a photo deletes the file in stgreg. It can be restored from Azure for 7 days.
