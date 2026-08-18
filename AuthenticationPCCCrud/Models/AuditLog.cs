using System.ComponentModel.DataAnnotations;

namespace AuthenticationPCCCrud.Models
{
    public class AuditLog
    {
        [Key]
        public int AuditLogId { get; set; }

        public string UserName { get; set; }

        public string Action { get; set; }

        public string Module { get; set; }

        public string Description { get; set; }

        public DateTime CreatedDate { get; set; }
    }
}