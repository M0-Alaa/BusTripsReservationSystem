using System.Data.SqlClient;

namespace WinFormsApp1
{
    public static class Db
    {
        private static readonly string ConnectionString = new SqlConnectionStringBuilder
        {
            DataSource = "localhost",
            InitialCatalog = "BusTripsReservation",
            Encrypt = true,
            TrustServerCertificate = true,
            IntegratedSecurity = true,
        }.ConnectionString;

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }
    }
}