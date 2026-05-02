using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsApp1
{
    public static class UserSession
    {
        public static int CurrentClientId { get; set; }

        public static void Clear()
        {
            CurrentClientId = 0;
        }
    }
}