# WFC Football Club - Booking Management System

## Project Setup Complete! ?

### Next Steps:

1. **Configure Database Connection**
   - Open ppsettings.json
   - Update the ConnectionStrings:DefaultConnection with your SQL Server details

2. **Configure Application Settings**
   - JWT Secret (minimum 32 characters)
   - Razorpay credentials
   - Email SMTP settings
   - WhatsApp/Twilio settings

3. **Run Database Migrations**
   `ash
   dotnet ef migrations add InitialCreate
   dotnet ef database update
   `

4. **Run the Application**
   `ash
   dotnet run
   `

5. **Access Swagger UI**
   - Navigate to: https://localhost:5001/swagger
   - Test your API endpoints

### Default Admin Credentials
- Username: dmin
- Password: Admin@123

### Project Structure
- Models/Entities - Database entities
- Models/DTOs - Data transfer objects
- Data - DbContext
- Repositories - Data access layer (TO BE CREATED)
- Services - Business logic layer (TO BE CREATED)
- Controllers - API endpoints (TO BE CREATED)
- Utilities - Helper classes
- Middleware - Custom middleware

### TODO:
- [ ] Complete Repository implementations
- [ ] Complete Service implementations
- [ ] Create Controllers
- [ ] Create Background Services
- [ ] Build React Frontend
- [ ] Deploy to production

### Support
For issues or questions, refer to the project documentation.
