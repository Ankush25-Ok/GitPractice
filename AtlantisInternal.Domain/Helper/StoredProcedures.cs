using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AtlantisInternal.Domain.Helper
{
    public enum StoredProcedures
    {
        [Description("OMMS_CheckUserExistBasedOnUserNamePassword")]
        AuthenticateUser,
        [Description("OMMS_CheckUserUsingEmailAndToken")]
        OMMS_CheckUserUsingEmailAndToken,
        [Description("OMMS_ResetUserPassword")]
        OMMS_ResetUserPassword,
        [Description("AI_GetContentDetails")]
        AI_GetContentDetailslist,
    }
}
