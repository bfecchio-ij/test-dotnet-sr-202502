using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicantTracking.Application.Events
{
    using MediatR;

    public class CandidateActionOccurredEvent : INotification
    {
        public int CandidateId { get; }
        public object OldData { get; }
        public object NewData { get; }
        public int TimelineType { get; } // 1=Create, 2=Update, 3=Delete

        public CandidateActionOccurredEvent(int candidateId, object oldData, object newData, int type)
        {
            CandidateId = candidateId;
            OldData = oldData;
            NewData = newData;
            TimelineType = type;
        }
    }
}
