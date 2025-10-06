using LibraryManagement.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagement.Services.Interfaces
{
    public interface IMemberService
    {
        IEnumerable<Member> GetAllMembers();
        IEnumerable<Member> GetActiveMembers();
        void AddMember(Member member);
        Member GetMemberById(int memberId);
        void UpdateMember(Member member);
        void RemoveMember(int memberId);
        string GenerateMembershipNumber();
        bool RenewMembership(int memberId, int numberOfMonths);

    }
}
