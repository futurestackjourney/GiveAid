using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GiveAid.Application.Interfaces
{
    public interface ISoftDelete
    {
        bool IsDeleted { get; set; }
    }

    public abstract class BaseEntity : ISoftDelete
    {
        public int Id { get; set; }
        public bool IsDeleted { get; set; } = false;
    }
    //public abstract class BaseEntity
    //{
    //    public int Id { get; set; }

    //    // Soft Delete
    //    public bool IsDeleted { get; set; }
    //    public DateTime? DeletedAt { get; set; }
    //}
}
