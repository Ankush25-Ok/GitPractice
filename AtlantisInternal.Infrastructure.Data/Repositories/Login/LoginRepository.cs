using AtlantisInternal.Domain.Extensions;
using AtlantisInternal.Domain.Helper;
using AtlantisInternal.Domain.Interfaces.Login;
using AtlantisInternal.Domain.Models;
using Dapper;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AtlantisInternal.Infrastructure.Data.Repositories.Login
{
    public class LoginRepository : BaseRepository, ILoginRepository
    {
        private SqlConnection _conn;
        private string errorMethodRoute = "";
        public LoginRepository(IConfiguration configuration) : base(configuration)
        {

        }
        public UserDetail checkUserExist(string userName, string userPassword, out string Statustxt)
        {
            Statustxt = "";
            UserDetail userDetail = (UserDetail)null;
            try
            {
                DynamicParameters dynamicParameters1 = new DynamicParameters();
                dynamicParameters1.Add("UserName", (object)userName, new DbType?(), new ParameterDirection?(), new int?(), new byte?(), new byte?());
                dynamicParameters1.Add("Password", (object)userPassword, new DbType?(), new ParameterDirection?(), new int?(), new byte?(), new byte?());
                _conn = GetConnection();
                OpenConnection(this._conn);
                SqlMapper.GridReader gridReader = SqlMapper.QueryMultiple((IDbConnection)_conn, "OMMS_CheckUserExistBasedOnUserNamePassword", (object)dynamicParameters1, commandType: CommandType.StoredProcedure);
                string str = gridReader.Read<string>(true).FirstOrDefault<string>();
                Statustxt = str;
                if (str == "Success")
                    userDetail = gridReader.Read<UserDetail>(true).FirstOrDefault<UserDetail>();
                CloseConnection(this._conn);
            }
            catch (Exception ex)
            {
                WriteErrorLog(ex, errorMethodRoute, nameof(checkUserExist));
            }
            return userDetail;
        }

        public UserDetail CheckUserValidWithToken(string email, string strUserToken)
        {
            UserDetail userDetail = (UserDetail)null;
            try
            {
                if (!string.IsNullOrEmpty(strUserToken))
                {
                    DynamicParameters dynamicParameters1 = new DynamicParameters();
                    dynamicParameters1.Add("UserName", (object)email, new DbType?(), new ParameterDirection?(), new int?(), new byte?(), new byte?());
                    dynamicParameters1.Add("UserToken", (object)strUserToken.Replace(' ', '+'), new DbType?(), new ParameterDirection?(), new int?(), new byte?(), new byte?());
                    _conn = GetConnection();
                    OpenConnection(this._conn);
                    userDetail = _conn.Query<UserDetail>(StoredProcedures.OMMS_CheckUserUsingEmailAndToken.ToDescription(), dynamicParameters1, commandType: CommandType.StoredProcedure).FirstOrDefault();
                    CloseConnection(this._conn);
                }
            }
            catch (Exception ex)
            {
                WriteErrorLog(ex, errorMethodRoute, nameof(CheckUserValidWithToken));
            }
            return userDetail;
        }
        public int ResetUserPassword(string email, string password, int userId, string strUserToken)
        {
            int num = 0;
            try
            {
                if (!string.IsNullOrEmpty(strUserToken))
                {
                    DynamicParameters dynamicParameters1 = new DynamicParameters();
                    dynamicParameters1.Add("UserName", (object)email, new DbType?(), new ParameterDirection?(), new int?(), new byte?(), new byte?());
                    dynamicParameters1.Add("Password", (object)password, new DbType?(), new ParameterDirection?(), new int?(), new byte?(), new byte?());
                    dynamicParameters1.Add("UserToken", (object)strUserToken.Replace(' ', '+'), new DbType?(), new ParameterDirection?(), new int?(), new byte?(), new byte?());
                    dynamicParameters1.Add("UpdatedBy", (object)userId, new DbType?(), new ParameterDirection?(), new int?(), new byte?(), new byte?());
                    _conn = GetConnection();
                    OpenConnection(this._conn);
                    string str = _conn.ExecuteScalar<string>(StoredProcedures.OMMS_ResetUserPassword.ToDescription(), dynamicParameters1, commandType: CommandType.StoredProcedure).ToString();
                    CloseConnection(this._conn);
                    num = Convert.ToInt32(str);
                }
            }
            catch (Exception ex)
            {
                WriteErrorLog(ex, errorMethodRoute, nameof(ResetUserPassword));
            }
            return num;
        }


    }

}
