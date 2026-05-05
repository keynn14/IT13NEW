using System;
using System.Configuration;

namespace MauiApp2.Services
{
    public interface ITenantProvider
    {
        string GetConnectionString();
        void SetTenantConnectionString(string connectionString);
        void ResetToDefault();
        bool HasActiveTenant { get; }
    }

    public class TenantProvider : ITenantProvider
    {
        private string _tenantConnectionString = string.Empty;

        public bool HasActiveTenant => !string.IsNullOrEmpty(_tenantConnectionString);

        public string GetConnectionString()
        {
            // If a tenant has logged in, return their specific standalone database connection
            if (HasActiveTenant)
            {
                return _tenantConnectionString;
            }

            // Fallback to the default local connection (useful for development or before login)
            return ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
        }

        public void SetTenantConnectionString(string connectionString)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
                throw new ArgumentException("Connection string cannot be empty", nameof(connectionString));
                
            _tenantConnectionString = connectionString;
        }

        public void ResetToDefault()
        {
            _tenantConnectionString = string.Empty;
        }
    }
}
