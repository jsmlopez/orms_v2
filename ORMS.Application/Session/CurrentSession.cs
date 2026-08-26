using ORMS.Application.DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace ORMS.Application.Session
{
    public static class CurrentSession
    {
        public static long UserID { get; private set; }
        public static string UserName { get; private set; }
        public static string UserFullname { get; private set; }
        public static string UserTellerCode { get; private set; }

        public static void SetUser(UserDto user)
        {
            UserID = user.UserID;
            UserName = user.UserName;
            UserFullname = user.UserFullname;
            UserTellerCode = user.UserTellerCode;
        }

        public static void Clear()
        {
            UserID = 0;
            UserName = null;
            UserFullname = null;
            UserTellerCode = null;
        }
    }
}
