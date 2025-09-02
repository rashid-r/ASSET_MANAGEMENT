using ASSET_MANAGEMENT.Application.Interface.IRepository;
using ASSET_MANAGEMENT.Domain.Models;
using Microsoft.Extensions.Configuration;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Reflection.PortableExecutable;

namespace ASSET_MANAGEMENT.Infrastructure.Repositories
{
    public class DepreciationMethodRepository : IDepreciationMethodRepository
    {
        private readonly string _connection;
        public DepreciationMethodRepository(IConfiguration configuration)
        {
            _connection = configuration.GetConnectionString("DefaultConnection");
        }

        public async Task<int> DeleteAsync(int MethodId)
        {
            using var con = new SqlConnection(_connection);
            using var cmd = new SqlCommand("SP_DEPRECIATIONMETHOD", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@FLAG", "DELETE");
            cmd.Parameters.AddWithValue("@METHODID", MethodId);

            await con.OpenAsync();
            return await cmd.ExecuteNonQueryAsync();
        }
        public async Task<int> AddAsync(DepreciationMethod method)
        {
            using var con = new SqlConnection(_connection);
            using var cmd = new SqlCommand("SP_DEPRECIATIONMETHOD", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@FLAG", "INSERT");
            cmd.Parameters.AddWithValue("@METHODNAME", method.MethodName);
            cmd.Parameters.AddWithValue("@CREATEDBY", method.CreatedBy);

            await con.OpenAsync();
            return await cmd.ExecuteNonQueryAsync();

        }
        public async Task<int> UpdateAsync(DepreciationMethod method)
        {
            using var con = new SqlConnection(_connection);
            using var cmd = new SqlCommand("SP_DEPRECIATIONMETHOD", con);
            cmd.CommandType= CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@FLAG", "UPDATE");
            cmd.Parameters.AddWithValue("@METHODNAME",method.MethodName);
            cmd.Parameters.AddWithValue("@UPDATEDBY", method.UpdatedBy);

            await con.OpenAsync();
            return await cmd.ExecuteNonQueryAsync();
        }
        public async Task<IEnumerable<dynamic>> GetAllAysnc()
        {
            using var con = new SqlConnection(_connection);
            using var cmd = new SqlCommand("SP_DEPRECIATIONMETHOD", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@FLAG", "GETALL");

            await con.OpenAsync();
            using var reader = await cmd.ExecuteReaderAsync();

            var list = new List<DepreciationMethod>();
            while (await reader.ReadAsync())
            {
                list.Add(new DepreciationMethod
                {
                    MethodName = reader["METHODNAME"].ToString()!,
                    CreatedBy = reader["CREATEDBY"]?.ToString()!,
                });
            }
            return list;
        }

        public async Task<IEnumerable<dynamic>> GetByIdAsync(int MethodId)

        {
            using var con = new SqlConnection(_connection);
            using var cmd = new SqlCommand("SP_DEPRECIATIONMETHOD", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@FLAG", "GETBYID");
            cmd.Parameters.AddWithValue("@METHODID", MethodId);

            await con.OpenAsync();
            using var reader = await cmd.ExecuteReaderAsync();
            var list = new List<DepreciationMethod>();
            while (reader.Read())
            {
                list.Add(new DepreciationMethod
                {
                    MethodName = reader["MethodName"].ToString()!,
                    UpdatedBy = reader["UpdatedBy"].ToString()!
                });
            }

            return list;
        }
    }
}
