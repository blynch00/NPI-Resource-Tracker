# NPI Healthcare Provider Directory

[![Backend Test](https://github.com/blynch00/NPI-Resource-Tracker/actions/workflows/backend-tests.yaml/badge.svg?branch=main)](https://github.com/blynch00/NPI-Resource-Tracker/actions/workflows/backend-tests.yaml)

A full-stack app for looking up healthcare providers and saving them to a personal list. Provider data comes from the public National Provider Identifier (NPI) registry, published by the Centers for Medicare & Medicaid Services (CMS).

A Python pipeline cleans the raw registry file, MySQL stores it, an ASP.NET Core API serves it, and React provides the frontend.

```mermaid
flowchart LR
    A[CMS registry file] --> B[Python pipeline]
    B --> C[Cleaned CSV]
    C --> D[(MySQL)]
    D <--> E[ASP.NET Core API]
    E -.-> F[React frontend]
```

## Tech stack

- **Pipeline:** Python, pandas, SQLAlchemy
- **Database:** MySQL 8.0, Docker
- **Backend:** C#, ASP.NET Core (.NET 10), Entity Framework Core
- **Testing:** xUnit, GitHub Actions
- **Frontend:** React, Vite

## Project structure

```text
NPI-Resource-Tracker/
├── .github/workflows/   # Runs the backend tests on GitHub Actions
├── BackendApi/          # ASP.NET Core API
├── npi-etl/             # Python pipeline that cleans the registry data
├── react-frontend/      # React app
├── sql_db/              # MySQL schema, sample users and Docker setup
├── xUnitTests/          # Backend tests and their test data
├── requirements.txt     # Python packages for the pipeline
└── README.md
```

## API endpoints

| Method | Route | Description |
|---|---|---|
| `GET` | `/providers` | List providers (first 10) |
| `GET` | `/providers/{npi}` | Get one provider by NPI number |
| `GET` | `/saved` | List saved providers (first 10, all users) |
| `GET` | `/saved/{npi}?userId={id}` | Get one of a user's saved providers |
| `POST` | `/saved` | Save a provider for a user |
| `DELETE` | `/saved/{npi}?userId={id}` | Remove a provider from a user's saved list |

With the API running locally, every endpoint can be tested in the browser through Scalar at `https://localhost:7005/scalar`.

> **Note:** Auth0 login has not been implemented yet. Requests temporarily skip that step and include the user's ID directly.

## Running it locally

You need [Docker](https://docs.docker.com/get-docker/) and the [.NET 10 SDK](https://dotnet.microsoft.com/download). Run each command from the top folder of the repository.

### 1. Start the database

```bash
docker compose -f sql_db/docker-compose.yml up -d --build
```

### 2. Connect the API to it

```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=127.0.0.1;Port=3308;Database=npi;User=app;Password=<app password from sql_db/users_test.sql>" --project BackendApi
```

### 3. Run the API

```bash
dotnet run --project BackendApi
```

## Testing

The xUnit tests call the API's controllers against a real MySQL database, covering successful requests as well as missing and duplicate records. Each test's changes are undone when it finishes.

GitHub Actions runs them on every pull request into `main` and again after each merge. It starts a temporary MySQL container, loads `sql_db/npi_schema.sql` and `xUnitTests/test_data.sql`, then runs `dotnet test`.

## Running the data pipeline

This step is optional, since the cleaned data is already in `npi-etl/data/new_npi.csv`. To rebuild it, download the full file from the [CMS NPI files page](https://download.cms.gov/nppes/NPI_Files.html), then run:

```bash
python3 -m venv .venv
source .venv/bin/activate
pip install -r requirements.txt

cd npi-etl
python main.py <path-to-registry-file>.csv data/new_npi.csv
```

The pipeline:

1. Reads the registry file in chunks of 500,000 rows, because it is too large to load at once.
2. Keeps individual providers in Colorado, and drops rows without an NPI number or last name.
3. Picks each provider's primary specialty code.
4. Writes the result to a CSV file, and also to MySQL if `DB_PATH` is set in a `.env` file.
