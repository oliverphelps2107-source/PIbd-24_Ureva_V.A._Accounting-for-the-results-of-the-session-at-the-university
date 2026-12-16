using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WinFormsApp1.Entities;

namespace WinFormsApp1.Repositories
{
    public interface ISessionResultRepository
    {
        IEnumerable<SessionResult> ReadSessionResults();
        void CreateSessionResult(SessionResult result);
    }
}