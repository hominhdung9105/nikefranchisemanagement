using System;
using System.Collections.Generic;
using System.Text;

namespace IAM.Infrastructure.Options
{
    public class JwtOptions
    {
        public string Issuer { get; set; } = default!;
        public string Audience { get; set; } = default!;
        public int ExpireMinutes { get; set; }
        public string KeyId { get; set; } = default!;
        public string PrivateKeyPath { get; set; } = default!;
    }


}
