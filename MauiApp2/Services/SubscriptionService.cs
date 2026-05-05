using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using MauiApp2.Models;
using MauiApp2.Components.Database;

namespace MauiApp2.Services
{
    public interface ISubscriptionService
    {
        Task<List<Subscription>> GetAllSubscriptionsAsync();
        Task<List<Subscription>> GetTenantSubscriptionsAsync(int tenantId);
        Task<decimal> GetTotalRevenueAsync();
        Task<bool> AddSubscriptionAsync(Subscription sub);
        Task InitializeTableAsync(); // For demo purposes to ensure table exists
    }

    public class SubscriptionService : ISubscriptionService
    {
        public async Task InitializeTableAsync()
        {
            try
            {
                using var connection = db.GetConnection();
                await connection.OpenAsync();
                
                var cmd = new SqlCommand(@"
                    IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='tbl_subscriptions' and xtype='U')
                    CREATE TABLE tbl_subscriptions (
                        Id INT PRIMARY KEY IDENTITY(1,1),
                        TenantId INT NOT NULL,
                        TenantName NVARCHAR(100),
                        PlanName NVARCHAR(50),
                        Amount DECIMAL(18,2),
                        StartDate DATETIME,
                        EndDate DATETIME,
                        Status NVARCHAR(20),
                        PaymentDate DATETIME
                    )", connection);
                await cmd.ExecuteNonQueryAsync();
            }
            catch { /* Ignore if it fails */ }
        }

        public async Task<List<Subscription>> GetAllSubscriptionsAsync()
        {
            var list = new List<Subscription>();
            try
            {
                using var connection = db.GetConnection();
                await connection.OpenAsync();
                var cmd = new SqlCommand("SELECT Id, TenantId, TenantName, PlanName, Amount, StartDate, EndDate, Status, PaymentDate FROM tbl_subscriptions ORDER BY PaymentDate DESC", connection);
                using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    list.Add(new Subscription
                    {
                        Id = reader.GetInt32(0),
                        TenantId = reader.GetInt32(1),
                        TenantName = reader.GetString(2),
                        PlanName = reader.GetString(3),
                        Amount = reader.GetDecimal(4),
                        StartDate = reader.GetDateTime(5),
                        EndDate = reader.GetDateTime(6),
                        Status = reader.GetString(7),
                        PaymentDate = reader.GetDateTime(8)
                    });
                }
            }
            catch { }
            return list;
        }

        public async Task<List<Subscription>> GetTenantSubscriptionsAsync(int tenantId)
        {
            var list = new List<Subscription>();
            try
            {
                using var connection = db.GetConnection();
                await connection.OpenAsync();
                var cmd = new SqlCommand("SELECT Id, TenantId, TenantName, PlanName, Amount, StartDate, EndDate, Status, PaymentDate FROM tbl_subscriptions WHERE TenantId = @TenantId ORDER BY PaymentDate DESC", connection);
                cmd.Parameters.AddWithValue("@TenantId", tenantId);
                using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    list.Add(new Subscription
                    {
                        Id = reader.GetInt32(0),
                        TenantId = reader.GetInt32(1),
                        TenantName = reader.GetString(2),
                        PlanName = reader.GetString(3),
                        Amount = reader.GetDecimal(4),
                        StartDate = reader.GetDateTime(5),
                        EndDate = reader.GetDateTime(6),
                        Status = reader.GetString(7),
                        PaymentDate = reader.GetDateTime(8)
                    });
                }
            }
            catch { }
            return list;
        }

        public async Task<decimal> GetTotalRevenueAsync()
        {
            try
            {
                using var connection = db.GetConnection();
                await connection.OpenAsync();
                var cmd = new SqlCommand("SELECT ISNULL(SUM(Amount), 0) FROM tbl_subscriptions WHERE Status = 'Active' OR Status = 'Paid'", connection);
                return (decimal)await cmd.ExecuteScalarAsync();
            }
            catch { return 0; }
        }

        public async Task<bool> AddSubscriptionAsync(Subscription sub)
        {
            try
            {
                using var connection = db.GetConnection();
                await connection.OpenAsync();
                var cmd = new SqlCommand(@"
                    INSERT INTO tbl_subscriptions (TenantId, TenantName, PlanName, Amount, StartDate, EndDate, Status, PaymentDate)
                    VALUES (@TenantId, @TenantName, @PlanName, @Amount, @StartDate, @EndDate, @Status, @PaymentDate)", connection);
                
                cmd.Parameters.AddWithValue("@TenantId", sub.TenantId);
                cmd.Parameters.AddWithValue("@TenantName", sub.TenantName);
                cmd.Parameters.AddWithValue("@PlanName", sub.PlanName);
                cmd.Parameters.AddWithValue("@Amount", sub.Amount);
                cmd.Parameters.AddWithValue("@StartDate", sub.StartDate);
                cmd.Parameters.AddWithValue("@EndDate", sub.EndDate);
                cmd.Parameters.AddWithValue("@Status", sub.Status);
                cmd.Parameters.AddWithValue("@PaymentDate", sub.PaymentDate);
                
                return await cmd.ExecuteNonQueryAsync() > 0;
            }
            catch { return false; }
        }
    }
}
