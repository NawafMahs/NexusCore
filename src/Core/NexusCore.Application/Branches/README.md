# Branch Command Layer

This directory contains command-related components for branch management following CQRS principles.

## Structure

- **Commands**: Command objects that represent operations to be performed on branches
  - `CreateBranchCommand`: Creates a new branch
  - `UpdateBranchCommand`: Updates an existing branch
  - `DeleteBranchCommand`: Deactivates (soft deletes) a branch

- **Validators**: Ensures commands meet business rules before processing
  - `CreateBranchCommandValidator`: Validates branch creation input
  - `UpdateBranchCommandValidator`: Validates branch update input
  - `DeleteBranchCommandValidator`: Validates branch deletion input

- **Handlers**: Process commands and interact with repositories
  - `CreateBranchCommandHandler`: Processes creation requests
  - `UpdateBranchCommandHandler`: Processes update requests
  - `DeleteBranchCommandHandler`: Processes deletion requests

## CQRS Implementation Notes

The command side of CQRS is implemented here with these key principles:

1. **Commands** encapsulate the intent to change state
2. **Handlers** process commands and interact with repositories
3. **Validation** occurs before state changes
4. **Commands return minimal data** - typically just IDs or success indicators

Queries are implemented separately in the `NexusCore.Query` project to maintain clean separation.
