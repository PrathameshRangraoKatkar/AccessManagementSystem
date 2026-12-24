# Access Management System

A beginner-friendly ASP.NET Core 8 Web API assignment using Entity Framework Core, SQL Server and LINQ.

## Requirements

- Visual Studio 2022/2026 or .NET 8 SDK
- SQL Server LocalDB, SQL Server Express or SQL Server
- Internet connection for the first NuGet restore

## Open and run

1. Extract the ZIP.
2. Open `AccessManagementSystem.sln` in Visual Studio.
3. In `appsettings.json`, update `ConnectionStrings:DefaultConnection` if you are not using LocalDB.
4. Open Tools > NuGet Package Manager > Package Manager Console.
5. Set Default project to `AccessManagement.API`.
6. Run:

   ```powershell
   Add-Migration InitialCreate
   Update-Database
   ```

   Alternatively, install `dotnet-ef` and run from the folder containing the `.csproj`:

   ```bash
   dotnet tool install --global dotnet-ef
   dotnet ef migrations add InitialCreate
   dotnet ef database update
   ```

7. Press F5. Swagger should open in the browser.

## Important: add sample users before creating assets

This starter project intentionally does not invent an employee-management or user-registration workflow. Add users to the `Users` table in SQL Server first. Example:

```sql
INSERT INTO Users (FullName, Email)
VALUES
('Rahul Employee', 'rahul@abc.com'),
('Amit Approver', 'amit@abc.com'),
('Sneha Approver', 'sneha@abc.com'),
('IT Admin', 'itadmin@abc.com');
```

Then use the returned IDs in Swagger. Usually these will be 1, 2, 3 and 4 in a new database.

## API endpoints

| Method | URL | Purpose |
|---|---|---|
| POST | `/api/assets` | Create an asset and assign two approvers |
| POST | `/api/access-requests` | Submit an access request |
| GET | `/api/access-requests/pending/{userId}` | List requests waiting for this approver |
| PUT | `/api/access-requests/{requestId}/approve` | Approve a request |
| PUT | `/api/access-requests/{requestId}/reject` | Reject a request |
| GET | `/api/assets/{assetId}/users` | List users with active access to an asset |
| GET | `/api/users/{userId}/assets` | List assets a user can access |

## Sample request bodies

Create asset:

```json
{
  "assetName": "Production Server",
  "assetType": "Server",
  "firstApproverId": 2,
  "secondApproverId": 3
}
```

Request access:

```json
{
  "userId": 1,
  "assetId": 1,
  "reason": "Required for production support"
}
```

Approve:

```json
{
  "approverUserId": 2
}
```

## Design notes and assignment limitations

- Four main tables are used: Users, Assets, AccessRequests and UserAssetAccess.
- The two approver IDs are copied into each access request. If asset approvers change later, existing requests keep their original approval chain.
- Approval is sequential: approver one must approve before approver two.
- The requester cannot approve or reject their own request.
- The same approval step cannot be processed twice.
- Access is recorded only after both approvals.
- The sample uses user IDs in request bodies/routes to make it easy to test in Swagger. This is for assignment/demo purposes only. In a real system, use JWT authentication and read the current user ID from authenticated claims. Do not trust a client-supplied approver ID.
- IT provisioning is represented by recording the access grant in `UserAssetAccess`. Actual server/application provisioning would require a separate integration with the company's identity or asset platform.
- For production use, add database-level safeguards for concurrent duplicate requests and grants, audit history, pagination, structured logging, authorization policies and integration tests.
