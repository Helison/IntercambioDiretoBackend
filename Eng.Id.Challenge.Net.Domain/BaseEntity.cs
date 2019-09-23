using System;

namespace Eng.Id.Challenge.Net.Domain
{
    public class BaseEntity
    {
        public int Id { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public virtual bool IsActive { get; set; } = true;
    }
}
