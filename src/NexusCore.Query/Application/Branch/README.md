# Branch Query Layer

This directory contains query-related components for branch management following CQRS principles.

## Structure

- **Queries**: Query objects that represent read operations on branches
  - `GetBranchesQuery`: Retrieves multiple branches with optional filtering
  - `GetBranchByIdQuery`: Retrieves a specific branch by ID

- **Handlers**: Process queries and return projected results
  - `GetBranchesQueryHandler`: Processes multi-branch retrieval requests
  - `GetBranchByIdQueryHandler`: Processes single-branch retrieval requests

## CQRS Implementation Notes

The query side of CQRS is implemented here with these key principles:

1. **Queries** represent read operations without side effects
2. **Projection** occurs directly in the query handlers
3. **Query models** are tailored specifically for client needs
4. **Results are returned directly** without transformation in controllers

Commands are implemented separately in the `NexusCore.Application` project to maintain clean separation.
