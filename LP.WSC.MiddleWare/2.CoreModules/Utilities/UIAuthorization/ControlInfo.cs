namespace LP.Core.Utilities.UIAuthorization
{
    public class ControlInfo
    {
        private string _name;
        private ControlType _type;
        private bool _visible;
        private string _subName;

        public string SubName
        {
            get { return _subName; }
            set { _subName = value; }
        }

        public ControlInfo(string name, ControlType type, bool visible)
        {
            this._name = name;
            this._type = type;
            this._visible = visible;
        }

        public ControlInfo(string name, ControlType type, bool visible, string subName)
        {
            this._name = name;
            this._type = type;
            this._visible = visible;
            this._subName = subName;
        }

        public string Name
        {
            get { return _name; }
            set { _name = value; }
        }


        public bool Visible
        {
            get { return _visible; }
            set { _visible = value; }
        }


        public ControlType Type
        {
            get { return _type; }
            set { _type = value; }
        }
    }

    public enum ControlType
    {
        TreeNode,
        Tree,
        Button,
        Page,
        Panel,
        Label,
        DropDownList,
        Menu,
        MenuItem
    }
}