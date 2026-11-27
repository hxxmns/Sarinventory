using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Data.SQLite;
using System.Windows.Forms;
using System.Data;
using System.Data.SqlClient;
using static System.ComponentModel.Design.ObjectSelectorEditor;
using System.Diagnostics;
using System.Xml.Linq;

namespace tryulit.CLASSES
{
    internal class Database1
    {
        private static string connectionString;

        // This method checks if the database file exists and initializes it if necessary
        public static void InitializeDatabase()
        {
            string dbFilePath = GetDatabaseFilePath(); // Always retrieves the AppData file path

            // If the database doesn't exist, create it and set up the tables
            if (!File.Exists(dbFilePath))
            {
                CreateDatabaseAndTables(dbFilePath); // Create the database and tables without prompting the user
            }
            else
            {
                connectionString = $"Data Source={dbFilePath};Version=3;"; // Set up the connection string to the existing DB
            }
        }

        // Method to create tables after the database is saved
        private static void CreateDatabaseAndTables(string dbFilePath)
        {
            // Create the database file if it doesn't exist
            if (!File.Exists(dbFilePath))
            {
                File.Create(dbFilePath).Dispose();
            }

            using (var connection = new SQLiteConnection($"Data Source={dbFilePath};Version=3;"))
            {
                connection.Open();

                string createProductsTable = @"
            CREATE TABLE IF NOT EXISTS products (
                name STRING NOT NULL,
                price INTEGER NOT NULL,
                invPrice INTEGER NOT NULL,
                interest INTEGER NOT NULL,
                quantity INTEGER NOT NULL);";

                string createSaleTable = @"
            CREATE TABLE IF NOT EXISTS sale (
                name STRING NOT NULL,
                price INTEGER NOT NULL,
                invPrice INTEGER NOT NULL,
                interest INTEGER NOT NULL,
                quantity INTEGER NOT NULL,
                date DATETIME NOT NULL);";

                string createBalanceTable = @"
            CREATE TABLE IF NOT EXISTS balance (
                revenue INTEGER NOT NULL,
                roi INTEGER NOT NULL,
                profit INTEGER NOT NULL,
                total INTEGER NOT NULL,
                id INTEGER NOT NULL);";

                string createUsersTable = @"
            CREATE TABLE IF NOT EXISTS users (
                username STRING NOT NULL,
                password STRING NOT NULL);";

                string createDebitTable = @"
            CREATE TABLE IF NOT EXISTS debit (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                cname TEXT NOT NULL,
                name TEXT NOT NULL,
                price INTEGER NOT NULL,
                invPrice INTEGER NOT NULL,
                interest INTEGER NOT NULL,
                quantity INTEGER NOT NULL,
                date DATETIME NOT NULL,
                datePay DATETIME NOT NULL,
                datePaid DATETIME,
                status TEXT NOT NULL);";

                using (var command = new SQLiteCommand(connection))
                {
                    command.CommandText = createProductsTable;
                    command.ExecuteNonQuery();

                    command.CommandText = createSaleTable;
                    command.ExecuteNonQuery();

                    command.CommandText = createBalanceTable;
                    command.ExecuteNonQuery();

                    command.CommandText = createUsersTable;
                    command.ExecuteNonQuery();

                    command.CommandText = createDebitTable;
                    command.ExecuteNonQuery();
                }

                MessageBox.Show("Database and tables created successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // Get the path where the database file should be saved (in AppData)
        private static string GetDatabaseFilePath()
        {
            // Get the path to the AppData folder (this is where the database should always be stored)
            string appDataFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "YourAppName");

            // Create the directory if it doesn't exist
            if (!Directory.Exists(appDataFolder))
            {
                Directory.CreateDirectory(appDataFolder);
            }

            // Combine the AppData folder with your database file name
            string dbFilePath = Path.Combine(appDataFolder, "SarInventory.db");

            return dbFilePath; // This ensures the database is always saved/loaded from AppData
        }

        // function to add balance to the accoubt
        public bool AddBalance(int revenue, int roi, int profit, int total)
        {
            using (var connection = new SQLiteConnection(connectionString)) // the connection
            {
                connection.Open();

                // Check if a balance record already exists
                string checkQuery = "SELECT COUNT(*) FROM balance";
                SQLiteCommand checkCommand = new SQLiteCommand(checkQuery, connection);
                int recordCount = Convert.ToInt32(checkCommand.ExecuteScalar());

                if (recordCount > 0)
                {
                    MessageBox.Show("A balance entry already exists. Use the update method instead.", "Entry Exists", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                // Insert a new balance record
                string insertQuery = "INSERT INTO balance (revenue, roi, profit, total, id) VALUES (@revenue, @roi, @profit, @total, 1)";

                using (SQLiteCommand insertCommand = new SQLiteCommand(insertQuery, connection))
                {
                    insertCommand.Parameters.AddWithValue("@revenue", revenue);
                    insertCommand.Parameters.AddWithValue("@roi", roi);
                    insertCommand.Parameters.AddWithValue("@profit", profit);
                    insertCommand.Parameters.AddWithValue("@total", total);
                    //insertCommand.Parameters.AddWithValue("@id", id);

                    return insertCommand.ExecuteNonQuery() == 1;
                }
            }
        }

        // Edit cash balance
        public Boolean EditCashBalance(int revenue, int roi, int profit, int total)
        {
            string query = "UPDATE balance SET revenue = @revenue, roi = @roi, profit = @profit, total = @total WHERE id = 1";

            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();

                using (SQLiteCommand command = new SQLiteCommand(query, connection))
                {
                    // Define parameters for cash balance, interest, and total
                    SQLiteParameter[] parameters = new SQLiteParameter[4];

                    parameters[0] = new SQLiteParameter("@revenue", DbType.Int64);
                    parameters[0].Value = revenue;

                    parameters[1] = new SQLiteParameter("@roi", DbType.Int64);
                    parameters[1].Value = roi;

                    parameters[2] = new SQLiteParameter("@profit", DbType.Int64);
                    parameters[2].Value = profit;

                    parameters[3] = new SQLiteParameter("@total", DbType.Int64);
                    parameters[3].Value = total;

                    // Add parameters to the command
                    command.Parameters.AddRange(parameters);

                    // Execute the query and check for success
                    return command.ExecuteNonQuery() == 1;
                }
            }
        }


        // function to add a product
        public Boolean addProduct(string name, int price, int inv_price, int interest, int quantity)
        {
            string query = "INSERT INTO products (name, price, invPrice, interest, quantity) VALUES (@nm, @pr, @ipr, @int, @qty)";

            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();

                using (SQLiteCommand command = new SQLiteCommand(query, connection))
                {
                    SQLiteParameter[] parameters = new SQLiteParameter[5];

                    parameters[0] = new SQLiteParameter("@nm", DbType.String);
                    parameters[0].Value = name;

                    parameters[1] = new SQLiteParameter("@pr", DbType.Int64);
                    parameters[1].Value = price;

                    parameters[2] = new SQLiteParameter("@ipr", DbType.Int64);
                    parameters[2].Value = inv_price;

                    parameters[3] = new SQLiteParameter("@int", DbType.Int64);
                    parameters[3].Value = interest;

                    parameters[4] = new SQLiteParameter("@qty", DbType.Int64);
                    parameters[4].Value = quantity;

                    command.Parameters.AddRange(parameters);

                    return command.ExecuteNonQuery() == 1;
                }
            }
        }

        // Determine if the product name exists. Because you cannot add a product with the same name
        public Boolean isNameExists(string name)
        {
            string query = "SELECT * FROM products WHERE name = @name";

            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();

                using (SQLiteCommand command = new SQLiteCommand(query, connection))
                {
                    // Define the parameter
                    SQLiteParameter parameter = new SQLiteParameter("@name", DbType.String);
                    parameter.Value = name;

                    command.Parameters.Add(parameter);

                    using (SQLiteDataAdapter adapter = new SQLiteDataAdapter(command))
                    {
                        DataTable table = new DataTable();
                        adapter.Fill(table);

                        // Check if any rows exist
                        return table.Rows.Count > 0;
                    }
                }
            }
        }

        // search product
        public DataTable searchProduct(string name)
        {
            string query;

            // Initialize the query
            query = "SELECT * FROM products WHERE name = @nm";

            // Create an array of SQLiteParameter
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();

                using (SQLiteCommand command = new SQLiteCommand(query, connection))
                {
                    // Define parameters for the query
                    command.Parameters.AddWithValue("@nm", name);

                    // Initialize a DataTable to hold the result
                    DataTable table = new DataTable();

                    // Use SQLiteDataAdapter to fill the DataTable with the result
                    using (SQLiteDataAdapter adapter = new SQLiteDataAdapter(command))
                    {
                        adapter.Fill(table);
                    }

                    return table;
                }
            }
        }

