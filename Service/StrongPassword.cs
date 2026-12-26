using System;
using System.Collections.Generic;
using System.Text;
using Zxcvbn;

namespace Service
{
    public class StrongPassword : IStrongPassword
    {
        public int GetStrongPassword(string password)
        {
            if(password == "" || password == null)
            {
                return 0;
            }

            var Result = Zxcvbn.Core.EvaluatePassword(password);
            return Result.Score;
        }
    }
}
