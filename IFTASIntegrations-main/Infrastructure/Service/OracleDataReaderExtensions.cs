using System;
using Oracle.ManagedDataAccess.Client;

namespace IFTASIntegration.Infrastructure.Service
{
    public static class OracleDataReaderExtensions
    {
        /// <summary>
        /// Safely get the column index. Returns -1 if the column does not exist.
        /// </summary>
        public static int GetOrdinalOrDefault(this OracleDataReader reader, string columnName)
        {
            try
            {
                return reader.GetOrdinal(columnName);
            }
            catch (IndexOutOfRangeException)
            {
                // Column not found
                return -1;
            }
        }
    }
}
