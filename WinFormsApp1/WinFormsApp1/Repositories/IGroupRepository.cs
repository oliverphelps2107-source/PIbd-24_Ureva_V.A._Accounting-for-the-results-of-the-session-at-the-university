using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WinFormsApp1.Entities;

namespace WinFormsApp1.Repositories
{
    public interface IGroupRepository
    {
        IEnumerable<Group> ReadGroups();
        Group ReadGroupById(int id);
        void CreateGroup(Group group);
        void UpdateGroup(Group group);
        void DeleteGroup(int id);
    }
}