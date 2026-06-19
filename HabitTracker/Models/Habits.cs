namespace HabitTracker.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class Habits
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public Habits()
        {
            HabitLogs = new HashSet<HabitLogs>();
        }

        [Key]
        public int id_habit { get; set; }

        public int user_id { get; set; }

        [Required]
        [StringLength(50)]
        public string habit_name { get; set; }

        [StringLength(50)]
        public string description { get; set; }

        [Required]
        [StringLength(50)]
        public string color { get; set; }

        public int target_count { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<HabitLogs> HabitLogs { get; set; }

        public virtual Users Users { get; set; }
    }
}
