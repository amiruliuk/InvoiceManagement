using System;
using System.Data;
using System.Data.SqlClient;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace InvoiceManagement
{
    public class DataAccess
    {
        private readonly string _connectionString;

        public DataAccess(string connectionString)
        {
            _connectionString = connectionString;
        }

        private SqlConnection GetConnection()
        {
            return new SqlConnection(_connectionString);
        }

        #region Complete Invoice Operations (Master-Detail)

        public int SaveCompleteInvoice(string invoiceNumber, decimal totalAmount, int createdBy, List<InvoiceDetail> details)
        {
            using (SqlConnection conn = GetConnection())
            {
                conn.Open();
                using (SqlTransaction transaction = conn.BeginTransaction())
                {
                    try
                    {
                        // Insert into InvoiceMaster
                        string invoiceQuery = @"INSERT INTO InvoiceMaster (InvoiceNumber, TotalAmount, CreatedBy, CreatedAt) 
                                                VALUES (@InvoiceNumber, @TotalAmount, @CreatedBy, GETDATE());
                                                SELECT SCOPE_IDENTITY();";

                        int invoiceId;
                        using (SqlCommand cmd = new SqlCommand(invoiceQuery, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@InvoiceNumber", invoiceNumber);
                            cmd.Parameters.AddWithValue("@TotalAmount", totalAmount);
                            cmd.Parameters.AddWithValue("@CreatedBy", createdBy);
                            invoiceId = Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        // Insert into InvoiceDetail
                        string detailQuery = @"INSERT INTO InvoiceDetail (InvoiceID, ProductCode, ProductName, Quantity, UnitPrice, LineTotal, Description, CreatedAt) 
                                               VALUES (@InvoiceID, @ProductCode, @ProductName, @Quantity, @UnitPrice, @LineTotal, @Description, GETDATE())";

                        foreach (var detail in details)
                        {
                            using (SqlCommand cmd = new SqlCommand(detailQuery, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@InvoiceID", invoiceId);
                                cmd.Parameters.AddWithValue("@ProductCode", detail.ProductCode);
                                cmd.Parameters.AddWithValue("@ProductName", detail.ProductName);
                                cmd.Parameters.AddWithValue("@Quantity", detail.Quantity);
                                cmd.Parameters.AddWithValue("@UnitPrice", detail.UnitPrice);
                                cmd.Parameters.AddWithValue("@LineTotal", detail.LineTotal);
                                cmd.Parameters.AddWithValue("@Description", string.IsNullOrEmpty(detail.Description) ? (object)DBNull.Value : detail.Description);
                                cmd.ExecuteNonQuery();
                            }
                        }

                        transaction.Commit();
                        return invoiceId;
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        public bool UpdateCompleteInvoice(int invoiceId, string invoiceNumber, decimal totalAmount, List<InvoiceDetail> details)
        {
            using (SqlConnection conn = GetConnection())
            {
                conn.Open();
                using (SqlTransaction transaction = conn.BeginTransaction())
                {
                    try
                    {
                        // Update InvoiceMaster
                        string updateInvoiceQuery = @"UPDATE InvoiceMaster 
                                                      SET InvoiceNumber = @InvoiceNumber, TotalAmount = @TotalAmount
                                                      WHERE InvoiceID = @InvoiceID";

                        using (SqlCommand cmd = new SqlCommand(updateInvoiceQuery, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@InvoiceID", invoiceId);
                            cmd.Parameters.AddWithValue("@InvoiceNumber", invoiceNumber);
                            cmd.Parameters.AddWithValue("@TotalAmount", totalAmount);
                            cmd.ExecuteNonQuery();
                        }

                        // Delete existing details
                        string deleteDetailsQuery = "DELETE FROM InvoiceDetail WHERE InvoiceID = @InvoiceID";
                        using (SqlCommand cmd = new SqlCommand(deleteDetailsQuery, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@InvoiceID", invoiceId);
                            cmd.ExecuteNonQuery();
                        }

                        // Insert new details
                        string insertDetailQuery = @"INSERT INTO InvoiceDetail (InvoiceID, ProductCode, ProductName, Quantity, UnitPrice, LineTotal, Description, CreatedAt) 
                                                     VALUES (@InvoiceID, @ProductCode, @ProductName, @Quantity, @UnitPrice, @LineTotal, @Description, GETDATE())";

                        foreach (var detail in details)
                        {
                            using (SqlCommand cmd = new SqlCommand(insertDetailQuery, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@InvoiceID", invoiceId);
                                cmd.Parameters.AddWithValue("@ProductCode", detail.ProductCode);
                                cmd.Parameters.AddWithValue("@ProductName", detail.ProductName);
                                cmd.Parameters.AddWithValue("@Quantity", detail.Quantity);
                                cmd.Parameters.AddWithValue("@UnitPrice", detail.UnitPrice);
                                cmd.Parameters.AddWithValue("@LineTotal", detail.LineTotal);
                                cmd.Parameters.AddWithValue("@Description", string.IsNullOrEmpty(detail.Description) ? (object)DBNull.Value : detail.Description);
                                cmd.ExecuteNonQuery();
                            }
                        }

                        transaction.Commit();
                        return true;
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        #endregion

        #region Invoice Master Operations

        public DataTable GetAllInvoices()
        {
            string query = @"SELECT i.InvoiceID, i.InvoiceNumber, i.InvoiceDate, i.TotalAmount, 
                                    i.CreatedBy, u.FullName as CreatedByName
                             FROM InvoiceMaster i
                             LEFT JOIN Users u ON i.CreatedBy = u.UserID
                             ORDER BY i.InvoiceDate DESC";

            return ExecuteQuery(query);
        }

        public DataTable GetInvoiceById(int invoiceId)
        {
            string query = @"SELECT i.*, u.FullName as CreatedByName
                             FROM InvoiceMaster i
                             LEFT JOIN Users u ON i.CreatedBy = u.UserID
                             WHERE i.InvoiceID = @InvoiceID";

            SqlParameter[] parameters = { new SqlParameter("@InvoiceID", invoiceId) };
            return ExecuteQuery(query, parameters);
        }

        public int DeleteInvoice(int invoiceId)
        {
            string query = "DELETE FROM InvoiceMaster WHERE InvoiceID = @InvoiceID";
            SqlParameter[] parameters = { new SqlParameter("@InvoiceID", invoiceId) };
            return ExecuteNonQuery(query, parameters);
        }

        #endregion

        #region Invoice Detail Operations

        public DataTable GetInvoiceDetails(int invoiceId)
        {
            string query = "SELECT DetailID, ProductCode, ProductName, Quantity, UnitPrice, LineTotal, Description FROM InvoiceDetail WHERE InvoiceID = @InvoiceID ORDER BY DetailID";
            SqlParameter[] parameters = { new SqlParameter("@InvoiceID", invoiceId) };
            return ExecuteQuery(query, parameters);
        }

        #endregion

        #region User Operations

        public DataTable GetAllUsers()
        {
            string query = "SELECT UserID, Username, FullName, Email, Phone, UserType FROM Users WHERE IsActive = 1";
            return ExecuteQuery(query);
        }

        #endregion

        #region Generic Execute Methods

        private int ExecuteNonQuery(string query, SqlParameter[] parameters = null)
        {
            using (SqlConnection conn = GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    if (parameters != null)
                        cmd.Parameters.AddRange(parameters);
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        private DataTable ExecuteQuery(string query, SqlParameter[] parameters = null)
        {
            using (SqlConnection conn = GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    if (parameters != null)
                        cmd.Parameters.AddRange(parameters);

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        return dt;
                    }
                }
            }
        }

        #endregion

        #region Product Operations

        public DataTable GetAllProducts()
        {
            string query = "SELECT ProductID, ProductCode, ProductName, Category, UnitPrice, StockQuantity, Description FROM Products WHERE IsActive = 1 ORDER BY ProductName";
            return ExecuteQuery(query);
        }

        public DataTable GetProductById(int productId)
        {
            string query = "SELECT ProductID, ProductCode, ProductName, Category, UnitPrice, StockQuantity, Description FROM Products WHERE ProductID = @ProductID AND IsActive = 1";
            SqlParameter[] parameters = { new SqlParameter("@ProductID", productId) };
            return ExecuteQuery(query, parameters);
        }

        //public DataTable GetProductByCode(string productCode)
        //{
        //    string query = "SELECT ProductID, ProductCode, ProductName, Category, UnitPrice, StockQuantity, Description FROM Products WHERE ProductCode = @ProductCode AND IsActive = 1";
        //    SqlParameter[] parameters = { new SqlParameter("@ProductCode", productCode) };
        //    return ExecuteQuery(query, parameters);
        //}

        public DataTable SearchProducts(string searchText)
        {
            string query = @"SELECT ProductID, ProductCode, ProductName, Category, UnitPrice, StockQuantity 
                     FROM Products 
                     WHERE (ProductCode LIKE @Search OR ProductName LIKE @Search) 
                     AND IsActive = 1 
                     ORDER BY ProductName";
            SqlParameter[] parameters = { new SqlParameter("@Search", "%" + searchText + "%") };
            return ExecuteQuery(query, parameters);
        }

        #endregion
        #region Stock Management

        public void UpdateProductStock(string productCode, int quantitySold)
        {
            string query = @"UPDATE Products 
                     SET StockQuantity = StockQuantity - @Quantity,
                         UpdatedAt = GETDATE()
                     WHERE ProductCode = @ProductCode AND StockQuantity >= @Quantity";

            SqlParameter[] parameters = {
        new SqlParameter("@ProductCode", productCode),
        new SqlParameter("@Quantity", quantitySold)
    };

            ExecuteNonQuery(query, parameters);
        }

        public void RestoreProductStock(string productCode, int quantity)
        {
            string query = @"UPDATE Products 
                     SET StockQuantity = StockQuantity + @Quantity,
                         UpdatedAt = GETDATE()
                     WHERE ProductCode = @ProductCode";

            SqlParameter[] parameters = {
        new SqlParameter("@ProductCode", productCode),
        new SqlParameter("@Quantity", quantity)
    };

            ExecuteNonQuery(query, parameters);
        }

        public int GetProductQuantityInInvoice(int invoiceId, string productCode)
        {
            string query = @"SELECT ISNULL(SUM(Quantity), 0) 
                     FROM InvoiceDetail 
                     WHERE InvoiceID = @InvoiceID AND ProductCode = @ProductCode";

            SqlParameter[] parameters = {
        new SqlParameter("@InvoiceID", invoiceId),
        new SqlParameter("@ProductCode", productCode)
    };

            using (SqlConnection conn = GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddRange(parameters);
                    object result = cmd.ExecuteScalar();
                    return result != DBNull.Value ? Convert.ToInt32(result) : 0;
                }
            }
        }

        public DataTable GetProductByCode(string productCode)
        {
            string query = "SELECT * FROM Products WHERE ProductCode = @ProductCode AND IsActive = 1";
            SqlParameter[] parameters = { new SqlParameter("@ProductCode", productCode) };
            return ExecuteQuery(query, parameters);
        }

        #endregion

    }
}