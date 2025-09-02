using ASSET_MANAGEMENT.Application.Interface.IRepository;
using ASSET_MANAGEMENT.Domain.Models;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ASSET_MANAGEMENT.Infrastructure.Repositories
{
    public class AssetDepreciationRepository : IAssetDepreciationRepository
    {
        private readonly string _connection;
        public AssetDepreciationRepository(IConfiguration config)
        {
            _connection = config.GetConnectionString("DefaultConnection");
        }
        public async Task<int> DeleteAsync(int DepreciationId)
        {
            using var con = new SqlConnection(_connection);
            using var cmd = new SqlCommand("[SP_AssetDepreciation]", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@FLAG", "DELETE");
            cmd.Parameters.AddWithValue("@DepreciationId", DepreciationId);

            await con.OpenAsync();
            return await cmd.ExecuteNonQueryAsync();
        }

        public async Task<int> AddAsync(AssetDepreciation depreciation)
        {
            using var con = new SqlConnection(_connection);
            using var cmd = new SqlCommand("[SP_AssetDepreciation]", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@FLAG", "INSERT");
            cmd.Parameters.AddWithValue("@PurchaseId", depreciation.PurchaseId);
            cmd.Parameters.AddWithValue("@AssetId", depreciation.AssetId);
            cmd.Parameters.AddWithValue("@Month", depreciation.Month);
            cmd.Parameters.AddWithValue("@DepreciationPercent", depreciation.DepreciationPercent);
            cmd.Parameters.AddWithValue("@DepreciationAmount", depreciation.DepreciationAmount);
            cmd.Parameters.AddWithValue("@BookValueAfter", depreciation.BookValueAfter);
            cmd.Parameters.AddWithValue("@PostedDate", depreciation.PostedDate);

            await con.OpenAsync();
            return await cmd.ExecuteNonQueryAsync();
        }

        public async Task<int> UpdateAsync(AssetDepreciation depreciation)
        {
            using var con = new SqlConnection(_connection);
            using var cmd = new SqlCommand("[SP_AssetDepreciation]", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@FLAG", "UPDATE");
            cmd.Parameters.AddWithValue("@PurchaseId", depreciation.PurchaseId);
            cmd.Parameters.AddWithValue("@AssetId", depreciation.AssetId);
            cmd.Parameters.AddWithValue("@Month", depreciation.Month);
            cmd.Parameters.AddWithValue("@DepreciationPercent", depreciation.DepreciationPercent);
            cmd.Parameters.AddWithValue("@DepreciationAmount", depreciation.DepreciationAmount);
            cmd.Parameters.AddWithValue("@BookValueAfter", depreciation.BookValueAfter);
            cmd.Parameters.AddWithValue("@PostedDate", depreciation.PostedDate);

            con.Open();
            return await cmd.ExecuteNonQueryAsync();
        }

        public async Task<IEnumerable<dynamic>> GetAllAsync()
        {
            using var con = new SqlConnection(_connection);
            using var cmd = new SqlCommand("[SP_AssetDepreciation]", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@FLAG", "GETALL");
            
            await con.OpenAsync();
            var reader = await cmd.ExecuteReaderAsync();
            var list = new List<AssetDepreciation>();
            while (reader.Read())
            {
                list.Add(new AssetDepreciation
                {
                    PurchaseId = Convert.ToInt32(reader["PuchaseId"]),
                    AssetId = Convert.ToInt32(reader["AssetId"]),
                    Year = Convert.ToInt32(reader["Year"]),
                    Month = Convert.ToInt32(reader["Month"]),
                    DepreciationPercent = Convert.ToDecimal(reader["DepreciationPercent"]),
                    DepreciationAmount = Convert.ToDecimal(reader["DepreciationAmount"]),
                    BookValueAfter = Convert.ToDecimal(reader["BookValueAfter"]),
                    PostedDate = Convert.ToDateTime(reader["PostedDate"])
                });
            }
            return list;
        }

        public async Task<IEnumerable<dynamic>> GetByIdAsync(int DepreciationId)
        {
            using var con = new SqlConnection(_connection);
            using var cmd = new SqlCommand("[SP_AssetDepreciation]", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@FLAG", "GETBYID");
            cmd.Parameters.AddWithValue("@DepreciationId", DepreciationId);

            await con.OpenAsync();
            var reader = await cmd.ExecuteReaderAsync();
            var list = new List<AssetDepreciation>();
            while (reader.Read())
            {
                list.Add(new AssetDepreciation
                {
                    PurchaseId = Convert.ToInt32(reader["PuchaseId"]),
                    AssetId = Convert.ToInt32(reader["AssetId"]),
                    Year = Convert.ToInt32(reader["Year"]),
                    Month = Convert.ToInt32(reader["Month"]),
                    DepreciationPercent = Convert.ToDecimal(reader["DepreciationPercent"]),
                    DepreciationAmount = Convert.ToDecimal(reader["DepreciationAmount"]),
                    BookValueAfter = Convert.ToDecimal(reader["BookValueAfter"]),
                    PostedDate = Convert.ToDateTime(reader["PostedDate"])
                });
            }
            return list;
        }
    }
}
