# MiniSimulator
The project is divided into several layers to ensure a clean architecture and separation of concerns:
- **Business Logic Layer**: Contains the core logic for simulating tournaments and managing teams.
- **Storage Layer**: Handles data persistence and retrieval.
- **Presentation Layer**: Provides the user interface, in this case, a console application.
The idea is that the business logic is completely independent of more frequently changing layers like storage and presentation.
An example of this is the `ITeamRepository` interface in the Business Logic Layer, which is implemented in the Storage Layer. This allows for easy swapping of storage mechanisms without affecting the core logic.

A unit test project is included to ensure the reliability of the business logic.

Run MiniSimulator.Console to get started!