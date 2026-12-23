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
            //In C#, local variables are written in camelCase: result.
            var Result = Zxcvbn.Core.EvaluatePassword(password);
            return Result.Score;
        }
    }
}
