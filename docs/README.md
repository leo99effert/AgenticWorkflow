# Wiki Rules

## Source of truth

* This wiki is the single source of truth for AgenticWorkflow.
* The operator edits the wiki. AI agents do not; they flag problems and suggest changes.
* AI agents flag every potential problem in the wiki as soon as they find it.

## Spec-driven development

* Specifications come first: features and changes are specified in the wiki before they are implemented.
* Specifications say what to build and why. They say how only where the operator cares how.
* Specifications must be clear and consistent. Unclear or conflicting specifications are resolved in the wiki before implementation.
* Implementation follows the specifications and stays within the current sprint's scope.
* Applications run on Azure. Agents may run them locally but the operator does not.
* An app's current sprint is its latest sprint not marked as done.

## Details the wiki leaves open

* The implementing agent decides details the wiki doesn't specify. It picks the simplest option that meets the specification and follows common conventions for the technology.
* If a detail affects cost, security, stored data or Azure resources, the agent asks the operator instead of deciding. Exception: the agent decides database field types, lengths and required fields.
