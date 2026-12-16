using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WinFormsApp1.Entities;


namespace WinFormsApp1.Repositories.Implementations
{
    internal class GroupRepository : IGroupRepository
    {
        public void CreateGroup(Group group) { }
        public void DeleteGroup(int id) { }
        public Group ReadGroupById(int id) => Group.CreateEntity(0, string.Empty, 0);
        public IEnumerable<Group> ReadGroups() => [];
        public void UpdateGroup(Group group) { }
    }
}