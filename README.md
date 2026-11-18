# University Explorer Portal

Blazor Web App (.NET 10, Interactive Server render mode) that combines the Countries API and the Universities API (API Mashup) and manages student applications through the Edutots API.

Course: Full Stack Development, Dorset College Dublin (CA2).

## Features

1. Navigation menu with four links: Home, University Explorer, Student Applications and Create Student Application.
2. Home page with the project title, an overview and links to the main pages.
3. University Explorer: the user picks a country from a dropdown, sees the country details card and the list of universities of that country.
4. Live search by university name, filtering while the user types.
5. University details panel with name, country, website and domains.
6. Student Applications list (GET) with an Edit button per row.
7. Create Student Application (POST) with validation and a success message.
8. Edit Student Application (PUT) with the form pre-filled and a redirect to the list after saving.
9. Loading and error messages in every API call.
10. Delete student application (DELETE) with a Confirm and Cancel step. This is an optional distinction feature.

## APIs Used

| API | Base address | Used for |
|---|---|---|
| Countries API (countries.dev) | `https://countries.dev/` | List of countries and country details |
| Universities API (Hipolabs) | `http://universities.hipolabs.com/` | Universities by country (`search?country=`) |
| Edutots Student Application API | `https://edutots.net/api/` | Student applications (GET, POST, PUT, DELETE) |

## Tech Stack

1. .NET 10 SDK
2. Blazor Web App, Interactive Server render mode with prerender disabled
3. Typed `HttpClient` registered in `Program.cs`
4. Data Annotations and `EditForm` for validation
5. Bootstrap (template default)

## How to Run

Requirement: .NET 10 SDK.

```bash
git clone https://github.com/DiegoAlvesOL/UniversityExplorer.git
cd UniversityExplorer
dotnet run --project UniversityExplorer
```

Open the address shown in the terminal (for example `http://localhost:5xxx`).

## Project Structure

```
UniversityExplorer/
├── README.md
├── docs/
│   └── screenshots/
└── UniversityExplorer/
    ├── Program.cs
    ├── Models/
    │   ├── Country.cs
    │   ├── University.cs
    │   └── StudentApplication.cs
    ├── Services/
    │   ├── CountryService.cs
    │   ├── UniversityService.cs
    │   └── StudentApplicationService.cs
    └── Components/
        ├── App.razor
        ├── Routes.razor
        ├── _Imports.razor
        ├── Layout/
        │   ├── MainLayout.razor
        │   └── NavMenu.razor
        ├── Pages/
        │   ├── Home.razor
        │   ├── UniversityExplorerPage.razor
        │   ├── StudentApplications.razor
        │   ├── CreateStudentApplication.razor
        │   └── EditStudentApplication.razor
        └── Shared/
            ├── CountrySelector.razor
            ├── CountryDetails.razor
            ├── UniversityCard.razor
            ├── UniversityDetails.razor
            └── StudentApplicationForm.razor
```

## Application Date: API limitation

The assignment asks for an Application Date in the student applications list (Requirement 7). The Edutots API does not provide this field, so it is not part of the model or of the form. The Application Date column shows "Not available".

How I reached this conclusion:

1. I inspected the JSON returned by the GET endpoint with `curl`. Every record has only: `id`, `studentName`, `email`, `country`, `university`, `course` and `personalStatement`. There is no date field.
2. I looked for API documentation (Swagger) to check whether a date field existed but was undocumented. The documentation address returned 404.
3. I tried to send the date myself in a POST request, using the field name `applicationDate`.
4. The API accepted the request (HTTP 200) and created the record, but the response did not contain `applicationDate`. The field was ignored.
5. I read the record back with a GET request to confirm what was actually stored. The date was not there either.
6. I repeated the test a second time with different data. Same result.

Both tests were made only with my own test records (ids 82 and 83), to avoid changing data from other students on the shared API.

### Test 1 (record id 82, `applicationDate` sent as `2026-11-17`)

```bash
curl -sL -X POST https://edutots.net/api/studentapplication \
  -H "Content-Type: application/json" \
  -d '{"studentName":"Diego Test CA2","email":"diego.test@example.com","country":"Ireland","university":"Dorset","course":"Test","personalStatement":"CA2 API test","applicationDate":"2026-11-17"}' \
  -w "\n%{http_code}\n"
```

Response of the POST (status 200):

```json
{"id":82,"studentName":"Diego Test CA2","email":"diego.test@example.com","country":"Ireland","university":"Dorset","course":"Test","personalStatement":"CA2 API test"}
```

Reading the record back with GET:

```bash
curl -sL https://edutots.net/api/studentapplication | grep -o '{[^{}]*Diego Test CA2[^{}]*}'
```

```json
{"id":82,"studentName":"Diego Test CA2","email":"diego.test@example.com","country":"Ireland","university":"Dorset","course":"Test","personalStatement":"CA2 API test"}
```

### Test 2 (record id 83, `applicationDate` sent as `2026-11-18`)

```bash
curl -sL -X POST https://edutots.net/api/studentapplication \
  -H "Content-Type: application/json" \
  -d '{"studentName": "Diego Alves","email": "diego.test@example.com","country": "Brazil","university": "Dorset","course": "Computer Science","personalStatement": "CA2 API test","applicationDate": "2026-11-18"}' \
  -w "\n%{http_code}\n"
```

Response of the POST (status 200):

```json
{"id":83,"studentName":"Diego Alves","email":"diego.test@example.com","country":"Brazil","university":"Dorset","course":"Computer Science","personalStatement":"CA2 API test"}
```

