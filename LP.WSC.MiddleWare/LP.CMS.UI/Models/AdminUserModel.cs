using System;

namespace LP.CMS.UI
{
    public class AdminUserModel
    {
        [DisplayName("ID")]
        public int AdminUserID { get; set; }

        [Required]
        [DisplayName("FullName")]
        public string FullName { get; set; }

        [Required]
        [DisplayName("LoginID")]
        public string LoginID { get; set; }

        [Required]
        [DisplayName("Password")]
        public string Password { get; set; }

        [Required]
        [DisplayName("Email")]
        public string Email { get; set; }

        [Required]
        [DisplayName("Mobile")]
        public string Mobile { get; set; }

        [DisplayName("Active")]
        public bool Active { get; set; }
    }
}