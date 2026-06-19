namespace HabitTracker.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class HabitLogs
    {
        [Key]
        public int id_log { get; set; }

        public int user_id { get; set; }

        public int habit_id { get; set; }

        [Required]
        [StringLength(50)]
        public string log_date { get; set; }

        public int is_done { get; set; }

        public virtual Habits Habits { get; set; }

        public virtual Users Users { get; set; }
    }
}
