using CornDome.Common;
using CornDome.Models.Users;

namespace CornDome.Helpers
{
    public enum UserIcon
    {
        None, 
        Dweeb,
        CoolGuy,
        EarlyBacker
    }
    public class IconHelper
    {
        private static readonly string[] CoolGuyRoles = [AppConstants.ROLE_COOL_GUY];
        private static readonly string[] EarlyBackerRole = [AppConstants.ROLE_EARLY_BACKER];
        public static UserIcon GetUserIcon(User user)
        {
            if (user == null || user.UserRoles == null)
            {
                return UserIcon.None;
            }
            if (user.UserRoles.Any(x => EarlyBackerRole.Contains(x.Role.Name)))
            {
                return UserIcon.EarlyBacker;
            }
            else if (user.UserRoles.Any(x => CoolGuyRoles.Contains(x.Role.Name)))
            {
                return UserIcon.CoolGuy;
            }
            else
            {
                return UserIcon.None;
            }
        }

        public static bool HasIcon(User user)
        {
            return user?.UserRoles != null && user.UserRoles.Any(x => CoolGuyRoles.Contains(x.Role.Name));
        }
    }
}
