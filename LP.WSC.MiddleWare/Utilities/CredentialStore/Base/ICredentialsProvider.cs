using System.Collections.Generic;

namespace LP.Core.Utilities.CredentialStore.Base
{
    public interface ICredentialsProvider
    {
        User GetUser(string userId);
        Role GetRole(string roleId);
        User IsUserExist(string userName);
        Role IsRoleExist(string roleName);
        List<User> GetUsers();
        List<Role> GetRoles();

        List<User> GetRoleUsers(string roleId);
        List<Role> GetUserRoles(string userId);
        void InsertUserRole(string userId, string roleId);
        void DeleteUserRoles(string userId);
        void DeleteRoleUsers(string roleId);

        void InsertUser(User user);
        void UpdateUser(User user);
        void DeleteUser(string userId);

        void InsertRole(Role role);
        void UpdateRole(Role role);
        void DeleteRole(string roleId);

        Status GetStatus(int statusId);
        List<Status> GetStatuses();

        List<Privilage> GetPrivilages();
        List<Privilage> GetRolePrivilages(string roleId);
        void InsertRolePrivilage(string roleId, int privilageId);
        void DeleteRolePrivilages(string roleId);
    }
}