using AtlantisInternal.Domain.Extensions;
using AtlantisInternal.Domain.Helper;
using AtlantisInternal.Domain.Interfaces.ContentDetail;
using AtlantisInternal.Domain.Models.ContentDetail;
using Dapper;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace AtlantisInternal.Infrastructure.Data.Repositories.ContectDetail
{
    public class ContentDetailRepository : BaseRepository, IContentDetailRepository
    {
        private SqlConnection _conn;
        private string errorMethodRoute = "";
        public ContentDetailRepository(IConfiguration configuration) : base(configuration)
        {

        }
        public List<ContectDetails> lstContentdetails()
        {
            List<ContectDetails> getcontentlist = new List<ContectDetails>();
            try
            {
                DynamicParameters dynamicParameters1 = new DynamicParameters();
                _conn = GetConnection();
                OpenConnection(_conn);
                getcontentlist = _conn.Query<ContectDetails>(StoredProcedures.AI_GetContentDetailslist.ToDescription(), dynamicParameters1, commandType: CommandType.StoredProcedure).ToList();
                CloseConnection(_conn);//OMMS_DeleteCityDetail
            }
            catch (Exception ex)
            {
                WriteErrorLog(ex, errorMethodRoute, nameof(lstContentdetails));
            }
            return getcontentlist;
        }

        public int SaveContentDetails(ContectDetails obj, int UserId)
        {
            int num = 0;
            try
            {
                DynamicParameters dynamicParameters1 = new DynamicParameters();
                dynamicParameters1.Add("Id", (object)obj.Id, new DbType?(), new ParameterDirection?(), new int?(), new byte?(), new byte?());
                dynamicParameters1.Add("UserId", (object)1, new DbType?(), new ParameterDirection?(), new int?(), new byte?(), new byte?());
                dynamicParameters1.Add("DownloadType", (object)obj.DownloadType, new DbType?(), new ParameterDirection?(), new int?(), new byte?(), new byte?());
                this._conn = GetConnection();
                OpenConnection(this._conn);
                SqlConnection conn = this._conn;
                DynamicParameters dynamicParameters2 = dynamicParameters1;
                CommandType? nullable1 = new CommandType?(CommandType.StoredProcedure);
                int? nullable2 = new int?();
                CommandType? nullable3 = nullable1;
                string str = SqlMapper.ExecuteScalar((IDbConnection)conn, "AI_SaveContentDetails", (object)dynamicParameters2, (IDbTransaction)null, nullable2, nullable3).ToString();
                CloseConnection(this._conn);
                num = Convert.ToInt32(str);
            }
            catch (Exception ex)
            {
                this.WriteErrorLog(ex, this.errorMethodRoute, nameof(SaveContentDetails));
            }
            return num;
        }


    }
}

