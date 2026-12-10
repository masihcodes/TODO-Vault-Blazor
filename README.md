<div align="center">

# TODO Vault

A full-stack task manager built with C# and .NET 10.

**[Live demo](https://todo-vault-blazor.vercel.app/)** · [Project highlights](#project-highlights) · [Run locally](#run-locally)

<sub>Sign-up and sign-in require an API key.</sub>

</div>

## Tech stack

| Frontend | API and data | Deployment |
| :---: | :---: | :---: |
| ![Blazor][blazor-badge]<br>WebAssembly UI in C# | ![ASP.NET Core][aspnet-badge]<br>Minimal API endpoints | ![Vercel][vercel-badge]<br>Hosts the web app |
| ![Tailwind CSS][tailwind-badge]<br>Page layout and styles | ![EF Core][efcore-badge]<br>Queries and migrations | ![Render][render-badge]<br>Runs the API |
| ![daisyUI][daisyui-badge]<br>Components and themes | ![PostgreSQL][postgres-badge]<br>Task and account data | ![Docker][docker-badge]<br>Packages the API |

## Project highlights

- **Manage tasks** by adding, editing, and deleting them. Set due dates and update task status.
- **Find tasks** by name, status, or due date. The API sorts results and returns one page at a time.
- **Keep a personal task list.** The API uses JWTs to identify the signed-in user and show their tasks.
- **Choose from five color themes.** The app shows loading, success, and error states.

The web app and API share C# request and response types. [Web app](TODOs.Portal/) · [API](TODOs.API/) · [Shared models](TODOs.Models/)

## Run locally

You need the .NET 10 SDK, Node.js with npm, PostgreSQL, and the EF Core CLI (`dotnet-ef`).

<details>
<summary>Show local setup</summary>

Create `TODOs.API/appsettings.json`. Add your PostgreSQL details and use two different random keys for `Jwt.Key` and `ApiKey`. You can generate each key with `openssl rand -hex 32`.

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=todo_vault;Username=postgres;Password=YOUR_PASSWORD"
  },
  "Jwt": {
    "Key": "YOUR_SIGNING_KEY",
    "Issuer": "TODOs.API",
    "Audience": "TODOs.Portal",
    "ExpireMinutes": 60
  },
  "ApiKey": "YOUR_API_KEY"
}
```

From the repository root, install the web app packages, apply the database migration, and start the API.

```bash
npm ci --prefix TODOs.Portal
dotnet ef database update --project TODOs.API --startup-project TODOs.API
dotnet run --project TODOs.API --launch-profile http
```

The web app uses `http://localhost:5000/` for the API by default. If you already set `ApiUrl` in `TODOs.Portal/wwwroot/appsettings.json`, use that local API address.

In a second terminal at the repository root, start the web app.

```bash
dotnet run --project TODOs.Portal --launch-profile http
```

Open the [local app](http://localhost:4000/) and use the `ApiKey` from your settings to create an account. You can try the API in [Swagger UI](http://localhost:5000/swagger/).

</details>

[blazor-badge]: https://img.shields.io/badge/Blazor-512BD4?style=for-the-badge&logo=blazor&logoColor=white
[aspnet-badge]: https://img.shields.io/badge/ASP.NET%20Core-512BD4?style=for-the-badge&logo=dotnet&logoColor=white
[vercel-badge]: https://img.shields.io/badge/Vercel-151515?style=for-the-badge&logo=vercel&logoColor=white
[tailwind-badge]: https://img.shields.io/badge/Tailwind%20CSS-0A677D?style=for-the-badge&logo=tailwindcss&logoColor=white
[efcore-badge]: https://img.shields.io/badge/EF%20Core-59428B?style=for-the-badge&logo=dotnet&logoColor=white
[render-badge]: https://img.shields.io/badge/Render-35314A?style=for-the-badge&logo=render&logoColor=white
[daisyui-badge]: https://img.shields.io/badge/daisyUI-385D68?style=for-the-badge&logo=daisyui&logoColor=white
[postgres-badge]: https://img.shields.io/badge/PostgreSQL-315C81?style=for-the-badge&logo=postgresql&logoColor=white
[docker-badge]: https://img.shields.io/badge/Docker-176B9D?style=for-the-badge&logo=docker&logoColor=white
