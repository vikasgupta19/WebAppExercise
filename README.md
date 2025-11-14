# WebAppExercise

## Setup Instructions

### Backend (NotesApi)
1. Navigate to `Backend/NotesApi`.
2. Add your SQL Server connection string in `appsettings.json`:
	```json
	"ConnectionStrings": {
	  "DefaultConnection": "Server=YOUR_SERVER;Database=NotesDb;Trusted_Connection=True;MultipleActiveResultSets=true"
	}
	```
3. Run EF Core migrations:
	- Initialize: `dotnet ef migrations add InitialCreate`
	- Update DB: `dotnet ef database update`
4. Start backend API: `dotnet run`

### UI (NotesMvc)
1. Navigate to `UI/NotesMvc`.
2. Update API base URL in UI if needed.
3. Start frontend: `dotnet run`
