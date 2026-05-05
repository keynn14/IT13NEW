using Microsoft.Data.SqlClient;
using System;
using System.Configuration;
using MauiApp2.Services;

namespace MauiApp2.Components.Database
{
    public class db
    {
       public static SqlConnection GetConnection()
        {
            try
            {
                // Attempt to resolve ITenantProvider from MAUI's DI container
                var tenantProvider = Application.Current?.Handler?.MauiContext?.Services.GetService(typeof(ITenantProvider)) as ITenantProvider;
                if (tenantProvider != null && tenantProvider.HasActiveTenant)
                {
                    return new SqlConnection(tenantProvider.GetConnectionString());
                }
            }
            catch 
            {
                // Ignore DI resolution errors during startup/offline
            }

            // Fallback to default local connection
            return new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString);
        }
    }
}
