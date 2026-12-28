namespace Raft.Core;

public enum NodeRole
{
    Follower,
    Candidate,
    Leader
}

public record LogEntry(long Term, long Index, byte[] Command);
public record RequestVoteArgs(long Term, string CandidateId, long LastLogIndex, long LastLogTerm);
public record RequestVoteReply(long Term, bool VoteGranted);
public record AppendEntriesArgs(long Term, string LeaderId, long PrevLogIndex, long PrevLogTerm, IReadOnlyList<LogEntry> Entries, long LeaderCommit);
public record AppendEntriesReply(long Term, bool Success);


public class RaftLog
{
    public long LastIndex => _entries[^1].Index;
    public long LastTerm => _entries[^1].Term;

    private readonly List<LogEntry> _entries = [new LogEntry(0, 0, [])];

    public LogEntry TermAt(int index)
    {
        if (index > LastIndex || index < 0)
            throw new ArgumentOutOfRangeException($"Index: {index} cannot be greater than {LastIndex}");

        return _entries[index];
    }
    public void Append(LogEntry entry)
    {
        if (entry.Index != LastIndex + 1)
            throw new ArgumentOutOfRangeException($"Append entry should be equal to {LastIndex + 1}");
        _entries.Add(entry);
    }
    public void TruncateFrom(long index)
    {
        if (index is 0)
            throw new ArgumentOutOfRangeException($"Index: {index} cannot be 0");
    }

}
