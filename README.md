# Access Management System

An ASP.NET Core 8 Web API project developed as an assignment to manage access requests for company assets such as laptops, servers and applications.

The system uses a two-level approval process. After both approvers approve a request, an IT user can grant access to the requested asset.

## Technologies Used

- C#
- ASP.NET Core 8 Web API
- Entity Framework Core
- SQL Server
- LINQ
- Repository Pattern
- Service Layer
- Swagger

## Prerequisites

- Visual Studio 2022 or later
- .NET 8 SDK
- SQL Server or SQL Server Express
- Internet connection for NuGet package restore

## Getting Started

1. Clone this repository.
2. Open `AccessManagementSystem.sln` in Visual Studio.
3. Update the database connection string in `appsettings.json`.
4. Open Package Manager Console.
5. Select `AccessManagement.API` as the Default Project.
6. Run the following command to create or update the database using the existing migrations:

   ```powershell
   Update-Database
   ```

   Alternatively, run this command from the folder containing the API `.csproj`:

   ```bash
   dotnet ef database update
   ```

7. Press F5 to run the application.
8. Open Swagger to test the APIs.

## Sample User Data

The project does not include a user registration module. Add sample users directly to the `Users` table before creating assets.

```sql
INSERT INTO Users (FullName, Email, UserType, UserRole)
VALUES
('Rahul Employee', 'rahul@abc.com', 'Employee', 'Employee'),
('Amit Approver', 'amit@abc.com', 'Approver', 'Approver'),
('Sneha Approver', 'sneha@abc.com', 'Approver', 'Approver'),
('IT Admin', 'itadmin@abc.com', 'IT', 'IT');
```

Use the generated user IDs while testing the APIs. In a fresh database, the IDs will normally be 1, 2, 3 and 4.

## API Endpoints

| Method | Endpoint | Description |
|---|---|---|
| POST | `/api/assets` | Create an asset with two approvers |
| POST | `/api/Access-Requests/CreateAssetRequest` | Submit an access request |
| GET | `/api/Access-Requests/GetPendingAssetRequests/{userId}` | Get pending requests for an approver |
| PUT | `/api/Access-Requests/{requestId}/ApproveAssetRequest` | Approve an access request |
| PUT | `/api/Access-Requests/{requestId}/RejectAssetRequest` | Reject an access request |
| PUT | `/api/Access-Requests/{requestId}/GrantAccess` | Grant access through IT |
| GET | `/api/assets/{assetId}/users` | Get users who have access to an asset |
| GET | `/api/users/{userId}/assets` | Get assets accessible by a user |

## Sample API Requests

### Create Asset

```json
{
  "assetName": "Production Server",
  "assetType": "Hardware",
  "firstApproverId": 2,
  "secondApproverId": 3
}
```

### Request Asset Access

```json
{
  "userId": 1,
  "assetId": 1,
  "reason": "Required for production support"
}
```

### Approve Request

```json
{
  "approverUserId": 2
}
```

The second approver must use their own user ID when approving the request.

### Grant Access

```json
{
  "approverUserId": 4
}
```

Only an IT user can grant access after both approvals are completed.

## Approval Workflow

1. An employee submits an access request for an asset.
2. The first approver reviews the request and approves or rejects it.
3. After the first approval, the second approver can review the request.
4. Once both approvers approve, the request status changes to `Approved`.
5. An IT user grants access using the Grant Access API.
6. The granted access is saved in the `UserAssetAccesses` table, and the request status changes to `Granted`.

## Key Features

- Create assets and assign two approvers.
- Submit access requests for assets.
- Two-level sequential approval process.
- Prevent users from approving or rejecting their own requests.
- Prevent the same approval step from being processed more than once.
- Validate approver and IT user roles.
- Grant access only after both approvals.
- View users who have access to an asset.
- View assets accessible by a user.

## Database Structure

The application uses four main tables:

| Table | Purpose |
|---|---|
| Users | Stores employees, approvers and IT users |
| Assets | Stores asset details and assigned approvers |
| AccessRequests | Stores access requests and approval details |
| UserAssetAccesses | Stores granted asset access |

When a request is created, the assigned approver IDs are saved with that request. This means changes to an asset's approvers will not affect existing requests.

## Notes

- User IDs are passed through API requests for testing purposes.
- In a real application, JWT authentication should be used to identify the logged-in user instead of trusting user IDs received from the client.
- IT access granting is currently recorded in the database. Actual provisioning would require integration with the company's identity or asset management system.
- Additional improvements for production could include audit logs, authorization policies, pagination and integration tests.

## Author

Prathamesh Katkar
