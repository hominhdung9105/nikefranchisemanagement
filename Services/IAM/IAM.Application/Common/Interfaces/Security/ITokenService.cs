using IAM.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace IAM.Application.Common.Interfaces.Security
{
    public interface ITokenService
    {
        string GenerateAccessToken(User user);
    }

}
