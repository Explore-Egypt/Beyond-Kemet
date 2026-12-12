# Beyond-Kemet — Documentation

Submission documents for the Beyond-Kemet (Explore Egypt) graduation project, DEPI Full Stack .NET track.

| File | What it is |
| --- | --- |
| [Project documentation (PDF)](https://drive.google.com/file/d/16FV4lxWzfAQ1JrF7bkQ6r_4G93aQG7RW/view) | The full project documentation (22 pages): the problem and the idea, technology choices, architecture, design patterns and the alternatives not used, domain model and database, API design, authentication and security, every feature, testing and setup. Hosted on the author's Google Drive and opens without signing in; it is an external link, not a file stored in this repository. |
| [`API.md`](API.md) | API and endpoint reference: 112 endpoints, their routes, verbs, access rules and request bodies, plus the shared response shape and status-code contract. |
| [`ERD.md`](ERD.md) | Data model: entity-relationship diagram, table list, relationships with delete behaviour, unique constraints, check constraints and the migration list. |
| [`diagrams/erd-logical-model.svg`](diagrams/erd-logical-model.svg) | ERD logical model (design-time diagram, from the system-analysis phase). |
| [`Presentation/OUTLINE.md`](Presentation/OUTLINE.md) | Slide-by-slide outline of the 16-slide defense presentation: why the project exists, who uses it, the six feature areas, architecture and request flow, design patterns and why the alternatives were not used, the data model, security, the planner, milestones, the team, and what comes next. Text only; the PowerPoint file itself is not stored in this repository. |
| [`Infographic/Beyond-Kemet-Roadmap-Slide.html`](Infographic/Beyond-Kemet-Roadmap-Slide.html) | One-slide project roadmap infographic. Open it in a browser; it scales to the window and prints in 16:9. |

The source code, the EF Core migrations and the Swagger configuration live in [`backend/`](../backend). Setup and run instructions are in the [root README](../README.md).
