using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Configuration;

namespace TechnoSystemsRentalApp.Models
{
    public class DatabaseHelper
    {
        private string connectionString;

        public DatabaseHelper()
        {
            connectionString = ConfigurationManager.ConnectionStrings["TechnoSystemDB"].ConnectionString;
        }

        // Метод для аутентификации пользователя
        public User AuthenticateUser(string login, string password)
        {
            User user = null;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT u.Id, u.FullName, u.RoleId, r.Name as RoleName, 
                           u.Login, u.Password, u.Email, u.Phone, u.RegistrationDate
                    FROM [User] u
                    INNER JOIN Role r ON u.RoleId = r.Id
                    WHERE u.Login = @Login AND u.Password = @Password";

                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Login", login);
                command.Parameters.AddWithValue("@Password", password);

                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    user = new User
                    {
                        Id = (int)reader["Id"],
                        FullName = reader["FullName"].ToString(),
                        RoleId = (int)reader["RoleId"],
                        RoleName = reader["RoleName"].ToString(),
                        Login = reader["Login"].ToString(),
                        Password = reader["Password"].ToString(),
                        Email = reader["Email"]?.ToString(),
                        Phone = reader["Phone"]?.ToString(),
                        RegistrationDate = (DateTime)reader["RegistrationDate"]
                    };
                }

                reader.Close();
            }

