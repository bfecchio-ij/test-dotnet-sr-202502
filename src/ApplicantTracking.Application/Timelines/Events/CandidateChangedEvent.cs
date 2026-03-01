using ApplicantTracking.Domain.Enumerators;
using MediatR;

namespace ApplicantTracking.Application.Timelines.Events;

public sealed record CandidateChangedEvent(
    TimelineTypes TimelineType,
    int IdCandidate,
    string OldData,
    string NewData) : INotification;

