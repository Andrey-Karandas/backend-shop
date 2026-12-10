# Contributing
		
## Guidelines

- Follow the existing project architecture and abstractions.
- Use the Repository pattern for data access.
- Services and controllers must access persisted data through repository interfaces rather than directly through `DbContext`.
- Keep authentication and token-generation logic in the service layer.