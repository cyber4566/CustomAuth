using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuthNZ.Orchestration.Implementation
{
    public interface ISecurityOrhestration
    {
        public int Authenticate(string Username, string Password);

        public bool Authorize(int UserID, string Roles);
    }
}