        // create a function to edit the selected product
        public Boolean editProduct(string name, string nName, int price, int inv_price, int interest, int quantity)
        {
            string query = "UPDATE products SET name = @nnm, price = @pr, invPrice = @ipr, interest = @int, quantity = @qty WHERE name = @nm";

            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();

                using (SQLiteCommand command = new SQLiteCommand(query, connection))
                {
                    // Add parameters directly to the command without overwriting
                    command.Parameters.AddWithValue("@nnm", nName);
                    command.Parameters.AddWithValue("@nm", name);
                    command.Parameters.AddWithValue("@pr", price);
                    command.Parameters.AddWithValue("@ipr", inv_price);
                    command.Parameters.AddWithValue("@int", interest);
                    command.Parameters.AddWithValue("@qty", quantity);

                    // Execute the query and return true if exactly one row is affected
                    return command.ExecuteNonQuery() == 1;
                }
            }
        }

        // Create a function to remove the selected product
        public Boolean RemoveProduct(string name)
        {
            string query = "DELETE FROM products WHERE name = @name";

            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();

                using (SQLiteCommand command = new SQLiteCommand(query, connection))
                {
                    // Add the parameter for the product name
                    command.Parameters.AddWithValue("@name", name);

                    // Execute the query and check if at least one row was affected
                    return command.ExecuteNonQuery() > 0;
                }
            }
        }

        // search product list
        public DataTable productList()
        {
            string query = "SELECT * FROM products ORDER BY name";

            // Initialize a new DataTable to hold the result
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();

                using (SQLiteCommand command = new SQLiteCommand(query, connection))
                {
                    // Initialize a DataTable to store the query results
                    DataTable table = new DataTable();

                    // Use SQLiteDataAdapter to fill the DataTable with the results
                    using (SQLiteDataAdapter adapter = new SQLiteDataAdapter(command))
                    {
                        adapter.Fill(table);
                    }

                    return table;
                }
            }
        }

        // function to search product using its name
        public DataTable SearchProductByName(string productName)
        {
            string query = "SELECT * FROM products WHERE name LIKE @productName ORDER BY name";

            // Initialize the SQLite parameters
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();

                using (SQLiteCommand command = new SQLiteCommand(query, connection))
                {
                    // Add the parameter for the query with wildcards for partial matching
                    command.Parameters.AddWithValue("@productName", $"%{productName}%");

                    // Initialize a DataTable to store the result
                    DataTable table = new DataTable();

                    // Use SQLiteDataAdapter to fill the DataTable with the results
                    using (SQLiteDataAdapter adapter = new SQLiteDataAdapter(command))
                    {
                        adapter.Fill(table);
                    }

                    return table;
                }
            }
        }

        // Add sale
        public Boolean AddSale(string name, int price, int inv_price, int interest, int quantity, DateTime date)
        {
            string query = "INSERT INTO sale (name, price, invPrice, interest, quantity, date) VALUES (@nm, @pr, @ipr, @int, @qty, @dt)";

            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();

                using (SQLiteCommand command = new SQLiteCommand(query, connection))
                {
                    // Define parameters
                    SQLiteParameter[] parameters = new SQLiteParameter[6];

                    parameters[0] = new SQLiteParameter("@nm", DbType.String);
                    parameters[0].Value = name;

                    parameters[1] = new SQLiteParameter("@pr", DbType.Int64);
                    parameters[1].Value = price;

                    parameters[2] = new SQLiteParameter("@ipr", DbType.Int64);
                    parameters[2].Value = inv_price;

                    parameters[3] = new SQLiteParameter("@int", DbType.Int64);
                    parameters[3].Value = interest;

                    parameters[4] = new SQLiteParameter("@qty", DbType.Int64);
                    parameters[4].Value = quantity;

                    parameters[5] = new SQLiteParameter("@dt", DbType.DateTime);
                    parameters[5].Value = date;

                    // Add parameters to the command
                    command.Parameters.AddRange(parameters);

                    // Execute the command and return the result
                    return command.ExecuteNonQuery() == 1;
                }
            }
        }

        // if there is an existing balance, add the price, investment price, and interest to the balance.
        // otherwise, make a new balance with the sale as the starting balance.
        public Boolean UpdateBalanceAfterSale(int revenue, int roi, int profit, int total)
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();

                // Check if a balance row exists
                string checkQuery = "SELECT COUNT(*) FROM balance WHERE id = 1";
                using (SQLiteCommand checkCommand = new SQLiteCommand(checkQuery, connection))
                {
                    int count = Convert.ToInt32(checkCommand.ExecuteScalar());

                    if (count == 0)
                    {
                        // Insert a new row if no balance exists
                        string insertQuery = "INSERT INTO balance (revenue, roi, profit, total, id) VALUES (@revenue, @roi, @profit, @total, 1)";
                        using (SQLiteCommand insertCommand = new SQLiteCommand(insertQuery, connection))
                        {
                            insertCommand.Parameters.AddWithValue("@revenue", revenue);
                            insertCommand.Parameters.AddWithValue("@roi", roi);
                            insertCommand.Parameters.AddWithValue("@profit", profit);
                            insertCommand.Parameters.AddWithValue("@total", total);

                            if (insertCommand.ExecuteNonQuery() == 1)
                            {
                                MessageBox.Show("A new balance entry has been created.", "Balance Created", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                return true;
                            }
                            else
                            {
                                return false;
                            }
                        }
                    }
                }

                // Update the existing balance row if it exists
                string updateQuery = "UPDATE balance SET revenue = revenue + @revenue, roi = roi + @roi, profit = profit + @profit, total = total + @total WHERE id = 1";
                using (SQLiteCommand updateCommand = new SQLiteCommand(updateQuery, connection))
                {
                    updateCommand.Parameters.AddWithValue("@revenue", revenue);
                    updateCommand.Parameters.AddWithValue("@roi", roi);
                    updateCommand.Parameters.AddWithValue("@profit", profit);
                    updateCommand.Parameters.AddWithValue("@total", total);

                    return updateCommand.ExecuteNonQuery() == 1;
                }
            }
        }


        // Method to check if the product exists
        public bool CheckProductExists(string name)
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();

                string query = "SELECT COUNT(*) FROM products WHERE name = @name";
                using (SQLiteCommand command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@name", name);
                    int count = Convert.ToInt32(command.ExecuteScalar());
                    return count > 0;
                }
            }
        }


        // Method to check the available quantity of a product
        public int GetAvailableQuantity(string productName)
        {
            string query = "SELECT quantity FROM products WHERE name = @name";

            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();

                using (SQLiteCommand command = new SQLiteCommand(query, connection))
                {
                    // Add the parameter for the product name
                    command.Parameters.AddWithValue("@name", productName);

                    // Execute the query and retrieve the result
                    using (SQLiteDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read()) // Check if a row is returned
                        {
                            return Convert.ToInt32(reader["quantity"]); // Get the quantity value
                        }
                    }
                }
            }

            return 0; // Return 0 if the product is not found or has no quantity
        }


        // minus the quantity after sale
        public Boolean QuantityMinusAmount(string name, int quantityToSubtract)
        {
            // Update query to subtract a specified amount from the quantity
            string query = "UPDATE products SET quantity = quantity - @qtyToSubtract WHERE name = @nm";

            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();

                using (SQLiteCommand command = new SQLiteCommand(query, connection))
                {
                    SQLiteParameter[] parameters = new SQLiteParameter[2];

                    parameters[0] = new SQLiteParameter("@nm", DbType.String);
                    parameters[0].Value = name;

                    parameters[1] = new SQLiteParameter("@qtyToSubtract", DbType.Int64);
                    parameters[1].Value = quantityToSubtract;

                    command.Parameters.AddRange(parameters);

                    // Execute query and return true if one row was updated
                    return command.ExecuteNonQuery() == 1;
                }
            }
        }

        // Get data
        public DataTable Balance()
        {
            string query = "SELECT * FROM balance";

            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();

                using (SQLiteCommand command = new SQLiteCommand(query, connection))
                {
                    using (SQLiteDataAdapter adapter = new SQLiteDataAdapter(command))
                    {
                        DataTable table = new DataTable();
                        adapter.Fill(table);
                        return table;
                    }
                }
            }
        }

        // Sale list
        public DataTable SalesList()
        {
            string query = "SELECT * FROM sale ORDER BY date DESC";

            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();

                using (SQLiteCommand command = new SQLiteCommand(query, connection))
                {
                    using (SQLiteDataAdapter adapter = new SQLiteDataAdapter(command))
                    {
                        DataTable table = new DataTable();
                        adapter.Fill(table);
                        return table;
                    }
                }
            }
        }

        // Retrieve all sales records, ordered by the most recent date
        public DataTable SalesListAll()
        {
            string query = "SELECT * FROM sale ORDER BY date DESC";
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                using (SQLiteCommand command = new SQLiteCommand(query, connection))
                {
                    using (SQLiteDataAdapter adapter = new SQLiteDataAdapter(command))
                    {
                        DataTable table = new DataTable();
                        adapter.Fill(table);
                        return table;
                    }
                }
            }
        }

        // sum up all sales and display to designated textboxes
        public (decimal TotalRevenue, decimal TotalROI, decimal TotalProfit) GetTotalSalesSummary()
        {
            string query = @"
            SELECT 
            SUM(price) AS TotalRevenue, 
            SUM(invPrice) AS TotalROI, 
            SUM(interest) AS TotalProfit 
            FROM sale";

            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                using (SQLiteCommand command = new SQLiteCommand(query, connection))
                {
                    using (SQLiteDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            decimal revenue = reader["TotalRevenue"] != DBNull.Value ? Convert.ToDecimal(reader["TotalRevenue"]) : 0;
                            decimal roi = reader["TotalROI"] != DBNull.Value ? Convert.ToDecimal(reader["TotalROI"]) : 0;
                            decimal profit = reader["TotalProfit"] != DBNull.Value ? Convert.ToDecimal(reader["TotalProfit"]) : 0;
                            return (revenue, roi, profit);
                        }
                    }
                }
            }
            return (0, 0, 0); // Default return values if no data found
        }

        // Retrieve the daily sales data
        public DataTable GetDailySales(DateTime selectedDate)
        {
            string query = "SELECT * FROM sale WHERE strftime('%Y-%m-%d', date) = strftime('%Y-%m-%d', @selectedDate) ORDER BY date DESC";
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                using (SQLiteCommand command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@selectedDate", selectedDate.ToString("yyyy-MM-dd"));
                    using (SQLiteDataAdapter adapter = new SQLiteDataAdapter(command))
                    {
                        DataTable table = new DataTable();
                        adapter.Fill(table);
                        return table;
                    }
                }
            }
        }

        // sum up all sales daily as the date selected and display to designated textboxes
        public (decimal Revenue, decimal ROI, decimal Profit) GetDailySalesSummary(DateTime selectedDate)
        {
            string summaryQuery = @"SELECT 
                                    IFNULL(SUM(price), 0) AS TotalRevenue,
                                    IFNULL(SUM(invPrice), 0) AS TotalROI,
                                    IFNULL(SUM(interest), 0) AS TotalProfit
                                    FROM sale
                                    WHERE strftime('%Y-%m-%d', date) = strftime('%Y-%m-%d', @selectedDate)";
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                using (SQLiteCommand command = new SQLiteCommand(summaryQuery, connection))
                {
                    command.Parameters.AddWithValue("@selectedDate", selectedDate.ToString("yyyy-MM-dd"));
                    using (SQLiteDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            decimal revenue = reader.GetDecimal(reader.GetOrdinal("TotalRevenue"));
                            decimal roi = reader.GetDecimal(reader.GetOrdinal("TotalROI"));
                            decimal profit = reader.GetDecimal(reader.GetOrdinal("TotalProfit"));
                            return (revenue, roi, profit);
                        }
                        else
                        {
                            return (0, 0, 0);
                        }
                    }
                }
            }
        }

        // get weekly sales as the selected date
        public DataTable GetWeeklySales(DateTime selectedDate)
        {
            string query = "SELECT * FROM sale WHERE strftime('%Y-%W', date) = strftime('%Y-%W', @selectedDate) ORDER BY date DESC";
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                using (SQLiteCommand command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@selectedDate", selectedDate.ToString("yyyy-MM-dd"));
                    using (SQLiteDataAdapter adapter = new SQLiteDataAdapter(command))
                    {
                        DataTable table = new DataTable();
                        adapter.Fill(table);
                        return table;
                    }
                }
            }
        }

        // sum up all sales weekly as the date selected and display to designated textboxes
        public (decimal Revenue, decimal ROI, decimal Profit) GetWeeklySalesSummary(DateTime selectedDate)
        {
            string query = @"
                SELECT 
                SUM(price) AS TotalRevenue, 
                SUM(invPrice) AS TotalROI, 
                SUM(interest) AS TotalProfit 
                FROM sale 
                WHERE strftime('%Y-%W', date) = strftime('%Y-%W', @selectedDate)";

            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                using (SQLiteCommand command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@selectedDate", selectedDate.ToString("yyyy-MM-dd"));
                    using (SQLiteDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            decimal revenue = reader["TotalRevenue"] != DBNull.Value ? Convert.ToDecimal(reader["TotalRevenue"]) : 0;
                            decimal roi = reader["TotalROI"] != DBNull.Value ? Convert.ToDecimal(reader["TotalROI"]) : 0;
                            decimal profit = reader["TotalProfit"] != DBNull.Value ? Convert.ToDecimal(reader["TotalProfit"]) : 0;
                            return (revenue, roi, profit);
                        }
                    }
                }
            }
            return (0, 0, 0); // Default return values if no rows are found
        }

        // Retrieve sales records for the same month and year as the selected date
        public DataTable SalesListMonthly(DateTime selectedDate)
        {
            string query = "SELECT * FROM sale WHERE strftime('%m', date) = strftime('%m', @selectedDate) AND strftime('%Y', date) = strftime('%Y', @selectedDate) ORDER BY date DESC";
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                using (SQLiteCommand command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@selectedDate", selectedDate);
                    using (SQLiteDataAdapter adapter = new SQLiteDataAdapter(command))
                    {
                        DataTable table = new DataTable();
                        adapter.Fill(table);
                        return table;
                    }
                }
            }
        }

        // sum up all sales monthly as the date selected and display to designated textboxes
        public (decimal Revenue, decimal ROI, decimal Profit) GetMonthlySalesSummary(DateTime selectedDate)
        {
            string query = @"
            SELECT 
            SUM(price) AS TotalRevenue, 
            SUM(invPrice) AS TotalROI, 
            SUM(interest) AS TotalProfit 
            FROM sale 
            WHERE strftime('%Y-%m', date) = strftime('%Y-%m', @selectedDate)";

            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                using (SQLiteCommand command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@selectedDate", selectedDate.ToString("yyyy-MM-dd"));
                    using (SQLiteDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            decimal revenue = reader["TotalRevenue"] != DBNull.Value ? Convert.ToDecimal(reader["TotalRevenue"]) : 0;
                            decimal roi = reader["TotalROI"] != DBNull.Value ? Convert.ToDecimal(reader["TotalROI"]) : 0;
                            decimal profit = reader["TotalProfit"] != DBNull.Value ? Convert.ToDecimal(reader["TotalProfit"]) : 0;
                            return (revenue, roi, profit);
                        }
                    }
                }
            }
            return (0, 0, 0); // Default return values if no rows are found
        }


        // Retrieve sales records for the same year as the selected date
        public DataTable SalesListYearly(DateTime selectedDate)
        {
            string query = "SELECT * FROM sale WHERE strftime('%Y', date) = strftime('%Y', @selectedDate) ORDER BY date DESC";
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                using (SQLiteCommand command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@selectedDate", selectedDate);
                    using (SQLiteDataAdapter adapter = new SQLiteDataAdapter(command))
                    {
                        DataTable table = new DataTable();
                        adapter.Fill(table);
                        return table;
                    }
                }
            }
        }

        // sum up all sales yearly as the date selected and display to designated textboxes
        public (decimal Revenue, decimal ROI, decimal Profit) GetYearlySalesSummary(DateTime selectedDate)
        {
            string query = @"
            SELECT 
            SUM(price) AS TotalRevenue, 
            SUM(invPrice) AS TotalROI, 
            SUM(interest) AS TotalProfit 
            FROM sale 
            WHERE strftime('%Y', date) = strftime('%Y', @selectedDate)";

            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                using (SQLiteCommand command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@selectedDate", selectedDate.ToString("yyyy-MM-dd"));
                    using (SQLiteDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            decimal revenue = reader["TotalRevenue"] != DBNull.Value ? Convert.ToDecimal(reader["TotalRevenue"]) : 0;
                            decimal roi = reader["TotalROI"] != DBNull.Value ? Convert.ToDecimal(reader["TotalROI"]) : 0;
                            decimal profit = reader["TotalProfit"] != DBNull.Value ? Convert.ToDecimal(reader["TotalProfit"]) : 0;
                            return (revenue, roi, profit);
                        }
                    }
                }
            }
            return (0, 0, 0); // Default return values if no rows are found
        }

        // Add debit
        public Boolean AddDebit(string cname, string name, int price, int inv_price, int interest, int quantity, DateTime date, DateTime datep, string status)
        {
            string query = "INSERT INTO debit (cname, name, price, invPrice, interest, quantity, date, datePay, status) VALUES (@cnm, @nm, @pr, @ipr, @int, @qty, @dt, @dtp, @stt)";

            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();

                using (SQLiteCommand command = new SQLiteCommand(query, connection))
                {
                    // Define parameters
                    SQLiteParameter[] parameters = new SQLiteParameter[9];

                    parameters[0] = new SQLiteParameter("@cnm", DbType.String);
                    parameters[0].Value = cname;

                    parameters[1] = new SQLiteParameter("@nm", DbType.String);
                    parameters[1].Value = name;

                    parameters[2] = new SQLiteParameter("@pr", DbType.Int64);
                    parameters[2].Value = price;

                    parameters[3] = new SQLiteParameter("@ipr", DbType.Int64);
                    parameters[3].Value = inv_price;

                    parameters[4] = new SQLiteParameter("@int", DbType.Int64);
                    parameters[4].Value = interest;

                    parameters[5] = new SQLiteParameter("@qty", DbType.Int64);
                    parameters[5].Value = quantity;

                    parameters[6] = new SQLiteParameter("@dt", DbType.DateTime);
                    parameters[6].Value = date;

                    parameters[7] = new SQLiteParameter("@dtp", DbType.DateTime);
                    parameters[7].Value = datep;

                    parameters[8] = new SQLiteParameter("@stt", DbType.String);
                    parameters[8].Value = status;

                    // Add parameters to the command
                    command.Parameters.AddRange(parameters);

                    // Execute the command and return the result
                    return command.ExecuteNonQuery() == 1;
                }
            }
        }

        // Add debit
        public Boolean PayDebit(int id, string cname, string name, int price, int inv_price, int interest, int quantity, DateTime date, DateTime datep, DateTime datePaid, string status)
        {
            string query = "UPDATE debit SET cname = @cnm, name = @nm, price = @pr, invPrice = @ipr, interest = @int, quantity = @qty, date = @dt, datePay = @dtp, datePaid = @dtpd, status = @stt WHERE id = @id";

            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();

                using (SQLiteCommand command = new SQLiteCommand(query, connection))
                {
                    // Define parameters
                    SQLiteParameter[] parameters = new SQLiteParameter[11];

                    parameters[0] = new SQLiteParameter("@cnm", DbType.String);
                    parameters[0].Value = cname;

                    parameters[1] = new SQLiteParameter("@nm", DbType.String);
                    parameters[1].Value = name;

                    parameters[2] = new SQLiteParameter("@pr", DbType.Int64);
                    parameters[2].Value = price;

                    parameters[3] = new SQLiteParameter("@ipr", DbType.Int64);
                    parameters[3].Value = inv_price;

                    parameters[4] = new SQLiteParameter("@int", DbType.Int64);
                    parameters[4].Value = interest;

                    parameters[5] = new SQLiteParameter("@qty", DbType.Int64);
                    parameters[5].Value = quantity;

                    parameters[6] = new SQLiteParameter("@dt", DbType.DateTime);
                    parameters[6].Value = date;

                    parameters[7] = new SQLiteParameter("@dtp", DbType.DateTime);
                    parameters[7].Value = datep;

                    parameters[8] = new SQLiteParameter("@dtpd", DbType.DateTime);
                    parameters[8].Value = datePaid;

                    parameters[9] = new SQLiteParameter("@stt", DbType.String);
                    parameters[9].Value = status;

                    parameters[10] = new SQLiteParameter("@id", DbType.Int64);
                    parameters[10].Value = id;

                    // Add parameters to the command
                    command.Parameters.AddRange(parameters);

                    // Execute the command and return the result
                    return command.ExecuteNonQuery() == 1;
                }
            }
        }

        // Retrieve all sales records, ordered by the most recent date
        public DataTable DebitList()
        {
            string query = "SELECT * FROM debit ORDER BY id DESC";
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                using (SQLiteCommand command = new SQLiteCommand(query, connection))
                {
                    using (SQLiteDataAdapter adapter = new SQLiteDataAdapter(command))
                    {
                        DataTable table = new DataTable();
                        adapter.Fill(table);
                        return table;
                    }
                }
            }
        }

        // function to search debit from button and display the datas to textboxes
        public DataTable searchDebit(string id)
        {
            string query;

            // Initialize the query
            query = "SELECT * FROM debit WHERE status == 'Debitted' AND id = @id";

            // Create an array of SQLiteParameter
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();

                using (SQLiteCommand command = new SQLiteCommand(query, connection))
                {
                    // Define parameters for the query
                    command.Parameters.AddWithValue("@id", id);

                    // Initialize a DataTable to hold the result
                    DataTable table = new DataTable();

                    // Use SQLiteDataAdapter to fill the DataTable with the result
                    using (SQLiteDataAdapter adapter = new SQLiteDataAdapter(command))
                    {
                        adapter.Fill(table);
                    }

                    return table;
                }
            }
        }

        // Function to search debit using its ID
        public DataTable SearchDebitByID(int id)
        {
            string query = "SELECT * FROM debit WHERE status != 'Paid' AND id = @id";
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                using (SQLiteCommand command = new SQLiteCommand(query, connection))
                {
                    // Add the parameter with its value
                    command.Parameters.AddWithValue("@id", id);

                    using (SQLiteDataAdapter adapter = new SQLiteDataAdapter(command))
                    {
                        DataTable table = new DataTable();
                        adapter.Fill(table);
                        return table;
                    }
                }
            }
        }

        // Search debit list using textbox function
        public DataTable SearchDebitByName(string cName)
        {
            string query = "SELECT * FROM debit WHERE cname LIKE @cName ORDER BY id DESC";

            // Initialize the SQLite parameters
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();

                using (SQLiteCommand command = new SQLiteCommand(query, connection))
                {
                    // Add the parameter for the query with wildcards for partial matching
                    command.Parameters.AddWithValue("@cName", $"%{cName}%");

                    // Initialize a DataTable to store the result
                    DataTable table = new DataTable();

                    // Use SQLiteDataAdapter to fill the DataTable with the results
                    using (SQLiteDataAdapter adapter = new SQLiteDataAdapter(command))
                    {
                        adapter.Fill(table);
                    }

                    return table;
                }
            }
        }

        // function to select all not paid and yet due debits
        public DataTable DueDebitList()
        {
            string query = "SELECT * FROM debit WHERE date(datePay) <= DATE('now') AND status == 'Debitted' ORDER BY id DESC";
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                using (SQLiteCommand command = new SQLiteCommand(query, connection))
                {
                    using (SQLiteDataAdapter adapter = new SQLiteDataAdapter(command))
                    {
                        DataTable table = new DataTable();
                        adapter.Fill(table);
                        return table;
                    }
                }
            }
        }

        // function to select all late paid debits
        public DataTable PaidLateDebitList()
        {
            string query = "SELECT * FROM debit WHERE date(datePaid) >= date(datePay) AND status == 'Paid' ORDER BY id DESC";
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                using (SQLiteCommand command = new SQLiteCommand(query, connection))
                {
                    using (SQLiteDataAdapter adapter = new SQLiteDataAdapter(command))
                    {
                        DataTable table = new DataTable();
                        adapter.Fill(table);
                        return table;
                    }
                }
            }
        }

        // function to select all not payed debits
        public DataTable NotPayedDebitList()
        {
            string query = "SELECT * FROM debit WHERE status == 'Debitted' ORDER BY id DESC";
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                using (SQLiteCommand command = new SQLiteCommand(query, connection))
                {
                    using (SQLiteDataAdapter adapter = new SQLiteDataAdapter(command))
                    {
                        DataTable table = new DataTable();
                        adapter.Fill(table);
                        return table;
                    }
                }
            }
        }

        // function to select all not payed debits
        public DataTable PayedDebitList()
        {
            string query = "SELECT * FROM debit WHERE status == 'Paid' ORDER BY id DESC";
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                using (SQLiteCommand command = new SQLiteCommand(query, connection))
                {
                    using (SQLiteDataAdapter adapter = new SQLiteDataAdapter(command))
                    {
                        DataTable table = new DataTable();
                        adapter.Fill(table);
                        return table;
                    }
                }
            }
        }

        // login
        public DataTable login(string pin)
        {
            string query = "SELECT * FROM users WHERE password = @pass";
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                using (SQLiteCommand command = new SQLiteCommand(query, connection))
                {
                    // Add the parameter with its value
                    command.Parameters.AddWithValue("@pass", pin);

                    using (SQLiteDataAdapter adapter = new SQLiteDataAdapter(command))
                    {
                        DataTable table = new DataTable();
                        adapter.Fill(table);
                        return table;
                    }
                }
            }
        }

        // function to add balance to the accoubt
        public bool createPin(string username, string password)
        {
            using (var connection = new SQLiteConnection(connectionString)) // the connection
            {
                connection.Open();

                // Check if a balance record already exists
                string checkQuery = "SELECT COUNT(*) FROM users";
                SQLiteCommand checkCommand = new SQLiteCommand(checkQuery, connection);
                int recordCount = Convert.ToInt32(checkCommand.ExecuteScalar());

                if (recordCount > 0)
                {
                    MessageBox.Show("A PIN entry already exists. Forgot my PIN instear.", "Entry Exists", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                // Insert a new balance record
                string insertQuery = "INSERT INTO users (username, password) VALUES (@user, @pass)";

                using (SQLiteCommand insertCommand = new SQLiteCommand(insertQuery, connection))
                {
                    insertCommand.Parameters.AddWithValue("@user", username);
                    insertCommand.Parameters.AddWithValue("@pass", password);

                    return insertCommand.ExecuteNonQuery() == 1;
                }
            }
        }

        // apply to edit PIN with username
        public DataTable editPINwithUser(string user)
        {
            string query = "SELECT * FROM users WHERE username = @user";
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                using (SQLiteCommand command = new SQLiteCommand(query, connection))
                {
                    // Add the parameter with its value
                    command.Parameters.AddWithValue("@user", user);

                    using (SQLiteDataAdapter adapter = new SQLiteDataAdapter(command))
                    {
                        DataTable table = new DataTable();
                        adapter.Fill(table);
                        return table;
                    }
                }
            }
        }

        // edit pin
        public Boolean UpdatePin(string pin)
        {
            string query = "UPDATE users SET password = @pass";

            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();

                using (SQLiteCommand command = new SQLiteCommand(query, connection))
                {
                    // Define parameters
                    SQLiteParameter[] parameters = new SQLiteParameter[1];

                    parameters[0] = new SQLiteParameter("@pass", DbType.String);
                    parameters[0].Value = pin;

                    // Add parameters to the command
                    command.Parameters.AddRange(parameters);

                    // Execute the command and return the result
                    return command.ExecuteNonQuery() == 1;
                }
            }
        }

        // function to select all not payed debits
        public DataTable checkPin()
        {
            string query = "SELECT * FROM users";
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                using (SQLiteCommand command = new SQLiteCommand(query, connection))
                {
                    using (SQLiteDataAdapter adapter = new SQLiteDataAdapter(command))
                    {
                        DataTable table = new DataTable();
                        adapter.Fill(table);
                        return table;
                    }
                }
            }
        }
    }
}
