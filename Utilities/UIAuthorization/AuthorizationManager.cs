using System.Collections.Generic;

namespace LP.Core.Utilities.UIAuthorization
{
    public sealed class AuthorizationManager
    {
        private AuthorizationManager()
        {
        }

        public static bool CanAccessPage(string pageName, List<int> privilages)
        {
            List<ControlInfo> controlsCollection = new List<ControlInfo>();

            //Configuration for the page
            ConfigView view = AzConfigurationManager.Views[pageName];

            if (view == null || privilages.Contains(view.privilageID))
            {
                return true;
            }

            return false;
        }

        public static List<ControlInfo> PopulatePrivilageControlsList(string pageName, List<int> privilages)
        {
            List<ControlInfo> controlsCollection = new List<ControlInfo>();

            //Configuration for the view
            ConfigView view = AzConfigurationManager.Views[pageName];
            if (view != null)
            {
                controlsCollection.Add(new ControlInfo(
                    view.Name, view.Type, IsControlVisible(view.privilageID, privilages)));

                foreach (ConfigControl control in view.Controls)
                {
                    controlsCollection.Add(new ControlInfo(
                        control.Name, control.Type, IsControlVisible(control.privilageID, privilages)));
                }
            }

            //Configuration for the Trees 
            foreach (ConfigTree tree in AzConfigurationManager.Trees)
            {
                if (tree != null)
                {
                    controlsCollection.Add(new ControlInfo(
                        tree.Name, ControlType.Tree, IsControlVisible(tree.privilageID, privilages)));

                    foreach (ConfigTreeNode treeNode in tree.TreeNodes)
                    {
                        controlsCollection.Add(new ControlInfo(
                            tree.Name, ControlType.TreeNode, IsControlVisible(treeNode.privilageID, privilages), treeNode.Name));
                    }
                }
            }

            //Configuration for the Menus 
            foreach (ConfigMenu menu in AzConfigurationManager.Menus)
            {
                if (menu != null)
                {
                    controlsCollection.Add(new ControlInfo(
                        menu.Name, ControlType.Menu, IsControlVisible(menu.privilageID, privilages)));

                    foreach (ConfigMenuItem menuItem in menu.MenuItems)
                    {
                        controlsCollection.Add(new ControlInfo(
                            menu.Name, ControlType.MenuItem, IsControlVisible(menuItem.privilageID, privilages), menuItem.Name));
                    }
                }
            }

            return controlsCollection;
        }

        private static bool IsControlVisible(int privilageID, List<int> privilages)
        {
            if (privilageID == 0 || privilages.Contains(privilageID))
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}