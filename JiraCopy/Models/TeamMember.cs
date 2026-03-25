using System;
using System.Collections.Generic;
using System.Text;

namespace JiraCopy.Models
{
    public class TeamMember
    {
        private int TeamId;
        private int AccountId;
        private DateTime JoinAt;
        private bool IsActive;

    public TeamMember(int teamId, int accountId, DateTime joinAt, bool isActive)
        {
            teamId = TeamId;
            accountId = AccountId;
            joinAt = JoinAt;
            isActive = IsActive;
        }
        public int GetteamId() { return TeamId; }
        public int GetAccountId() { return AccountId; }
        public DateTime GetJoinAt() { return JoinAt; }
        public bool GetIsActive() { return IsActive; }

        public void SetTeamId(int teamId) { TeamId = teamId; }
        public void SetAccountId(int accountId) { AccountId = accountId; }
        public void SetJoinAt(DateTime joinAt) { JoinAt = joinAt; }
        public void SetIsActive(bool isActive) { IsActive = isActive; }
    }
}
