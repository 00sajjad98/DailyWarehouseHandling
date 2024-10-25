using DailyWarehouseHandling.Domain.Models.Sepidz;
using DailyWarehouseHandling.Services.DomainService.Sepidz.Interfaces;
using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace DailyWarehouseHandling.Services.DomainService.Sepidz.Impelementation
{
    public class SepidzHandlerService : ISepidzHandlerService
    {
        private readonly string _connectionString = "Password=5544332211;Persist Security Info=True;User ID=sa;Initial Catalog=Restaurant;Data Source=192.168.250.80";
        private readonly string GetDataFromMoshRoz = $@"SELECT [Num] ,Code,[Name] ,[Tel] ,[TarYY] ,[TarMM],[TarDD],[Takhfif] ,[Price] , [CodeR] ,[Keryeh] ,[Address] ,[NamePard] ,Gerd , NameR FROM [Restaurant].[dbo].[MoshRoz1]";
        private readonly string GetDataFromMosh1 = $@"SELECT [Num] ,Code,[Name] ,[Tel] ,[TarYY] ,[TarMM],[TarDD],[Takhfif] ,[Price] , [CodeR] ,[Keryeh] ,[Address] ,[NamePard] ,Gerd , NameR FROM [Restaurant].[dbo].[Mosh1]";
        private readonly string GetDataFromMoshRoz2 = $@"SELECT [Num] ,Code,[Name] ,[Tel] ,[TarYY] ,[TarMM],[TarDD],[Takhfif] ,[Price] , [CodeR] ,[Keryeh] ,[Address] ,[NamePard] ,Gerd , NameR FROM [Restaurant].[dbo].[MoshRoz2]";
        private readonly string GetDataFromMosh2 = $@"SELECT [Num] ,Code,[Name] ,[Tel] ,[TarYY] ,[TarMM],[TarDD],[Takhfif] ,[Price] , [CodeR] ,[Keryeh] ,[Address] ,[NamePard] ,Gerd , NameR FROM [Restaurant].[dbo].[Mosh2]";

        public async Task<List<SepidzCard>> GetSepidzCards(long Num)
        {
            var NewQuery = GetDataFromMoshRoz2 + $@"  where Num = {Num}";
            using IDbConnection con = new SqlConnection(_connectionString);
            if (con.State == ConnectionState.Closed) { con.Open(); }
            var _objs = await con.QueryAsync<SepidzCard>(NewQuery);
            var result = _objs.ToList();

            if (result is null && !result.Any())
            {
                NewQuery = GetDataFromMosh2 + $@"  where Num = {Num}";
                using IDbConnection con2 = new SqlConnection(_connectionString);
                if (con2.State == ConnectionState.Closed) con2.Open();
                _objs = await con.QueryAsync<SepidzCard>(NewQuery);
                result = _objs.ToList();
            }

            return result;
        }

        public async Task<List<SepidzCard>> GetSepidzCards(long FromNum, long ToNum)
        {
            var NewQuery = GetDataFromMoshRoz2 + $@"  where Num >= {FromNum} and Num <={ToNum}";
            using IDbConnection con = new SqlConnection(_connectionString);
            if (con.State == ConnectionState.Closed) { con.Open(); }
            var _objs = await con.QueryAsync<SepidzCard>(NewQuery);
            var result = _objs.ToList();

            if (result is null && !result.Any())
            {
                NewQuery = GetDataFromMosh2 + $@"  where Num >= {FromNum} and Num <={ToNum}";
                using IDbConnection con2 = new SqlConnection(_connectionString);
                if (con2.State == ConnectionState.Closed) con2.Open();
                _objs = await con.QueryAsync<SepidzCard>(NewQuery);
                result = _objs.ToList();
            }

            return result;
        }

        public async Task<List<SepidzFood>> GetSepidzFoodsAsync()
        {
            var Q = @$"SELECT   [Code]      ,[Name]      ,[FoodTypeName]      ,[Price]  FROM[Restaurant].[dbo].[KalaToleed]";
            using IDbConnection con = new SqlConnection(_connectionString);
            if (con.State == ConnectionState.Closed) con.Open();
            var _objs = await con.QueryAsync<SepidzFood>(Q);
            return _objs.ToList();
        }

        public async Task<List<SepidzOrder>> GetSepidzOrders(string query = null)
        {
            var NewQuery = GetDataFromMoshRoz + query;
            using IDbConnection con = new SqlConnection(_connectionString);
            if (con.State == ConnectionState.Closed)
                con.Open();
            var _objs = await con.QueryAsync<SepidzOrder>(NewQuery);
            var result = _objs.ToList();
            if (result is null && !result.Any())
            {
                NewQuery = GetDataFromMosh1 + query;

                using IDbConnection con2 = new SqlConnection(_connectionString);
                if (con2.State == ConnectionState.Closed)
                    con2.Open();
                _objs = await con.QueryAsync<SepidzOrder>(NewQuery);
                result = _objs.ToList();
            }

            return result;
        }
    }
}
