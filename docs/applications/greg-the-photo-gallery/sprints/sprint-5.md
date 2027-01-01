# Sprint 5

Fix the height issue on iPhone 17. The Photos page must be scrolled to see all of its content.

Expected behavior:

* The Photos and Folders pages fit the screen in Safari, held upright. The page itself never scrolls.
* If there are too many folders to fit, only the folder boxes scroll on the Photos page, and only the folder list scrolls on the Folders page.
* The photo, the arrows and the Photos/Folders tabs are always visible.

Likely cause: the page has a minimum height of 100dvh but no maximum height.

This sprint is iterative and may need several deployments. Caleb tests at iPhone 17 screen size before each deployment, then the operator verifies on Azure.

Done when the operator can use both pages on an iPhone 17 in Safari, in the Azure hosted UI, without scrolling the page itself.

The sprint is done, the bug could not fully be resolved do to conflicts between Greg-UI and the floating address bar in Safari. But by saving the app as a shortcut ("Add to Home Screen"), the address bar can be removed. This work around combined with the added max height is a sufficient solution for this sprint.&#x20;
