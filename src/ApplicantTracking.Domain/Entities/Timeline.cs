using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicantTracking.Domain.Entities
{
    public class Timeline
    {
        public int IdTimeline { get; set; }
        public byte IdTimelineType { get; set; } // De acordo com o enumerador
        public int IdAggregateRoot { get; set; } // ID do Candidato
        public string OldData { get; set; } // JSON
        public string NewData { get; set; } // JSON
        public DateTime CreatedAt { get; set; }
    }
}
