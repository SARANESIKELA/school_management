# Database Setup and Issue Resolution

## Problem
The error `Table 'railway.users' doesn't exist` occurs because the MySQL database on Railway doesn't have the required `users` table.

## Solution Implemented

### 1. Created Database Schema File
**File:** `Data/schema.sql`
- Contains the SQL to create the `users` table
- Includes indexes for performance
- Uses UTF8MB4 character set for proper Unicode support

### 2. Created Database Initializer Service
**File:** `Services/DatabaseInitializer.cs`
- Automatically creates the `users` table on application startup
- Runs the schema creation using `CREATE TABLE IF NOT EXISTS`
- Logs the initialization process

### 3. Updated Program.cs
- Registered `DatabaseInitializer` as a service
- Added initialization code that runs on startup
- Creates the table automatically before the app starts accepting requests

### 4. Updated appsettings.json
- Added placeholder for production connection string
- **YOU NEED TO UPDATE THIS** with your actual Railway MySQL credentials

## Steps to Deploy

### Option 1: Using Railway Environment Variables (Recommended)
Instead of hardcoding the connection string in appsettings.json, use Railway's environment variables:

1. Go to your Railway project dashboard
2. Navigate to Variables tab
3. Add a new variable:
   - **Name:** `ConnectionStrings__DefaultConnection`
   - **Value:** Your MySQL connection string from Railway (usually provided in the MySQL service variables)
   
   The connection string format should be:
   ```
   Server=YOUR_HOST;Port=YOUR_PORT;Database=railway;User ID=YOUR_USER;Password=YOUR_PASSWORD;SSL Mode=Required;
   ```

### Option 2: Update appsettings.json
Update the `appsettings.json` file with your Railway MySQL connection details:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_RAILWAY_HOST;Port=YOUR_PORT;Database=railway;User ID=YOUR_USER;Password=YOUR_PASSWORD;SSL Mode=Required;"
  }
}
```

**Important:** Get your connection details from Railway:
- Go to your MySQL service in Railway
- Copy the connection string variables
- Database name should be `railway` (as shown in your error)

## What Changed

### Files Created:
1. `Data/schema.sql` - Database schema definition
2. `Services/DatabaseInitializer.cs` - Auto-initialization service
3. `DATABASE_SETUP.md` - This documentation file

### Files Modified:
1. `Program.cs` - Added database initialization on startup
2. `appsettings.json` - Added connection string placeholder

## Testing After Deployment

1. Deploy your updated code to Railway
2. Check the application logs in Railway dashboard
3. You should see: "Database schema initialized successfully."
4. Test the registration endpoint again:

```bash
POST https://schoolmanagement-production-9b30bc4c.up.railway.app/api/auth/register
Content-Type: application/json

{
  "username": "SaranShane",
  "password": "Saran@123",
  "userType": "Student"
}
```

Expected response:
```json
{
  "message": "User registered successfully."
}
```

## Users Table Schema

The `users` table will have:
- `id` - Auto-incrementing primary key
- `username` - Unique, required (max 100 chars)
- `password_hash` - BCrypt hashed password (max 255 chars)
- `user_type` - ENUM: 'Admin', 'Teacher', or 'Student'
- `created_at` - Timestamp when user was created
- `updated_at` - Timestamp when user was last updated
- Indexes on `username` and `user_type` for query performance

## Troubleshooting

If you still get errors after deployment:

1. **Check Railway Logs:**
   - Look for "Database schema initialized successfully"
   - If you see connection errors, verify your connection string

2. **Verify Connection String:**
   - Ensure the database name is `railway` (not `schoolmanagementsystem`)
   - Check that SSL Mode is included
   - Verify host, port, user, and password from Railway

3. **Manual Table Creation:**
   If automatic creation fails, you can manually run the SQL:
   - Connect to your Railway MySQL database
   - Run the SQL from `Data/schema.sql`

## Security Notes

- Never commit connection strings with real credentials to Git
- Use Railway environment variables for sensitive data
- Keep `appsettings.Development.json` in `.gitignore`
- The production `appsettings.json` should only have placeholders
