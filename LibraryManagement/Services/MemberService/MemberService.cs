using LibraryManagement.Data;
using LibraryManagement.Models;
using LibraryManagement.Services.Interfaces;


namespace LibraryManagement.Services.MemberService
{
    public class MemberService : IMemberService
    {
        private readonly LibraryDbContext _context;

        public MemberService(LibraryDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Member> GetAllMembers()
        {
            return _context.Members.ToList();
        }

        public IEnumerable<Member> GetActiveMembers()
        {
            var Members = _context.Members.ToList();
            var activeMembers = Members.Where(m => m.IsActive).ToList();
            return activeMembers;
        } 

        public void AddMember(Member member)
        {
            _context.Members.Add(member);
            _context.SaveChanges();
        }

        public Member GetMemberById(int memberId)
        {
            var member = _context.Members.FirstOrDefault(m => m.Id == memberId);
            return member;
        }

        public void UpdateMember(Member member)
        {
            _context.Members.Update(member);
            _context.SaveChanges();
        }

        public void RemoveMember(int memberId)
        {
            var member = GetMemberById(memberId);
            _context.Members.Remove(member);
            _context.SaveChanges();
        }

        public string GenerateMembershipNumber()
        {
            string number;
            Random random = new Random();
            bool isUnique;
            do
            {
                int randomPart = random.Next(1000, 9999);
                number = $"Lib-{DateTime.Now:yyyyMMdd}{randomPart}";
                isUnique = !_context.Members.Any(m => m.MembershipNumber == number);
            } while (!isUnique);

            return number;
        }

        public bool RenewMembership(int memberId, int numberOfMonths)
        {
            if (numberOfMonths <= 0)
                throw new ArgumentException("Number of months should be more than 0");


            var member = GetMemberById(memberId);
            if (member == null)
                return false;

            try
            {
                member.ExpiryDate = member.IsActive && member.ExpiryDate.HasValue
                ? member.ExpiryDate.Value.AddMonths(numberOfMonths)
                : DateTime.Now.AddMonths(numberOfMonths);

                _context.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }

        }
    }
}