Reading the record back with GET:

```bash
curl -sL https://edutots.net/api/studentapplication | grep -o '{[^{}]*Diego Alves[^{}]*}'
```

```json
{"id":83,"studentName":"Diego Alves","email":"diego.test@example.com","country":"Brazil","university":"Dorset","course":"Computer Science","personalStatement":"CA2 API test"}
```

In both tests the request body contained `applicationDate`, and in both tests the stored record came back without it.

Decision: since the API does not store or return the date, the application does not invent one. Showing a made-up date would present false data, so the column displays "Not available".

## How I Organized the Task

I split the assignment into cards and phases. Each card has its own Git branch, a pull request merged with "Create a merge commit", and acceptance criteria that I checked before moving on.

Legend: 🟢 implemented, 🔴 not implemented.

### Cards

| Card | Title | Status |
|---|---|---|
| 0.1 | Project setup and GitHub repository | 🟢 |
| 0.2 | Navigation menu and base pages | 🟢 |
| 1.1 | Countries and Universities services | 🟢 |
| 1.2 | Country dropdown (CountrySelector) | 🟢 |
| 1.3 | Country details card (CountryDetails) | 🟢 |
| 1.4 | Universities list (UniversityCard) | 🟢 |
| 1.5 | Search by name | 🟢 |
| 1.6 | University details (UniversityDetails) | 🟢 |
| 2.1 | Student application model and service | 🟢 |
| 2.2 | Student applications list (GET) | 🟢 |
| 2.3 | Create student application (POST) | 🟢 |
| 2.4 | Edit student application (PUT) | 🟢 |
| 4.1 | Final review, loading and error states | 🟢 |
| 4.2 | README with screenshots | 🟢 |
| 4.3 | Delivery on GitHub and Moodle | 🟢 |

### Requirements and where each one is implemented

| Requirement | Description | Card |
|---|---|---|
| Menu | Navigation with 4 links | 🟢 0.2 |
| Home | Title, overview, links | 🟢 0.2 |
| Req 1 | University Explorer (API Mashup) | 🟢 1.1 to 1.4 |
| Req 2 | Countries dropdown | 🟢 1.2 |
| Req 3 | Country details card | 🟢 1.3 |
| Req 4 | Universities list | 🟢 1.4 |
| Req 5 | Search by name with oninput | 🟢 1.5 |
| Req 6 | University details | 🟢 1.6 |
| Req 7 | Applications list (GET) | 🟢 2.2 |
| Req 8 | Create application (POST) | 🟢 2.3 |
| Req 9 | Edit application (PUT) | 🟢 2.4 |
| Req 10 | Validation with Data Annotations | 🟢 2.1 and 2.3 |
| Req 11 | Loading in countries, universities and applications | 🟢 1.2, 1.4, 2.2 |
| Req 12 | API error handling | 🟢 1.2, 1.4, 2.2, 2.3, 2.4 |
| Req 13 | Reusable components | 🟢 1.3, 1.4, 1.6, 2.3 |
| Req 14 | EventCallback | 🟢 1.2, 1.4, 2.3 |

### Phases

| Phase | Goal | Cards | Lessons |
|---|---|---|---|
| 0. Foundation | Project created, on GitHub, with menu and empty pages | 🟢 0.1, 0.2 | 2 |
| 1. API Mashup | Complete University Explorer page | 🟢 1.1 to 1.6 | 6 |
| 2. Student Applications | GET, POST and PUT with a reusable form | 🟢 2.1 to 2.4 | 4 |
| 3. Distinction (optional) | Extra features | 🟢 3.1, 🔴 3.2 to 3.8 | 8 |
| 4. Delivery | Review, README with screenshots and submission | 🟢 4.1 to 4.3 | 3 |

## Distinction Features (optional)

| Card | Feature | Status |
|---|---|---|
| 3.1 | Delete application with confirmation | 🟢 |
| 3.2 | Sort universities by name | 🔴 |
| 3.3 | Favorites with Local Storage | 🔴 |
| 3.4 | Universities pagination | 🔴 |
| 3.5 | Applications statistics dashboard | 🔴 |
| 3.6 | Responsive design review | 🔴 |
| 3.7 | Dark mode | 🔴 |
| 3.8 | bUnit tests | 🔴 |

## Screenshots

### 1. Home Page
![Home Page](docs/screenshots/01-home-page.png)

### 2. University Explorer Page
![University Explorer Page](docs/screenshots/02-university-explorer-page.png)

### 3. Country Selected, Details Displayed
![Country Selected](docs/screenshots/03-country-selected-details.png)

### 4. Universities Loaded for the Selected Country
![Universities Loaded](docs/screenshots/04-universities-loaded.png)

### 5. University Search
![University Search](docs/screenshots/05-university-search.png)

### 6. University Details
![University Details](docs/screenshots/06-university-details.png)

### 7. Student Applications (GET)
![Student Applications](docs/screenshots/07-student-applications-get.png)

### 8. Create Student Application (POST)
![Create Student Application](docs/screenshots/08-create-student-application-post.png)

### 9. Edit Student Application (PUT)
![Edit Student Application](docs/screenshots/09-edit-student-application-put.png)

### 10. Loading State
![Loading State](docs/screenshots/10-loading-state.png)

### 11. Error Handling State
![Error Handling State](docs/screenshots/11-error-state.png)


## Author

Diego Alves de Oliveira - ID: 78952

Full Stack Development, CA2