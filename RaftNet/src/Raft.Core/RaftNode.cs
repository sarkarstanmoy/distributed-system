using System;

namespace Raft.Core;

public class RaftNode
{
    public long CurrentTerm { get; private set; } = 0;
    public string? VotedFor { get; private set; } = null;
    public NodeRole Role { get; private set; } = NodeRole.Follower;
    public readonly RaftLog Log = new();

    public RequestVoteReply HandleRequestVote(RequestVoteArgs args)
    {
        if (args.Term < CurrentTerm)
            return new RequestVoteReply(CurrentTerm, false);
        StepDown(args.Term);
        if ((VotedFor == null || VotedFor == args.CandidateId) && IsUpToDate(args.LastLogIndex, args.LastLogTerm))
        {
            VotedFor = args.CandidateId;
            return new RequestVoteReply(CurrentTerm, true);
        }
        return new RequestVoteReply(CurrentTerm, false);
    }

    void StepDown(long newTerm)
    {
        if (newTerm > CurrentTerm)
        {
            CurrentTerm = newTerm;
            VotedFor = null;
            Role = NodeRole.Follower;
        }
    }

    bool IsUpToDate(long lastIndex, long lastTerm)
    {
        if (lastTerm != Log.LastTerm) return lastTerm > Log.LastTerm;
        return lastIndex >= Log.LastIndex;
    }
}