            return user;
        }

        // Получение всех тарифов
        public List<Tariff> GetAllTariffs()
        {
            List<Tariff> tariffs = new List<Tariff>();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT t.*, s.Name as ServiceName, s.Category
                    FROM Tarif t
                    INNER JOIN Service s ON t.ServiceId = s.Id
                    WHERE t.IsActive = 1
                    ORDER BY t.Date";

                SqlCommand command = new SqlCommand(query, connection);
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    var tariff = new Tariff
                    {
                        Id = (int)reader["Id"],
                        Name = reader["Name"].ToString(),
                        ServiceId = (int)reader["ServiceId"],
                        ServiceName = reader["ServiceName"].ToString(),
                        Category = reader["Category"].ToString(),
                        MonthCount = (int)reader["MonthCount"],
                        Date = (DateTime)reader["Date"],
                        Price = (decimal)reader["Price"],
                        BasePrice = reader["BasePrice"] != DBNull.Value ? (decimal?)reader["BasePrice"] : null,
                        UserLimit = (int)reader["UserLimit"],
                        FreeLicense = (int)reader["FreeLicense"],
                        Image = reader["Image"]?.ToString(),
                        Description = reader["Description"]?.ToString(),
                        IsActive = (bool)reader["IsActive"]
                    };

                    tariffs.Add(tariff);
                }

                reader.Close();
            }

            return tariffs;
        }

        // Получение всех заявок
        public List<Request> GetAllRequests()
        {
            List<Request> requests = new List<Request>();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT r.*, t.Name as TarifName, u.FullName as UserFullName, 
                           rs.Name as RequestStatusName
                    FROM Request r
                    INNER JOIN Tarif t ON r.TarifId = t.Id
                    INNER JOIN [User] u ON r.UserId = u.Id
                    INNER JOIN RequestStatus rs ON r.RequestStatusId = rs.Id
                    ORDER BY r.CreatedDate DESC";

                SqlCommand command = new SqlCommand(query, connection);
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    var request = new Request
                    {
                        Id = (int)reader["Id"],
                        TarifId = (int)reader["TarifId"],
                        TarifName = reader["TarifName"].ToString(),
                        UserId = (int)reader["UserId"],
                        UserFullName = reader["UserFullName"].ToString(),
                        Date = (DateTime)reader["Date"],
                        RequestStatusId = (int)reader["RequestStatusId"],
                        RequestStatusName = reader["RequestStatusName"].ToString(),
                        LicenseCount = (int)reader["LicenseCount"],
                        FullPrice = (decimal)reader["FullPrice"],
                        Comment = reader["Comment"]?.ToString(),
                        CreatedDate = (DateTime)reader["CreatedDate"],
                        ModifiedDate = (DateTime)reader["ModifiedDate"]
                    };

                    requests.Add(request);
                }

                reader.Close();
            }

            return requests;
        }

        // Поиск заявок
        public List<Request> SearchRequests(string searchTerm)
        {
            List<Request> requests = new List<Request>();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT r.*, t.Name as TarifName, u.FullName as UserFullName, 
                           rs.Name as RequestStatusName
                    FROM Request r
                    INNER JOIN Tarif t ON r.TarifId = t.Id
                    INNER JOIN [User] u ON r.UserId = u.Id
                    INNER JOIN RequestStatus rs ON r.RequestStatusId = rs.Id
                    WHERE u.FullName LIKE @Search OR CAST(r.Id AS NVARCHAR(10)) LIKE @Search
                    ORDER BY r.CreatedDate DESC";

                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Search", $"%{searchTerm}%");
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    var request = new Request
                    {
                        Id = (int)reader["Id"],
                        TarifId = (int)reader["TarifId"],
                        TarifName = reader["TarifName"].ToString(),
                        UserId = (int)reader["UserId"],
                        UserFullName = reader["UserFullName"].ToString(),
                        Date = (DateTime)reader["Date"],
                        RequestStatusId = (int)reader["RequestStatusId"],
                        RequestStatusName = reader["RequestStatusName"].ToString(),
                        LicenseCount = (int)reader["LicenseCount"],
                        FullPrice = (decimal)reader["FullPrice"],
                        Comment = reader["Comment"]?.ToString(),
                        CreatedDate = (DateTime)reader["CreatedDate"],
                        ModifiedDate = (DateTime)reader["ModifiedDate"]
                    };

                    requests.Add(request);
                }

                reader.Close();
            }

            return requests;
        }

        // Обновление статуса заявки
        public bool UpdateRequestStatus(int requestId, int statusId)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = @"
                        UPDATE Request 
                        SET RequestStatusId = @StatusId, 
                            ModifiedDate = GETDATE()
                        WHERE Id = @RequestId";

                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@RequestId", requestId);
                    command.Parameters.AddWithValue("@StatusId", statusId);

                    connection.Open();
                    int rowsAffected = command.ExecuteNonQuery();

                    return rowsAffected > 0;
                }
            }
            catch
            {
                return false;
            }
        }

        // Создание новой заявки
        public bool CreateRequest(Request request)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    // Проверка наличия лицензий
                    string checkQuery = "SELECT FreeLicense FROM Tarif WHERE Id = @TarifId";
                    SqlCommand checkCommand = new SqlCommand(checkQuery, connection);
                    checkCommand.Parameters.AddWithValue("@TarifId", request.TarifId);

                    connection.Open();
                    int freeLicenses = (int)checkCommand.ExecuteScalar();

                    if (freeLicenses < request.LicenseCount)
                    {
                        throw new Exception("Недостаточно свободных лицензий в выбранном тарифе");
                    }

                    // Создание заявки
                    string insertQuery = @"
                        INSERT INTO Request (TarifId, UserId, Date, RequestStatusId, 
                                           LicenseCount, FullPrice, Comment, CreatedDate, ModifiedDate)
                        VALUES (@TarifId, @UserId, @Date, @RequestStatusId, 
                               @LicenseCount, @FullPrice, @Comment, GETDATE(), GETDATE());
                        
                        UPDATE Tarif SET FreeLicense = FreeLicense - @LicenseCount 
                        WHERE Id = @TarifId;
                        
                        SELECT SCOPE_IDENTITY();";

                    SqlCommand insertCommand = new SqlCommand(insertQuery, connection);
                    insertCommand.Parameters.AddWithValue("@TarifId", request.TarifId);
                    insertCommand.Parameters.AddWithValue("@UserId", request.UserId);
                    insertCommand.Parameters.AddWithValue("@Date", request.Date);
                    insertCommand.Parameters.AddWithValue("@RequestStatusId", request.RequestStatusId);
                    insertCommand.Parameters.AddWithValue("@LicenseCount", request.LicenseCount);
                    insertCommand.Parameters.AddWithValue("@FullPrice", request.FullPrice);
                    insertCommand.Parameters.AddWithValue("@Comment", request.Comment ?? string.Empty);

                    int newId = Convert.ToInt32(insertCommand.ExecuteScalar());

                    return newId > 0;
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при создании заявки: {ex.Message}");
            }
        }

        // Получение всех клиентов
        public List<User> GetAllClients()
        {
            List<User> clients = new List<User>();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT Id, FullName, Login, Email, Phone, RegistrationDate
                    FROM [User]
                    WHERE RoleId = 3
                    ORDER BY FullName";

                SqlCommand command = new SqlCommand(query, connection);
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    var client = new User
                    {
                        Id = (int)reader["Id"],
                        FullName = reader["FullName"].ToString(),
                        Login = reader["Login"].ToString(),
                        Email = reader["Email"]?.ToString(),
                        Phone = reader["Phone"]?.ToString(),
                        RegistrationDate = (DateTime)reader["RegistrationDate"]
                    };

                    clients.Add(client);
                }

                reader.Close();
            }

            return clients;
        }

        // Обновление количества лицензий
        public bool UpdateTariffLicenses(int tariffId, int freeLicenses)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = "UPDATE Tarif SET FreeLicense = @FreeLicense WHERE Id = @TariffId";
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@FreeLicense", freeLicenses);
                    command.Parameters.AddWithValue("@TariffId", tariffId);

                    connection.Open();
                    int rowsAffected = command.ExecuteNonQuery();

                    return rowsAffected > 0;
                }
            }
            catch
            {
                return false;
            }
        }
    }
}