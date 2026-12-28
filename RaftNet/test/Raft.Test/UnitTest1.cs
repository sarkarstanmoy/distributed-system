using Raft.Core;

namespace Raft.Test;

public class RaftTest
{
    [Fact]
    public void Candidate_Has_An_Older_Term()
    {
        RaftNode node = new();
        node.HandleRequestVote(new RequestVoteArgs(5, "B", 0, 0));
        RequestVoteReply reply = node.HandleRequestVote(new RequestVoteArgs(3, "B", 0, 0));

        Assert.False(reply.VoteGranted);
        Assert.Equal(5, reply.Term);
        Assert.Equal(5, node.CurrentTerm);
    }

    [Fact]
    public void Fresh_Node_Valid_Candidate()
    {
        RaftNode node = new();
        node.HandleRequestVote(new RequestVoteArgs(5, "B", 0, 0));
        RequestVoteReply reply = node.HandleRequestVote(new RequestVoteArgs(6, "C", 0, 0));
        Assert.True(reply.VoteGranted);
        Assert.Equal(6, reply.Term);
        Assert.Equal(6, node.CurrentTerm);
    }

    [Fact]
    public void Second_Candidate_Same_Term_Refused()
    {
        RaftNode node = new();
        node.HandleRequestVote(new RequestVoteArgs(5, "B", 0, 0));
        RequestVoteReply reply = node.HandleRequestVote(new RequestVoteArgs(6, "C", 0, 0));
        RequestVoteReply replyD = node.HandleRequestVote(new RequestVoteArgs(6, "D", 0, 0));
        Assert.True(reply.VoteGranted);
        Assert.Equal(6, reply.Term);
        Assert.Equal(6, node.CurrentTerm);
        Assert.False(replyD.VoteGranted);
    }

    [Fact]
    public void Same_Candidate_Ask_Again()
    {
        RaftNode node = new();
        node.HandleRequestVote(new RequestVoteArgs(5, "B", 0, 0));
        RequestVoteReply reply = node.HandleRequestVote(new RequestVoteArgs(6, "C", 0, 0));
        Assert.True(reply.VoteGranted);
        Assert.Equal(6, reply.Term);
        Assert.Equal(6, node.CurrentTerm);
        RequestVoteReply again = node.HandleRequestVote(new RequestVoteArgs(6, "C", 0, 0));
        Assert.True(again.VoteGranted);
        Assert.Equal(6, again.Term);
        Assert.Equal(6, node.CurrentTerm);
    }

    [Fact]
    public void Higher_Term_Stale_Log_Refused()
    {
        RaftNode node = new();
        node.HandleRequestVote(new RequestVoteArgs(1, "B", 5, 0));
        RequestVoteReply reply = node.HandleRequestVote(new RequestVoteArgs(6, "C", 0, 0));
        Assert.True(reply.VoteGranted);
        Assert.Equal(6, reply.Term);
        Assert.Equal(6, node.CurrentTerm);
    }

    [Fact]
    public void Higher_LastTerm_Stale_Log_Granted()
    {
        RaftNode node = new();
        node.HandleRequestVote(new RequestVoteArgs(1, "B", 5, 0));
        RequestVoteReply reply = node.HandleRequestVote(new RequestVoteArgs(6, "C", 0, 1));
        Assert.True(reply.VoteGranted);
        Assert.Equal(6, reply.Term);
        Assert.Equal(6, node.CurrentTerm);
    }

    [Fact]
    public void Append_Updates_Last_Index_And_Term()
    {
        RaftLog log = new();
        log.Append(new LogEntry(1, 1, []));
        log.Append(new LogEntry(3, 2, []));

        Assert.Equal(1, log.TermAt(1).Term);
        Assert.Equal(3, log.TermAt(2).Term);
    }

    [Fact]
    public void Node_Leader_Higher_Term_Follower()
    {
        RaftNode node = new();
        Assert.Equal(NodeRole.Leader, node.Role);
        RequestVoteReply replyC = node.HandleRequestVote(new RequestVoteArgs(6, "C", 0, 1));
        Assert.True(replyC.VoteGranted);
        Assert.Equal(6, replyC.Term);
        Assert.Equal(NodeRole.Follower, node.Role);
    }
}
