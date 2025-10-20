using BSSA.Common.Core;
using BSSA.Common.Data;
using Dapper;
using ErrorOr;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace STM.Application.Common.Extensions
{
    public static class DBMAExtensions
    {
        public static async Task<ErrorOr<(List<T1>, List<T2>)>> GetMultiResultAsync<T1, T2>(
       string storeName, object? parameters = null, CancellationToken cancellationToken = default)
        {
            try
            {
                using IDbConnection connection = DBMA.GetDbConnection(DBMA.ConnectionString);
                await connection.TryOpenAsync(cancellationToken);

                var dynParams = new DynamicParameters();
                if (parameters != null)
                    dynParams = (DynamicParameters)typeof(DBMA)
                        .GetMethod("ToPrefixedParameters", BindingFlags.NonPublic | BindingFlags.Static)!
                        .Invoke(null, new[] { parameters, "p" })!;

                using var multi = await connection.QueryMultipleAsync(storeName, dynParams, commandType: CommandType.StoredProcedure);

                var result1 = (await multi.ReadAsync<T1>()).ToList();
                var result2 = (await multi.ReadAsync<T2>()).ToList();

                return (result1, result2);
            }
            catch (Exception ex)
            {
                return ex.ToError("GetMultiResultAsync Failure: " + storeName);
            }
        }

        public static async Task<ErrorOr<(List<T1>, List<T2>, List<T3>)>> GetMultiResultAsync<T1, T2, T3>(
    string storeName,
    object? parameters = null,
    CancellationToken cancellationToken = default)
        {
            try
            {
                using IDbConnection connection = DBMA.GetDbConnection(DBMA.ConnectionString);
                await connection.TryOpenAsync(cancellationToken);

                var dynParams = new DynamicParameters();
                if (parameters != null)
                    dynParams = (DynamicParameters)typeof(DBMA)
                        .GetMethod("ToPrefixedParameters", BindingFlags.NonPublic | BindingFlags.Static)!
                        .Invoke(null, new[] { parameters, "p" })!;

                using var multi = await connection.QueryMultipleAsync(storeName, dynParams, commandType: CommandType.StoredProcedure);

                var result1 = (await multi.ReadAsync<T1>()).ToList();
                var result2 = (await multi.ReadAsync<T2>()).ToList();
                var result3 = (await multi.ReadAsync<T3>()).ToList();

                return (result1, result2, result3);
            }
            catch (Exception ex)
            {
                return ex.ToError("GetMultiResultAsync Failure: " + storeName);
            }
        }

    }
}
