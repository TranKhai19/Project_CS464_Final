using System;
using System.Data.SqlClient;
using System.Diagnostics;

namespace BookStoreLIB {
    internal class DALUserInfo {

        public int LogIn(string username, string password)
        {
            string connStr = Properties.Settings.Default.Connection;
            Debug.WriteLine($"Using Connection: {connStr}");
            var conn = new SqlConnection(connStr);
            try
            {
                Debug.WriteLine($"Login attempt: Username={username.Trim()}, Password={password.Trim()}");
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                cmd.CommandText = "SELECT UserID FROM dbo.UserData WHERE UserName = @UserName AND Password = @Password"; // Sửa UserId thành UserID (theo schema)
                cmd.Parameters.AddWithValue("@UserName", username.Trim());
                cmd.Parameters.AddWithValue("@Password", password.Trim());
                conn.Open();
                object result = cmd.ExecuteScalar();
                if (result != null && int.TryParse(result.ToString(), out int userId))
                {
                    Debug.WriteLine($"Login successful, UserID: {userId}");
                    return userId;
                }
                else
                {
                    Debug.WriteLine("No matching user found in database.");
                    return -1;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Login error: {ex.ToString()}");
                return -1;
            }
            finally
            {
                if (conn.State == System.Data.ConnectionState.Open)
                {
                    conn.Close();
                }
            }
        }

        public int SignUp(string username, string password, string fullName) {
            var conn = new SqlConnection(Properties.Settings.Default.Connection);
            try {
                SqlCommand checkExsitingUser = new SqlCommand();
                checkExsitingUser.Connection = conn;
                checkExsitingUser.CommandText = "SELECT COUNT(*) FROM UserData WHERE UserName = @UserName";
                checkExsitingUser.Parameters.AddWithValue("@UserName", username);
                conn.Open();

                int userCount = (int)checkExsitingUser.ExecuteScalar();
                if (userCount > 0) {
                    Debug.WriteLine("Username already exists.");
                    return -1;
                }

                SqlCommand maxIdCmd = new SqlCommand("SELECT ISNULL(MAX(UserID), 0) FROM UserData", conn);
                int newUserId = (int)maxIdCmd.ExecuteScalar() + 1;

                SqlCommand addUser = new SqlCommand();
                addUser.Connection = conn;
                addUser.CommandText = "INSERT INTO UserData (UserID, UserName, Password, Type, Manager, FullName) VALUES (@UserID, @UserName, @Password, @Type, @Manager, @FullName)";
                addUser.Parameters.AddWithValue("@UserID", newUserId);
                addUser.Parameters.AddWithValue("@UserName", username);
                addUser.Parameters.AddWithValue("@Password", password);
                addUser.Parameters.AddWithValue("@Type", "CM");
                addUser.Parameters.AddWithValue("@Manager", false);
                addUser.Parameters.AddWithValue("@FullName", fullName);
                addUser.ExecuteNonQuery();

                SqlCommand checkSignUp = new SqlCommand();
                checkSignUp.Connection = conn;
                checkSignUp.CommandText = "SELECT UserId FROM UserData WHERE UserName = @UserName AND Password = @Password";
                checkSignUp.Parameters.AddWithValue("@UserName", username);
                checkSignUp.Parameters.AddWithValue("@Password", password);
                object result = checkSignUp.ExecuteScalar();
                if (result != null && int.TryParse(result.ToString(), out int userId)) {
                    return userId;
                } else {
                    Debug.WriteLine("User not added to database");
                    return -1;
                }
            } catch (Exception ex) {
                Debug.WriteLine(ex.ToString());
                return -1;
            } finally {
                if (conn.State == System.Data.ConnectionState.Open) {
                    conn.Close();
                }
            }
        }

        public bool GetManagerStatus(int userId) {
            using (var conn = new SqlConnection(Properties.Settings.Default.Connection)) {
                string query = "SELECT Manager FROM UserData WHERE UserID = @UserId";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@UserId", userId);

                conn.Open();
                var result = cmd.ExecuteScalar();
                conn.Close();

                return result != null && (bool)result;
            }
        }
    }
}